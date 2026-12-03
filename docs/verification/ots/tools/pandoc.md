## Pandoc

### Verification Approach

Pandoc has no self-validation. After each document is generated, the build-docs job runs FileAssert on the HTML output;
each `Pandoc_*Html` test asserts that the file exists, has a title in its head (present only when the HTML template was
applied), and contains the expected document text. A passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**Pandoc_BuildNotesHtml**: confirms `Pandoc-HtmlConversion`.

**Pandoc_CodeQualityHtml**: confirms `Pandoc-HtmlConversion`.

**Pandoc_ReviewPlanHtml**: confirms `Pandoc-HtmlConversion`.

**Pandoc_ReviewReportHtml**: confirms `Pandoc-HtmlConversion`.

**Pandoc_DesignHtml**: confirms `Pandoc-HtmlConversion`.

**Pandoc_VerificationHtml**: confirms `Pandoc-HtmlConversion`.

**Pandoc_UserGuideHtml**: confirms `Pandoc-HtmlConversion`.
