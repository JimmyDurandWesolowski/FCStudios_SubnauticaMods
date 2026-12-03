#!/usr/bin/env bash
# Builds all six FCS mods (Release) and assembles a drop-in BepInEx package:
#   release/FCS_Nautilus_Port/BepInEx/plugins/<Mod>/{<Mod>.dll, Assets/...}
# Assets (asset bundles, icons, audio, encyclopedia data) are taken from the original 2022 mod
# folders, which are not part of the source repository.
#
# usage: ./package.sh [ORIGINAL_MODS_DIR] [GAME_DIR]
set -euo pipefail

HERE="$(cd "$(dirname "$0")" && pwd)"
ORIGINALS="${1:-$HERE/..}"
GAME_DIR="${2:-$HOME/.local/share/Steam/steamapps/common/Subnautica}"
if [ -z "${DOTNET:-}" ]; then
  if [ -x "$HERE/../tools/dotnet/dotnet" ]; then
    DOTNET="$HERE/../tools/dotnet/dotnet"
    export DOTNET_ROOT="$(dirname "$DOTNET")"   # private SDK copy, not installed system-wide
  else
    DOTNET=dotnet                              # e.g. GitHub Actions (actions/setup-dotnet)
  fi
fi
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
# Without a game install at GAME_DIR, the build references NuGet packages instead
# (see Directory.Build.props, UseGameLibsPackage).

MODS=(FCS_AlterraHub FCS_EnergySolutions FCS_HomeSolutions FCS_LifeSupportSolutions FCS_ProductionSolutions FCS_StorageSolutions)

for mod in "${MODS[@]}"; do
  echo "== building $mod"
  "$DOTNET" build -c Release "$HERE/$mod/$mod.csproj" -p:GameDir="$GAME_DIR" -v quiet -nologo
done

OUT="$HERE/release/FCS_Nautilus_Port"
rm -rf "$OUT"
for mod in "${MODS[@]}"; do
  dest="$OUT/BepInEx/plugins/$mod"
  mkdir -p "$dest"
  cp "$HERE/build/$mod/$mod.dll" "$dest/"
  # Third-party runtime dependencies copied next to the plugin (HomeSolutions uses NAudio).
  find "$HERE/build/$mod" -maxdepth 1 -name '*.dll' ! -name "$mod.dll" ! -name 'FCS_AlterraHub.dll' -exec cp {} "$dest/" \;
  if [ -d "$ORIGINALS/$mod/Assets" ]; then
    cp -r "$ORIGINALS/$mod/Assets" "$dest/"
  else
    echo "WARNING: no Assets folder found for $mod in $ORIGINALS" >&2
  fi
done
cp "$HERE/INSTALL.md" "$HERE/PORTING_NOTES.md" "$OUT/" 2>/dev/null || true

# Prerequisites for the test machine: BepInExPack 5.4.2305 and Nautilus (the versions built against).
LIBS="$HERE/../libs"
if [ -d "$LIBS/BepInExPack/BepInExPack" ] && [ -f "$LIBS/Nautilus/lib/net472/Nautilus.dll" ]; then
  mkdir -p "$OUT/prerequisites/Nautilus"
  cp -r "$LIBS/BepInExPack/BepInExPack" "$OUT/prerequisites/BepInExPack"
  cp "$LIBS/Nautilus/lib/net472/Nautilus.dll" "$OUT/prerequisites/Nautilus/"
else
  echo "WARNING: prerequisites not found in $LIBS; package will not include BepInEx/Nautilus" >&2
fi

(cd "$HERE/release" && rm -f FCS_Nautilus_Port.zip && zip -qr FCS_Nautilus_Port.zip FCS_Nautilus_Port)
echo "Package: $HERE/release/FCS_Nautilus_Port.zip"
