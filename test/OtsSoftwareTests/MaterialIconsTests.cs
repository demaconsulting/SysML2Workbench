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
    ///     Validates that every icon kind the workbench's menus, toolbars, and workspace tree use resolves to
    ///     non-empty SVG path data from the package's icon data provider, so no icon renders blank.
    /// </summary>
    [Fact]
    public void IconKinds_UsedByWorkbench_ProvideGlyphPathData()
    {
        // Arrange: the kinds used by the workspace tree (WorkspacePanelToolViewModel) and the main window menus
        var kinds = new[]
        {
            MaterialIconKind.Folder,
            MaterialIconKind.FileOutline,
            MaterialIconKind.FolderOpenOutline,
            MaterialIconKind.ContentCopy,
            MaterialIconKind.FileTree,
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
