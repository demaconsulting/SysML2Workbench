using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;

namespace DemaConsulting.SysML2Workbench.UiTests.AppShellSubsystem;

/// <summary>
///     Tests for <see cref="AvaloniaClipboardService" />, the Avalonia implementation of
///     <see cref="IClipboardService" /> in the ClipboardService unit, against the headless platform's real clipboard.
/// </summary>
public sealed class ClipboardServiceUiTests : IDisposable
{
    private readonly string _tempLogRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-clipboard-logs-").FullName;

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_tempLogRoot))
        {
            Directory.Delete(_tempLogRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Validates that copying text through a service anchored to a control in a shown window places that text
    ///     on the window's clipboard.
    /// </summary>
    [AvaloniaFact]
    public async Task AvaloniaClipboardService_AnchorInShownWindow_PlacesTextOnClipboard()
    {
        // Arrange
        var anchor = new Border();
        var window = new Window { Content = anchor };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var service = new AvaloniaClipboardService(anchor);

        // Act
        var copy = service.SetTextAsync("view Sample { expose Engine; }");
        Dispatcher.UIThread.RunJobs();
        await copy;

        // Assert
        var clipboard = TopLevel.GetTopLevel(window)?.Clipboard;
        Assert.NotNull(clipboard);
        Assert.Equal("view Sample { expose Engine; }", await clipboard.TryGetTextAsync());

        window.Close();
    }

    /// <summary>
    ///     Validates that copying through a service whose anchor is in no window logs an error and completes
    ///     without throwing, since there is no clipboard to write to.
    /// </summary>
    [AvaloniaFact]
    public async Task AvaloniaClipboardService_DetachedAnchor_LogsErrorWithoutThrowing()
    {
        // Arrange
        var logger = new RollingFileLogger(_tempLogRoot);
        var service = new AvaloniaClipboardService(new Border(), logger);

        // Act
        var copy = service.SetTextAsync("view Sample {}");
        Dispatcher.UIThread.RunJobs();
        var exception = await Record.ExceptionAsync(() => copy);

        // Assert
        Assert.Null(exception);
        Assert.Contains("Unable to copy to the clipboard", await File.ReadAllTextAsync(logger.ActiveFilePath));
    }

    /// <summary>
    ///     Validates that the service rejects a missing anchor control at construction.
    /// </summary>
    [AvaloniaFact]
    public void AvaloniaClipboardService_NullAnchor_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => new AvaloniaClipboardService(null!));

        // Assert
        Assert.IsType<ArgumentNullException>(exception);
    }
}
