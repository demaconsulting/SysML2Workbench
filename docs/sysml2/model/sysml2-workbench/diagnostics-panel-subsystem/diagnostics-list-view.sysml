package SysML2Workbench_DiagnosticsListView {
    private import SoftwareItemMetadata::*;

    part def DiagnosticsListView {
        doc /* Displays workspace diagnostics in the UI list panel. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/DiagnosticsPanelSubsystem/DiagnosticsListView.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/DiagnosticsPanelSubsystem/DiagnosticsListViewTests.cs");
            designFiles = ("docs/design/sysml2-workbench/diagnostics-panel-subsystem/diagnostics-list-view.md");
            verificationFiles = ("docs/verification/sysml2-workbench/diagnostics-panel-subsystem/diagnostics-list-view.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/diagnostics-panel-subsystem/diagnostics-list-view.yaml");
        }
    }

    // DiagnosticsListView presents SysML2Tools diagnostics
    dependency DiagnosticsListView to OtsDependencies::SysML2Tools;
}
