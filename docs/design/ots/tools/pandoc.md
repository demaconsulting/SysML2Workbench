## Pandoc

### Purpose

Pandoc (`DemaConsulting.PandocTool`) converts the Markdown document collections to standalone HTML.

### Features Used

- **Defaults files**: each `docs/*/definition.yaml` lists the input files, resource paths, and filters.
- **HTML template**: `docs/template/template.html` produces a standalone HTML document with a table of contents and
  numbered sections.
- **Lua filters**: runs the CanvasNet filter for diagrams.

### Integration Pattern

Pandoc is installed as a `dotnet` tool from the tool manifest. The build-docs job runs it once per document; FileAssert
then checks each HTML file (`Pandoc_*Html` tests), which is the OTS evidence because Pandoc has no self-validation.
