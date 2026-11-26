# Plugin Server PoC

## Purpose

Design a personal-use .NET plugin server that can be administered through a central web UI and initially run on a Raspberry Pi 3B+. The existing scaffold targets .NET 10; the target device has a runtime installed. This document is the main specification, with focused [frontend](frontend.md) and [backend](backend.md) subspecs.

## Product Shape

The host provides the plugin runtime and catalog, a shared single-administrator sign-in and session, a protected admin API, and a minimal recovery page. After sign-in, the host serves the administrator-selected dashboard plugin's `index.html` directly at `/` without redirecting. Dashboard APIs and other plugin endpoints remain under their configured plugin route subpaths. The normal dashboard and full Plugin Server management UI are plugins. The management UI opens as a standalone page in a separate browser tab. A future Dock app may provide plugin-management workflows inside the dashboard. Enabled plugins are discovered and activated at server startup; saved changes do not affect the running plugin set until restart.
The home page is provided by a replaceable dashboard plugin. The default dashboard plugin ships with the server and is currently named Dock for the PoC; any compatible plugin may provide a replacement dashboard. The host owns the home-page entry point; per-user dashboards are out of scope.

## Goals

- Persist plugin records in SQLite through EF Core.
- Let one administrator create, edit, enable/disable, and delete plugin records.
- Let the administrator upload a complete ZIP plugin bundle for a new plugin or to replace its active bundle.
- Allow each plugin to register host DI services and map HTTP endpoints under its own configured route subpath.
- Optionally serve plugin-owned frontend assets from a configured public folder under that same route subpath.
- Provide a replaceable dashboard plugin as the home page, with a default dashboard included in the deployment.
- Include a plugin-provided Plugin Server management UI that opens in a separate browser tab; keep host-owned login, API, and recovery access available if a UI plugin fails.
- Show runtime plugin status and whether saved changes require restart, and provide a graceful restart request control.
- Keep the central UI and plugin endpoints/assets in one ASP.NET Core process for the PoC.

## Explicitly Out Of Scope

- Security isolation for untrusted plugin code. In-process plugins run with the server's permissions and can affect the shared host.
- Runtime plugin activation, unloading, or hot reload.
- Linux-integrated authentication and a managed trust/approval workflow.
- Plugin-provided login flows; the host owns login and session handling in the PoC.
- Non-.NET and frontend-only plugin runtimes, including Node.js or PHP; all PoC plugins are .NET DLLs implementing `IPluginEntry`.
- Multi-user accounts, household membership, external collaborators, and per-user app or file permissions. The PoC considers only the single administrator; broader access, including future external file-sharing users, is deferred.
- Per-user dashboards; the PoC has one administrator-selected dashboard.
- Per-user preferences for restoring open dashboard windows or their layout.
- A final frontend visual design and framework for standalone new-tab plugin UIs. React is required for the dashboard and in-dashboard app modules.
- Choosing a Raspberry Pi process supervisor or deployment packaging.

## Agreed Domain Decisions

