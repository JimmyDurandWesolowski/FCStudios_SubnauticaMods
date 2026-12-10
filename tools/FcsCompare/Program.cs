// FcsCompare: structural comparison of a decompiled assembly (ILSpy project output)
// against the original C# source tree, using Roslyn syntax trees only (no compilation).
//
// usage: FcsCompare <csproj of original source> <decompiled dir> <report.md> [DEFINE;DEFINE...]
//
// It compares: type inventory, member inventory (name + parameter count), enum members,
// and for every matched method/ctor/accessor a body fingerprint made of
// invoked member names, created types and string literals.
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length < 3) { Console.Error.WriteLine("usage: FcsCompare <csproj> <decompiledDir> <report.md> [defines]"); return 2; }
var csproj = Path.GetFullPath(args[0]);
var decompDir = Path.GetFullPath(args[1]);
var reportPath = args[2];
var defines = (args.Length > 3 ? args[3] : "TRACE;SUBNAUTICA;SUBNAUTICA_STABLE").Split(';', StringSplitOptions.RemoveEmptyEntries);
var opts = new CSharpParseOptions(LanguageVersion.Preview, preprocessorSymbols: defines);

var srcFiles = CompileItems(csproj).Where(File.Exists).Distinct().ToList();
var decFiles = Directory.EnumerateFiles(decompDir, "*.cs", SearchOption.AllDirectories)
    .Where(f => !f.Contains("/obj/") && !f.EndsWith("AssemblyInfo.cs")).ToList();

var src = Collect(srcFiles, opts);
var dec = Collect(decFiles, opts);

var sb = new StringBuilder();
var modName = Path.GetFileNameWithoutExtension(csproj);
sb.AppendLine($"# {modName}: decompiled vs GitHub source\n");
sb.AppendLine($"- Source files compiled (per csproj): {srcFiles.Count}; decompiled files: {decFiles.Count}");
sb.AppendLine($"- Types: source {src.Types.Count}, decompiled {dec.Types.Count}");
sb.AppendLine($"- Members: source {src.Members.Count}, decompiled {dec.Members.Count}\n");

var typesOnlySrc = src.Types.Keys.Except(dec.Types.Keys).OrderBy(x => x).ToList();
var typesOnlyDec = dec.Types.Keys.Except(src.Types.Keys).OrderBy(x => x).ToList();
var commonTypes = src.Types.Keys.Intersect(dec.Types.Keys).ToHashSet();

// Members only compared for types present on both sides.
var memOnlySrc = src.Members.Keys.Where(k => commonTypes.Contains(TypeOf(k))).Except(dec.Members.Keys).OrderBy(x => x).ToList();
var memOnlyDec = dec.Members.Keys.Where(k => commonTypes.Contains(TypeOf(k))).Except(src.Members.Keys).OrderBy(x => x).ToList();

var bodyDiffs = new List<(string key, double callSim, double litSim, string detail)>();
int bodiesCompared = 0, bodiesIdentical = 0;
foreach (var key in src.Members.Keys.Intersect(dec.Members.Keys).OrderBy(x => x))
{
    var a = src.Members[key]; var b = dec.Members[key];
    if (a.Calls == null || b.Calls == null) continue;
    bodiesCompared++;
    var cs = Jaccard(a.Calls, b.Calls);
    var ls = Jaccard(a.Literals, b.Literals);
    if (cs >= 0.999 && ls >= 0.999) { bodiesIdentical++; continue; }
    var d = new StringBuilder();
    var cOnlyS = a.Calls.Except(b.Calls).ToList(); var cOnlyD = b.Calls.Except(a.Calls).ToList();
    var lOnlyS = a.Literals.Except(b.Literals).ToList(); var lOnlyD = b.Literals.Except(a.Literals).ToList();
    if (cOnlyS.Count > 0) d.Append($" calls only in source: `{string.Join("`, `", cOnlyS.Take(8))}`;");
    if (cOnlyD.Count > 0) d.Append($" calls only in binary: `{string.Join("`, `", cOnlyD.Take(8))}`;");
    if (lOnlyS.Count > 0) d.Append($" literals only in source: {string.Join(", ", lOnlyS.Take(5).Select(Q))};");
    if (lOnlyD.Count > 0) d.Append($" literals only in binary: {string.Join(", ", lOnlyD.Take(5).Select(Q))};");
    bodyDiffs.Add((key, cs, ls, d.ToString()));
}

