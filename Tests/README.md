# RimMind Actions tests

Unit and contract tests for `RimMind-Actions` covering all 12 composite tools,
`CompositeToolCallBase` execution guards, `CompositeToolRegistrar`, `ActionsToolArgumentAdapter`,
`ResourceSafetyPolicy`, `BuildableStructureCatalogPolicy`, and `ColonySpatialClusterSolver`.

Tests run with `dotnet test RimMind-Actions/Tests/RimMindActions.Tests.csproj -c Release -m:2 /p:BuildInParallel=false`
under root `Directory.Build.props` C# 10.0 settings (`RIMMIND_ACTIONS_TESTS`), staying well below the `< 1000`
per-module test-case budget.

Deletion of any test file requires explicit owner approval for that exact path;
directories are never deletion candidates.
