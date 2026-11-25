#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd "$script_dir/.." && pwd)"
publish_dir="$repo_root/artifacts/publish/linux-arm64"
server_deploy_script="$repo_root/deploy/server-deploy-openharbor.sh"
remote_host="${DEPLOY_HOST:-xmaspi}"
deployment_id="openharbor-$(date +%Y%m%d%H%M%S)"
remote_deployment_dir="/webserver/deployments/$deployment_id"
remote_deploy_script="/webserver/deployments/server-deploy-openharbor.sh"

bash "$script_dir/publish-openharbor.sh"

ssh "$remote_host" "mkdir -p '$remote_deployment_dir'"
scp -r "$publish_dir/." "$remote_host:$remote_deployment_dir/"
scp "$server_deploy_script" "$remote_host:$remote_deploy_script"
ssh "$remote_host" "bash '$remote_deploy_script' '$remote_deployment_dir'"

printf 'Deployed Open Harbor to %s:%s\n' "$remote_host" "$remote_deployment_dir"
