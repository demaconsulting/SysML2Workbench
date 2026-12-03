### DiagramDocument

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

DiagramDocument presents one diagram tab in the document area: it shows the
tab's rendered SVG diagram, zooms it with the mouse wheel, pans it by dragging,
and copies the tab's SysML view text to the clipboard from a context menu. It
is documented as one unit covering `DiagramDocumentViewModel` (the Dock
`Document` bound to a shell tab) and `DiagramDocumentView` (the Avalonia view
and its code-behind).

#### Data Model

**Shell**: `MainWindowShell` — the shell owning the tab; never `null`.

**TabId**: `string` — identifier of the shell tab this document presents;
never `null`.

**Canvas**: `SvgCanvasHost` — the tab's own canvas from
`MainWindowShell.GetTabCanvas(TabId)`, holding the SVG text, zoom level, and
viewport offset; a private empty canvas when the shell has no such tab (the
XAML previewer case).

**CanCopyAsSysml**: `bool` — `MainWindowShell.CanExportTabAsSysml(TabId)`;
binds the context menu item's `IsEnabled`.

**ClipboardService**: `IClipboardService?` — the clipboard used by
`CopyAsSysmlAsync`; assigned by the view.

**View state**: a `ScaleTransform` and a `TranslateTransform` applied to the
`DiagramImage` control, and a panning flag with the last pointer position.

#### Key Methods

**CopyAsSysmlAsync**: Copies the tab's SysML view text.

- *Returns*: `Task`.
- *Postconditions*: When `MainWindowShell.ExportTabAsSysmlSnippet(TabId)`
  returns text and a clipboard service is assigned, that text is written
  through the service; otherwise nothing happens.

**RaiseDiagramChanged**: Called by MainWindow after the tab is rendered
again; raises `DiagramChanged` and a property change for `CanCopyAsSysml`.

**OnDataContextChanged** (view): Unsubscribes from the previous view model,
subscribes to the new one's `DiagramChanged`, assigns it a new
`AvaloniaClipboardService` anchored to this view, and loads the diagram. The
clipboard service is replaced on every attach because Dock can re-create the
view for a persisting view model, and a service anchored to a detached view
would find no clipboard.

**LoadCurrentDiagram** (view): When the canvas holds SVG text, sets
`DiagramImage.Source` to a new `SvgImage` loaded from that text and applies the
canvas zoom and offset to the transforms.

**Pointer handling** (view): With content loaded, a wheel step multiplies the
zoom by 1.1 (forward) or divides it by 1.1 (backward) through
`SvgCanvasHost.SetZoom`, which clamps it; a left-button press starts panning,
each pointer move while panning adds the pointer delta through
`SvgCanvasHost.PanViewport`, and release or capture loss ends panning. The
transforms are updated after each change.

#### Error Handling

Input arrives only when content is loaded, so `SvgCanvasHost` never sees a
zoom or pan request without a diagram. A tab without a derivable definition
disables the copy command, and `CopyAsSysmlAsync` is a no-op without text or
without a clipboard service, so copying never throws for those cases.
Clipboard failures are handled by ClipboardService.

#### Dependencies

- **MainWindowShell** — tab canvas, exportability, and SysML export.
- **SvgCanvasHost** — zoom and viewport state of the tab.
- **ClipboardService** — `IClipboardService` and `AvaloniaClipboardService`.
- **ApplicationHost** — `DesignTimeShellFactory` for the XAML previewer.
- **Avalonia** — the user control, pointer events, transforms, and context
  menu.
- **Svg.Controls.Skia.Avalonia** — `SvgImage`/`SvgSource` to draw the SVG
  text.
- **Dock** — `Document` base class of the view model.
- **Material.Icons.Avalonia** — the context menu item icon.

#### Callers

- **MainWindow** — creates one view model per open diagram tab and calls
  `RaiseDiagramChanged` after re-rendering; Dock builds the view through the
  ApplicationHost view locator.
