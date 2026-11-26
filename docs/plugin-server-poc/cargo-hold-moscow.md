# Cargo Hold Plugin: MoSCoW Todo List

## Destination

Define a small, staged feature list for a single-administrator file manager that opens in a Dock dashboard window. Stage 1 is the basic file manager (Must-have); Stage 2 adds features that make it practical for regular use (Should-have).

## Scope agreed so far

- The file manager is a Dock dashboard-window app and follows the existing plugin contract.
- It browses only configured folders owned by the regular user running the web server. Initial locations are folders used by Syncthing and possibly the web server itself; the exact folders are to be configured explicitly.
- The server process must not run as root to make these folders available. The app does not grant access beyond the process user's existing filesystem permissions and configured locations.
- Stage 1 targets Linux filesystem behavior (M). Windows-specific filesystem behavior is deferred (C). macOS-specific filesystem behavior is excluded from these stages (W) when it differs from Linux; shared behavior may work without macOS-specific support.
- Full-system browsing is a Could-have and is excluded from Stages 1 and 2.
- Use the existing single-administrator sign-in. This app does not add accounts or permissions.

## Stage 1 — Must-have (M)

- [ ] Declare a launchable Cargo Hold application in the plugin contract and open it in a Dock dashboard window.
- [ ] Configure one or more allowed starting folders on the server. Do not accept arbitrary filesystem paths from the browser.
- [ ] Browse folders and files under those allowed locations, including opening a folder, going to its parent, and returning to the configured starting location.
- [ ] Display each entry's name and whether it is a file or folder. Show file size and last-modified time when the filesystem provides them; show a clear unavailable value otherwise.
- [ ] Keep every listing and file operation within the configured locations. Reject path traversal and prevent links or other filesystem entries from escaping those locations.
- [ ] Show useful empty-folder and access/error states without exposing server paths or disrupting Dock.

## Stage 2 — Should-have (S)

- [ ] Upload files into the currently open folder, with progress and a clear result for failures.
- [ ] Create a folder in the currently open folder.
- [ ] Rename files and folders.
- [ ] Copy files and folders between allowed locations.
- [ ] Move files and folders between allowed locations.
- [ ] Delete files and folders after an explicit confirmation.
- [ ] Select multiple entries for copy, move, and delete operations.
- [ ] Navigate backward and forward through recently visited folders.
- [ ] Show a breadcrumb path and let the administrator jump to an ancestor folder.
- [ ] Search names within the currently selected allowed location.
- [ ] Sort the current listing by name, type, size, or last-modified time, with a visible sort direction.
- [ ] Show file details or properties, including type, size, and full last-modified time when available.

## Separate deferred list — Could-have (C)

- [ ] Browse additional configured locations beyond the initial Syncthing and web-server folders.
- [ ] Browse the full system, limited to what the regular server user can access. This does not imply running the server as root.
- [ ] Switch between list and grid views.
- [ ] Show or hide hidden files and folders.
- [ ] Preview common image, text, audio, or video formats without downloading them.
- [ ] Add favorites, recent locations, or other navigation shortcuts.
- [ ] Add a recycle bin or recover recently deleted files.
- [ ] Add Windows-specific filesystem support where behavior differs from Linux, including drive-root and path handling.

## Separate deferred list — Won't-have (W) for these first two stages

- [ ] Manage filesystem permissions, ownership, or system services.
- [ ] Add multi-user accounts, per-user access rules, or public file sharing.
- [ ] Implement file synchronization; Syncthing remains responsible for synchronization.
- [ ] Browse remote cloud-storage providers or network shares.
- [ ] Edit office documents in the file manager.
- [ ] Open files in the browser or download them to the administrator's device.
- [ ] Add macOS-specific filesystem support where behavior differs from Linux.

## Decisions to settle before implementation

- Which exact server paths are the initial allowed locations, and is the web-server folder needed in Stage 1?
- Should the app start at one configured location or show a small list of allowed locations?
- Which file types should open in the browser, and should all other types always download?
- What upload size limit and overwrite behavior should Stage 2 use?
- Should move support cross-volume moves, or only moves that the filesystem can complete within the selected allowed locations?
