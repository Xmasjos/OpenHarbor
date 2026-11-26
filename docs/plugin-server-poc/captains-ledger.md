# Captain's Ledger Plugin Spec

## Purpose

Captain's Ledger is a single-administrator, dashboard-window application for managing one persistent list of Todos. It is a PoC feature plugin, not a dashboard provider.

## Ownership And Runtime

- Declare one launchable application named Captain's Ledger with dashboard-window launch mode. The host owns its structural application descriptor and window shell; the plugin owns Todo behavior and data.
- Implement the plugin as a trusted .NET plugin using the existing `IPluginEntry` contract. Register its backend dependencies during startup and map its authenticated API beneath its configured plugin route subpath.
- Provide the in-page UI as a React module at `/window.js`. Render it in the selected dashboard's React tree, without an iframe, and import shared UI components from the host runtime at `/_host/plugin-ui.js`.
- Use the host's abstract component contract and do not import Dock's Ant Design implementation directly. Provide accessible multiline text input, confirmation, icon, and sorting interactions using the agreed shared contract; extend that contract only if the required behavior cannot be expressed with its existing components.
- The host has one administrator in the PoC. Do not add multiple lists, per-user lists, or Todo-specific account management.

## Domain Model

- The plugin provides exactly one Todo List. The list and its contents persist across window close, page refresh, and server restart.
- Each Todo has a stable identity, a required name, an optional description, and an active or finished state. Names are labels, not identities; duplicate names are allowed.
- Names must contain at least one non-whitespace character and must not exceed 256 characters. Descriptions are optional multiline plain text and must not exceed 10,000 characters.
- Preserve names and descriptions as entered, including leading and trailing whitespace. Do not trim or otherwise normalize either value.
- Both fields can be edited in place for active and finished Todos. Editing content does not change the Todo's list position.
- Finishing is reversible. A finished Todo can be reopened and completed again.
- Deleting a Todo permanently removes it. Deleted Todos are not archived or recoverable.

## Persistence And Lifecycle

- Persist Todo data in a plugin-owned SQLite database managed with EF Core. Store it in persistent storage outside the replaceable plugin bundle and outside public web roots.
- Keep Todo data when the plugin is disabled or its active bundle is replaced.
- When the plugin is deleted, the plugin manager is responsible for deleting its Todo data. Do not make Todo data cleanup depend on the plugin continuing to run after deletion.
- Persist each Todo's state and the ordering needed to reconstruct both list sections after restart.

## List Behavior

- Render one vertical list, with active Todos first and finished Todos below them.
- Put newly created Todos at the top of the active section.
- Allow active Todos to be manually reordered. Dragging a Todo must work with mouse, touch, and keyboard input. Finished Todos are not manually reordered.
- Finishing a Todo moves it to the end of the finished section. Keep finished Todos visible, visually greyed out, and ordered by their latest completion, oldest first.
- Reopening a Todo moves it to the top of the active section. Finishing it again moves it to the end of the finished section.

## User Experience

- Show a compact Todo composer above the list, with a required name, optional multiline description, and an explicit create action.
- Present each Todo as a small, borderless card with a distinct subtle background and enough spacing to distinguish cards. Make the whole card draggable so long as those visual distinctions and an edit action are present.
- Place a completion control at the upper left of the card. Show an empty circle for an active Todo; when finished, show a green tick or green background and grey out the card.
- Provide an edit action that switches the card into inline editing with explicit Save and Cancel actions. Cancel discards unsaved edits.
- Place a trash icon at the upper right of each active and finished Todo.
- Before deletion, show an app-styled confirmation dialog identifying the Todo and offering explicit Cancel and permanent Delete actions. Cancel leaves the Todo unchanged; confirmation permanently removes it.

## Failure Behavior

- Validate names and descriptions on the server as well as in the UI. Reject invalid lengths and names that contain only whitespace without modifying valid input values.
- Do not report a create, edit, completion, reorder, or deletion as successful until its persistent change succeeds. On failure, keep the user's unsaved input where possible and show a clear error.
- A Todo API or UI failure must remain isolated to the Todo application and must not prevent the dashboard or other plugins from operating.

## Acceptance Criteria

- The administrator can open Captain's Ledger as a dashboard window and manage one list.
- Creating, editing, finishing, reopening, reordering, and deleting Todos follows the field validation and ordering rules in this spec.
- Active and finished Todos remain visible in their respective sections, with finished items greyed out and ordered by latest completion.
- Drag sorting works with mouse, touch, and keyboard, and affects active Todos only.
- Deletion requires confirmation and is permanent for both active and finished Todos.
- Todo data survives window close, page refresh, server restart, plugin disablement, and bundle replacement; plugin deletion removes it through plugin-manager cleanup.
- The Captain's Ledger window uses the shared host UI runtime and does not depend directly on Dock's visual component library.
