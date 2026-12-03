### ClipboardService

![AppShellSubsystem Structure](AppShellSubsystemView.svg)

#### Purpose

ClipboardService gives view models a way to put text on the clipboard without
depending on Avalonia. It is documented as one unit covering the
`IClipboardService` interface and its Avalonia implementation,
`AvaloniaClipboardService`. View models depend on the interface, so their
tests can substitute a fake; views create the Avalonia implementation.

#### Data Model

**Anchor**: `Visual` — a control whose window owns the clipboard to use; never
`null`.

**Logger**: `RollingFileLogger?` — optional log for clipboard failures.

#### Key Methods

**IClipboardService.SetTextAsync(string text)**: Places text on the
clipboard.

- *Parameters*: `string text` — the text; must not be `null` (throws
  `ArgumentNullException`).
- *Returns*: `Task` that completes when the write has finished.

**AvaloniaClipboardService.SetTextAsync**: Runs on the Avalonia UI thread,
looks up the clipboard of the anchor's `TopLevel`, and writes the text to it.

#### Error Handling

A missing anchor at construction throws `ArgumentNullException`. When the
anchor is not shown in a window, or the window has no clipboard, the write is
skipped and an `Error` entry is logged (when a logger was given) instead of
throwing, because a copy command must not crash the shell.

#### Dependencies

- **RollingFileLogger** — optional failure log.
- **Avalonia** — `TopLevel.Clipboard` and the UI-thread `Dispatcher`.

#### Callers

- **DiagramDocument** — copies a diagram's SysML view text.
- **QueryDialog** — copies a query result as Markdown or JSON.
