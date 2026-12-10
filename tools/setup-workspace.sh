#!/usr/bin/env bash
# Recreates the downloadable parts of the workspace around this repository (one level up):
#   ../tools/dotnet   .NET 10 SDK (private copy; package.sh uses it when present)
#   ../tools/ilspy    ilspycmd (decompiler)
#   ../libs/BepInExPack/BepInExPack   BepInExPack 5.4.2305 (Thunderstore), bundled by package.sh
#   ../libs/Nautilus/lib/net472       Nautilus 1.0.0-pre.56 (NuGet), bundled by package.sh
# Each step is skipped when its target already exists.
#
# usage: tools/setup-workspace.sh [WORKSPACE_DIR]   (default: parent of the repository)
set -euo pipefail

REPO="$(cd "$(dirname "$0")/.." && pwd)"
WS="${1:-$(dirname "$REPO")}"
DL="$WS/downloads"
mkdir -p "$DL" "$WS/tools" "$WS/libs"

fetch() { [ -f "$2" ] || curl -fsSL --retry 3 -o "$2" "$1"; }

if [ ! -x "$WS/tools/dotnet/dotnet" ]; then
  echo "== .NET 10 SDK"
  fetch https://dot.net/v1/dotnet-install.sh "$DL/dotnet-install.sh"
  bash "$DL/dotnet-install.sh" --channel 10.0 --install-dir "$WS/tools/dotnet" --no-path
fi
export DOTNET_ROOT="$WS/tools/dotnet" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

if [ ! -x "$WS/tools/ilspy/ilspycmd" ]; then
  echo "== ilspycmd"
  "$DOTNET_ROOT/dotnet" tool install ilspycmd --version 11.2.0.10050 --tool-path "$WS/tools/ilspy"
fi

if [ ! -d "$WS/libs/BepInExPack/BepInExPack" ]; then
  echo "== BepInExPack 5.4.2305"
  fetch https://thunderstore.io/package/download/Subnautica_Modding/BepInExPack/5.4.2305/ "$DL/BepInExPack_5.4.2305.zip"
  unzip -q -o "$DL/BepInExPack_5.4.2305.zip" -d "$WS/libs/BepInExPack"
fi

if [ ! -f "$WS/libs/Nautilus/lib/net472/Nautilus.dll" ]; then
  echo "== Nautilus 1.0.0-pre.56"
  fetch https://api.nuget.org/v3-flatcontainer/subnautica.nautilus/1.0.0-pre.56/subnautica.nautilus.1.0.0-pre.56.nupkg "$DL/subnautica.nautilus.1.0.0-pre.56.nupkg"
  unzip -q -o "$DL/subnautica.nautilus.1.0.0-pre.56.nupkg" -d "$WS/libs/Nautilus"
fi

echo "Workspace ready: $WS"
