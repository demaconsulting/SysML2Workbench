## Svg.Controls.Skia.Avalonia

### Verification Approach

OTS integration tests in `test/OtsSoftwareTests/SvgSkiaTests.cs` load SVG text, the form the layout renderer
produces, into an `SvgImage` under Avalonia's headless platform.

### Test Scenarios

**LoadFromSvg_SvgText_ImageReportsDocumentSize**: `SvgSource.LoadFromSvg` parses a small SVG document and an
`SvgImage` built from it reports the width and height that the document declares, as the diagram tabs and the
view-builder preview rely on.