var callDiffs = bodyDiffs.Where(x => x.callSim < 0.999).OrderBy(x => x.callSim).ToList();
var litOnlyDiffs = bodyDiffs.Where(x => x.callSim >= 0.999).ToList();

sb.AppendLine("## Summary\n");
sb.AppendLine($"| Check | Count |\n|---|---|");
sb.AppendLine($"| Types only in source | {typesOnlySrc.Count} |");
sb.AppendLine($"| Types only in binary | {typesOnlyDec.Count} |");
sb.AppendLine($"| Members only in source (shared types) | {memOnlySrc.Count} |");
sb.AppendLine($"| Members only in binary (shared types) | {memOnlyDec.Count} |");
sb.AppendLine($"| Method bodies compared | {bodiesCompared} |");
sb.AppendLine($"| Bodies with identical fingerprint | {bodiesIdentical} |");
sb.AppendLine($"| Bodies whose calls differ | {callDiffs.Count} |");
sb.AppendLine($"| Bodies whose only difference is literals | {litOnlyDiffs.Count} |\n");

Section("Types only in source", typesOnlySrc.Select(t => $"`{t}` ({Rel(src.Types[t])})"));
Section("Types only in binary", typesOnlyDec.Select(t => $"`{t}`"));
Section("Members only in source", memOnlySrc.Select(m => $"`{m}`"));
Section("Members only in binary", memOnlyDec.Select(m => $"`{m}`"));
Section("Bodies whose calls differ (lowest similarity first)", callDiffs.Select(x => $"`{x.key}` calls {x.callSim:P0}, literals {x.litSim:P0} —{x.detail}"));
Section("Bodies differing only in literals", litOnlyDiffs.Select(x => $"`{x.key}` literals {x.litSim:P0} —{x.detail}"));

File.WriteAllText(reportPath, sb.ToString());
Console.WriteLine($"{modName}: types src/dec {src.Types.Count}/{dec.Types.Count}, onlySrc {typesOnlySrc.Count}, onlyDec {typesOnlyDec.Count}, members onlySrc {memOnlySrc.Count}, onlyDec {memOnlyDec.Count}, bodies {bodiesCompared} identical {bodiesIdentical} callDiff {callDiffs.Count} litDiff {litOnlyDiffs.Count}");
return 0;

void Section(string title, IEnumerable<string> lines)
{
    var l = lines.ToList();
    sb.AppendLine($"## {title} ({l.Count})\n");
    if (l.Count == 0) { sb.AppendLine("_none_\n"); return; }
    foreach (var x in l) sb.AppendLine($"- {x}");
    sb.AppendLine();
}
string Rel(string p) => Path.GetRelativePath(Path.GetDirectoryName(csproj)!, p);
static string Q(string s) => "\"" + (s.Length > 60 ? s[..60] + "…" : s).Replace("\n", "\\n") + "\"";
static string TypeOf(string memberKey) => memberKey[..memberKey.IndexOf("::", StringComparison.Ordinal)];
static double Jaccard(HashSet<string> a, HashSet<string> b)
    => a.Count + b.Count == 0 ? 1 : (double)a.Intersect(b).Count() / a.Union(b).Count();

