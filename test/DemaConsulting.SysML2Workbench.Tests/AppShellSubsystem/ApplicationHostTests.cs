namespace DemaConsulting.SysML2Workbench.Tests.AppShellSubsystem;

/// <summary>
///     Unit tests for the parts of the ApplicationHost unit that need no Avalonia platform: the
///     <see cref="PathHelpers" /> path-confinement helper. The Avalonia-bound parts (application styles, view
///     lookup, and UI-thread dispatch) are covered by <c>ApplicationHostUiTests</c> in the headless UI test project.
/// </summary>
public sealed class ApplicationHostTests
{
    /// <summary>
    ///     Validates that combining relative segments that stay under the base folder joins them onto it.
    /// </summary>
    [Fact]
    public void SafePathCombine_RelativeSegments_CombinesUnderBase()
    {
        // Arrange
        var basePath = Path.GetTempPath();

        // Act
        var combined = PathHelpers.SafePathCombine(basePath, "SysML2Workbench", "logs");

        // Assert
        Assert.Equal(Path.Join(basePath, "SysML2Workbench", "logs"), combined);
    }

    /// <summary>
    ///     Validates that a segment climbing out of the base folder is rejected rather than combined.
    /// </summary>
    [Fact]
    public void SafePathCombine_EscapingSegment_ThrowsArgumentException()
    {
        // Arrange
        var basePath = PathHelpers.SafePathCombine(Path.GetTempPath(), "SysML2Workbench");

        // Act
        var exception = Record.Exception(() => PathHelpers.SafePathCombine(basePath, "..", "outside"));

        // Assert
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Equal("relativePaths", argumentException.ParamName);
    }

    /// <summary>
    ///     Validates that a null segment is rejected rather than silently skipped.
    /// </summary>
    [Fact]
    public void SafePathCombine_NullSegment_ThrowsArgumentNullException()
    {
        // Arrange
        var basePath = Path.GetTempPath();

        // Act
        var exception = Record.Exception(() => PathHelpers.SafePathCombine(basePath, "logs", null!));

        // Assert
        Assert.IsType<ArgumentNullException>(exception);
    }
}