- **Trust:** PoC plugins are trusted, personally managed code. This is an operational assumption, not a sandbox.
- **Catalog:** SQLite with EF Core stores plugin metadata; assemblies and static assets remain files in managed storage.
- **Plugin record:** A record has a stable identifier, editable display name, route subpath, one currently active managed bundle directory, and enabled flag. The bundle contains one entry DLL, its private dependencies, and matching public assets. Names are labels, not identity. Each plugin entry also provides a short description of its function for the catalog.
- **Plugin version:** `IPluginEntry` exposes the plugin's version as an opaque string. The host displays it without enforcing a versioning scheme or validating its format; it is unknown when the DLL cannot load.
- **Launchable application:** A plugin may declare at most one launchable application in the PoC through an optional application subobject on `IPluginEntry`; a null subobject means the plugin has no user-facing application. Its structural descriptor includes its own user-facing name, an icon string containing SVG markup, and one launch-mode enum value: open in a dashboard window or open in a new browser tab. The plugin server owns this descriptor contract; the selected dashboard consumes it to render the user-facing launcher. The host does not infer launchability from the presence of frontend assets.
- **Dashboard provider:** Dashboard-capable plugins explicitly declare that capability through `IPluginEntry`. The administrator selects exactly one enabled provider globally through Plugin Server management; Dock is selected by default. Changes take effect on the next startup. If the selected provider is unavailable or fails, show the host recovery page.
- **SVG icons:** Apply lightweight validation to plugin-provided SVG strings and render them in an image context. Invalid icons fall back to a default icon without preventing the plugin or application from loading.
- **Dashboard windows:** The dashboard can keep different applications open concurrently, with at most one window per application. A windowed app remains mounted and active while open, including when hidden; closing it or refreshing the browser ends that instance. The app switcher brings an open app to the foreground. Windows support close and full-screen; user-controlled dragging, resizing, and a separate minimize control are out of scope for the PoC. Full-screen is available at every viewport and is the default on small screens. On small screens, show one app at a time and let the administrator switch among open apps without discarding their page-session state. Open windows and their positions reset on page reload. New-tab applications may be opened repeatedly; tab concurrency is left to the browser.
- **Application selector:** Keep the desktop surface clean. Open the application selector from a button in the persistent dashboard taskbar to find launchable apps using fuzzy search; focus the search field when the selector opens. Show all launchable apps when the query is empty, filter as the administrator types, support arrow-key navigation and Enter to open, and use Escape to close. The selector lists the app catalog, separate from already-open apps. Selecting an already-open dashboard-window app brings its window to the foreground instead of creating a duplicate; selecting a new-tab app opens another browser tab. A global keyboard shortcut is out of scope for the PoC.
- **Plugin Server management UI:** The standalone management UI is listed in the application selector as a launchable application with new-browser-tab mode.
- **Dashboard taskbar:** Keep a persistent taskbar that contains the application-selector button and shortcuts for currently open apps; selecting an open-app shortcut brings that app to the foreground. On small screens, keep the selector button fixed and allow the app shortcuts to scroll horizontally.
- **State ownership:** The selected dashboard plugin owns window lifecycle (open, close, focus, full-screen, and placement). Each app plugin owns its feature-specific interaction state.
- **Dashboard-window UI:** Dashboard-window apps mount into the selected dashboard's page without an iframe and compose their feature-specific UI from host-defined abstract components. The plugin server owns the structural app descriptor and abstract component semantics; app plugins own interaction logic; the selected dashboard plugin owns graphical rendering, launcher, window shell, and visual language. The standardized compiled module path is `/window.js`; the application descriptor has no plugin-specific entry-point path. New-tab apps provide their standalone UI at `/`, served from `index.html` fallback.
- **In-page UI framework:** Use React for the dashboard plugin and dashboard-window app modules. Plugin source may use JSX/TSX and is built/transpiled before deployment; the standardized `/window.js` entry point is ready-to-serve JavaScript that default-exports a React component rendered in the selected dashboard's React tree. App modules import named semantic components from the host UI runtime; the initial set is `Button`, `Label`, `Text`, `Input`, `Form`, `Layout`, `Checkbox`, `Toggle`, and `Upload`. The host runtime exports abstract wrappers that resolve their visual implementations from a React context provider; the selected dashboard wraps each app with a provider supplying those implementations. Follow React's one-way data-flow model; other in-page UI frameworks are deferred.
- **Dock visual implementation:** Dock uses Ant Design behind the host's library-neutral semantic component contract; application plugins do not depend on Ant Design directly. See the [Dock Plugin Spec](dock.md).
- **Shared frontend runtime:** The host serves one React and UI-contract runtime instance. Dashboard and app plugin builds externalize these shared imports rather than bundling duplicate copies.
- **Shared runtime import:** Dashboard and window-app modules import the shared runtime from a fixed same-origin URL, `/_host/plugin-ui.js`; do not require npm-style package-name resolution in the browser.
- **Plugin SDK:** A plugin-authoring SDK and prescribed build toolchain are future conveniences and are not required for the PoC. Plugins provide the agreed ready-to-serve assets; developers may use any build tools, but no package manager is required by the plugin contract.
- **Files:** Upload a ZIP bundle containing a manifest, one entry DLL, its private dependencies, and optional matching assets under `public/`. The manifest identifies the entry DLL; `IPluginEntry` supplies the plugin version. The server owns a configured plugin root, validates and extracts uploads atomically, and stores only the currently active bundle for each plugin. Replacing a plugin discards the prior server-side bundle; rollback requires uploading a previously saved ZIP. Reject paths that escape the root.
- **Upload validation:** Reject a bundle unless its manifest identifies a valid .NET entry DLL implementing `IPluginEntry`; do not replace the active bundle until validation succeeds.
- **Public assets:** PoC exposure is selected by plugin configuration (option 2 from the design discussion). Preserve the other considered approaches for later evaluation: plugin self-registration of a shipped static folder (option 1), exposure through the plugin interface (option 3), and combinations of these.
- **Composition:** Plugins add service descriptors to the shared host DI container during startup and map endpoints through a route group constrained to their configured route subpath. The shared container is a PoC trade-off, not a long-term isolation decision.
- **Failures:** A bad plugin must not take down the host. Report per-plugin status and diagnostics, continue with healthy plugins, and retain a host-owned recovery page if a UI plugin fails. Recovery includes uploading a replacement bundle, selecting or re-enabling an existing plugin, and deleting records/current bundles using the normal safe-deletion rules; saved changes apply on restart. The server does not retain historical bundles; rollback requires re-upload.
- **Restart:** Configuration changes persist immediately but require a process restart for activation. The UI shows pending-restart state and exposes a graceful shutdown/restart request. The process only returns automatically if the deployment supervisor relaunches it.
- **Plugin update availability:** Keep startup-time plugin activation and supervisor-managed process restarts for the PoC. This is the smallest implementation and avoids introducing a second plugin lifecycle that would need substantial integration and testing. A restart causes a brief interruption, but the host returns automatically when run under the configured supervisor. Runtime reload is deferred until uninterrupted plugin updates are a demonstrated need.
- **Alternatives for keeping the host process alive:** (1) In-process plugin reload could replace one plugin without restarting the host, but requires safe endpoint removal, service disposal, draining in-flight requests, assembly unload, and handling plugins that retain references or background work. The shared DI container currently has no removal lifecycle. (2) Separate plugin worker processes could restart independently and improve fault isolation, but require a host-worker protocol and changes to endpoint and service composition. (3) A separate plugin host behind a proxy could be restarted independently, but requires routing and operational integration. These options are future architectural choices, not PoC requirements.
- **Authentication:** The host owns one simple administrator login and session using credentials supplied through environment variables. User management and Linux-integrated login are out of scope for the PoC.
- **Frontend:** The host provides the login and minimal recovery page. The dashboard and standalone Plugin Server management UI are supplied by plugins; plugin frontend assets are served under each plugin's configured route subpath. A Dock-integrated plugin-management app is a later addition.
- **Dashboard:** The home page is rendered by a replaceable dashboard plugin. Ship a default dashboard plugin and let the administrator choose its replacement; per-user dashboards are out of scope.
- **Default dashboard name:** Dock is the working name for the PoC's default dashboard plugin, not a trademark-cleared public product brand.
- **Deletion:** Confirm record deletion. Ask separately whether to delete its current managed bundle when applicable; do not delete shared files while another record references them.

