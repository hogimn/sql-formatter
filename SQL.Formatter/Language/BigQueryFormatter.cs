using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class BigQueryFormatter : AbstractFormatter
    {
        public BigQueryFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ALL", "ALL COLUMNS", "ANY", "ANY TYPE", "ARRAY", "AS", "ASC", "ASSERT_ROWS_MODIFIED",
                    "AT", "BETWEEN", "BIGDECIMAL", "BIGINT", "BIGNUMERIC", "BOOL", "BY", "BYTEINT",
                    "BYTES", "CASCADE", "CAST", "CLONE", "COLLATE", "CONTAINS", "COPY", "CREATE", "CROSS",
                    "CUBE", "CURRENT", "DATE", "DATETIME", "DECIMAL", "DEFAULT", "DEFINE", "DESC",
                    "DETERMINISTIC", "DISTINCT", "ENUM", "ESCAPE", "EXCEPT", "EXCLUDE", "EXISTS",
                    "EXTRACT", "FALSE", "FETCH", "FLOAT64", "FOLLOWING", "FULL", "GEOGRAPHY", "GROUP",
                    "GROUPING", "GROUPS", "HASH", "IF", "IGNORE", "IN", "INNER", "INOUT", "INT", "INT64",
                    "INTEGER", "INTERSECT", "INTERVAL", "INTO", "IS", "IS DISTINCT FROM",
                    "IS NOT DISTINCT FROM", "LANGUAGE", "LATERAL", "LEFT", "LIKE", "LOOKUP", "NATURAL",
                    "NEW", "NO", "NOT", "NOT DETERMINISTIC", "NULL", "NULLS", "NUMERIC", "OF", "ON",
                    "ORDER", "OUT", "OUTER", "OVER", "PARTITION", "PRECEDING", "PROTO", "RANGE",
                    "RANGE BETWEEN", "RECURSIVE", "RESPECT", "RESTRICT", "RETURNS", "RIGHT", "ROLLUP",
                    "ROWS", "ROWS BETWEEN", "SAFE", "SMALLINT", "SOME", "STRING", "STRUCT", "TABLE",
                    "TABLESAMPLE", "TABLESAMPLE SYSTEM", "THEN", "TIME", "TIMEZONE", "TINYINT", "TO",
                    "TREAT", "TRUE", "UNBOUNDED", "UNION", "UNNEST", "USING", "WITHIN",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ADD COLUMN", "ADD COLUMN IF NOT EXISTS", "ALTER BI_CAPACITY", "ALTER COLUMN",
                    "ALTER COLUMN IF EXISTS", "ALTER MATERIALIZED VIEW",
                    "ALTER MATERIALIZED VIEW IF EXISTS", "ALTER SCHEMA", "ALTER SCHEMA IF EXISTS",
                    "ALTER TABLE", "ALTER TABLE IF EXISTS", "ALTER VIEW", "ALTER VIEW IF EXISTS",
                    "AS JSON", "ASSERT", "BEGIN", "BEGIN TRANSACTION", "BREAK", "CALL", "CLUSTER BY",
                    "COMMIT TRANSACTION", "CONTINUE", "CREATE ASSIGNMENT", "CREATE CAPACITY",
                    "CREATE EXTERNAL TABLE", "CREATE EXTERNAL TABLE IF NOT EXISTS", "CREATE FUNCTION",
                    "CREATE FUNCTION IF NOT EXISTS", "CREATE MATERIALIZED VIEW",
                    "CREATE MATERIALIZED VIEW IF NOT EXISTS", "CREATE OR REPLACE EXTERNAL TABLE",
                    "CREATE OR REPLACE EXTERNAL TABLE IF NOT EXISTS", "CREATE OR REPLACE FUNCTION",
                    "CREATE OR REPLACE FUNCTION IF NOT EXISTS", "CREATE OR REPLACE MATERIALIZED VIEW",
                    "CREATE OR REPLACE MATERIALIZED VIEW IF NOT EXISTS", "CREATE OR REPLACE PROCEDURE",
                    "CREATE OR REPLACE PROCEDURE IF NOT EXISTS", "CREATE OR REPLACE ROW ACCESS POLICY",
                    "CREATE OR REPLACE ROW ACCESS POLICY IF NOT EXISTS",
                    "CREATE OR REPLACE SNAPSHOT TABLE", "CREATE OR REPLACE SNAPSHOT TABLE IF NOT EXISTS",
                    "CREATE OR REPLACE TABLE", "CREATE OR REPLACE TABLE FUNCTION",
                    "CREATE OR REPLACE TABLE FUNCTION IF NOT EXISTS",
                    "CREATE OR REPLACE TABLE IF NOT EXISTS", "CREATE OR REPLACE TEMP FUNCTION",
                    "CREATE OR REPLACE TEMP FUNCTION IF NOT EXISTS", "CREATE OR REPLACE TEMP TABLE",
                    "CREATE OR REPLACE TEMP TABLE IF NOT EXISTS", "CREATE OR REPLACE TEMPORARY FUNCTION",
                    "CREATE OR REPLACE TEMPORARY FUNCTION IF NOT EXISTS",
                    "CREATE OR REPLACE TEMPORARY TABLE",
                    "CREATE OR REPLACE TEMPORARY TABLE IF NOT EXISTS", "CREATE OR REPLACE VIEW",
                    "CREATE OR REPLACE VIEW IF NOT EXISTS", "CREATE PROCEDURE",
                    "CREATE PROCEDURE IF NOT EXISTS", "CREATE RESERVATION", "CREATE ROW ACCESS POLICY",
                    "CREATE ROW ACCESS POLICY IF NOT EXISTS", "CREATE SCHEMA",
                    "CREATE SCHEMA IF NOT EXISTS", "CREATE SEARCH INDEX",
                    "CREATE SEARCH INDEX IF NOT EXISTS", "CREATE SNAPSHOT TABLE",
                    "CREATE SNAPSHOT TABLE IF NOT EXISTS", "CREATE TABLE", "CREATE TABLE FUNCTION",
                    "CREATE TABLE FUNCTION IF NOT EXISTS", "CREATE TABLE IF NOT EXISTS",
                    "CREATE TEMP FUNCTION", "CREATE TEMP FUNCTION IF NOT EXISTS", "CREATE TEMP TABLE",
                    "CREATE TEMP TABLE IF NOT EXISTS", "CREATE TEMPORARY FUNCTION",
                    "CREATE TEMPORARY FUNCTION IF NOT EXISTS", "CREATE TEMPORARY TABLE",
                    "CREATE TEMPORARY TABLE IF NOT EXISTS", "CREATE VIEW", "CREATE VIEW IF NOT EXISTS",
                    "DECLARE", "DEFAULT COLLATE", "DELETE", "DELETE FROM", "DROP",
                    "DROP ALL ROW ACCESS POLICIES", "DROP ASSIGNMENT", "DROP ASSIGNMENT IF EXISTS",
                    "DROP CAPACITY", "DROP CAPACITY IF EXISTS", "DROP COLUMN", "DROP COLUMN IF EXISTS",
                    "DROP EXTERNAL TABLE", "DROP EXTERNAL TABLE IF EXISTS", "DROP FUNCTION",
                    "DROP FUNCTION IF EXISTS", "DROP IF EXISTS", "DROP MATERIALIZED VIEW",
                    "DROP MATERIALIZED VIEW IF EXISTS", "DROP NOT NULL", "DROP PROCEDURE",
                    "DROP PROCEDURE IF EXISTS", "DROP RESERVATION", "DROP RESERVATION IF EXISTS",
                    "DROP ROW ACCESS POLICY", "DROP SCHEMA", "DROP SCHEMA IF EXISTS", "DROP SEARCH INDEX",
                    "DROP SEARCH INDEX IF EXISTS", "DROP SNAPSHOT TABLE", "DROP SNAPSHOT TABLE IF EXISTS",
                    "DROP TABLE", "DROP TABLE FUNCTION", "DROP TABLE FUNCTION IF EXISTS",
                    "DROP TABLE IF EXISTS", "DROP VIEW", "DROP VIEW IF EXISTS", "END FOR", "END LOOP",
                    "END REPEAT", "END WHILE", "EXECUTE IMMEDIATE", "EXPORT DATA", "FILTER USING", "FOR",
                    "FOR SYSTEM_TIME AS OF", "FROM", "GRANT", "GRANT TO", "GROUP BY", "HAVING", "INSERT",
                    "INSERT INTO", "ITERATE", "LEAVE", "LIMIT", "LOOP", "MERGE", "MERGE INTO", "OFFSET",
                    "OMIT RECORD IF", "ORDER BY", "PARTITION BY", "QUALIFY", "RAISE",
                    "REMOTE WITH CONNECTION", "RENAME TO", "REPEAT", "RETURN", "REVOKE",
                    "ROLLBACK TRANSACTION", "SELECT", "SELECT ALL", "SELECT ALL AS STRUCT",
                    "SELECT ALL AS VALUE", "SELECT AS STRUCT", "SELECT AS VALUE", "SELECT DISTINCT",
                    "SELECT DISTINCT AS STRUCT", "SELECT DISTINCT AS VALUE", "SET", "SET DATA TYPE",
                    "SET DEFAULT COLLATE", "SET OPTIONS", "TRUNCATE TABLE", "UPDATE", "UPDATE SET",
                    "VALUES", "WHEN MATCHED", "WHEN MATCHED BY SOURCE", "WHEN MATCHED BY SOURCE THEN",
                    "WHEN MATCHED BY TARGET", "WHEN MATCHED BY TARGET THEN", "WHEN MATCHED THEN",
                    "WHEN NOT MATCHED", "WHEN NOT MATCHED BY SOURCE", "WHEN NOT MATCHED BY SOURCE THEN",
                    "WHEN NOT MATCHED BY TARGET", "WHEN NOT MATCHED BY TARGET THEN",
                    "WHEN NOT MATCHED THEN", "WHERE", "WHILE", "WINDOW", "WITH", "WITH CONNECTION",
                    "WITH PARTITION COLUMNS", "WITH RECURSIVE",
                })
                .ReservedTopLevelWordsNoIndent(new List<string> { "EXCEPT DISTINCT", "INTERSECT DISTINCT", "UNION ALL", "UNION DISTINCT" })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "CROSS JOIN", "ELSE", "FULL JOIN", "FULL OUTER JOIN", "INNER JOIN", "JOIN",
                    "LEFT JOIN", "LEFT OUTER JOIN", "OR", "RIGHT JOIN", "RIGHT OUTER JOIN", "WHEN",
                })
                .StringTypes(new List<string>
                {
                    "R|B|RB|BR:\"\"\"..\"\"\"", "R|B|RB|BR:'''..'''", "\"\"", "''", "R|B|RB|BR:\"\"-raw!",
                    "R|B|RB|BR:''-raw!", "``",
                })
                .OpenParens(new List<string> { "(", "CASE", "[" })
                .CloseParens(new List<string> { ")", "END", "]" })
                .IndexedPlaceholderTypes(new List<string> { "?" })
                .NamedPlaceholderTypes(new List<string> { "@" })
                .LineCommentTypes(new List<string> { "--", "#" })
                .Operators(new List<string>
                {
                    "&", "|", "^", "~", ">>", "<<", "||", "=>",
                })
                .Build();
        }
    }
}
