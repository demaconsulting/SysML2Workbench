## WeasyPrint

### Verification Approach

WeasyPrint has no self-validation. After each PDF is generated, the build-docs job runs FileAssert; each
`WeasyPrint_*Pdf` test asserts that the PDF exists, carries the expected title, author, and subject metadata, has at
least one page, and contains the expected text. A passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**WeasyPrint_BuildNotesPdf**: confirms `WeasyPrint-PdfConversion`.

**WeasyPrint_CodeQualityPdf**: confirms `WeasyPrint-PdfConversion`.

**WeasyPrint_ReviewPlanPdf**: confirms `WeasyPrint-PdfConversion`.

**WeasyPrint_ReviewReportPdf**: confirms `WeasyPrint-PdfConversion`.

**WeasyPrint_DesignPdf**: confirms `WeasyPrint-PdfConversion`.

**WeasyPrint_VerificationPdf**: confirms `WeasyPrint-PdfConversion`.

**WeasyPrint_UserGuidePdf**: confirms `WeasyPrint-PdfConversion`.
