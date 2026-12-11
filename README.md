# SQL Formatter
[![](https://img.shields.io/badge/License-MIT-green.svg)](https://github.com/hogimn/sql-formatter/blob/main/LICENSE)
[![](https://img.shields.io/badge/.NET%20Standard-2.0-brightgreen.svg)](https://learn.microsoft.com/dotnet/standard/net-standard?tabs=net-standard-2-0)
[![](https://github.com/hogimn/SqlFormatter/actions/workflows/dotnet-desktop.yml/badge.svg?branch=main)](https://github.com/hogimn/SqlFormatter/actions/workflows/dotnet-desktop.yml)
[![](https://img.shields.io/nuget/v/Hogimn.Sql.Formatter.svg)](https://www.nuget.org/packages/Hogimn.Sql.Formatter/)
[![](https://img.shields.io/nuget/dt/Hogimn.Sql.Formatter?style=flat-square)](https://nugettrends.com/packages?ids=Hogimn.Sql.Formatter)

[**Try the SQL Formatter demo**](https://hogimn.github.io/sql-formatter/)

This project is a C# port of the [Java SQL formatter](https://github.com/vertical-blank/sql-formatter).
It also draws on the [JavaScript SQL Formatter](https://github.com/sql-formatter-org/sql-formatter)
for dialect definitions, keyword lists, and compatibility tests.

This does not support:

- Stored procedures.
- Changing of the delimiter type to something else than ;.

# Usage

## NuGet

To install the Hogimn.Sql.Formatter package with NuGet, you can use the following command in your terminal or command prompt.

```bash
dotnet add package Hogimn.Sql.Formatter --version 2.0.6
```

For more details, visit the [NuGet Gallery](https://www.nuget.org/packages/Hogimn.Sql.Formatter/) page.

# Examples

You can easily use `SQL.Formatter.SqlFormatter` :

```c#
SqlFormatter.Format("SELECT * FROM table1")
```

This will output:

```sql
SELECT
  *
FROM
  table1
```

You can also pass `FormatConfig` object built by builder:

```c#
SqlFormatter.Format("SELECT * FROM tbl",
  FormatConfig.Builder()
    .Indent("    ") // Defaults to two spaces
    .Case(CaseTypes.UPPER) // Defaults to NONE (not safe to use when SQL dialect has case-sensitive identifiers)
    .LinesBetweenQueries(2) // Defaults to 1
    .MaxColumnLength(100) // Defaults to 50
    .Params(new List<string>{"a", "b", "c"}) // Dictionary or List. See Placeholders replacement.
    .Build());
);
```

## Dialect

You can pass dialect `SQL.Formatter.Language.Dialect` or `String` to `SqlFormatter.Of` :

```c#
SqlFormatter
    .Of(Dialect.N1ql)  // Recommended
     //.Of("n1ql")      // String can be passed
    .Format("SELECT *");
```

SQL formatter supports the following dialects:

- **sql** - [Standard SQL][] (**Default**)
- **mariadb** - [MariaDB][]
- **mysql** - [MySQL][]
- **postgresql** - [PostgreSQL][]
- **db2** - [IBM DB2][]
- **plsql** - [Oracle PL/SQL][]
- **n1ql** - [Couchbase N1QL][]
- **redshift** - [Amazon Redshift][]
- **spark** - [Spark][]
- **tsql** - [SQL Server Transact-SQL][tsql]
- **bigquery** - [BigQuery][]
- **clickhouse** - [ClickHouse][]
- **db2i** - [IBM Db2 for i][]
- **duckdb** - [DuckDB][]
- **hive** - [Hive][]
- **singlestoredb** - [SingleStoreDB][]
- **snowflake** - [Snowflake][]
- **sqlite** - [SQLite][]
- **tidb** - [TiDB][]
- **trino** - [Trino][]

I’m currently using the default dialect for Oracle SQL, and it performs well for my needs.  
As such, I don’t have the motivation to maintain or expand support for other dialects.  
If you require support for additional dialects, please consider contributing to this project.  

## Extend formatters

Formatters can be extended as below :

```c#
SqlFormatter
    .Of(Dialect.MySql)
    .Extend(cfg => cfg.PlusOperators("=>"))
    .Format("SELECT * FROM table WHERE A => 4")
```

Then it results in:

```sql
SELECT
  *
FROM
  table
WHERE
  A => 4
```

## Placeholders replacement

You can pass `List` or `Dictionary` to `Format` :

```c#
// Named placeholders
Dictionary<string, string> namedParams = new Dictionary<string, string>();
namedParams.Add("foo", "'bar'");
SqlFormatter.Of(Dialect.TSql).Format("SELECT * FROM tbl WHERE foo = @foo", namedParams);

// Indexed placeholders
SqlFormatter.Format("SELECT * FROM tbl WHERE foo = ?", new List<string> {"'bar'"});
```

Both result in:

```sql
SELECT
  *
FROM
  tbl
WHERE
  foo = 'bar'
```

[standard sql]: https://www.iso.org/standard/76584.html
[couchbase n1ql]: https://docs.couchbase.com/server/current/n1ql/n1ql-language-reference/index.html
[ibm db2]: https://www.ibm.com/support/pages/sql-reference-cross-platform-development-0
[oracle pl/sql]: https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/
[amazon redshift]: https://docs.aws.amazon.com/redshift/latest/dg/cm_chap_SQLCommandRef.html
[spark]: https://spark.apache.org/docs/latest/sql-ref.html
[postgresql]: https://www.postgresql.org/docs/current/sql.html
[mariadb]: https://mariadb.com/docs/server/reference/sql-statements
[mysql]: https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html
[tsql]: https://learn.microsoft.com/en-us/sql/t-sql/language-reference
[bigquery]: https://docs.cloud.google.com/bigquery/docs/reference/standard-sql/query-syntax
[clickhouse]: https://clickhouse.com/docs/reference/home
[ibm db2 for i]: https://www.ibm.com/docs/en/i/7.4.0?topic=reference-about-sql
[duckdb]: https://duckdb.org/docs/current/sql/introduction
[hive]: https://hive.apache.org/docs/latest/language/
[singlestoredb]: https://docs.singlestore.com/db/v9.0/reference/sql-reference/
[snowflake]: https://docs.snowflake.com/en/sql-reference
[sqlite]: https://www.sqlite.org/lang.html
[tidb]: https://docs.pingcap.com/tidb/stable/sql-statement-overview/
[trino]: https://trino.io/docs/current/sql.html
