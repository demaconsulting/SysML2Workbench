### SourceTextDocument

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

SourceTextDocument presents one read-only source-text tab in the document
area: it reads the tab's file once and shows it in a syntax-highlighted
AvaloniaEdit editor. It is documented as one unit covering
`SourceTextDocumentViewModel` (the Dock `Document` bound to a shell tab),
`SourceTextDocumentView` (the Avalonia view and its code-behind), and the
embedded `Assets/SysML.xshd` highlighting definition.

#### Data Model

**Shell**: `MainWindowShell` — the shell owning the tab; never `null`.

**TabId**: `string` — identifier of the shell tab; never `null`.

**Title**: `string` — the file name of the tab's file, or `Source` when the
tab has no file.

**Text**: `string` — the file's full text, read once at construction, or a
readable message when the file cannot be read; never `null`.

**SysML highlighting definition**: one `IHighlightingDefinition` per process,
created on first use from `Assets/SysML.xshd` (colors for keywords, comments,
strings, and numbers) plus a keyword rule built from the SysML v2 lexer, and
registered with AvaloniaEdit's `HighlightingManager` as `SysML` for `.sysml`.

#### Key Methods

**SourceTextDocumentViewModel(MainWindowShell shell, string tabId)**: Reads
the tab's file.

- *Postconditions*: The file path comes from
  `MainWindowShell.GetTabFilePath(tabId)`. `Title` and `Text` are set as
  described under Data Model. The file is not watched, cached, or written.

**SourceTextDocumentView()**: Builds the view.

- *Postconditions*: The `SourceTextEditor` (`TextEditor`, read-only, line
  numbers, monospaced font) uses the SysML highlighting definition. When the
  data context becomes a `SourceTextDocumentViewModel`, the editor text is set
  to its `Text`.

**LoadSysMlHighlighting**: Loads `Assets/SysML.xshd` through Avalonia's asset
loader and AvaloniaEdit's `HighlightingLoader`, then adds a rule that colors
every keyword with the definition's `Keyword` color. The keyword list is
read from the SysML2Tools `SysMLv2Lexer` literal names (those starting with a
letter), so it follows the grammar; the regular expression has a two-second
match timeout to bound backtracking on arbitrary text.

#### Error Handling

An `IOException` or `UnauthorizedAccessException` while reading the file is
caught and replaced by the message `Unable to read '{path}': {reason}`; a tab
with no file shows a fixed message. Neither is propagated, so a deleted or
locked file never crashes the shell. If the lexer's keyword table cannot be
read by reflection, a built-in keyword list is used instead.

#### Dependencies

- **MainWindowShell** — resolves the tab's file path.
- **ApplicationHost** — `DesignTimeShellFactory` for the XAML previewer.
- **AvaloniaEdit** — `TextEditor`, `HighlightingLoader`, and
  `HighlightingManager`.
- **Avalonia** — the user control and the `AssetLoader` for the embedded
  resource.
- **Dock** — `Document` base class of the view model.
- **SysML2Tools** — `SysMLv2Lexer`, the source of the keyword list.

#### Callers

- **MainWindow** — creates one view model per open source-text tab; Dock
  builds the view through the ApplicationHost view locator.
