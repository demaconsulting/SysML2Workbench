## Material.Icons.Avalonia

### Purpose

Material.Icons.Avalonia was chosen to give the workbench a consistent set of
Material Design icons for its menus, toolbars, and workspace tree without
shipping image assets of its own.

### Features Used

- **`Material.Icons.MaterialIconKind`** — the enumeration of icon kinds that
  the workspace tree's node view models expose as their `IconKind`.
- **`Material.Icons.Avalonia.MaterialIcon`** — the control that draws an icon
  kind, used in the menus, toolbars, and tree item templates.
- **`MaterialIconStyles`** — the style set included by `App.axaml` so the
  control has a template.

### Integration Pattern

`App.axaml` includes the package's styles once. Views declare
`MaterialIcon` controls in XAML with a fixed `Kind`, and the workspace tree
binds `MaterialIcon.Kind` to each node's `IconKind`. No unit calls the package
beyond choosing an icon kind; it ships with the application as a NuGet
dependency.
