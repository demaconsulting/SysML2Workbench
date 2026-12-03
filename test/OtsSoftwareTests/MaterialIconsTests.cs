using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Material.Icons;
using Material.Icons.Avalonia;

namespace OtsSoftwareTests;

/// <summary>
///     Verifies the OTS Material.Icons.Avalonia requirements in docs/reqstream/ots/material-icons.yaml: that the
///     icon kinds the workbench uses resolve to real Material Design glyph geometry, and that a real,
///     headless-hosted <see cref="MaterialIcon" /> control accepts and keeps the kind it is given, using Avalonia's
///     headless test platform (<see cref="AvaloniaFactAttribute" />) rather than a mocked harness.
/// </summary>
public sealed class MaterialIconsTests
{
    /// <summary>
    ///     Validates that every icon kind used in the workbench's sources (menus, toolbars, panels, dialogs, and the
    ///     workspace tree) resolves to non-empty, distinct SVG path data from the package's icon data provider, so
    ///     no icon renders blank.
    /// </summary>
    [Fact]
    public void IconKinds_UsedByWorkbench_ProvideGlyphPathData()
    {
        // Arrange: every kind used in src - each Kind="..." in the .axaml views and each MaterialIconKind.X in
        // the view models (keep in step when an icon is added)
        var kinds = new[]
        {
            MaterialIconKind.AlertCircleOutline,
            MaterialIconKind.CloseBoxMultipleOutline,
            MaterialIconKind.ContentCopy,
            MaterialIconKind.ExitToApp,
            MaterialIconKind.FileOutline,
            MaterialIconKind.FileTree,
            MaterialIconKind.Folder,
            MaterialIconKind.FolderOpenOutline,
            MaterialIconKind.InformationOutline,
            MaterialIconKind.Magnify,
            MaterialIconKind.PencilRuler,
            MaterialIconKind.ViewList,
        };

        // Act
        var data = kinds.Select(MaterialIconDataProvider.GetData).ToList();

        // Assert: each kind yields real, distinct glyph geometry
        Assert.All(data, path => Assert.False(string.IsNullOrWhiteSpace(path)));
        Assert.Equal(kinds.Length, data.Distinct(StringComparer.Ordinal).Count());
    }

    /// <summary>
    ///     Validates that a real <see cref="MaterialIcon" /> control hosted in a shown headless window keeps the
    ///     kind it is given, as the workspace tree's item template binds it.
    /// </summary>
    [AvaloniaFact]
    public void MaterialIcon_HostedInWindow_ShowsAssignedKind()
    {
        // Arrange
        var icon = new MaterialIcon { Kind = MaterialIconKind.Folder };
        var window = new Window { Content = icon };

        // Act
        window.Show();
        icon.Kind = MaterialIconKind.FileOutline;

        // Assert: the control is attached to the visual tree and reports the newly assigned kind
        Assert.True(icon.IsAttachedToVisualTree());
        Assert.Equal(MaterialIconKind.FileOutline, icon.Kind);

        window.Close();
    }
}
