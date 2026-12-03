## SysML2Tools

### Verification Approach

OTS integration tests in `test/OtsSoftwareTests/SysML2ToolsTests.cs` verify the real parsing, semantic-resolution,
standard-library, querying, rendering, and lexer APIs consumed by SysML2Workbench (`GlobFileCollector`,
`StdlibProvider`, `WorkspaceLoader`, `QueryEngine`, `DiagramRenderer`, `SysMLv2Lexer`), exercised against representative
workspace fixtures, because vendor behavior is the primary evidence target for this dependency.

### Test Scenarios

**LoadWorkspaceModel_ParsesAndResolvesImports**: A two-file workspace, where one file imports a definition declared in
the other, is discovered and loaded through the same `GlobFileCollector`/`StdlibProvider`/`WorkspaceLoader` pipeline the
workbench's `WorkspaceModel` uses. The dependency proves it discovers both files, parses without diagnostics, and
resolves the cross-file import.

**RenderView_GeneratesLayoutGraph**: A loaded workspace containing a named view usage is submitted to
`DiagramRenderer.RenderWorkspace`, and the dependency returns non-empty rendered diagram output for that view. The test
name predates the empirical discovery that SysML2Tools has no public `LayoutGraph` type or layout-strategy registry (see
the planning report's Assumption #1); the name is kept for ReqStream traceability, and the scenario verifies the real
single-call `RenderWorkspace` contract instead. The scenario runs against the SysML2Tools version pinned in
`src/DemaConsulting.SysML2Workbench/DemaConsulting.SysML2Workbench.csproj`, so every dependency update re-verifies it.

**ImpactQuery_IncludeConnections_TraversesConnectorEdges**: A workspace containing two sibling parts joined only by a
`connect` is loaded, and the same impact query is run against one of them twice - once with connection awareness off and
once on. The dependency proves that the connector-reached sibling is absent from the default result and present when
connections are included, and that the entry produced by the connector traversal carries both a traversal depth and a
resolved relation kind. This scenario also pins the dependency's default behavior: the impact walk follows resolved
reference edges only, so connector reachability must be requested explicitly.

**ImpactQuery_WalkDepth_BoundsConnectorTraversalUniformly**: A workspace containing a chain of four parts joined only by
`connect` relationships is loaded, and a connection-aware impact query is run against one end of the chain three times -
unbounded, bounded to one hop, and bounded to two. The dependency proves that an unbounded walk reaches the entire chain
and reports each element's distance from the subject (1, 2, 3), and that an explicit walk depth truncates that same
chain at exactly that many connector hops. This scenario guards against a dependency that caps an unbounded connector
walk at a single hop, which would make the full connector closure unreachable at any setting and contradict the
workbench's "blank = unlimited" walk-depth label. The reported depths are also what let
the results panel present impact as an increasing blast radius rather than a flat set.

**ModelAccess_WorkspaceWithViewAndError_ProvidesViewsDiagnosticsAndFilters**: A workspace with a valid view in one
file and a syntax error in another is loaded. The dependency reports the broken file as a `SysmlDiagnostic` with
`DiagnosticSeverity.Error`, lists the view through `DiagramRenderer.GetViewIdentities`, gives the view's
`SysmlViewNode` an expose member with the expected `ExposeRecursionKind`, and `FilterExpressionParser` accepts a valid
filter and reports an invalid one. These are the types and helpers that the diagnostics, view-catalog, view-builder,
and shell units use without loading, rendering, or querying themselves.

**LexerKeywords_LiteralNames_IncludeSysmlKeywords**: The static `_LiteralNames` table of the SysML v2 lexer
(`SysMLv2Lexer`) is read by reflection, exactly as the workbench's `SourceTextDocumentView` reads it. The dependency
proves the table exists and lists the keywords `part`, `view`, and `expose` and the keyword `occurrence`, which the
view's built-in fallback list lacks, as quoted literals. Because the table is a private member of generated code, this
scenario is what detects a dependency update that renames or removes it; the view would then fall back to its built-in
list.
