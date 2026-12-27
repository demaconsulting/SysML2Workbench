## PrintMark

### Purpose

PrintMark (`DemaConsulting.PrintMark.Tool`) compiles the Markdown source of each documentation collection directly
into a tagged PDF/UA and PDF/A-3u PDF document. It needs no intermediate HTML stage, no HTML template, and no filter,
and it draws Mermaid and SVG diagrams itself, so each documentation collection is delivered as a final PDF by one tool.

### Features Used

- **Project files**: each `docs/*/printmark.yaml` lists the ordered Markdown files, the cover, contents, and content
  parts, the resource paths, and the output settings.
- **Shared house theme**: `docs/theme/dema.theme.yaml` styles every collection.
- **Numbered headings and a generated table of contents**.
- **Metadata overrides** from the command line (`--meta version` and `--meta date`).
- **PDF/A-3u output** with a tagged PDF/UA structure.
- **Native drawing** of Mermaid blocks and of the SVG pictures, including the SVG views that SysML2Tools renders for
  the design document.
- **Strict mode** (`--strict`), which fails the build on errors and on the warnings that strict mode turns into
  errors, such as a broken link, a missing or unreadable picture, or a project or theme warning; some layout and
  content warnings (for example PM0004, PM0007, and PM0011) remain non-fatal warnings under `--strict` and still
  exit 0.

### Integration Pattern

PrintMark is installed as a `dotnet` tool from the tool manifest. The build-docs job compiles each collection (build
notes, code quality, review plan, review report, design, verification, user guide, requirements, and trace matrix) with
`dotnet printmark --project docs/{collection}/printmark.yaml --strict` and writes the PDF into `docs/generated/`.
Paths in a project file are relative to the folder of the project file. PrintMark has no self-validation in this
pipeline; FileAssert checks each PDF (the `PrintMark_*Pdf` tests), which is the OTS evidence. The requirements and
trace-matrix documents are compiled twice: after a first, non-enforcing ReqStream run, so that their FileAssert result
exists as evidence, and again after the enforcing run that consumes it. Each invocation is a single process call with
no persistent state.
