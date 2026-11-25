# Backend Subspec

## Runtime And Persistence

- Keep the existing ASP.NET Core .NET 10 web application as the host for the PoC.
- Add EF Core with the SQLite provider at versions compatible with the target .NET runtime. Store the database at a configured writable data location; do not place it under a public web root.
- Persist plugin records with a stable ID, display name, route subpath, currently active managed bundle directory relative path, enabled flag, and normal creation/update timestamps if useful for operations. The active bundle contains exactly one entry DLL, its private dependencies, and the matching optional public assets.
- Treat names as labels. Require route subpaths to be valid, normalized, and unique without regard to case so plugin routes cannot collide.
- Keep runtime status separate from editable catalog data. Status is computed for the current process and includes disabled, loaded, and failed outcomes plus diagnostics.
- Maintain a startup snapshot/revision so the admin API can report when persisted catalog changes differ from the currently active plugin set.

## Plugin File Management

- Configure a single managed plugin root outside static web roots. Resolve selected version directories against it, canonicalize the result, and reject traversal or symlink/path resolutions that escape the root.
- Enumerate only installed plugin records/current bundles under managed storage; do not accept arbitrary client-supplied absolute paths.
- Accept ZIP bundles containing a manifest, one entry DLL, its private dependencies, and optional public assets under `public/`. Enforce configurable archive size and entry limits, reject absolute paths and traversal (including ZIP-slip paths), validate the manifest and final extracted paths, and extract to staging before atomic activation.
- Store only one active bundle per plugin record. After a replacement bundle validates and is activated, remove the prior bundle; rollback requires the administrator to upload a previously saved ZIP. A DLL is executable code; authentication and trusted-operator assumptions apply to upload.
- On record delete, remove the catalog entry first. If the administrator separately approved bundle removal and no remaining record references that bundle, delete its managed directory; otherwise retain it. Handle file-operation failures visibly and avoid deleting shared bundles.
- The `public/` directory is optional and part of the version bundle. Serve only its contents beneath the plugin's route subpath; do not expose the containing DLL directory.

## Plugin Contract And Startup Composition

- Define a small shared plugin contract assembly referenced by both host and plugin projects. A plugin entry point should expose its version as an opaque string, without host-side scheme or format validation, and provide a service-registration hook that receives a staging `IServiceCollection` and configuration, and an endpoint-mapping hook that receives a route group created by the host for the configured subpath.
- Expose the optional application descriptor as a nullable subobject on `IPluginEntry`, not as a separate capability interface. A null value means the plugin has no user-facing application. When present, the descriptor carries its own name, a string containing plugin-supplied SVG markup, and a launch mode enum with two values: dashboard window or new browser tab. This declaration is authoritative; do not infer launchability from public assets or add a separate administrator override in the PoC.
- Expose dashboard capability as a separate optional subobject on `IPluginEntry`. Store one administrator-selected dashboard provider globally, defaulting to the bundled Dock plugin; only enabled providers are eligible. Apply selection changes on next startup. If the selected dashboard cannot load, retain the host recovery page.
- After authentication, serve the selected dashboard plugin's `index.html` at `/` without redirecting. Keep its API endpoints under its configured plugin route subpath; serve its public assets using the configured public-folder route.
- Apply lightweight SVG checks without adding a general-purpose sanitizer: bound the string length, parse XML with DTD/external entities disabled, require an SVG root, and reject script/foreign-content, event-handler attributes, and external references. An invalid icon should produce a diagnostic and use a fallback, not fail plugin activation.
- Keep the structural application descriptor and abstract UI component semantics (for example, Button, Text, and layout primitives) in the plugin-server contract. App plugins own their interaction logic; the selected dashboard plugin renders these components and owns the graphical launcher, window shell, and visual language. Do not put the dashboard's visual implementation in the host core or make the host interpret a full UI-description language.
- A plugin declaring dashboard-window mode provides a compiled browser module at the fixed `/window.js` path in its public folder; React source may use JSX/TSX and is built/transpiled before deployment. The module default-exports a React component rendered in the selected dashboard's React tree, without an iframe, and uses host-defined abstract components for its feature UI. Do not add a plugin-specific module-path field to the application descriptor. A plugin declaring new-tab mode serves its standalone UI at `/` using an `index.html` fallback. The host serves ready-to-run plugin assets and must not require a package manager or external registry at runtime. Define the browser-module packaging and component-sharing contract before implementing the Dock plugin.
- Serve one host-owned React/UI-contract runtime for in-page plugins. Dashboard and app bundles must externalize React and the UI SDK and import the same host-served instances; do not bundle duplicate copies into plugins. The stable runtime URL and exact import-map/build configuration remain to be defined.
- Use a fixed same-origin ESM URL (`/_host/plugin-ui.js`) for the shared runtime import; browser modules must not depend on npm-style package-name resolution or an import map.
- Do not require or run a plugin-authoring SDK or package manager in the PoC. Plugins provide ready-to-serve assets at the agreed conventional paths. Developers may use any local toolchain to produce them; a prescribed SDK/build workflow may be introduced later.
- Export semantic React components directly from the host UI runtime for app modules to import. The initial component set is `Button`, `Label`, `Text`, `Input`, `Form`, `Layout`, `Checkbox`, `Toggle`, and `Upload`. The runtime's abstract wrappers resolve graphical implementations from a React context provider; the selected dashboard wraps each app with a provider that supplies its implementations.
- Export `TextArea` as a semantic primitive for accessible multiline input; Dock backs it with its existing `Input.TextArea` implementation.
- Use React as the shared in-page UI framework for dashboard plugins and dashboard-window app modules. The dashboard passes context and abstract components into app modules; app actions return through explicit callbacks or events.
- Permit any compatible plugin to provide the dashboard UI; Dock is the bundled default implementation.
- Load enabled plugin assemblies at startup using a plugin-aware `AssemblyLoadContext` and dependency resolution rooted in the plugin's managed directory. Ensure the shared contract assembly resolves to the host's contract assembly so interface identity is shared.
- Collect a plugin's service descriptors separately and merge them into the host service collection only after its registration hook succeeds. This limits partial DI registration on failure but is not a security boundary; plugins remain trusted code.
- Build the host provider after plugin service registration; map plugin endpoints under a route group derived from the validated route subpath. Do not permit plugins to map routes outside their group through the supported contract.
- Keep all plugin registrations in the shared host container for the PoC. Document service lifetime and collision consequences: plugin singletons live for the host lifetime, duplicate service registrations can affect resolution, and registrations cannot be removed for runtime unload.
- Isolate load and service-registration failures per plugin, record diagnostics, and continue startup with the admin UI and healthy plugins.
- Validate endpoint mapping failure behavior in an implementation spike. Arbitrary endpoint registration can have partial side effects if a plugin throws while mapping; the adapter must either stage mappings before commit or constrain the contract so failed mapping leaves no active plugin routes. Do not claim strict route isolation until that behavior is tested.
- Load no plugin or plugin-owned assets for disabled records. Changes to enabled state, files, paths, or route subpath are applied on the next startup only.

