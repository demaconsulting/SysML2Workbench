### PredefinedViewsPanel

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

PredefinedViewsPanel is the Dock tool panel that lists the views the loaded
model defines and renders the one the user selects. It is documented as one
unit covering `PredefinedViewsToolViewModel` (the Dock `Tool`) and
`PredefinedViewsToolView` (the Avalonia view and its code-behind).

#### Data Model

**AvailableViews**: `IReadOnlyList<ViewDescriptor>` — the catalog's views,
equal to `MainWindowShell.ViewCatalog.AvailableViews` after the last refresh.

**SelectedView**: `ViewDescriptor?` — the view the user selected, bound
two-way to the list box; cleared on every refresh.

**StatusMessage**: `string?` — the reason the last selection could not be
rendered, or `null`.

**IsWorkspaceEmpty**: `bool` — `true` when the workspace has no sources;
shows the panel's empty-workspace message.

All four are generated observable properties.

#### Key Methods

**PredefinedViewsToolViewModel(MainWindowShell shell)**: Subscribes to
`MainWindowShell.SourcesChanged` and refreshes once. Throws
`ArgumentNullException` for a `null` shell.

**RefreshFromWorkspace**: Sets `AvailableViews` and `IsWorkspaceEmpty` from
the shell and clears `SelectedView` and `StatusMessage`. Called on every
`SourcesChanged` and by MainWindow after File-menu and drop commands.

**OnSelectedViewChanged(ViewDescriptor? value)**: Generated change handler.
For a non-`null` selection it calls
`MainWindowShell.SelectPredefinedView(value.QualifiedName)` and clears
`StatusMessage`; clearing the selection does nothing.

#### Error Handling

Any exception from `SelectPredefinedView` is caught, because the selection
handler is a UI event boundary, and shown as
`Failed to render '{DisplayName}': {reason}` in `StatusMessage`.

#### Dependencies

- **MainWindowShell** — the view catalog, the source count, `SourcesChanged`,
  and `SelectPredefinedView`.
- **ViewCatalogPresenter** — supplies `ViewDescriptor` through the shell.
- **ApplicationHost** — `DesignTimeShellFactory` for the XAML previewer.
- **CommunityToolkit.Mvvm** — the generated observable properties and the
  selection change handler.
- **Dock** — `Tool` base class.
- **Avalonia** — the user control with its list box.

#### Callers

- **MainWindow** — creates the panel, places it in the layout, and refreshes
  it after source commands.
