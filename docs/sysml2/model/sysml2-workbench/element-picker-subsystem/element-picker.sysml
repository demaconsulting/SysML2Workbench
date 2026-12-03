package SysML2Workbench_ElementPicker {
    private import SoftwareItemMetadata::*;

    part def ElementPicker {
        doc /* Reusable Avalonia UserControl and ObservableObject view model that presents a filterable list of candidate elements: type-label chip row (OR), substring search text (AND), single selection. Independent of any workspace or shell type - callers hand it a candidate list. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementPickerViewModel.cs", "src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementPickerView.axaml", "src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementPickerView.axaml.cs", "src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementTypeLabeler.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/ElementPickerSubsystem/ElementPickerViewModelTests.cs", "test/DemaConsulting.SysML2Workbench.Tests/ElementPickerSubsystem/ElementTypeLabelerTests.cs");
            designFiles = ("docs/design/sysml2-workbench/element-picker-subsystem/element-picker.md");
            verificationFiles = ("docs/verification/sysml2-workbench/element-picker-subsystem/element-picker.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/element-picker-subsystem/element-picker.yaml");
        }
    }

    // ElementPicker's view is an Avalonia UserControl
    dependency ElementPicker to OtsDependencies::Avalonia;

    // ElementPicker generates its observable view-model properties with CommunityToolkit.Mvvm
    dependency ElementPicker to OtsDependencies::CommunityToolkitMvvm;

    // ElementPicker labels candidate elements by their SysML2Tools semantic-model node type
    dependency ElementPicker to OtsDependencies::SysML2Tools;
}
