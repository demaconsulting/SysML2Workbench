using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Svg.Skia;

namespace OtsSoftwareTests;

/// <summary>
///     Verifies the OTS Svg.Controls.Skia.Avalonia requirements in docs/reqstream/ots/svg-skia.yaml: that an SVG
///     document given as text, the form the workbench's layout renderer produces, loads into an
///     <see cref="SvgImage" /> whose size follows the document, using Avalonia's headless test platform
///     (<see cref="AvaloniaFactAttribute" />) rather than a mocked harness.
/// </summary>
public sealed class SvgSkiaTests
{
    /// <summary>
    ///     Validates that <see cref="SvgSource.LoadFromSvg(string)" /> parses SVG text and that an <see cref="SvgImage" />
    ///     built from it, as the diagram tabs and the view-builder preview do, reports the document's size.
    /// </summary>
    [AvaloniaFact]
    public void LoadFromSvg_SvgText_ImageReportsDocumentSize()
    {
        // Arrange
        const string svg =
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"120\" height=\"80\">" +
            "<rect x=\"10\" y=\"10\" width=\"100\" height=\"60\" fill=\"none\" stroke=\"black\" /></svg>";

        // Act
        var image = new SvgImage { Source = SvgSource.LoadFromSvg(svg) };

        // Assert: the image has a parsed source and takes the size declared by the document
        Assert.NotNull(image.Source);
        Assert.Equal(new Size(120, 80), image.Size);
    }
}
