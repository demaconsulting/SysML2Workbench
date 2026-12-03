## Svg.Controls.Skia.Avalonia

### Verification Approach

OTS integration tests in `test/OtsSoftwareTests/SvgSkiaTests.cs` load SVG text, the form the layout renderer
produces, into an `SvgImage` and draw it in an Avalonia `Image` control under Avalonia's headless platform.

### Test Scenarios

**LoadFromSvg_SvgText_ImageReportsDocumentSize**: `SvgSource.LoadFromSvg` parses a small SVG document and an
`SvgImage` built from it reports the width and height that the document declares, as the diagram tabs and the
view-builder preview rely on.

**SvgImage_InImageControl_MeasuresAndRendersDocument**: An `SvgImage` of a 100 x 100 red document is assigned to an
Avalonia `Image` control in a shown headless window. The control measures to the document's size, and the rendered
frame is red inside the image and white outside it, so the package draws the SVG in an Avalonia control as the
diagram tabs and the view-builder preview use it.
