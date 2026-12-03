package SysML2Workbench_SvgCanvasHost {
    private import SoftwareItemMetadata::*;

    part def SvgCanvasHost {
        doc /* Hosts rendered SVG output in the Avalonia diagram canvas. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/LayoutRenderingSubsystem/SvgCanvasHost.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/LayoutRenderingSubsystem/SvgCanvasHostTests.cs");
            designFiles = ("docs/design/sysml2-workbench/layout-rendering-subsystem/svg-canvas-host.md");
            verificationFiles = ("docs/verification/sysml2-workbench/layout-rendering-subsystem/svg-canvas-host.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/layout-rendering-subsystem/svg-canvas-host.yaml");
        }
    }

    // SvgCanvasHost hosts its views and controls in Avalonia
    dependency SvgCanvasHost to OtsDependencies::Avalonia;
}
