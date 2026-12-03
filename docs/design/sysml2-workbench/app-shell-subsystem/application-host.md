### ApplicationHost

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

ApplicationHost starts and hosts the desktop application. It is documented as
one unit covering the code that every other unit runs inside of:

- the desktop entry point `Program` with its `app.manifest` and project file,
  and the Windows installer definition (`Package.wxs` and its project);
- the Avalonia application `App` (`App.axaml` and its code-behind) and the
  shared UI project file, which declares the runtime OTS packages and embedded
  assets;
- `ViewLocator`, which turns view models into views;
- `AvaloniaUiDispatcher`, the Avalonia implementation of the workspace
  subsystem's `IUiDispatcher`;
- `DesignTimeShellFactory`, which builds a shell for the XAML previewer;
- `PathHelpers`, the path-confinement helper shared across the project.

#### Data Model

**App styles**: the Fluent theme, the Dock Fluent theme, the Material icon
styles, and the AvaloniaEdit and `Avalonia.Controls.DataGrid` Fluent style
includes, in that order. **App data templates**: one `ViewLocator`.

**Startup options for tests**: the `SYSML2WORKBENCH_THEME` environment
variable (`DARK` or `LIGHT`, case-insensitive) overrides the theme variant,
and each `--startup-source <path>` argument pair adds that folder or file as a
workspace source at startup. Both exist so the Appium tests can launch the
application in a known state.

**Log folder**: `{LocalApplicationData}/SysML2Workbench/logs`.

#### Key Methods

**Program.Main(string[] args)**: Configures Avalonia with `App`, platform
detection, the Inter font, and trace logging, and starts the classic desktop
lifetime with the command-line arguments.

**App.OnFrameworkInitializationCompleted**: Applies the theme override; for a
classic desktop lifetime, composes MainWindowShell with a new
WorkspaceModel, FileWatcher (500 ms debounce, posting through
`AvaloniaUiDispatcher`), DiagnosticsAggregator, ViewCatalogPresenter,
LayoutInvoker, DiagnosticsListView, SysmlSnippetGenerator, and
RollingFileLogger (log folder above), with `AvaloniaUiDispatcher` as the
shell's dispatcher; makes a new `MainWindowView` over it the main window;
disposes the shell when shutdown is requested; and applies the
`--startup-source` arguments.

**ViewLocator.Match(object? data)** / **Build(object? data)**: For a type
whose full name ends in `ViewModel`, look up the type with the same full name
ending in `View` in the same assembly. `Match` is `true` when that type exists
and is a `Control`. `Build` returns a new instance of it, `null` for `null`
data, and a `TextBlock` reading `Not Found: {type}` otherwise.

**AvaloniaUiDispatcher.Post(Action action)**: Queues the action on the
Avalonia UI thread. Throws `ArgumentNullException` for a `null` action.

**DesignTimeShellFactory.Create()**: Returns a MainWindowShell composed like
the real one but logging to a temporary folder, for the parameterless view
constructors that the XAML previewer calls.

**PathHelpers.SafePathCombine(string basePath, params string[] relativePaths)**:
Joins the segments onto the base path and returns the result.

- *Preconditions*: No argument or segment is `null` (throws
  `ArgumentNullException`).
- *Postconditions*: The result resolves inside the base folder; a result that
  resolves to the base's parent or outside it throws `ArgumentException`
  instead.

#### Error Handling

Startup failures (for example an unwritable log folder) propagate out of
`OnFrameworkInitializationCompleted` and end the process, since the
application cannot run without its shell. `ViewLocator` never throws for an
unknown object; it shows the placeholder. `AvaloniaUiDispatcher` and
`PathHelpers` validate their arguments as described above. A
`--startup-source` path that does not exist is ignored.

#### Dependencies

- **MainWindowShell**, **MainWindow** — composed and shown at startup.
- **WorkspaceModel**, **FileWatcher**, **DiagnosticsAggregator**,
  **ViewCatalogPresenter**, **LayoutInvoker**, **DiagnosticsListView**,
  **SysmlSnippetGenerator**, **RollingFileLogger** — the shell's services.
- **Avalonia** — application lifetime, themes, data templates, dispatcher,
  and the desktop platform (`Avalonia.Desktop`).
- **Dock**, **Material.Icons.Avalonia**, **AvaloniaEdit** — their styles are
  applied in `App.axaml`.

#### Callers

- **Host operating system** — starts `Program.Main`; the installer installs
  the published application on Windows.
- **Dock** — uses `ViewLocator` to show every panel and document view model.
- **MainWindow**, **DiagramDocument**, **SourceTextDocument**,
  **DiagnosticsPanel**, **PredefinedViewsPanel**, and the dialog views — use
  `DesignTimeShellFactory` in their parameterless constructors.
- **RollingFileLogger** and **WorkspaceSourceSet** — use `PathHelpers`.