## Key User Flows

1. The administrator signs in through the host and lands on the dashboard plugin; plugin management is available through its own plugin UI.
2. The administrator creates or edits a record, entering its name, route subpath, and enabled state.
3. The administrator uploads a ZIP plugin bundle; a replacement atomically becomes the plugin's sole active bundle after validation.
4. The server validates the record and persists it. The current process continues to use its existing startup snapshot and reports pending restart.
5. On a later startup, the server loads enabled plugins, isolates plugin-specific failures, and reports each plugin's outcome.
6. The administrator can request graceful process shutdown from the UI; a configured supervisor is responsible for relaunch.
7. On record deletion, the UI asks for confirmation and, if the active bundle becomes unreferenced, separately asks whether to remove it.

## Deployment And Future Decisions

- Initial device: Raspberry Pi 3B+ with an installed .NET runtime. Verify the chosen .NET runtime, OS architecture, EF Core SQLite provider, and plugin assemblies against the actual image before implementation.
- Use systemd as the process supervisor on Raspberry Pi OS. Configure the service with `Restart=always` so it relaunches after both an unexpected failure and the app's graceful `StopApplication` shutdown request; verify this behavior before relying on the restart button.
- Treat network exposure as sensitive: admin credentials and plugin upload grant effective code execution. Use HTTPS when credentials or admin sessions cross an untrusted network.
- Before publication beyond personal use, revisit trust, plugin isolation, authentication, authorization, upload policy, and shared-container behavior.
- Define the exact ZIP bundle manifest and dependency layout; each bundle contains one entry DLL, its private dependencies, and matching public assets.

## Subspecs

- [Frontend Subspec](frontend.md)
- [Backend Subspec](backend.md)
- [Dock Plugin Spec](dock.md)
- [Captain's Ledger Plugin Spec](captains-ledger.md)
- [Cargo Hold MoSCoW Todo List](cargo-hold-moscow.md)
