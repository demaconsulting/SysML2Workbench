using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.DiagnosticsPanelSubsystem;
using DemaConsulting.SysML2Workbench.LayoutRenderingSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;
using DemaConsulting.SysML2Workbench.ViewBuilderSubsystem;
using DemaConsulting.SysML2Workbench.ViewCatalogSubsystem;
using DemaConsulting.SysML2Workbench.WorkspaceSubsystem;
using Dock.Avalonia.Controls;
using Material.Icons;
using Material.Icons.Avalonia;

namespace DemaConsulting.SysML2Workbench.UiTests.AppShellSubsystem;

/// <summary>
///     Tests for the Avalonia-bound parts of the ApplicationHost unit: the <see cref="App" /> styles, the
///     <see cref="ViewLocator" /> view lookup, and the <see cref="AvaloniaUiDispatcher" />. They run inside this
///     assembly's headless application, which <see cref="TestAppBuilder" /> builds from the real <see cref="App" />.
/// </summary>
public sealed class ApplicationHostUiTests : IDisposable
{
    private readonly string _tempLogRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-host-logs-").FullName;

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_tempLogRoot))
        {
            Directory.Delete(_tempLogRoot, recursive: true);
        }
    }

    private MainWindowShell CreateShell()
    {
        return new MainWindowShell(
            new MainWindowShellDependencies(
            new WorkspaceModel(),
            new FileWatcher(TimeSpan.FromMilliseconds(1)),
            new DiagnosticsAggregator(),
            new ViewCatalogPresenter(),
            new LayoutInvoker(),
            new DiagnosticsListView(),
            new SysmlSnippetGenerator(),
            new RollingFileLogger(_tempLogRoot)));
    }

    /// <summary>
    ///     Validates that the application's styles give every third-party control the workbench hosts - a Fluent
    ///     button, a Dock control, a Material icon, an AvaloniaEdit text editor, and a data grid - a control
    ///     template, since a control without one draws nothing.
    /// </summary>
    [AvaloniaFact]
    public void App_HostedControls_GetThemedTemplates()
    {
        // Arrange
        var button = new Button { Content = "OK" };
        var dockControl = new DockControl();
        var icon = new MaterialIcon { Kind = MaterialIconKind.FileOutline };
        var editor = new TextEditor { Text = "package Sample {}\n" };
        var grid = new DataGrid();
        var panel = new StackPanel { Children = { button, dockControl, icon, editor, grid } };
        var window = new Window { Content = panel, Width = 600, Height = 600 };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.IsType<App>(Application.Current);
        Assert.NotEmpty(button.GetVisualChildren());
        Assert.NotEmpty(dockControl.GetVisualChildren());
        Assert.NotEmpty(icon.GetVisualChildren());
        Assert.NotEmpty(editor.GetVisualChildren());
        Assert.NotEmpty(grid.GetVisualChildren());

        window.Close();
    }

    /// <summary>
    ///     Validates that the application registers the view locator, and that the locator builds the matching
    ///     view for a view model that follows the naming convention.
    /// </summary>
    [AvaloniaFact]
    public void ViewLocator_ViewModelWithMatchingView_BuildsThatView()
    {
        // Arrange
        using var shell = CreateShell();
        var locator = new ViewLocator();
        var viewModel = new DiagnosticsToolViewModel(shell);

        // Act
        var matches = locator.Match(viewModel);
        var view = locator.Build(viewModel);

        // Assert
        Assert.Contains(Application.Current!.DataTemplates, template => template is ViewLocator);
        Assert.True(matches);
        Assert.IsType<DiagnosticsToolView>(view);
    }

    /// <summary>
    ///     Validates that the locator does not claim objects that have no matching view, builds nothing for a null
    ///     object, and builds a visible "Not Found" placeholder when asked to build a view it cannot find.
    /// </summary>
    [AvaloniaFact]
    public void ViewLocator_ObjectWithoutView_ShowsNotFoundPlaceholder()
    {
        // Arrange
        var locator = new ViewLocator();

        // Act
        var matchesObject = locator.Match(new object());
        var matchesNull = locator.Match(null);
        var builtForNull = locator.Build(null);
        var builtForObject = locator.Build(new object());

        // Assert
        Assert.False(matchesObject);
        Assert.False(matchesNull);
        Assert.Null(builtForNull);
        var placeholder = Assert.IsType<TextBlock>(builtForObject);
        Assert.Equal("Not Found: System.Object", placeholder.Text);
    }

    /// <summary>
    ///     Validates that an action posted from a background thread runs on the user-interface thread.
    /// </summary>
    [AvaloniaFact]
    public async Task AvaloniaUiDispatcher_PostFromBackgroundThread_RunsActionOnUiThread()
    {
        // Arrange
        var dispatcher = new AvaloniaUiDispatcher();
        bool? ranOnUiThread = null;

        // Act
        await Task.Run(() => dispatcher.Post(() => ranOnUiThread = Dispatcher.UIThread.CheckAccess()));
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.True(ranOnUiThread);
    }

    /// <summary>
    ///     Validates that the dispatcher rejects a null action.
    /// </summary>
    [AvaloniaFact]
    public void AvaloniaUiDispatcher_NullAction_ThrowsArgumentNullException()
    {
        // Arrange
        var dispatcher = new AvaloniaUiDispatcher();

        // Act
        var exception = Record.Exception(() => dispatcher.Post(null!));

        // Assert
        Assert.IsType<ArgumentNullException>(exception);
    }
}
