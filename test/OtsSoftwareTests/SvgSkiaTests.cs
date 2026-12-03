using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Svg.Skia;

namespace OtsSoftwareTests;

/// <summary>
///     Verifies the OTS Svg.Controls.Skia.Avalonia requirements in docs/reqstream/ots/svg-skia.yaml: that an SVG
///     document given as text, the form the workbench's layout renderer produces, loads into an
///     <see cref="SvgImage" /> whose size follows the document and that an Avalonia <see cref="Image" /> control measures and draws,
///     using Avalonia's headless test platform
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

    /// <summary>
    ///     Validates that an <see cref="SvgImage" /> assigned to an Avalonia <see cref="Image" /> control, as the
    ///     diagram tabs and the view-builder preview do, makes the control measure to the document's size and draw
    ///     the document's pixels in a rendered headless frame.
    /// </summary>
    [AvaloniaFact]
    public void SvgImage_InImageControl_MeasuresAndRendersDocument()
    {
        // Arrange: a 100 x 100 document filled red, shown unscaled at the top-left of a white window
        const string svg =
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\">" +
            "<rect x=\"0\" y=\"0\" width=\"100\" height=\"100\" fill=\"#FF0000\" /></svg>";
        var image = new Image
        {
            Source = new SvgImage { Source = SvgSource.LoadFromSvg(svg) },
            Stretch = Stretch.None,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        var window = new Window { Width = 200, Height = 200, Background = Brushes.White, Content = image };

        // Act
        window.Show();
        using var frame = window.CaptureRenderedFrame()!;
        var inside = ReadPixel(frame, 50, 50);
        var outside = ReadPixel(frame, 150, 150);

        // Assert: the control takes the document's size, draws red inside it, and leaves the window white outside
        Assert.Equal(new Size(100, 100), image.DesiredSize);
        Assert.True(inside.R > 200 && inside.G < 60 && inside.B < 60, $"Expected red inside the image, got {inside}.");
        Assert.True(outside.R > 200 && outside.G > 200 && outside.B > 200, $"Expected white outside the image, got {outside}.");

        window.Close();
    }

    /// <summary>
    ///     Reads one pixel of a rendered frame as red, green, and blue components.
    /// </summary>
    /// <param name="frame">The rendered frame.</param>
    /// <param name="x">The pixel column.</param>
    /// <param name="y">The pixel row.</param>
    /// <returns>The red, green, and blue components of the pixel.</returns>
    private static (byte R, byte G, byte B) ReadPixel(Avalonia.Media.Imaging.WriteableBitmap frame, int x, int y)
    {
        using var buffer = frame.Lock();
        var bytes = new byte[4];
        Marshal.Copy(buffer.Address + (y * buffer.RowBytes) + (x * 4), bytes, 0, 4);
        return buffer.Format == PixelFormat.Rgba8888 ? (bytes[0], bytes[1], bytes[2]) : (bytes[2], bytes[1], bytes[0]);
    }
}
