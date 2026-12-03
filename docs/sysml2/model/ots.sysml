package OtsDependencies {
    private import SoftwareItemMetadata::*;

    doc /* Off-the-shelf (OTS) runtime dependencies shipped with SysML2Workbench. */

    part def Avalonia {
        doc /* Avalonia UI framework (Avalonia, Avalonia.Desktop, Avalonia.Skia, Avalonia.Themes.Fluent, Avalonia.Fonts.Inter, Avalonia.Controls.DataGrid) for the desktop application shell and controls. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/avalonia.md");
            verificationFiles = ("docs/verification/ots/avalonia.md");
            requirementFiles = ("docs/reqstream/ots/avalonia.yaml");
        }
    }

    part def AvaloniaEdit {
        doc /* Avalonia.AvaloniaEdit NuGet dependency for the read-only, syntax-highlighted text editor control backing the source-text viewer document tabs. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/avaloniaedit.md");
            verificationFiles = ("docs/verification/ots/avaloniaedit.md");
            requirementFiles = ("docs/reqstream/ots/avaloniaedit.yaml");
        }
    }

    part def CommunityToolkitMvvm {
        doc /* CommunityToolkit.Mvvm NuGet dependency providing observable-property source generation for the panel and dialog view models. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/communitytoolkit-mvvm.md");
            verificationFiles = ("docs/verification/ots/communitytoolkit-mvvm.md");
            requirementFiles = ("docs/reqstream/ots/communitytoolkit-mvvm.yaml");
        }
    }

    part def Dock {
        doc /* AvaloniaUI/Dock NuGet dependency (Dock.Avalonia, Dock.Model.Mvvm, Dock.Avalonia.Themes.Fluent) for the resizable, floatable, closable dockable panel layout hosting the desktop application shell. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/dock.md");
            verificationFiles = ("docs/verification/ots/dock.md");
            requirementFiles = ("docs/reqstream/ots/dock.yaml");
        }
    }

    part def MaterialIcons {
        doc /* Material.Icons.Avalonia NuGet dependency providing the Material Design icon glyphs of the menus, toolbars, and workspace tree. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/material-icons.md");
            verificationFiles = ("docs/verification/ots/material-icons.md");
            requirementFiles = ("docs/reqstream/ots/material-icons.yaml");
        }
    }

    part def Rendering {
        doc /* DemaConsulting.Rendering NuGet dependency for SVG generation and rendering primitives. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/rendering.md");
            verificationFiles = ("docs/verification/ots/rendering.md");
            requirementFiles = ("docs/reqstream/ots/rendering.yaml");
        }
    }

    part def SvgSkia {
        doc /* Svg.Controls.Skia.Avalonia NuGet dependency that draws the rendered SVG diagrams in Avalonia controls. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/svg-skia.md");
            verificationFiles = ("docs/verification/ots/svg-skia.md");
            requirementFiles = ("docs/reqstream/ots/svg-skia.yaml");
        }
    }

    part def SysML2Tools {
        doc /* Collective SysML2Tools NuGet dependencies (Core, Language, Stdlib) for parsing, standard library loading, and layout generation. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/sysml2-tools.md");
            verificationFiles = ("docs/verification/ots/sysml2-tools.md");
            requirementFiles = ("docs/reqstream/ots/sysml2-tools.yaml");
        }
    }
}
