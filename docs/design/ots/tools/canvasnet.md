## CanvasNet

### Purpose

CanvasNet (`DemaConsulting.CanvasNet.Tool`) draws the pictures of the repository at authoring time: it renders the SVG
source of the README hero image (`docs/images/hero.svg`) to the PNG image that the README shows, and compares a fresh
drawing with the committed PNG. The documents of the repository are compiled by PrintMark, which embeds the CanvasNet
drawing library itself, so the CanvasNet command-line tool is not part of the document pipeline.

### Features Used

- **Rendering**: `canvasnet render` draws the SVG hero image to PNG.
- **Comparison**: `canvasnet compare` checks an image against another with thresholds.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

CanvasNet is installed as a `dotnet` tool from the tool manifest. `docs/images/render-hero.ps1` runs
`dotnet canvasnet render` to draw the hero image and `dotnet canvasnet compare` to check that the committed image is
current. The build-docs job runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx` before
the first document is compiled and stores the results as OTS evidence. It then runs
`pwsh docs/images/render-hero.ps1 -Check`, which draws the image again and fails the build when the committed
`hero.png` differs.
