# Frontend Subspec

## Scope

The host provides the single-administrator login, structural application descriptor and abstract UI component contracts, and a minimal recovery page. After authentication, `/` renders the selected dashboard plugin. Plugin-provided login flows are a future direction; the host owns login and session handling in the PoC. The selected dashboard plugin renders those components and owns the graphical launcher, window shell, and visual language; any compatible plugin may provide the dashboard UI. The full plugin-management experience is also provided by a plugin. Keep plugin UIs compatible with the admin API so their presentation can be changed independently.

## Admin Experience

- The host authenticates the single administrator and provides a shared authenticated session. Credentials come from environment variables; do not add user management or store admin credentials in SQLite.
- Provide a host-owned recovery page, protected by the same admin session, that can inspect plugin status and restore access to the plugin-management UI if that plugin fails. It can upload a replacement bundle, select or re-enable an installed plugin, and delete unneeded records/current bundles under the normal safe-deletion rules; historical versions are not stored server-side, so rollback requires re-uploading a saved ZIP. Changes take effect after restart.
- Ship a standalone Plugin Server management UI plugin for routine catalog administration; it opens in a separate browser tab with its own full-page UI.
- Include the Plugin Server management UI in the application selector as a new-tab app.
- Keep a future Dock-integrated plugin-management app separate from this standalone management UI; it may be added later using Dock's shared React components.
- Keep the host recovery page deliberately minimal.
- Ship a default dashboard plugin as the home page; the administrator can select a replacement dashboard.
- After host authentication, render the selected dashboard plugin's `index.html` directly at `/`; do not redirect to its plugin route. Keep plugin APIs and public assets under their configured route subpaths.
- In Plugin Server management, allow the administrator to select exactly one enabled dashboard-capable plugin as the global home-page provider. Dock is selected by default; show that changes take effect after restart.
- Show launch entries only for plugins whose declared launch mode is a dashboard window or new browser tab; plugins declared not launchable do not appear as applications.
- Use each app descriptor's user-facing name and icon in the launcher and app switcher; do not use the plugin record's admin label as the application identity.
- Keep the desktop surface uncluttered. Provide an application selector with fuzzy search, automatically focusing the search field on open.
- Provide a persistent taskbar containing the selector button and shortcuts for open apps. Keep the catalog selector separate from the list of currently open apps.
- Selecting an open-app taskbar shortcut brings that app to the foreground. Do not require or reserve a global keyboard shortcut in the PoC.
- When the selector query is empty, list all launchable apps; fuzzy-filter the list as text is entered. Support arrow-key selection, Enter to launch, and Escape to close the selector.
- When a selected dashboard-window app is already open, bring its existing window to the foreground. Selecting a new-tab app opens a new browser tab on every launch.
- On small screens, keep the selector button fixed in the taskbar and make the open-app shortcut strip horizontally scrollable; the active app remains full-screen.
- Render the descriptor's SVG markup string in an image context rather than inserting arbitrary SVG markup into the dashboard DOM.
- Use a default icon when the host marks a plugin's SVG invalid; icon validation failure must not hide an otherwise launchable application.
- Allow multiple different applications to remain open in dashboard windows concurrently, but only one window per application.
- Allow repeated launches of an application declared for a new browser tab; do not impose an application-level tab limit.
- Load dashboard-window app modules from the standardized `/window.js` path and render their default-exported React component in the selected dashboard's React tree without an iframe. React source may use JSX/TSX and must be built/transpiled to browser JavaScript before deployment. The host owns app metadata and semantic UI component contracts; the selected dashboard owns graphical rendering and the shell. Windowed apps compose their feature UI from host-defined abstract components; new-tab apps serve their standalone UI at `/` via `index.html` fallback.
- Treat plugin-authoring SDK tooling as out of scope for the PoC. Dock and other plugins provide compiled browser assets directly; developers may choose their own build tools, but plugin development must not require a package manager.
- Keep interaction logic in the app plugin; abstract components define shared semantics while the selected dashboard supplies their visual implementation.
- Use React for the dashboard plugin and dashboard-window app modules. Pass host context and shared components down; communicate app actions through explicit callbacks or events rather than shared mutable dashboard state.
- Load React and the UI contract from one host-served runtime instance. Plugin builds must externalize those shared imports so all dashboard-window components use the same React/context identity.
- Import the shared runtime from the fixed same-origin URL `/_host/plugin-ui.js`; do not require browser import maps or package-name resolution.
- Let app modules import named semantic React components directly from the shared runtime. The initial set is `Button`, `Label`, `Text`, `Input`, `Form`, `Layout`, `Checkbox`, `Toggle`, and `Upload`. The runtime exports abstract wrappers; the selected dashboard provides their visual implementations through a React context provider around each app.
- Require dashboard-window modules to cleanly mount and unmount from a dashboard-managed root. The module packaging and component-sharing mechanism remain to be decided.

