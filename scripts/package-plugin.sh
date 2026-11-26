#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 || ! "$1" =~ ^(Dock|CargoHold|CaptainsLedger)$ ]]; then
  printf 'Usage: %s {Dock|CargoHold|CaptainsLedger}\n' "$0" >&2
  exit 2
fi

PLUGIN="$1"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
PLUGIN_DIR="$REPO_ROOT/OpenHarbor.Plugins.$PLUGIN"
PROJECT="$PLUGIN_DIR/OpenHarbor.Plugins.$PLUGIN.csproj"
FRONTEND_DIR="$PLUGIN_DIR/frontend"

if [[ -f "$FRONTEND_DIR/package-lock.json" ]]; then
  command -v npm >/dev/null 2>&1 || { printf 'Required command not found: npm\n' >&2; exit 1; }
  (cd "$FRONTEND_DIR" && npm ci && npm run build)
fi

command -v dotnet >/dev/null 2>&1 || { printf 'Required command not found: dotnet\n' >&2; exit 1; }
dotnet build "$PROJECT" --configuration Release
