using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.DiagnosticsPanelSubsystem;
using DemaConsulting.SysML2Workbench.LayoutRenderingSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;
using DemaConsulting.SysML2Workbench.ViewBuilderSubsystem;
using DemaConsulting.SysML2Workbench.ViewCatalogSubsystem;
using DemaConsulting.SysML2Workbench.WorkspaceSubsystem;

namespace DemaConsulting.SysML2Workbench.Tests.AppShellSubsystem;

/// <summary>
///     Unit tests for <see cref="DiagnosticsToolViewModel" />, the view model of the DiagnosticsPanel unit.
/// </summary>
public sealed class DiagnosticsToolViewModelTests : IDisposable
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
    ///     Validates that a panel built over a shell with no workspace sources lists no diagnostics and shows the
    ///     message stating that the workspace is empty.
    /// </summary>
    [Fact]
    public void Construction_EmptyWorkspace_ShowsEmptyWorkspaceMessage()
    {
        // Arrange
        using var shell = CreateShell();

        // Act
        var viewModel = new DiagnosticsToolViewModel(shell);

        // Assert
        Assert.Empty(viewModel.VisibleDiagnostics);
        Assert.True(viewModel.HasEmptyStateMessage);
        Assert.Equal("No diagnostics - workspace is empty", viewModel.EmptyStateMessage);
    }

    /// <summary>
    ///     Validates that adding a clean workspace source refreshes the panel to the message stating that no
    ///     issues were found, distinct from the empty-workspace message.
    /// </summary>
    [Fact]
    public async Task SourcesChanged_CleanWorkspace_ShowsNoIssuesMessage()
    {
        // Arrange
        await File.WriteAllTextAsync(
            PathHelpers.SafePathCombine(_tempRoot, "Clean.sysml"),
            "package Clean {\n    part def Widget;\n}\n",
            TestContext.Current.CancellationToken);
        using var shell = CreateShell();
        var viewModel = new DiagnosticsToolViewModel(shell);

        // Act
        await shell.AddFolderSourceAsync(_tempRoot);

        // Assert
        Assert.Empty(viewModel.VisibleDiagnostics);
        Assert.True(viewModel.HasEmptyStateMessage);
        Assert.Equal("No issues found", viewModel.EmptyStateMessage);
    }

    /// <summary>
    ///     Validates that adding a workspace source with a syntax error refreshes the panel to list the
    ///     workspace's diagnostics and hides the empty-state message.
    /// </summary>
    [Fact]
    public async Task SourcesChanged_WorkspaceWithErrors_ListsDiagnostics()
    {
        // Arrange
        await File.WriteAllTextAsync(
            PathHelpers.SafePathCombine(_tempRoot, "Broken.sysml"),
            "package Broken {\n    part def Widget\n",
            TestContext.Current.CancellationToken);
        using var shell = CreateShell();
        var viewModel = new DiagnosticsToolViewModel(shell);

        // Act
        await shell.AddFolderSourceAsync(_tempRoot);

        // Assert
        Assert.NotEmpty(viewModel.VisibleDiagnostics);
        Assert.Equal(shell.Diagnostics.VisibleDiagnostics, viewModel.VisibleDiagnostics);
        Assert.False(viewModel.HasEmptyStateMessage);
        Assert.Null(viewModel.EmptyStateMessage);
    }
}
