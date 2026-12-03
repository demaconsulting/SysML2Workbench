package SysML2Workbench_DiagramDocument {
    private import SoftwareItemMetadata::*;

    part def DiagramDocument {
        doc /* Dock document and Avalonia view for one diagram tab: shows the tab's rendered SVG, zooms with the mouse wheel, pans by dragging, and copies the tab's SysML view text to the clipboard from a context menu. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DiagramDocumentViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DiagramDocumentView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DiagramDocumentView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/DiagramDocumentViewModelTests.cs", "test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/DiagramDocumentUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/diagram-document.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/diagram-document.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/diagram-document.yaml");
        }
    }

    // DiagramDocument handles pointer input, transforms, and its context menu with Avalonia
    dependency DiagramDocument to OtsDependencies::Avalonia;

    // DiagramDocument is a Dock document in the document area
    dependency DiagramDocument to OtsDependencies::Dock;

    // DiagramDocument labels its Copy as SysML menu item with a Material icon
    dependency DiagramDocument to OtsDependencies::MaterialIcons;

    // DiagramDocument draws the tab's SVG text with Svg.Controls.Skia.Avalonia
    dependency DiagramDocument to OtsDependencies::SvgSkia;
}