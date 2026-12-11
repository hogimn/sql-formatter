# SQL Formatter tests

This xUnit project tests the C# SQL formatter on .NET 10.

## Run the tests

From the repository root, run:

```powershell
dotnet test SQL.Formatter.Test
```

## Test coverage

| Test class | What it verifies |
| --- | --- |
| [DialectFixtureTest](DialectFixtureTest.cs) | Runs the SQL examples in the dialect fixtures and compares the output or diagnostic with the expected result. |
| [DialectTest](DialectTest.cs) | Checks that dialect names and aliases resolve to the correct formatter. |
| [FormatConfigTest](FormatConfigTest.cs) | Checks keyword casing, builder defaults, precedence when settings are reapplied, and compatibility with the legacy uppercase option. |
| [ModifiedFormatterTest](ModifiedFormatterTest.cs) | Checks that dialect extensions can register operators such as `:=` and `=>` and format them as single tokens. |
| [SqlFormatterTest](SqlFormatterTest.cs) | Exercises common formatter calls, including custom indentation, named and positional parameter substitution, dialect extension, and Spark SQL lambda expressions. |

[DialectFixtureAssertion](DialectFixtureAssertion.cs) translates fixture options
into formatter settings, executes the SQL input, and compares the result.

## Dialect fixtures

[Fixtures](Fixtures/README.md) contains one JSON file per dialect. Each case
records its source, input SQL, formatting options, and expected result. The
default run includes the C# regression cases and the JavaScript cases that
currently match. The fixture README explains how to run the full comparison
and reproduce known differences.
