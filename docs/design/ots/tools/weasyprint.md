## WeasyPrint

### Purpose

WeasyPrint (`DemaConsulting.WeasyPrintTool`) renders the generated HTML documents to PDF.

### Features Used

- **HTML to PDF** with PDF metadata (title, author, subject) taken from the HTML document.

### Integration Pattern

WeasyPrint is installed as a `dotnet` tool from the tool manifest. The build-docs job runs it once per document;
FileAssert then checks each PDF (`WeasyPrint_*Pdf` tests), which is the OTS evidence because WeasyPrint has no
self-validation.
