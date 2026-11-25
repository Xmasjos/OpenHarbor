#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd "$script_dir/.." && pwd)"
publish_dir="$repo_root/artifacts/publish/linux-arm64"

dotnet publish "$repo_root/OpenHarbor/OpenHarbor.csproj" \
  --configuration Release \
  --runtime linux-arm64 \
  --self-contained false \
  --output "$publish_dir"

printf 'Published Open Harbor to %s\n' "$publish_dir"
