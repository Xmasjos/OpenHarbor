#!/usr/bin/env bash
set -Eeuo pipefail

deployments_dir="$(realpath -e -- "$(dirname -- "$0")")"
app_dir=/webserver/app

if [[ $# -ne 1 ]]; then
  printf 'Usage: %s DEPLOYMENT_DIRECTORY\n' "$0" >&2
  exit 2
fi

source_dir="$(realpath -e -- "$1")"
if [[ ! -d "$source_dir" ]]; then
  printf 'Deployment directory does not exist: %s\n' "$1" >&2
  exit 1
fi

case "$source_dir" in
  "$deployments_dir"/*) ;;
  *)
    printf 'Deployment directory must be inside %s\n' "$deployments_dir" >&2
    exit 1
    ;;
esac

if [[ "$source_dir" == "$deployments_dir" ]]; then
  printf 'Specify a deployment subdirectory, not %s\n' "$deployments_dir" >&2
  exit 1
fi

rsync --archive --delete -- "$source_dir"/ "$app_dir"/
sudo -n systemctl restart webserver.service
sudo -n systemctl is-active --quiet webserver.service

printf 'Deployed %s and restarted webserver.service\n' "$source_dir"
