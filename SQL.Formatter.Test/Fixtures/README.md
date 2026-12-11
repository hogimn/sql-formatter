# Dialect fixtures

Each SQL dialect has one JSON file in this directory. The files contain 124
C# formatter cases and 5,834 cases from [sql-formatter 15.10.0](https://github.com/sql-formatter-org/sql-formatter/tree/v15.10.0/test)
at revision `3bc645e5`. Each case retains its name, source, SQL, options, and
expected result or diagnostic.

`DialectFixtureTest` runs both sets. The `origin` field selects the option
semantics for that case. Public overloads, builder settings, dialect lookup,
and dialect extension are covered by the xUnit classes in the test project root.

Run the default suite from the repository root.

```powershell
dotnet test SQL.Formatter.Test
```

The default fixture run includes all cases marked `matches`. To also run
the JS cases marked `behavior-difference` or `unsupported-option`, enable
the full comparison. The one `upstream-skip` case retains its original status.

```powershell
$env:SQL_FORMATTER_JS_PARITY = '1'
dotnet test SQL.Formatter.Test --filter FullyQualifiedName~DialectFixtureTest
Remove-Item Env:SQL_FORMATTER_JS_PARITY
```

The full comparison currently exits with failures. Use the source locations
and assertion output to investigate gaps. Update a case's status to `matches`
once its assertions pass.
