# Upstream dialect tests

These fixtures contain the 5,834 test cases and 6,203 assertions registered by the
20 dialect suites in [sql-formatter 15.10.0](https://github.com/sql-formatter-org/sql-formatter/tree/v15.10.0/test)
at revision `3bc645e5`. They include the shared feature and option suites called
by each dialect. Each case retains its original test name, source location,
SQL, options, and expected output or diagnostic. Formatter calls inside assertions
are stored as objects so idempotence checks still format twice.

Run the C# regression suite from the repository root.

```powershell
dotnet test SQL.Formatter.Test
```

The default run compares all 2,707 cases marked `matches` against the upstream
expectations. Failures can be reproduced in the full comparison, which also
includes the 1,790 cases marked `behavior-difference` and the 1,336 marked
`unsupported-option`. The one `upstream-skip` case is kept with its original
status.

```powershell
$env:SQL_FORMATTER_JS_PARITY = '1'
dotnet test SQL.Formatter.Test --filter FullyQualifiedName~UpstreamDialectTest
Remove-Item Env:SQL_FORMATTER_JS_PARITY
```

The full comparison currently exits with failures. Use the fixture source
locations and failure output to investigate porting gaps. Update a case's
status to `matches` once its upstream assertions pass.
