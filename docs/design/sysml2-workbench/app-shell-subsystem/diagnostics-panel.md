### DiagnosticsPanel

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

DiagnosticsPanel is the Dock tool panel that lists the workspace diagnostics
along the bottom of the main window. It is documented as one unit covering
`DiagnosticsToolViewModel` (the Dock `Tool`) and `DiagnosticsToolView` (the
Avalonia view and its code-behind). It only presents the list that
DiagnosticsListView already filters; it adds the empty-state messages.

#### Data Model

**VisibleDiagnostics**: `IReadOnlyList<SysmlDiagnostic>` — the diagnostics
shown, equal to `MainWindowShell.Diagnostics.VisibleDiagnostics` after the
last refresh.

**EmptyStateMessage**: `string?` — `No diagnostics - workspace is empty` when
the workspace has no sources, `No issues found` when it has sources but no
diagnostics, and `null` otherwise.

**HasEmptyStateMessage**: `bool` — `true` exactly when `EmptyStateMessage` is
not `null`; binds the message's visibility.

All three are generated observable properties.

#### Key Methods

**DiagnosticsToolViewModel(MainWindowShell shell)**: Subscribes to
`MainWindowShell.SourcesChanged` and refreshes once. Throws
`ArgumentNullException` for a `null` shell.

**RefreshFromWorkspace**: Sets the three properties from the shell's current
diagnostics and source count. Called on every `SourcesChanged` and by
MainWindow after File-menu and drop commands.

#### Error Handling

N/A - the panel only copies state the shell already holds; it performs no
operation that can fail beyond the constructor's `null` check.

#### Dependencies

- **MainWindowShell** — the diagnostics list, the source count, and
  `SourcesChanged`.
- **DiagnosticsListView** — reached through `MainWindowShell.Diagnostics`.
- **ApplicationHost** — `DesignTimeShellFactory` for the XAML previewer.
- **SysML2Tools** — `SysmlDiagnostic`.
- **CommunityToolkit.Mvvm** — the generated observable properties.
- **Dock** — `Tool` base class.
- **Avalonia** — the user control with its list box.

#### Callers

- **MainWindow** — creates the panel, places it in the layout, and refreshes
  it after source commands.
