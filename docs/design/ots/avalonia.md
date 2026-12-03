## Avalonia

SysML2Workbench uses Avalonia 12 as the cross-platform desktop UI framework
for the application shell, control tree, data binding, and input handling.
This OTS item covers the Avalonia packages that ship with the application:
`Avalonia`, `Avalonia.Desktop`, `Avalonia.Skia`, `Avalonia.Themes.Fluent`,
`Avalonia.Fonts.Inter`, and `Avalonia.Controls.DataGrid` (the Query dialog's
results table).

### Purpose

Avalonia 12 was chosen because it supports a single .NET UI codebase across
Windows, Linux, and macOS while fitting the repository's desktop-only scope. It
provides the windowing, control composition, and binding infrastructure needed
for the main shell, diagnostics panel, and diagram canvas without requiring
platform-specific UI stacks.

### Features Used

- **Application lifetime hosting** — starts and shuts down the desktop
  application.
- **Window and control composition** — builds the main shell, catalog, view
  builder dialog, and diagnostics surfaces.
- **Data binding** — keeps shell and subsystem state synchronized with visible
  UI.
- **Pointer and keyboard input** — supports diagram pan and zoom plus workspace
  and view interactions.
- **`ContextMenu`/`MenuItem`** — every diagram tab's right-click "Copy as
  SysML" action (the app's first `ContextMenu` usage; see
  `docs/design/ots/dock.md`'s "Diagram Tab 'Copy as SysML' Context Menu"
  section).
- **`TopLevel.Clipboard`** — writes the generated SysML snippet to the OS
  clipboard, resolved from the diagram view's own control via
  `TopLevel.GetTopLevel(control)`; the only clipboard-copy caller in the
  app (see `docs/design/ots/dock.md`'s "Diagram Tab 'Copy as SysML' Context
  Menu" section for the `IClipboardService` seam this uses).

### Integration Pattern

MainWindowShell and the other UI-facing units consume Avalonia directly through
the shared application project, while the desktop head supplies the
platform-specific host bootstrap. The framework is initialized once during process
startup and remains active for the application's lifetime. UI-affecting
callbacks from file watching or rendering are marshaled back onto the Avalonia
dispatcher before mutating bound state or controls.