// Collects <Compile Include> items from the csproj, from imported .targets files and from
// shared-project .projitems. Paths are resolved case-insensitively because the projects were
// authored on Windows (e.g. csproj says "Mono\" while the folder on disk is "mono/").
static List<string> CompileItems(string csprojPath)
{
    var dir = Path.GetDirectoryName(csprojPath)!;
    var solutionDir = Path.GetDirectoryName(dir)! + "/";
    var files = new List<string>();
    var visited = new HashSet<string>();
    Scan(csprojPath, dir);
    return files;

    void Scan(string projFile, string baseDir)
    {
        if (!visited.Add(projFile)) return;
        var text = File.ReadAllText(projFile);
        foreach (Match m in Regex.Matches(text, "<Compile Include=\"([^\"]+)\""))
        {
            var p = Expand(m.Groups[1].Value, Path.GetDirectoryName(projFile)!);
            var resolved = ResolveCaseInsensitive(Path.IsPathRooted(p) ? p : Path.Combine(baseDir, p));
            if (resolved != null) files.Add(resolved);
        }
        foreach (Match m in Regex.Matches(text, "<Import Project=\"([^\"]+\\.(?:projitems|targets))\""))
        {
            var p = Expand(m.Groups[1].Value, Path.GetDirectoryName(projFile)!);
            var resolved = ResolveCaseInsensitive(Path.IsPathRooted(p) ? p : Path.Combine(baseDir, p));
            if (resolved != null) Scan(resolved, Path.GetDirectoryName(resolved)!);
        }
    }

    string Expand(string p, string thisFileDir) => p
        .Replace("$(SolutionDir)", solutionDir)
        .Replace("$(MSBuildThisFileDirectory)", thisFileDir + "/")
        .Replace('\\', '/');
}

static string? ResolveCaseInsensitive(string path)
{
    var full = Path.GetFullPath(path);
    if (File.Exists(full)) return full;
    var parts = full.Split('/', StringSplitOptions.RemoveEmptyEntries);
    var cur = "/";
    foreach (var part in parts)
    {
        var next = Path.Combine(cur, part);
        if (!File.Exists(next) && !Directory.Exists(next))
        {
            if (!Directory.Exists(cur)) return null;
            next = Directory.EnumerateFileSystemEntries(cur)
                .FirstOrDefault(e => string.Equals(Path.GetFileName(e), part, StringComparison.OrdinalIgnoreCase));
            if (next == null) return null;
        }
        cur = next;
    }
    return File.Exists(cur) ? cur : null;
}

static Model Collect(IEnumerable<string> files, CSharpParseOptions opts)
{
    var model = new Model();
    foreach (var f in files)
    {
        var root = CSharpSyntaxTree.ParseText(File.ReadAllText(f), opts, f).GetRoot();
        foreach (var t in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            var tn = TypeName(t);
            model.Types.TryAdd(tn, f);
            if (t is EnumDeclarationSyntax e)
            {
                foreach (var em in e.Members) model.Members.TryAdd($"{tn}::{em.Identifier.Text}", new Member());
                continue;
            }
            if (t is not TypeDeclarationSyntax td) continue;
            foreach (var m in td.Members)
            {
                switch (m)
                {
                    case MethodDeclarationSyntax md:
                        Add(model, $"{tn}::{md.Identifier.Text}({md.ParameterList.Parameters.Count})", (SyntaxNode?)md.Body ?? md.ExpressionBody);
                        break;
                    case ConstructorDeclarationSyntax cd:
                        var ck = $"{tn}::{(cd.Modifiers.Any(SyntaxKind.StaticKeyword) ? ".cctor" : ".ctor")}({cd.ParameterList.Parameters.Count})";
                        Add(model, ck, (SyntaxNode?)cd.Body ?? cd.ExpressionBody);
                        break;
                    case PropertyDeclarationSyntax pd:
                        Add(model, $"{tn}::{pd.Identifier.Text}", null);
                        if (pd.ExpressionBody != null) Add(model, $"{tn}::get_{pd.Identifier.Text}", pd.ExpressionBody);
                        foreach (var acc in pd.AccessorList?.Accessors ?? default)
                            if (acc.Body != null || acc.ExpressionBody != null)
                                Add(model, $"{tn}::{acc.Keyword.Text}_{pd.Identifier.Text}", (SyntaxNode?)acc.Body ?? acc.ExpressionBody);
                        break;
                    case IndexerDeclarationSyntax ix:
                        Add(model, $"{tn}::this[]", null);
                        break;
                    case FieldDeclarationSyntax fd:
                        foreach (var v in fd.Declaration.Variables) Add(model, $"{tn}::{v.Identifier.Text}", null);
                        break;
                    case EventFieldDeclarationSyntax ef:
                        foreach (var v in ef.Declaration.Variables) Add(model, $"{tn}::{v.Identifier.Text}", null);
                        break;
                    case EventDeclarationSyntax ed:
                        Add(model, $"{tn}::{ed.Identifier.Text}", null);
                        break;
                    case OperatorDeclarationSyntax od:
                        Add(model, $"{tn}::op_{od.OperatorToken.Text}({od.ParameterList.Parameters.Count})", (SyntaxNode?)od.Body ?? od.ExpressionBody);
                        break;
                    case ConversionOperatorDeclarationSyntax co:
                        Add(model, $"{tn}::op_{co.ImplicitOrExplicitKeyword.Text}_{co.Type}", (SyntaxNode?)co.Body ?? co.ExpressionBody);
                        break;
                    case DestructorDeclarationSyntax dd:
                        Add(model, $"{tn}::Finalize", dd.Body);
                        break;
                }
            }
        }
        // File-level delegates count as types too.
        foreach (var d in root.DescendantNodes().OfType<DelegateDeclarationSyntax>())
            model.Types.TryAdd(Ns(d) + d.Identifier.Text + Arity(d.TypeParameterList), f);
    }
    return model;
}

