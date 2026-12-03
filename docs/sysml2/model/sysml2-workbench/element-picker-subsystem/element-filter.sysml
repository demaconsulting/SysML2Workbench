package SysML2Workbench_ElementFilter {
    private import SoftwareItemMetadata::*;

    part def ElementFilter {
        doc /* Reusable Avalonia UserControl and ObservableObject view model that presents a filter-only candidate list: type-label chip row (OR), substring search text (AND). No selection concept. Composed by ElementPicker for callers that also need a selection, or used standalone by callers with no target-element concept (for example the Query dialog's List Query Type). */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementFilterViewModel.cs", "src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementFilterView.axaml", "src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementFilterView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/ElementPickerSubsystem/ElementFilterViewModelTests.cs");
            designFiles = ("docs/design/sysml2-workbench/element-picker-subsystem/element-filter.md");
            verificationFiles = ("docs/verification/sysml2-workbench/element-picker-subsystem/element-filter.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/element-picker-subsystem/element-filter.yaml");
        }
    }

    // ElementFilter's view is an Avalonia UserControl
    dependency ElementFilter to OtsDependencies::Avalonia;

    // ElementFilter generates its observable view-model properties with CommunityToolkit.Mvvm
    dependency ElementFilter to OtsDependencies::CommunityToolkitMvvm;
}
