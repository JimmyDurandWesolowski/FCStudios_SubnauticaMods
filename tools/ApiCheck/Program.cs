// ApiCheck: lists the game/Unity API a compiled mod references that no longer exists
// in a given game install, plus Harmony patch targets that can't be found.
//
// usage: ApiCheck <Managed dir> <report.md> <mod.dll> [mod.dll ...] [--ref <dir>]...
using Mono.Cecil;
using System.Text;

var managed = args[0];
var report = args[1];
var mods = new List<string>();
var refDirs = new List<string> { managed };
for (int i = 2; i < args.Length; i++)
{
    if (args[i] == "--ref") refDirs.Add(args[++i]);
    else mods.Add(args[i]);
}

var resolver = new DefaultAssemblyResolver();
foreach (var d in refDirs) resolver.AddSearchDirectory(d);
foreach (var m in mods) resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(m))!);

// Only references into assemblies shipped with the game are checked.
var gameAssemblies = Directory.EnumerateFiles(managed, "*.dll")
    .Select(Path.GetFileNameWithoutExtension).ToHashSet(StringComparer.OrdinalIgnoreCase);

var sb = new StringBuilder();
sb.AppendLine($"# Game API compatibility\n\nGame Managed dir: `{managed}`\n");
var summary = new List<string>();

