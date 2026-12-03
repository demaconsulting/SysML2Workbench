package SysML2Workbench_QueryDialog {
    private import SoftwareItemMetadata::*;

    part def QueryDialog {
        doc /* Modal dialog opened from the main window's Query menu that lets the user browse or query workspace elements through a single, always-visible adaptive form (no tabs, no "Run" button): a Query Type combo box offers a merged "List" client-side filter plus ten element-scoped QueryVerb operations dispatched through DemaConsulting.SysML2Tools.Query.QueryEngine.Execute, driven by one always-visible element picker. Every relevant change recomputes the result immediately. Results render through QueryResultRenderer and copy to the clipboard as Markdown or JSON via a right-click context menu on the results panel. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/QueryDialogViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/QueryDialogView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/QueryDialogView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/QueryDialogViewModelTests.cs", "test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/QueryDialogUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/query-dialog.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/query-dialog.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/query-dialog.yaml");
        }
    }

    // QueryDialog's view is a modal Avalonia window with a results DataGrid and context menu
    dependency QueryDialog to OtsDependencies::Avalonia;

    // QueryDialog generates its observable view-model properties with CommunityToolkit.Mvvm
    dependency QueryDialog to OtsDependencies::CommunityToolkitMvvm;

    // QueryDialog runs element queries through the SysML2Tools QueryEngine
    dependency QueryDialog to OtsDependencies::SysML2Tools;
}