static void Add(Model model, string key, SyntaxNode? body)
{
    if (model.Members.ContainsKey(key)) key += "#overload" + model.Members.Keys.Count(k => k.StartsWith(key));
    var m = new Member();
    if (body != null)
    {
        m.Calls = new HashSet<string>();
        m.Literals = new HashSet<string>();
        foreach (var n in body.DescendantNodesAndSelf())
        {
            switch (n)
            {
                case InvocationExpressionSyntax inv:
                    var name = LastName(inv.Expression);
                    if (name != null && name != "nameof") m.Calls.Add(name);
                    break;
                case BaseObjectCreationExpressionSyntax oc when oc is ObjectCreationExpressionSyntax o:
                    m.Calls.Add("new " + TypeLast(o.Type));
                    break;
                case LiteralExpressionSyntax lit when lit.IsKind(SyntaxKind.StringLiteralExpression):
                    if (lit.Token.ValueText.Length > 0) m.Literals.Add(lit.Token.ValueText);
                    break;
                case InterpolatedStringTextSyntax its:
                    var s = its.TextToken.ValueText.Trim();
                    if (s.Length > 0) m.Literals.Add(s);
                    break;
            }
        }
        // string.Format / Concat are frequently introduced or removed by the compiler/decompiler.
        m.Calls.RemoveWhere(c => c is "Format" or "Concat" or "ToString");
    }
    model.Members[key] = m;
}

static string? LastName(ExpressionSyntax e) => e switch
{
    IdentifierNameSyntax i => i.Identifier.Text,
    GenericNameSyntax g => g.Identifier.Text,
    MemberAccessExpressionSyntax ma => LastName(ma.Name),
    MemberBindingExpressionSyntax mb => LastName(mb.Name),
    QualifiedNameSyntax q => LastName(q.Right),
    AliasQualifiedNameSyntax a => LastName(a.Name),
    _ => null
};
static string TypeLast(TypeSyntax t) => t switch
{
    QualifiedNameSyntax q => TypeLast(q.Right),
    GenericNameSyntax g => g.Identifier.Text,
    IdentifierNameSyntax i => i.Identifier.Text,
    AliasQualifiedNameSyntax a => TypeLast(a.Name),
    _ => t.ToString()
};

static string Arity(TypeParameterListSyntax? tp) => tp == null || tp.Parameters.Count == 0 ? "" : "`" + tp.Parameters.Count;
static string TypeName(BaseTypeDeclarationSyntax t)
{
    var name = t.Identifier.Text + (t is TypeDeclarationSyntax td ? Arity(td.TypeParameterList) : "");
    for (var p = t.Parent; p != null; p = p.Parent)
        if (p is BaseTypeDeclarationSyntax outer) name = (outer.Identifier.Text + (outer is TypeDeclarationSyntax otd ? Arity(otd.TypeParameterList) : "")) + "+" + name;
    return Ns(t) + name;
}
static string Ns(SyntaxNode n)
{
    var parts = n.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Select(x => x.Name.ToString()).Reverse().ToList();
    return parts.Count == 0 ? "" : string.Join(".", parts) + ".";
}

class Model
{
    public Dictionary<string, string> Types = new();
    public Dictionary<string, Member> Members = new();
}
class Member
{
    public HashSet<string>? Calls;
    public HashSet<string> Literals = new();
}