foreach (var modPath in mods)
{
    var module = ModuleDefinition.ReadModule(modPath, new ReaderParameters { AssemblyResolver = resolver });
    var missingTypes = new SortedSet<string>();
    var missingMembers = new SortedDictionary<string, SortedSet<string>>(); // member -> users
    var missingPatches = new SortedSet<string>();
    int checkedRefs = 0;

    foreach (var tr in module.GetTypeReferences())
    {
        if (!IsGame(tr.Scope)) continue;
        checkedRefs++;
        if (Safe(() => tr.Resolve()) == null) missingTypes.Add($"{tr.FullName}  [{tr.Scope.Name}]");
    }

    // Map each member reference to the mod methods using it, for context.
    var users = new Dictionary<MemberReference, HashSet<string>>();
    foreach (var t in AllTypes(module))
    foreach (var md in t.Methods.Where(x => x.HasBody))
    foreach (var ins in md.Body.Instructions)
        if (ins.Operand is MemberReference mr && (mr is MethodReference || mr is FieldReference))
        {
            if (!users.TryGetValue(mr, out var set)) users[mr] = set = new();
            set.Add($"{t.Name}.{md.Name}");
        }

    foreach (var mr in module.GetMemberReferences())
    {
        var declaring = mr.DeclaringType?.GetElementType();
        if (declaring == null || !IsGame(declaring.Scope)) continue;
        checkedRefs++;
        object? resolved = mr switch
        {
            MethodReference m => Safe(() => m.Resolve()),
            FieldReference f => Safe(() => f.Resolve()),
            _ => mr
        };
        if (resolved != null) continue;
        if (Safe(() => declaring.Resolve()) == null) continue; // already reported as missing type
        var key = mr.FullName;
        var who = users.Where(kv => kv.Key.FullName == key).SelectMany(kv => kv.Value);
        if (!missingMembers.TryGetValue(key, out var s)) missingMembers[key] = s = new();
        foreach (var w in who) s.Add(w);
    }

    // Harmony patches declared with attributes: [HarmonyPatch(typeof(X), "Method", ...)].
    // Checks the target exists and that every patch parameter can be bound by Harmony
    // (a bad parameter name makes Harmony throw and abort PatchAll at runtime).
    foreach (var t in AllTypes(module))
    {
        var classInfo = PatchInfo(t.CustomAttributes);
        if (t.Methods.Any(m => m.Name is "TargetMethod" or "TargetMethods")) continue;
        var patchMethods = new List<(MethodDefinition m, PatchTarget info)>();
        foreach (var m in t.Methods)
        {
            var info = PatchInfo(m.CustomAttributes);
            bool isPatchMethod = m.Name is "Prefix" or "Postfix" or "Transpiler" or "Finalizer" ||
                                 m.CustomAttributes.Any(a => a.AttributeType.Name is "HarmonyPrefix" or "HarmonyPostfix" or "HarmonyTranspiler" or "HarmonyFinalizer");
            if (!classInfo.any && !info.any) continue;
            if (!isPatchMethod && !info.any) continue;
            patchMethods.Add((m, Merge(info, classInfo)));
        }

        foreach (var (pm, info) in patchMethods)
        {
            var where = $"{t.FullName}.{pm.Name}";
            if (info.type == null) continue;
            if (!IsGame(info.type.GetElementType().Scope)) continue;
            var td = Safe(() => info.type.Resolve());
            if (td == null) { missingPatches.Add($"`{where}` → type `{info.type.FullName}` not found"); continue; }

            List<MethodDefinition> candidates;
            string targetDesc;
            switch (info.kind)
            {
                case "Getter": candidates = FindProp(td, info.name ?? "")?.GetMethod is { } g ? new() { g } : new(); targetDesc = $"{td.FullName}.{info.name} (getter)"; break;
                case "Setter": candidates = FindProp(td, info.name ?? "")?.SetMethod is { } st ? new() { st } : new(); targetDesc = $"{td.FullName}.{info.name} (setter)"; break;
                case "Constructor": candidates = td.Methods.Where(x => x.Name == ".ctor").ToList(); targetDesc = $"{td.FullName} constructor"; break;
                case "StaticConstructor": candidates = td.Methods.Where(x => x.Name == ".cctor").ToList(); targetDesc = $"{td.FullName} static constructor"; break;
                default:
                    if (info.name == null) continue;
                    // Like Harmony's AccessTools: the most-derived type that declares the name wins.
                    candidates = new();
                    for (var cur = td; cur != null && candidates.Count == 0; cur = Safe(() => cur.BaseType?.Resolve()))
                        candidates = cur.Methods.Where(x => x.Name == info.name).ToList();
                    targetDesc = $"{td.FullName}.{info.name}";
                    break;
            }
            if (info.argTypes != null)
            {
                var wanted = info.argTypes.Select(a => a.FullName).ToList();
                candidates = candidates.Where(c => c.Parameters.Select(p => (p.ParameterType is ByReferenceType br ? br.ElementType : p.ParameterType).FullName)
                                                       .SequenceEqual(wanted.Select(w => w.TrimEnd('&')))).ToList();
            }
            if (candidates.Count == 0) { missingPatches.Add($"`{where}` → `{targetDesc}` not found"); continue; }
            if (candidates.Count > 1 && info.argTypes == null && info.kind == null)
            {
                missingPatches.Add($"`{where}` → `{targetDesc}` is ambiguous ({candidates.Count} overloads; Harmony will throw)");
                continue;
            }

            var target = candidates[0];
            foreach (var p in pm.Parameters)
            {
                var n = p.Name;
                if (n == "__result")
                {
                    var rt = target.ReturnType.FullName;
                    var pt = (p.ParameterType is ByReferenceType rbr ? rbr.ElementType : p.ParameterType).FullName;
                    if (rt == "System.Void")
                        missingPatches.Add($"`{where}` → uses `__result` but `{targetDesc}` returns void");
                    else if (pt != rt && pt != "System.Object")
                        missingPatches.Add($"`{where}` → `__result` is `{pt}` but `{targetDesc}` returns `{rt}`");
                    continue;
                }
                if (n is "__instance" or "__result" or "__state" or "__args" or "__originalMethod" or "__runOriginal" or "__exception" or "instructions" or "generator" or "original" or "__resultRef") continue;
                if (pm.Name == "Transpiler" || pm.CustomAttributes.Any(a => a.AttributeType.Name == "HarmonyTranspiler")) continue;
                if (n.StartsWith("___"))
                {
                    var field = n.Substring(3);
                    if (FindField(td, field) == null) missingPatches.Add($"`{where}` → field `{td.FullName}.{field}` (from `{n}`) not found");
                    continue;
                }
                if (n.StartsWith("__") && int.TryParse(n.Substring(2), out _)) continue;
                if (!target.Parameters.Any(tp => tp.Name == n))
                    missingPatches.Add($"`{where}` → parameter `{n}` not in `{targetDesc}({string.Join(", ", target.Parameters.Select(x => x.Name))})`");
            }
        }
    }

    var modName = Path.GetFileNameWithoutExtension(modPath);
    summary.Add($"| {modName} | {checkedRefs} | {missingTypes.Count} | {missingMembers.Count} | {missingPatches.Count} |");
    sb.AppendLine($"## {modName}\n");
    sb.AppendLine($"Checked {checkedRefs} references into game/Unity assemblies.\n");
    sb.AppendLine($"### Missing types ({missingTypes.Count})\n");
    foreach (var x in missingTypes) sb.AppendLine($"- `{x}`");
    sb.AppendLine($"\n### Missing members ({missingMembers.Count})\n");
    foreach (var (k, v) in missingMembers)
        sb.AppendLine($"- `{k}`{(v.Count > 0 ? " — used by " + string.Join(", ", v.Take(6)) + (v.Count > 6 ? $" (+{v.Count - 6})" : "") : "")}");
    sb.AppendLine($"\n### Harmony patch targets not found ({missingPatches.Count})\n");
    foreach (var x in missingPatches) sb.AppendLine($"- {x}");
    sb.AppendLine();
}

