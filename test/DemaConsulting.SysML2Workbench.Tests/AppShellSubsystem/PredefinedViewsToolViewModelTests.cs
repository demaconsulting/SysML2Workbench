using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.DiagnosticsPanelSubsystem;
using DemaConsulting.SysML2Workbench.LayoutRenderingSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;
using DemaConsulting.SysML2Workbench.ViewBuilderSubsystem;
using DemaConsulting.SysML2Workbench.ViewCatalogSubsystem;
using DemaConsulting.SysML2Workbench.WorkspaceSubsystem;

namespace DemaConsulting.SysML2Workbench.Tests.AppShellSubsystem;

/// <summary>
///     Unit tests for <see cref="PredefinedViewsToolViewModel" />, the view model of the PredefinedViewsPanel unit.
/// </summary>
public sealed class PredefinedViewsToolViewModelTests : IDisposable
{
    /// <summary>
    ///     Temporary workspace root folder created fresh for each test and removed on disposal.
    /// </summary>
    private readonly string _tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-tests-").FullName;

    /// <summary>
    ///     Temporary log directory created fresh for each test and removed on disposal.
    /// </summary>
    private readonly string _tempLogRoot = Directory.CreateTempSubdirectory("sysml2workbench-tests-logs-").FullName;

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
    ///     Writes a one-file workspace defining a single predefined view.
    /// </summary>
    private async Task WriteSampleWorkspaceAsync()
    {
        await File.WriteAllTextAsync(
            PathHelpers.SafePathCombine(_tempRoot, "Sample.sysml"),
            "package Sample {\n"
            + "    part def Engine;\n"
            + "    view PredefinedView {\n"
            + "        expose Engine;\n"
            + "        render asGeneralDiagram;\n"
            + "    }\n"
            + "}\n",
            TestContext.Current.CancellationToken);
    }

    /// <summary>
    ///     Builds a shell wired with real (non-mocked) subsystem units and an empty workspace.
    /// </summary>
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
    ///     Validates that a panel built over a shell with no workspace sources lists no views and reports the
    ///     workspace as empty, so the view can show its empty-workspace message.
    /// </summary>
    [Fact]
    public void Construction_EmptyWorkspace_ReportsEmptyWorkspace()
    {
        // Arrange
        using var shell = CreateShell();

        // Act
        var viewModel = new PredefinedViewsToolViewModel(shell);

        // Assert
        Assert.Empty(viewModel.AvailableViews);
        Assert.True(viewModel.IsWorkspaceEmpty);
        Assert.Null(viewModel.SelectedView);
    }

    /// <summary>
    ///     Validates that adding a workspace source refreshes the panel to list the workspace's predefined views,
    ///     with no view preselected.
    /// </summary>
    [Fact]
    public async Task SourcesChanged_WorkspaceWithViews_ListsAvailableViews()
    {
        // Arrange
        await WriteSampleWorkspaceAsync();
        using var shell = CreateShell();
        var viewModel = new PredefinedViewsToolViewModel(shell);

        // Act
        await shell.AddFolderSourceAsync(_tempRoot);

        // Assert
        Assert.False(viewModel.IsWorkspaceEmpty);
        var view = Assert.Single(viewModel.AvailableViews);
        Assert.Equal("Sample::PredefinedView", view.QualifiedName);
        Assert.Null(viewModel.SelectedView);
    }

    /// <summary>
    ///     Validates that selecting a listed view renders it through the shell into the active document tab and
    ///     leaves no status message.
    /// </summary>
    [Fact]
    public async Task SelectedView_Set_RendersViewInActiveTab()
    {
        // Arrange
        await WriteSampleWorkspaceAsync();
        using var shell = CreateShell();
        var viewModel = new PredefinedViewsToolViewModel(shell);
        await shell.AddFolderSourceAsync(_tempRoot);

        // Act
        viewModel.SelectedView = viewModel.AvailableViews[0];

        // Assert
        Assert.Equal("Sample::PredefinedView", shell.ActiveTabId);
        Assert.Single(shell.OpenTabs);
        Assert.True(shell.GetTabCanvas(shell.ActiveTabId!)!.IsContentLoaded);
        Assert.Null(viewModel.StatusMessage);
    }

    /// <summary>
    ///     Validates that a selection the shell cannot render (a view left over from a workspace that has since
    ///     been closed) is reported through the status message rather than thrown.
    /// </summary>
    [Fact]
    public async Task SelectedView_RenderFails_ReportsStatusMessage()
    {
        // Arrange: capture a view, then close every source so rendering it can no longer succeed
        await WriteSampleWorkspaceAsync();
        using var shell = CreateShell();
        var viewModel = new PredefinedViewsToolViewModel(shell);
        await shell.AddFolderSourceAsync(_tempRoot);
        var staleView = viewModel.AvailableViews[0];
        await shell.CloseAllSourcesAsync();

        // Act
        var exception = Record.Exception(() => viewModel.SelectedView = staleView);

        // Assert
        Assert.Null(exception);
        Assert.NotNull(viewModel.StatusMessage);
        Assert.StartsWith($"Failed to render '{staleView.DisplayName}':", viewModel.StatusMessage);
        Assert.Empty(shell.OpenTabs);
    }
}
