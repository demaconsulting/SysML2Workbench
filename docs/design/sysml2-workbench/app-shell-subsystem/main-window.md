### MainWindow

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

MainWindow is the Avalonia main window of the application. It presents the
menus, arranges the panels and documents in a Dock layout, shows the active
document's summary in a status bar, and turns user gestures (menu commands,
file pickers, drag-and-drop, tab focus and close) into calls on
MainWindowShell. It is documented as one unit covering `MainWindowView`
(`MainWindowView.axaml` and its code-behind) and `WorkbenchDockFactory`, the
Dock factory that only `MainWindowView` uses to build its layout.
MainWindowShell holds the session state; MainWindow holds no state of its own
beyond the mapping from shell tab identifiers to Dock documents.

#### Data Model

**WorkbenchDockControl**: `DockControl` — the Dock control that fills the
window below the menu and above the status bar and hosts the layout built by
`WorkbenchDockFactory`.

**StatusBarText**: `TextBlock` — the bottom status bar text, always equal to
`MainWindowShell.GetActiveTabStatusSummary()` after the last tab or focus
change; automation id `StatusBarText`.

**Panel view models**: one long-lived `WorkspacePanelToolViewModel`,
`PredefinedViewsToolViewModel`, and `DiagnosticsToolViewModel`, created at
construction with the Dock identifiers `WorkspacePanel`, `PredefinedViews`, and
`Diagnostics`. Each View-menu item binds its check mark to its panel's
`IsOpen`.

**Tab map**: `Dictionary<string, Document>` — the Dock document
(`DiagramDocumentViewModel` or `SourceTextDocumentViewModel`) shown for each
open shell tab identifier. Invariant: after every `TabsChanged`, its keys
equal the identifiers of `MainWindowShell.OpenTabs`.

**WorkbenchDockFactory.DiagramDock**: `IDocumentDock` — the document area,
with identifier `DiagramDock`, `IsCollapsable = false`, and
`EmptyContent = null`, so that with zero documents it stays in the layout as a
plain blank area.

**Layout**: a root dock holding a horizontal `ProportionalDock` of the left
sidebar `ToolDock` (WorkspacePanel then PredefinedViews, WorkspacePanel
active; 20%) and a vertical `ProportionalDock` of the document area (78%) and
the bottom `ToolDock` holding DiagnosticsPanel (22%). `HideToolsOnClose` is
`true`, so a closed tool is hidden, not destroyed.

#### Key Methods

**MainWindowView(MainWindowShell shell)**: Builds the window.

- *Parameters*: `MainWindowShell shell` — the session shell; must not be
  `null` (throws `ArgumentNullException`).
- *Postconditions*: The three panel view models exist, the layout is created
  and initialized and assigned to `WorkbenchDockControl`, the factory's
  focus-change and document-closed events and the shell's `TabsChanged` event
  are subscribed, the tab map is reconciled once, the File-menu and
  drag-and-drop handlers are attached, and the status bar shows the current
  summary. A parameterless constructor uses `DesignTimeShellFactory` for the
  XAML previewer.

**WorkbenchDockFactory.CreateLayout**: Builds the layout described under
Data Model and records the document area in `DiagramDock`.

**ShowOrFocusPanel(Tool tool)**: Handles a View-menu panel item.

- *Postconditions*: An open panel is closed through
  `WorkbenchDockFactory.CloseDockable` (hidden, since `HideToolsOnClose` is
  set). A closed panel is restored to its original dock through
  `RestoreDockable`, made active, and focused; the same view model instance is
  reused, so its state survives.

**OnShellTabsChanged**: Reconciles Dock documents with
`MainWindowShell.OpenTabs`.

- *Postconditions*: A new `SourceTextDocumentViewModel` (for a
  `WorkbenchTabKind.SourceText` tab) or `DiagramDocumentViewModel` (for any
  other tab) is added to `DiagramDock` for each tab not yet in the tab map;
  documents whose tab no longer exists are removed; the active tab's document
  gets the tab's current title, a diagram document is told to reload its
  diagram (`RaiseDiagramChanged`), and the document is made active and
  focused; the status bar is refreshed.

**OnFocusedDockableChanged**: Forwards a focus change onto a diagram or
source-text document to `MainWindowShell.NotifyActiveDocumentTab` and
refreshes the status bar; focus changes onto anything else are ignored.

**OnDiagramTabClosed** / **OnSourceTextTabClosed**: Raised by
`WorkbenchDockFactory.OnDockableClosed` when the user closes a document;
call `MainWindowShell.CloseDiagramTab` with the document's tab identifier and
remove it from the tab map.

**File menu and drag-and-drop**: *Open File...* and *Open Folder...* show the
storage provider's file or folder picker (file picker filtered to `*.sysml`)
and call `AddFileSourceAsync`/`AddFolderSourceAsync`; *Close All* calls
`CloseAllSourcesAsync`; *Exit* closes the window. A drop of files or folders
calls `AddFolderSourceAsync` for each existing folder and
`AddFileSourceAsync` for each existing file; the drag-over handler accepts
only file data. After each of these, the predefined-views and diagnostics
panels are refreshed.

**View, Query, and Help menus**: *Custom View Builder...*, *Run Query...*,
and *About* each create a fresh `ViewBuilderDialogView`, `QueryDialogView`,
or `AboutDialogView` and show it modally over this window.

#### Error Handling

The File-menu and drop handlers are UI event boundaries: any exception from a
picker or from adding or closing sources is caught and shown in the workspace
panel's `StatusMessage` instead of being propagated, and a failed dropped path
does not stop the remaining dropped paths. A cancelled picker, a picker that
returns no local path, or a window without a storage provider is a silent
no-op. Focus changes onto non-document dockables are ignored. Errors raised by
the shell while reconciling tabs are not caught here; the shell reports its
own failures.

#### Dependencies

- **MainWindowShell** — session state, tab list, status summary, and the
  source and tab commands this window invokes.
- **WorkspacePanel**, **PredefinedViewsPanel**, **DiagnosticsPanel** — the
  three tool panels placed in the layout.
- **DiagramDocument**, **SourceTextDocument** — the document view models
  created for open tabs.
- **AboutDialog**, **ViewBuilderDialog**, **QueryDialog** — the modal
  dialogs opened from the menus.
- **ApplicationHost** — `DesignTimeShellFactory` for the design-time
  constructor.
- **Avalonia** — the window, menus, status bar, storage provider pickers, and
  drag-and-drop.
- **Dock** — `DockControl`, the `Factory` base class, and the layout dock types.
- **Material.Icons.Avalonia** — the menu item icons.

#### Callers

- **ApplicationHost** — `App` constructs the window over the composed
  MainWindowShell and makes it the desktop lifetime's main window.
