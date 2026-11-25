# Dock Plugin Spec

## Purpose

Dock is the bundled default dashboard plugin and the authenticated home-page experience for the PoC administrator. The host selects one enabled dashboard provider and serves its `public/index.html` at `/` after login. Dock owns the desktop presentation and uses Ant Design for the concrete visual implementations of the host's abstract UI components; see the [component library comparison](component-library-options.md).

Dock is a dashboard provider, not the Plugin Server management UI. The management UI remains a separate new-tab plugin. A future Dock-integrated management app is out of scope for this plugin's initial version.

## Ownership And Runtime

- Dock is a trusted .NET plugin bundle with an `IPluginEntry` implementation and a dashboard-capability subobject. Its version is the opaque string reported by `IPluginEntry`.
- The ZIP bundle contains one entry DLL, its private dependencies, `public/index.html`, and Dock's compiled frontend assets. The manifest identifies the entry DLL; the exact manifest schema is defined by the backend contract.
- The host owns authentication, the dashboard selection, the plugin runtime, the semantic component wrappers, and the shared React runtime at `/_host/plugin-ui.js`.
- Dock owns the dashboard React tree, the desktop shell, window/taskbar/search behavior, and the visual implementation of shared components.
- Dock uses Ant Design internally. Application plugins import only semantic components from the host runtime; they must not import Ant Design directly.
- Dock may use a package manager or build tool during its own development. The host serves compiled assets and has no runtime package-manager or registry dependency.

## Shared Components

The host runtime exports the shared semantic component set: `Button`, `Label`, `Text`, `Input`, `Form`, `Layout`, `Checkbox`, `Toggle`, and `Upload`. Dock supplies the implementation mapping through the host UI provider:

| Host component | Dock implementation |
| --- | --- |
| `Button` | Ant Design `Button` |
| `Label` | Accessible field labels through Ant Design `Form.Item` |
| `Text` | Ant Design `Typography.Text` |
| `Input` | Ant Design `Input` |
| `Form` | Ant Design `Form` |
| `Layout` | Ant Design `Layout`, `Flex`, and spacing primitives |
| `Checkbox` | Ant Design `Checkbox` |
| `Toggle` | Ant Design `Switch` |
| `Upload` | Ant Design `Upload` |

Keep this mapping inside Dock. The host component contract must not expose Ant Design types or props as a requirement for application plugins. Dock customizes Ant Design's theme to fit the Linux desktop presentation rather than adopting its default branding unchanged.

## Desktop And Taskbar

- Keep the desktop surface clean; do not place a grid of application icons or widgets on it.
- Provide a persistent taskbar containing the application-selector button and a shortcut for each open dashboard-window app.
- Keep the application selector separate from open-app shortcuts. Opening it focuses the fuzzy-search field and initially lists all launchable applications.
- Fuzzy-filter by the app descriptor's user-facing name. Support arrow-key selection, Enter to launch, and Escape to close. Do not add a global keyboard shortcut in the PoC.
- Selecting a dashboard-window app that is already open brings its existing window forward rather than creating another. Selecting a new-tab app opens a new browser tab on each launch.
- Use the app descriptor's user-facing name and SVG icon, not the plugin record's administrator label. Render SVG markup in an image context; show the host fallback icon when validation fails.
- On small screens, keep the selector control fixed in the taskbar, allow open-app shortcuts to scroll horizontally, and show the active app full-screen.

## Application Windows

- Dashboard-window apps load their compiled `/window.js` module from the app plugin's configured public route and default-export a React component.
- Render app modules in Dock's React tree without an iframe. Dock wraps each app in the host UI provider, supplying Dock's Ant Design-backed implementations.
- Allow different apps to remain open concurrently, with at most one window per app. Keep hidden apps mounted and active so their in-memory state continues; closing an app unmounts it.
- On larger screens, app windows have close and full-screen controls. The taskbar brings an open app to the foreground. Defer user-controlled dragging, resizing, and a separate minimize control.
- Full-screen is available at every viewport and is the default on small screens. Show one app at a time on small screens; switching through the taskbar preserves other open apps' page-session state.
- Treat the open-window set and layout as page-session state. Invoke a dedicated `resetDashboardView` function on dashboard load so a browser refresh starts with the default desktop and no open apps. Keep this reset policy separate from launch/close behavior for a future per-user restore preference.
- Contain an app module load/render failure to its app window and provide a way to close it; it must not take down Dock or other open apps.

## Failure Behavior

- If Dock is disabled, unavailable, or fails to load, the host shows its recovery page instead of silently selecting another dashboard.
- If an app's SVG is invalid, show the default icon without hiding the app.
- If an app's `/window.js` fails to load or render, show an app-level failure state; keep Dock and other apps usable.
- Dock does not own plugin upload, deletion, dashboard selection, login, or recovery. Those remain in the standalone Plugin Server management UI or host recovery page.

## Acceptance Criteria

- An authenticated administrator at `/` sees Dock when it is the selected dashboard provider.
- Dock lists all launchable app descriptors in its focused fuzzy-search selector and supports the agreed keyboard controls.
- The persistent taskbar has separate selector and open-app controls; selecting an open app focuses its existing window.
- A dashboard-window plugin mounts from `/window.js` using the host semantic components backed by Dock's Ant Design implementation.
- Different apps can remain open concurrently, hidden apps remain active, and one app cannot create duplicate windows.
- Window controls, mobile full-screen behavior, horizontal taskbar scrolling, and page-refresh reset follow this spec.
- New-tab apps open their standalone plugin root in a browser tab.
- App-level load failures do not make Dock or other open apps unavailable.