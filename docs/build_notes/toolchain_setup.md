# Toolchain Setup

SysML2Workbench is a cross-platform Avalonia desktop application built on .NET
and the DemaConsulting.SysML2Tools and DemaConsulting.Rendering NuGet packages.

The exact pinned SDK version is not finalized yet. The repository's `global.json` selects
Microsoft.Testing.Platform as the `dotnet test` runner but pins no SDK version, so use a current
stable .NET SDK (10 or later, which runs `dotnet test` on Microsoft.Testing.Platform) that is
compatible with the referenced Avalonia version and this solution.

## Baseline Tools

- Install a current stable .NET SDK suitable for building modern Avalonia desktop applications.
- Install Git so the repository can be cloned, updated, and built from a local workspace.
- Install PowerShell (`pwsh`) if it is not already available, because repository automation uses `pwsh`.

## Recommended IDEs

- Visual Studio with the .NET desktop development workload
- JetBrains Rider with .NET support enabled
- Visual Studio Code with the C# Dev Kit extension set

## Package and Restore Expectations

No special .NET workloads are currently expected beyond the standard SDK-based
desktop toolchain. Restoring the solution should retrieve the Avalonia,
DemaConsulting.SysML2Tools, and DemaConsulting.Rendering packages from the
configured NuGet feeds.

## Basic Validation

After installing the toolchain, validate the environment with these commands:

```pwsh
dotnet --info
pwsh ./build.ps1 -All
```

If `build.ps1 -All` completes successfully, the local machine has the minimum toolchain
needed for the current repository state.
