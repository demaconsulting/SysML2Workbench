## AppShellSubsystem

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

### Overview

AppShellSubsystem is the composition root for the desktop application. It owns
the main window, navigation flow, and tabbed viewing experience that tie the
other subsystems into one coherent user workflow. Its units are:

- **MainWindowShell** — the Avalonia-free session state and commands.
- **MainWindow** — the Avalonia main window and its Dock layout.
- **WorkspacePanel**, **PredefinedViewsPanel**, **DiagnosticsPanel** — the
  three Dock tool panels.
- **DiagramDocument**, **SourceTextDocument** — the two kinds of document tab.
- **AboutDialog**, **ViewBuilderDialog**, **QueryDialog** — the modal dialogs.
- **ClipboardService** — the clipboard seam shared by diagram tabs and the
  Query dialog.
- **ApplicationHost** — the desktop entry point, installer, Avalonia
  application, view lookup, and UI-thread dispatcher that host all of the
  above.

### Interfaces

**Workbench Shell API**: The in-process command surface that coordinates user
actions across subsystems.

- *Type*: In-process .NET API.
- *Role*: Provider.
- *Contract*: Opens workspaces, manages active tabs, selects predefined views,
  previews custom views, exposes diagnostics, and routes logging-visible
  failures to the user.
- *Constraints*: The shell must preserve UI responsiveness and must keep
  subsystem orchestration deterministic even when the workspace reloads
  mid-session. Notifications the Avalonia UI layer consumes (`TabsChanged`)
  are marshaled onto the UI thread regardless of which thread raises them,
  since shell operations such as opening a workspace may complete on a
  background continuation after an asynchronous workspace load.

**Application Lifetime Host**: The platform-specific startup and shutdown
environment.

- *Type*: Desktop host integration.
- *Role*: Consumer.
- *Contract*: Consumes startup arguments, initializes Avalonia application
  lifetime, and disposes subsystem resources when the process exits.
- *Constraints*: Host integration must remain thin and must not absorb
  subsystem responsibilities that belong in the shared UI project.

### Design

1. MainWindowShell creates the user-facing composition of workspace loading,
   view selection, custom-view editing, diagnostics display, and diagram
   presentation.
2. The shell forwards workspace commands to WorkspaceSubsystem and listens for
   updated workspace, diagnostic, and view-catalog state.
3. It routes predefined selections to ViewCatalogSubsystem, custom preview
   requests to ViewBuilderSubsystem, and render requests to
   LayoutRenderingSubsystem.
4. It binds DiagnosticsPanelSubsystem and LoggingSubsystem outputs into the
   user workflow without pushing UI-specific code into those subsystems.
5. ApplicationHost starts the application lifetime, composes MainWindowShell
   with its services, and opens MainWindow; it holds no workflow logic.
6. The Avalonia UI layer presents MainWindowShell's panels (workspace,
   predefined views, diagnostics, and diagram) as a resizable, floatable Dock
   layout, composed by MainWindow's Dock factory from the thin panel units
   that hold no logic beyond forwarding to MainWindowShell and binding its
   state. The three Tool panels (workspace, predefined views, diagnostics)
   are closable and restorable via a View menu, which reuses the same
   long-lived panel view model instance so its in-progress state survives
   the close/restore cycle. The workspace and predefined-views panels share
   the left column, with Workspace as its leading tab and the one shown by
   default at startup (matching the order the View menu lists them in), so a
   freshly launched application presents the workspace tree first - the
   panel a user needs before any view can be rendered. Custom-view
   composition is not one of these
   docked panels: it is `ViewBuilderDialog`, a modal `Window` shown via
   `ShowDialog` (like `AboutDialog`), opened from the View menu and
   discarded on close rather than living in the persistent Dock layout. The
   diagram area hosts zero or more independently closable diagram
   Documents - one per open `WorkbenchTab`, each bound to its own
   `SvgCanvasHost` - and the same `DocumentDock` container also hosts
   independently closable read-only source-text Documents, one per
   `WorkbenchTab` opened via double-click from the workspace tree, sharing
   the diagram tabs' tabbed presentation area - and the Dock `DocumentDock`
   container itself remains visibly present even when no diagram tab is
   open, so an empty diagram area is a normal, supported state rather than
   a dead end. MainWindowShell
   itself has no dependency on Avalonia or Dock and is unaware of how its
   panels are arranged on screen.
7. A workspace with zero sources open is a first-class, non-error state, not
   a precondition failure: `MainWindowShell.CurrentWorkspace` is never null
   and starts as a valid empty snapshot at construction. Every panel that
   depends on workspace content - the workspace panel, predefined views, and
   diagnostics - presents a distinct, friendly empty-state message when
   `Sources.Count == 0` rather than rendering against an empty
   `SysmlWorkspace` or leaving a blank pane (`ViewBuilderDialog` shows its
   own equivalent empty-state message when opened with zero sources); the
   diagnostics panel in particular distinguishes "no diagnostics because the
   workspace is empty" from "no diagnostics because everything is clean,"
   since those are different facts the user needs to tell apart.
8. A status area runs along the bottom edge of the main window, below every
   docked panel, summarizing whatever document tab is currently active: the
   file name and full path for a source-text tab, the view kind plus the
   entities being viewed (elided to the first few with a trailing "+N more"
   count) for a diagram tab, and a neutral idle message when no tab is open.
   The summary text itself is computed by MainWindowShell
   (`GetActiveTabStatusSummary`), so the logic stays Avalonia-free and
   unit-testable and the UI layer only renders the resulting string,
   refreshing it whenever the open-tab set or the focused document changes.
   Because the shell is the only owner of that text, the status area never
   duplicates tab-presentation rules the shell already applies.