## HTTP Surface

Expose an authenticated admin API suitable for Razor Pages and a future React client. Exact route naming may be refined during implementation; the initial resource surface is:

- List, create, read, update, and delete plugin records.
- Upload a ZIP bundle as a new plugin or atomic replacement for an existing plugin; report the plugin-declared current version in record/status results.
- Return runtime status/diagnostics and whether a restart is pending.
- Accept a graceful restart request.

Validate DTOs server-side, enforce anti-forgery protection for cookie-authenticated mutations, and return conflicts for duplicate route subpaths or invalid paths. Keep plugin endpoints under `/plugins/{routeSubpath}` (or an equivalently configured base); keep administrative APIs and assets outside plugin route groups.

## Authentication And Restart

- Implement a single admin account with credentials supplied by environment variables. Do not provide development fallback credentials in production; fail safely when required credentials are absent or invalidly configured.
- Use ASP.NET Core cookie authentication with secure cookie settings and HTTPS in deployed use. Add login throttling or equivalent basic brute-force protection before exposing the UI beyond a trusted network.
- The host owns the single-admin login and session; plugin-provided UIs and the host recovery page use the same admin policy. Do not add user or role management for the PoC.
- The host owns `/login` and post-authentication routing to the selected dashboard at `/`. Plugin-provided login flows are deferred.
- The host recovery page supports plugin recovery: upload a replacement, select or re-enable an installed plugin, and delete records or active bundles using the catalog's reference checks and explicit file-removal confirmation. The host does not retain prior versions; upload the desired saved bundle to roll back. Changes remain pending until restart.
- The Plugin Server management UI is a plugin-provided standalone page opened in a separate browser tab. A future Dock app may call the protected admin API to provide in-dashboard plugin-management workflows.
- Declare the standalone Plugin Server management UI as the management plugin's one launchable application, using new-browser-tab mode so Dock lists and opens it as a separate page.
- Protect all management, upload, deletion, status-sensitive, and restart operations with the admin policy.
- A restart request should schedule `IHostApplicationLifetime.StopApplication` only after the HTTP acceptance response can be sent. It is a graceful shutdown request, not an operating-system restart command.
- On Raspberry Pi OS, run the app as a systemd service configured with `Restart=always`. The graceful restart request stops the current process normally, so `Restart=on-failure` would not relaunch it. Verify that systemd starts the service again after a restart request; without a relaunching supervisor, the service may remain stopped.

## Failure And Operational Requirements

- Database or plugin-management-UI failures should be logged with actionable messages; a plugin failure must not prevent the host login, admin API, or recovery page from starting.
- Report each plugin's failure reason without leaking secrets or arbitrary host paths through the UI.
- Ensure uploaded files and the SQLite database reside on persistent writable storage suitable for the Raspberry Pi deployment.
- Test startup, shutdown, and SQLite behavior on the actual Raspberry Pi OS/architecture and installed runtime before publication.

## Open Engineering Questions

- Define the exact bundle-manifest schema and dependency layout. The manifest identifies the entry DLL; `IPluginEntry` reports the plugin version as an uninterpreted string after successful load, and the UI reports it as unknown if the DLL cannot load. `AssemblyDependencyResolver` needs suitable dependency metadata; the extracted bundle keeps private dependencies and matching public assets together.
- Validate a plugin mapping failure can be isolated without leaving partial routes active.
- Define how the systemd unit and its `Restart=always` policy are installed and tested on Raspberry Pi OS.
- Define admin credential provisioning, HTTPS termination, and secure environment-variable storage for the chosen deployment.
- Revisit shared DI, in-process loading, and trust controls before any multi-user or public deployment.