var head = "## Summary\n\n| Mod | Game refs checked | Missing types | Missing members | Broken Harmony targets |\n|---|---|---|---|---|\n" + string.Join("\n", summary) + "\n\n";
var text = sb.ToString();
var idx = text.IndexOf("## ", StringComparison.Ordinal);
File.WriteAllText(report, text[..idx] + head + text[idx..]);
Console.WriteLine(head);
return 0;

bool IsGame(IMetadataScope scope)
{
    var name = scope switch { AssemblyNameReference a => a.Name, ModuleDefinition m => m.Assembly.Name.Name, _ => scope.Name };
    return gameAssemblies.Contains(name) && !name.StartsWith("System") && name != "mscorlib" && name != "netstandard";
}

static T? Safe<T>(Func<T> f) where T : class { try { return f(); } catch { return null; } }

static IEnumerable<TypeDefinition> AllTypes(ModuleDefinition m)
{
    foreach (var t in m.Types) foreach (var x in Nested(t)) yield return x;
    static IEnumerable<TypeDefinition> Nested(TypeDefinition t)
    {
        yield return t;
        foreach (var n in t.NestedTypes) foreach (var x in Nested(n)) yield return x;
    }
}

static PatchTarget PatchInfo(IEnumerable<CustomAttribute> attrs)
{
    var r = new PatchTarget();
    foreach (var a in attrs.Where(a => a.AttributeType.Name == "HarmonyPatch"))
    {
        r.any = true;
        foreach (var arg in a.ConstructorArguments)
        {
            switch (arg.Value)
            {
                case TypeReference tr: r.type ??= tr; break;
                case string s: r.name ??= s; break;
                case CustomAttributeArgument[] arr when arr.All(x => x.Value is TypeReference):
                    r.argTypes ??= arr.Select(x => (TypeReference)x.Value).ToList(); break;
            }
            if (arg.Type.Name == "MethodType") r.kind = arg.Value switch { 1 => "Getter", 2 => "Setter", 3 => "Constructor", 4 => "StaticConstructor", _ => null };
        }
    }
    return r;
}

static PatchTarget Merge(PatchTarget method, PatchTarget cls) => new()
{
    any = method.any || cls.any,
    type = method.type ?? cls.type,
    name = method.name ?? cls.name,
    kind = method.kind ?? cls.kind,
    argTypes = method.argTypes ?? cls.argTypes
};

static IEnumerable<MethodDefinition> AllMethods(TypeDefinition? t)
{
    for (; t != null; t = Safe(() => t.BaseType?.Resolve()))
        foreach (var m in t.Methods) yield return m;
}

static FieldDefinition? FindField(TypeDefinition? t, string name)
{
    for (; t != null; t = Safe(() => t.BaseType?.Resolve()))
    {
        var f = t.Fields.FirstOrDefault(f => f.Name == name);
        if (f != null) return f;
    }
    return null;
}

static PropertyDefinition? FindProp(TypeDefinition? t, string name)
{
    for (; t != null; t = Safe(() => t.BaseType?.Resolve()))
    {
        var p = t.Properties.FirstOrDefault(p => p.Name == name);
        if (p != null) return p;
    }
    return null;
}
static bool FindMethod(TypeDefinition? t, string name)
{
    for (; t != null; t = Safe(() => t.BaseType?.Resolve()))
        if (t.Methods.Any(m => m.Name == name)) return true;
    return false;
}

class PatchTarget
{
    public bool any;
    public TypeReference? type;
    public string? name;
    public string? kind;
    public List<TypeReference>? argTypes;
}
