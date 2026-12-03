## Material.Icons.Avalonia

### Verification Approach

OTS integration tests in `test/OtsSoftwareTests/MaterialIconsTests.cs` verify that every icon kind the
workbench uses resolves to real glyph geometry and that a real `MaterialIcon` control, hosted in a headless
Avalonia window, keeps the kind it is given.

### Test Scenarios

**IconKinds_UsedByWorkbench_ProvideGlyphPathData**: The package's icon data provider returns non-empty,
distinct SVG path data for every icon kind used in `src` (each `Kind=` in the views and each `MaterialIconKind`
value in the view models), so no icon draws blank.

**MaterialIcon_HostedInWindow_ShowsAssignedKind**: A `MaterialIcon` hosted in a shown headless window is
attached to the visual tree and reports a newly assigned kind, as the workspace tree's item template binds it.
