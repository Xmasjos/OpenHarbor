# OpenHarbor

Shared language for the personal plugin server and its dashboard.

## Plugin server

**Plugin**: A trusted server extension that may provide endpoints, static assets, or a user-facing application. A plugin runs as part of the server.

**Plugin Record**: The catalog entry used to identify and configure a plugin.

**Plugin Bundle**: The replaceable set of a plugin's server assembly, dependencies, and optional public assets.

**Launchable Application**: A user-facing application a plugin explicitly offers through its descriptor. A plugin may have none.

**Dashboard**: The home-page experience for discovering and opening launchable applications.

**Dashboard Provider**: The enabled plugin selected to provide the dashboard.

**Dashboard Window**: A dashboard-managed view for an application launched within the dashboard.

**Route Subpath**: The URL prefix assigned to a plugin's endpoints and public assets.

**Pending Restart**: A saved catalog change that has not yet affected the running plugin set.

## Todo

**Todo List**: The single collection of todo items provided by the Captain's Ledger plugin.

**Todo Item**: An item in the Todo List that can be edited, reordered while active, finished, reopened, or deleted.

**Active Todo**: A Todo Item that has not been finished.

**Finished Todo**: A completed Todo Item that remains visible and can be reopened.
