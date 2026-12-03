namespace DemaConsulting.SysML2Workbench.IntegrationTests;

/// <summary>
///     The single, non-parallel collection for every Appium test class. Each class reads the
///     <c>SYSML2WORKBENCH_APP_PATH</c> and <c>SYSML2WORKBENCH_ARTIFACTS_DIR</c> environment variables (through
///     <see cref="AppFixture" /> and <see cref="InspectionScreenshot" />), may fall back to the relative
///     <c>artifacts</c> folder, and drives one focus-stealing desktop window, so no two of them may run at once.
/// </summary>
[CollectionDefinition(DesktopApplicationCollection.Name, DisableParallelization = true)]
public sealed class DesktopApplicationCollection
{
    /// <summary>
    ///     The collection name used by the <c>[Collection]</c> attribute of every Appium test class.
    /// </summary>
    public const string Name = "DesktopApplication";
}
