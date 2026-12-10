# Development tools for the Nautilus port

Not needed to build the mods (see `package.sh` and the GitHub Actions workflow). These are the
tools used to port and check them. The commands assume the workspace layout:

```
Subnautica/                 workspace
├── port/                   this repository
├── tools/dotnet, tools/ilspy, libs/BepInExPack, libs/Nautilus   ← tools/setup-workspace.sh
└── FCS_*/                  the original 2022 FCStudios release (DLL + Assets/), not downloadable
                            from here: package.sh copies each Assets/ folder into the package
```

Set up with `tools/setup-workspace.sh`, then, from the repository root,
`export DOTNET_ROOT=$PWD/../tools/dotnet` and use `$DOTNET_ROOT/dotnet` below.
`tools/Directory.Build.props` keeps the mods' build settings away from these tools. `G` is the Steam game folder
(`~/.local/share/Steam/steamapps/common/Subnautica`) with BepInEx and Nautilus installed;
`tools/game-install-manifest.txt` lists what was added to it.

## ApiCheck

Lists every game/Unity/Nautilus/BepInEx member a compiled mod uses that the given install doesn't
have, and every Harmony patch target that doesn't resolve (method, overload, parameter names,
`___field` injections, `__result` type). Run it after each change and after each game update.

```sh
$DOTNET_ROOT/dotnet build -c Release tools/ApiCheck/ApiCheck.csproj -o tools/ApiCheck/bin/out
$DOTNET_ROOT/dotnet tools/ApiCheck/bin/out/ApiCheck.dll "$G/Subnautica_Data/Managed" comparison/port-api-check.md \
  release/FCS_Nautilus_Port/BepInEx/plugins/FCS_*/FCS_*.dll \
  --ref "$G/BepInEx/core" --ref "$G/BepInEx/plugins/Nautilus"
```

It also accepts the DLLs of a GitHub Actions artifact.

## FcsCompare

Roslyn comparison of a decompiled DLL against C# source (types, members, enum values and
per-method fingerprints of calls, created types and strings). It produced `comparison/FCS_*.md`,
which showed that the GitHub source matches the 2022 release DLLs (except Home Solutions' jukebox).

```sh
# Inputs: the original source (worktree of fork/master) and the 2022 release DLLs decompiled with
# ilspycmd -p into ../decompiled/FCS_<Mod> (references: Libs/SN_Stable from the original source,
# Subnautica.GameLibs 71288 and BepInExPack_Subnautica 5.4.1901, i.e. the 2022 game)
git worktree add ../src/FCStudios_SubnauticaMods fork/master
$DOTNET_ROOT/dotnet build -c Release tools/FcsCompare/FcsCompare.csproj -o tools/FcsCompare/bin/out
$DOTNET_ROOT/dotnet tools/FcsCompare/bin/out/FcsCompare.dll \
  ../src/FCStudios_SubnauticaMods/FCS_AlterraHub/FCS_AlterraHub.csproj ../decompiled/FCS_AlterraHub \
  comparison/FCS_AlterraHub.md "TRACE;SUBNAUTICA;SUBNAUTICA_STABLE"
```

## Decompiling (ILSpy)

```sh
M="$G/Subnautica_Data/Managed"
../tools/ilspy/ilspycmd -p -o ../decompiled/game/Assembly-CSharp -r "$M" "$M/Assembly-CSharp.dll"
../tools/ilspy/ilspycmd -p -o ../decompiled/Nautilus -r "$M" -r "$G/BepInEx/core" \
  "$G/BepInEx/plugins/Nautilus/Nautilus.dll"
```

## Reports (`comparison/`)

- `port-api-check.md`: ApiCheck of the port against game build 83031 (0 missing, 0 Harmony problems).
- `game-api-compat-83031.md`: ApiCheck of the original 2022 DLLs against build 83031, i.e. what the
  port had to change.
- `FCS_*.md`: FcsCompare of the 2022 release DLLs against the GitHub source.
