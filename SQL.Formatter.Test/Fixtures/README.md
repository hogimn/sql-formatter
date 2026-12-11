# Dialect fixtures

`DialectFixtureTest` runs both sets of SQL formatting cases through
`DialectFixtureAssertion`.

- `NativeDialects` contains the original C# formatter behavior and feature
  tests. Each case retains the original test name and expected results.
- `UpstreamDialects` contains the JavaScript formatter cases and their
  compatibility status. See the [upstream instructions](UpstreamDialects/README.md)
  for the full comparison.
- [Api](../Api) contains the C# tests for public overloads, builder settings,
  dialect lookup, and dialect extension.

Run the native fixtures from the repository root.

```powershell
dotnet test SQL.Formatter.Test --filter FullyQualifiedName~CheckNativeOutput
```
