using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Svg.Skia;
using Avalonia.Threading;
using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.DiagnosticsPanelSubsystem;
using DemaConsulting.SysML2Workbench.LayoutRenderingSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;
using DemaConsulting.SysML2Workbench.ViewBuilderSubsystem;
using DemaConsulting.SysML2Workbench.ViewCatalogSubsystem;
using DemaConsulting.SysML2Workbench.WorkspaceSubsystem;

namespace DemaConsulting.SysML2Workbench.UiTests.AppShellSubsystem;

/// <summary>
///     Local view/view-model interaction tests for <see cref="DiagramDocumentView" />, the view of the
///     DiagramDocument unit, driving its mouse handling through Avalonia's headless input simulation.
/// </summary>
public sealed class DiagramDocumentUiTests : IDisposable
{
    private readonly string _tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-diagram-").FullName;

    private readonly string _tempLogRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-diagram-logs-").FullName;

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }

        if (Directory.Exists(_tempLogRoot))
        {
            Directory.Delete(_tempLogRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Builds a shell over a one-file workspace and renders its predefined view into the active tab.
    /// </summary>
    /// <returns>The shell, whose active tab holds a rendered diagram.</returns>
    private async Task<MainWindowShell> CreateShellWithRenderedViewAsync()
    {
        await File.WriteAllTextAsync(
            PathHelpers.SafePathCombine(_tempRoot, "Sample.sysml"),
            "package Sample {\n"
            + "    part def Engine;\n"
            + "    view EngineView {\n"
            + "        expose Engine;\n"
            + "        render asGeneralDiagram;\n"
            + "    }\n"
            + "}\n");

        var shell = new MainWindowShell(
            new MainWindowShellDependencies(
            new WorkspaceModel(),
            new FileWatcher(TimeSpan.FromMilliseconds(1)),
            new DiagnosticsAggregator(),
            new ViewCatalogPresenter(),
            new LayoutInvoker(),
            new DiagnosticsListView(),
            new SysmlSnippetGenerator(),
            new RollingFileLogger(_tempLogRoot)));

        await shell.AddFolderSourceAsync(_tempRoot);
        shell.SelectPredefinedView(shell.ViewCatalog.AvailableViews[0].QualifiedName);
        return shell;
    }

    /// <summary>
    ///     Hosts a diagram document view for the shell's active tab in a shown window that it fills.
    /// </summary>
    /// <param name="shell">The shell whose active tab to present.</param>
    /// <returns>The window, view, and view model.</returns>
    private static (Window Window, DiagramDocumentView View, DiagramDocumentViewModel ViewModel) ShowActiveTab(MainWindowShell shell)
    {
        var viewModel = new DiagramDocumentViewModel(shell, shell.ActiveTabId!);
        var view = new DiagramDocumentView { DataContext = viewModel };
        var window = new Window { Content = view, Width = 400, Height = 300 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (window, view, viewModel);
    }

    /// <summary>
    ///     Validates that the view shows its tab's rendered diagram as an SVG image, and loads a fresh image when
    ///     the tab reports that it was re-rendered.
    /// </summary>
    [AvaloniaFact]
    public async Task DiagramDocumentView_RenderedTab_ShowsDiagramImage()
    {
        // Arrange
        using var shell = await CreateShellWithRenderedViewAsync();

        // Act
        var (window, view, viewModel) = ShowActiveTab(shell);
        var firstImage = view.DiagramImage.Source;
        viewModel.RaiseDiagramChanged();
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.IsType<SvgImage>(firstImage);
        Assert.IsType<SvgImage>(view.DiagramImage.Source);
        Assert.NotSame(firstImage, view.DiagramImage.Source);

        window.Close();
    }

    /// <summary>
    ///     Validates that turning the mouse wheel forward over the diagram zooms the tab's canvas in and scales the
    ///     displayed image to match.
    /// </summary>
    [AvaloniaFact]
    public async Task DiagramDocumentView_MouseWheel_ZoomsDiagram()
    {
        // Arrange
        using var shell = await CreateShellWithRenderedViewAsync();
        var (window, view, viewModel) = ShowActiveTab(shell);
        var initialZoom = viewModel.Canvas.ZoomLevel;

        // Act
        window.MouseWheel(new Point(200, 150), new Vector(0, 1));
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.True(viewModel.Canvas.ZoomLevel > initialZoom);
        var scale = ((TransformGroup)view.DiagramImage.RenderTransform!).Children.OfType<ScaleTransform>().Single();
        Assert.Equal(viewModel.Canvas.ZoomLevel, scale.ScaleX);
        Assert.Equal(viewModel.Canvas.ZoomLevel, scale.ScaleY);

        window.Close();
    }

    /// <summary>
    ///     Validates that dragging the diagram with the left mouse button pans the tab's canvas by the drag
    ///     distance and moves the displayed image to match.
    /// </summary>
    [AvaloniaFact]
    public async Task DiagramDocumentView_LeftDrag_PansDiagram()
    {
        // Arrange
        using var shell = await CreateShellWithRenderedViewAsync();
        var (window, view, viewModel) = ShowActiveTab(shell);
        var initialOffset = viewModel.Canvas.ViewportOffset;

        // Act
        window.MouseDown(new Point(100, 100), MouseButton.Left);
        window.MouseMove(new Point(130, 120), RawInputModifiers.LeftMouseButton);
        window.MouseUp(new Point(130, 120), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.Equal(initialOffset + new Point(30, 20), viewModel.Canvas.ViewportOffset);
        var translate = ((TransformGroup)view.DiagramImage.RenderTransform!).Children.OfType<TranslateTransform>().Single();
        Assert.Equal(viewModel.Canvas.ViewportOffset.X, translate.X);
        Assert.Equal(viewModel.Canvas.ViewportOffset.Y, translate.Y);

        window.Close();
    }
}
