## CanvasNet

### Purpose

CanvasNet (`DemaConsulting.CanvasNet.Tool`) draws the diagrams and pictures of the documents during the Pandoc
conversion.

### Features Used

- **Pandoc filter**: `docs/filters/canvasnet.lua` starts `canvasnet pandoc-filter` once per document to draw Mermaid
  blocks and the rendered SVG views into the HTML.
- **Rendering**: `docs/images/render-hero.ps1` (run locally, not in CI) draws the README hero image.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

CanvasNet is installed as a `dotnet` tool from the tool manifest. Every document definition lists
`docs/filters/canvasnet.lua` as a Pandoc filter, so each Pandoc step of the build-docs job uses it. The build-docs job
runs the self-validation before the first document is compiled and stores `artifacts/canvasnet-self-validation.trx` as
OTS evidence.