## Dashboard Window State

- The selected dashboard owns each window's open/close, focus, full-screen, and placement state. The app module owns its feature-specific interaction state.
- Keep an open app module mounted and active while its window is hidden. Unmount it only when the window is explicitly closed or the browser page is reloaded.
- Treat open dashboard windows and their positions as page-session state. A page reload starts with no app windows open and the default dashboard layout.
- Centralize the reload reset behavior in a `resetDashboardView` function invoked when the dashboard loads. Keep it separate from app launch and close behavior so a future per-user restore policy can replace it.
- Allow any dashboard window to switch to full-screen at every viewport. Default to full-screen on small screens; use windowed mode by default on larger screens.
- On small screens, show one open app at a time and provide an app switcher to move among open apps without discarding their page-session state.
- On larger screens, allow the app switcher to bring an open window to the foreground. Provide close and full-screen controls; omit user-controlled dragging, resizing, and a separate minimize control in the PoC.
- List plugin records with name, route subpath, the version string reported by `IPluginEntry`, enabled state, runtime status/diagnostic summary, and pending-restart indication. Display the version as supplied without scheme validation; show it as unknown when the plugin DLL cannot load.
- Create and edit a record. Name, route subpath, and enabled state are editable; uploading a replacement ZIP changes the active bundle.
- Support uploading a ZIP bundle for a new plugin or as an atomic replacement. Do not offer selection of historical versions stored on the server.
- Reject upload before replacing the active bundle when the manifest or entry DLL is invalid or the DLL does not implement `IPluginEntry`.
- Confirm deletion of the record. If the backend reports that the active bundle will have no remaining references, ask separately whether to delete that complete bundle. Do not offer file deletion while another record references it.
- Provide a graceful restart request action with a clear confirmation and a warning that relaunch depends on the configured process supervisor.
- Show plugin-specific load failures and diagnostics without obscuring access to catalog administration.

## Interaction And Validation

- Validate required name, route subpath, and bundle manifest before submission; the backend remains authoritative.
- Show field-level validation and server-side conflict errors, especially duplicate route subpaths and paths outside managed storage.
- After a successful save, update the record view and display pending-restart status; do not imply that the running plugin has changed.
- After a restart request is accepted, explain that the browser session may disconnect and that the hosting supervisor must bring the service back.
- Use authenticated, anti-forgery-protected requests for state-changing operations. Never expose an unauthenticated plugin-bundle upload or delete operation.

## Presentation Freedom

The exact visual layout and interaction details are intentionally open for implementation. The functional requirements above are the contract. Plugin UIs may use any frontend technology that can be served under the configured plugin route and call the protected admin API.

## Acceptance Criteria

- An administrator can sign in through the host using the configured single-admin credentials and reach the dashboard plugin.
- If the plugin-management UI fails, the host recovery page remains available to inspect status and restore access.
- If the selected dashboard plugin is disabled or fails to load, show the host recovery page rather than silently selecting a different dashboard.
- The administrator can create, edit, enable/disable, and delete plugin records.
- A complete ZIP bundle can be uploaded when creating a plugin or replacing its active bundle; its entry DLL and public assets remain paired.
- Deletion asks about the record first and asks about active-bundle removal only when it is unreferenced.
- The UI displays plugin runtime status, failure details, and pending-restart state.
- The restart control requests graceful shutdown and accurately communicates the supervisor dependency.
- Plugin public assets, when configured, are reachable under the record's route subpath; the plugin directory is not otherwise exposed.