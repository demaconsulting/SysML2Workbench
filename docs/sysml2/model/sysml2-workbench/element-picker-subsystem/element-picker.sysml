package SysML2Workbench_ElementPicker {
    private import SoftwareItemMetadata::*;

    part def ElementPicker {
        doc /* Reusable Avalonia UserControl and ObservableObject view model that presents a filterable list of candidate elements: type-label chip row (OR), substring search text (AND), single selection. Independent of any workspace or shell type - callers hand it a candidate list. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/ElementPickerSubsystem/ElementPickerViewModel.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/ElementPickerSubsystem/ElementPickerViewModelTests.cs");
            designFiles = ("docs/design/sysml2-workbench/element-picker-subsystem/element-picker.md");
            verificationFiles = ("docs/verification/sysml2-workbench/element-picker-subsystem/element-picker.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/element-picker-subsystem/element-picker.yaml");
        }
    }

    // ElementPicker hosts its views and controls in Avalonia
    dependency ElementPicker to OtsDependencies::Avalonia;

    // ElementPicker generates its observable view-model properties with CommunityToolkit.Mvvm
    dependency ElementPicker to OtsDependencies::CommunityToolkitMvvm;

    // ElementPicker parses, resolves, or queries the model with SysML2Tools
    dependency ElementPicker to OtsDependencies::SysML2Tools;
}
