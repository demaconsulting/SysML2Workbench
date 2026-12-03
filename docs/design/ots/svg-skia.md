## Svg.Controls.Skia.Avalonia

### Purpose

Svg.Controls.Skia.Avalonia was chosen to display the SVG text that the layout
renderer produces as an Avalonia image, drawn by Skia, so the workbench needs
no SVG parser or renderer of its own.

### Features Used

- **`Avalonia.Svg.Skia.SvgSource.LoadFromSvg`** — parses SVG text into a
  drawable source.
- **`Avalonia.Svg.Skia.SvgImage`** — an `IImage` built from that source and
  assigned to an Avalonia `Image` control.

### Integration Pattern

The diagram document tabs and the view-builder dialog preview take the
current SVG text from their `SvgCanvasHost`, load it with
`SvgSource.LoadFromSvg`, and assign a new `SvgImage` to their `Image`
control each time the SVG changes. Zoom and scroll are applied by the
surrounding Avalonia controls; the package only parses and draws the SVG.
