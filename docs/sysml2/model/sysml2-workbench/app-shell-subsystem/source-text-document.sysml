package SysML2Workbench_SourceTextDocument {
    private import SoftwareItemMetadata::*;

    part def SourceTextDocument {
        doc /* Dock document and Avalonia view for one read-only source-text tab: reads the tab's file once and shows it in an AvaloniaEdit editor with the embedded SysML v2 highlighting definition, or a readable message when the file cannot be read. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/SourceTextDocumentViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/SourceTextDocumentView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/SourceTextDocumentView.axaml.cs", "src/DemaConsulting.SysML2Workbench/Assets/SysML.xshd");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/SourceTextDocumentViewModelTests.cs", "test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/SourceTextDocumentUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/source-text-document.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/source-text-document.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/source-text-document.yaml");
        }
    }

    // SourceTextDocument loads its embedded highlighting resource through Avalonia's asset loader
    dependency SourceTextDocument to OtsDependencies::Avalonia;

    // SourceTextDocument shows the file in a read-only, highlighted AvaloniaEdit TextEditor
    dependency SourceTextDocument to OtsDependencies::AvaloniaEdit;

    // SourceTextDocument is a Dock document in the document area
    dependency SourceTextDocument to OtsDependencies::Dock;

    // SourceTextDocument takes its highlighted keywords from the SysML2Tools SysML v2 lexer
    dependency SourceTextDocument to OtsDependencies::SysML2Tools;
}