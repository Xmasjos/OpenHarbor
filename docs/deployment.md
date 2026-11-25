# Raspberry Pi deployment

Open Harbor uses the Pi's `webserver.service` on port 443 for the local network. The unit file is [webserver.service](../deploy/webserver.service). It preserves the current mount requirements, `/mnt/primary/dotnet` runtime, `/etc/webserver/environment`, service account, and systemd hardening, while changing the application DLL to `OpenHarbor.dll` and allowing writes to Open Harbor's plugin storage.

The server-side activation script is [server-deploy-openharbor.sh](../deploy/server-deploy-openharbor.sh). It accepts a deployment directory beneath `/webserver/deployments`, syncs that directory into `/webserver/app` with `rsync --delete`, then restarts and checks `webserver.service`. This intentionally replaces the current OPS webapp.

## Set up from scratch

1. Mount `/webserver` and `/mnt/primary/dotnet` as expected by the unit. Install the .NET 10 runtime under `/mnt/primary/dotnet` and configure `/etc/webserver/environment` with `DOTNET_ROOT`, production environment, and the existing HTTPS URL, protocol, and certificate settings. The service grants permission to bind port 443; its configured URL must bind to the Pi's LAN interfaces.
2. Create persistent storage and deployment directories. The service account needs write access to data and managed plugin files; the SSH deployment account needs write access to deployments and `/webserver/app` for the existing helper.

   ```bash
   sudo mkdir -p /webserver/app /webserver/data/tmp /webserver/managed-plugins /webserver/deployments
   sudo chown dotnet:dotnet /webserver/data /webserver/data/tmp /webserver/managed-plugins
   ```

### Temporary directories

The service sets both `ASPNETCORE_TEMP` and `TMPDIR` to `/webserver/data/tmp`. `ASPNETCORE_TEMP` selects the destination for ASP.NET Core request buffering. `TMPDIR` changes the operating-system temp directory returned by `Path.GetTempPath()`; ASP.NET Core's Linux buffering code also uses this directory while creating temporary files. Setting only `ASPNETCORE_TEMP` may therefore fail when `/tmp` is not writable.

If the service cannot write to `/tmp`, point `TMPDIR` at an existing writable directory, such as `/webserver/data/tmp`, and keep `ASPNETCORE_TEMP` set there as well. Ensure the `dotnet` service account owns the directory or otherwise has write access, then restart `webserver.service` so the process receives the updated environment.

Use `/health/detailed` to check both locations. `systemTempPath`, `systemTempExists`, and `systemTempWritable` show the OS temp directory used by `Path.GetTempPath()`; `aspNetCoreTempPath`, `aspNetCoreTempExists`, and `aspNetCoreTempWritable` show the ASP.NET Core buffering directory. The write checks create and remove a probe file. Both directories must exist and be writable for the health check to report `Healthy`.

3. Install and enable the unit:

   ```bash
   sudo install -m 0644 deploy/webserver.service /etc/systemd/system/webserver.service
   sudo systemctl daemon-reload
   sudo systemctl enable webserver.service
   ```

4. From a build machine with Bash, the .NET 10 SDK, and SSH access to `xmaspi`, deploy Open Harbor using the steps below. The client script copies the server-side activation script from this repository to the Pi before calling it. The unit's `ConditionPathExists` requires `OpenHarbor.dll` in `/webserver/app`; the activation script places it there and restarts the service.

The existing `/etc/webserver/environment` can be retained if it has suitable Open Harbor settings. Add `PLUGIN_ADMIN_USERNAME` and `PLUGIN_ADMIN_PASSWORD` before first startup. Keep the HTTPS binding and certificate values private.

The app's configured relative paths resolve from `/webserver/app`; its SQLite databases and managed plugins therefore live in `/webserver/data` and `/webserver/managed-plugins`. The deployment helper only syncs `/webserver/app`, so those persistent directories are retained.

## Deploy or reapply

From the repository root on the build machine:

```bash
bash scripts/deploy-openharbor.sh
```

`publish-openharbor.sh` creates the framework-dependent `linux-arm64` build. `deploy-openharbor.sh` stages it in a uniquely named directory under `/webserver/deployments`, copies the server-side activation script there, and calls it with the new deployment directory. Set `DEPLOY_HOST` to override `xmaspi` if needed.

The same process can be applied manually:

```bash
bash scripts/publish-openharbor.sh
ssh xmaspi 'mkdir -p /webserver/deployments/openharbor-YYYYMMDDHHMMSS'
scp -r artifacts/publish/linux-arm64/. xmaspi:/webserver/deployments/openharbor-YYYYMMDDHHMMSS/
scp deploy/server-deploy-openharbor.sh xmaspi:/webserver/deployments/server-deploy-openharbor.sh
ssh xmaspi 'bash /webserver/deployments/server-deploy-openharbor.sh /webserver/deployments/openharbor-YYYYMMDDHHMMSS'
```

Replace the example deployment directory name in all commands with the same unique name. After deployment, verify `systemctl status webserver.service` on the Pi and open the Pi's HTTPS address from a device on the local network.

## First Open Harbor startup

Open Harbor uses `PLUGIN_ADMIN_USERNAME` and `PLUGIN_ADMIN_PASSWORD` for its administrator login. Build the Dock bundle with `bash OpenHarbor.Plugins.Dock/package-plugin.sh`, then upload `OpenHarbor.Plugins.Dock/artifacts/OpenHarbor.Dock.zip` through the recovery/admin UI to provide the dashboard at `/`. Plugin files and catalog data persist outside `/webserver/app`.
