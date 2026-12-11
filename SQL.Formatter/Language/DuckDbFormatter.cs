using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class DuckDbFormatter : AbstractFormatter
    {
        public DuckDbFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ALL", "ANALYSE", "ANY", "ARRAY", "AS", "ASC", "ASYMMETRIC", "BIGINT", "BINARY",
                    "BIT", "BITSTRING", "BLOB", "BOOL", "BOOLEAN", "BOTH", "BPCHAR", "BYTEA", "CAST",
                    "CHAR", "CHECK", "COLLATE", "COLUMN", "CONSTRAINT", "CREATE", "DATE", "DATETIME",
                    "DEC", "DECIMAL", "DEFAULT", "DEFERRABLE", "DESC", "DISTINCT", "DO", "DOUBLE", "ENUM",
                    "FALSE", "FETCH", "FLOAT", "FLOAT4", "FLOAT8", "FOR", "FOREIGN", "GRANT", "GROUP",
                    "GROUPS BETWEEN", "GUID", "HUGEINT", "IN", "INET", "INITIALLY", "INT", "INT1",
                    "INT128", "INT16", "INT2", "INT32", "INT4", "INT64", "INT8", "INTEGER", "INTEGRAL",
                    "INTERVAL", "INTO", "IS", "IS DISTINCT FROM", "IS NOT DISTINCT FROM", "JSON",
                    "LATERAL", "LEADING", "LIST", "LOGICAL", "LONG", "MAP", "NOT", "NULL", "NUMERIC",
                    "NVARCHAR", "OID", "ON", "ONLY", "ORDER", "PIVOT_LONGER", "PLACING", "PRIMARY",
                    "RANGE BETWEEN", "REAL", "REFERENCES", "ROW", "ROWS BETWEEN", "SHORT", "SHOW",
                    "SIGNED", "SIMILAR TO", "SMALLINT", "SOME", "STRING", "STRUCT", "SYMMETRIC", "TABLE",
                    "TEXT", "THEN", "TIME", "TIMESTAMP", "TIMESTAMP WITH TIME ZONE", "TIMESTAMPTZ",
                    "TIMESTAMP_MS", "TIMESTAMP_NS", "TIMESTAMP_S", "TIMESTAMP_US", "TIMETZ", "TINYINT",
                    "TO", "TRAILING", "TRUE", "UBIGINT", "UHUGEINT", "UINT128", "UINT16", "UINT32",
                    "UINT64", "UINT8", "UINTEGER", "UNIQUE", "USING", "USMALLINT", "UTINYINT", "UUID",
                    "VARBINARY", "VARCHAR", "VARIADIC",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ABORT", "ADD", "ADD COLUMN", "ADD COLUMN IF NOT EXISTS", "ADD IF NOT EXISTS",
                    "ADD PRIMARY KEY", "ALTER", "ALTER COLUMN", "ALTER TABLE", "ALTER VIEW", "ANALYZE",
                    "ATTACH", "ATTACH DATABASE", "ATTACH DATABASE IF NOT EXISTS", "ATTACH IF NOT EXISTS",
                    "BEGIN TRANSACTION", "CALL", "CHECKPOINT", "COMMENT ON", "COMMENT ON COLUMN",
                    "COMMENT ON INDEX", "COMMENT ON MACRO", "COMMENT ON MACRO TABLE",
                    "COMMENT ON SEQUENCE", "COMMENT ON TABLE", "COMMENT ON TYPE", "COMMENT ON VIEW",
                    "COMMIT", "COPY", "COPY FROM DATABASE", "CREATE FUNCTION", "CREATE INDEX",
                    "CREATE INDEX IF NOT EXISTS", "CREATE MACRO", "CREATE OR REPLACE FUNCTION",
                    "CREATE OR REPLACE MACRO", "CREATE OR REPLACE PERSISTENT SECRET",
                    "CREATE OR REPLACE PERSISTENT SECRET IF NOT EXISTS", "CREATE OR REPLACE SCHEMA",
                    "CREATE OR REPLACE SCHEMA IF NOT EXISTS", "CREATE OR REPLACE SECRET",
                    "CREATE OR REPLACE SECRET IF NOT EXISTS", "CREATE OR REPLACE SEQUENCE",
                    "CREATE OR REPLACE TABLE", "CREATE OR REPLACE TABLE IF NOT EXISTS",
                    "CREATE OR REPLACE TEMP FUNCTION", "CREATE OR REPLACE TEMP MACRO",
                    "CREATE OR REPLACE TEMP SEQUENCE", "CREATE OR REPLACE TEMP TABLE",
                    "CREATE OR REPLACE TEMP TABLE IF NOT EXISTS", "CREATE OR REPLACE TEMP VIEW",
                    "CREATE OR REPLACE TEMP VIEW IF NOT EXISTS", "CREATE OR REPLACE TEMPORARY FUNCTION",
                    "CREATE OR REPLACE TEMPORARY MACRO", "CREATE OR REPLACE TEMPORARY SECRET",
                    "CREATE OR REPLACE TEMPORARY SECRET IF NOT EXISTS",
                    "CREATE OR REPLACE TEMPORARY SEQUENCE", "CREATE OR REPLACE TEMPORARY TABLE",
                    "CREATE OR REPLACE TEMPORARY TABLE IF NOT EXISTS", "CREATE OR REPLACE TEMPORARY VIEW",
                    "CREATE OR REPLACE TEMPORARY VIEW IF NOT EXISTS", "CREATE OR REPLACE VIEW",
                    "CREATE OR REPLACE VIEW IF NOT EXISTS", "CREATE PERSISTENT SECRET",
                    "CREATE PERSISTENT SECRET IF NOT EXISTS", "CREATE SCHEMA",
                    "CREATE SCHEMA IF NOT EXISTS", "CREATE SECRET", "CREATE SECRET IF NOT EXISTS",
                    "CREATE SEQUENCE", "CREATE TABLE", "CREATE TABLE IF NOT EXISTS",
                    "CREATE TEMP FUNCTION", "CREATE TEMP MACRO", "CREATE TEMP SEQUENCE",
                    "CREATE TEMP TABLE", "CREATE TEMP TABLE IF NOT EXISTS", "CREATE TEMP VIEW",
                    "CREATE TEMP VIEW IF NOT EXISTS", "CREATE TEMPORARY FUNCTION",
                    "CREATE TEMPORARY MACRO", "CREATE TEMPORARY SECRET",
                    "CREATE TEMPORARY SECRET IF NOT EXISTS", "CREATE TEMPORARY SEQUENCE",
                    "CREATE TEMPORARY TABLE", "CREATE TEMPORARY TABLE IF NOT EXISTS",
                    "CREATE TEMPORARY VIEW", "CREATE TEMPORARY VIEW IF NOT EXISTS", "CREATE TYPE",
                    "CREATE UNIQUE INDEX", "CREATE UNIQUE INDEX IF NOT EXISTS", "CREATE VIEW",
                    "CREATE VIEW IF NOT EXISTS", "DEALLOCATE", "DEALLOCATE PREPARE", "DEFAULT VALUES",
                    "DELETE FROM", "DESCRIBE", "DETACH", "DETACH DATABASE", "DETACH DATABASE IF EXISTS",
                    "DETACH IF EXISTS", "DROP", "DROP COLUMN", "DROP COLUMN IF EXISTS", "DROP DEFAULT",
                    "DROP FUNCTION", "DROP FUNCTION IF EXISTS", "DROP IF EXISTS", "DROP INDEX",
                    "DROP INDEX IF EXISTS", "DROP MACRO", "DROP MACRO IF EXISTS", "DROP MACRO TABLE",
                    "DROP MACRO TABLE IF EXISTS", "DROP NOT NULL", "DROP PERSISTENT SECRET",
                    "DROP PERSISTENT SECRET IF EXISTS", "DROP SCHEMA", "DROP SCHEMA IF EXISTS",
                    "DROP SECRET", "DROP SECRET IF EXISTS", "DROP SEQUENCE", "DROP SEQUENCE IF EXISTS",
                    "DROP TABLE", "DROP TABLE IF EXISTS", "DROP TEMPORARY SECRET",
                    "DROP TEMPORARY SECRET IF EXISTS", "DROP TYPE", "DROP TYPE IF EXISTS", "DROP VIEW",
                    "DROP VIEW IF EXISTS", "EXECUTE", "EXPLAIN", "EXPLAIN ANALYZE", "EXPORT DATABASE",
                    "FORCE CHECKPOINT", "FROM", "GROUP BY", "GROUP BY ALL", "HAVING", "IMPORT DATABASE",
                    "INSERT INTO", "INSERT OR REPLACE INTO", "INSTALL", "LIMIT", "LOAD", "OFFSET",
                    "ON CONFLICT", "ORDER BY", "ORDER BY ALL", "PARTITION BY", "PIVOT", "PIVOT_WIDER",
                    "PREPARE", "QUALIFY", "RENAME", "RENAME COLUMN", "RENAME TO", "RESET", "RESET GLOBAL",
                    "RESET LOCAL", "RESET SESSION", "RESET VARIABLE", "RETURNING", "ROLLBACK", "SELECT",
                    "SELECT ALL", "SELECT DISTINCT", "SET", "SET DATA TYPE", "SET DEFAULT", "SET GLOBAL",
                    "SET LOCAL", "SET NOT NULL", "SET SESSION", "SET TYPE", "SET VARIABLE", "SUMMARIZE",
                    "TRUNCATE", "UNPIVOT", "UPDATE", "USE", "USING SAMPLE", "VACUUM", "VACUUM ANALYZE",
                    "VALUES", "WHERE", "WINDOW", "WITH", "WITH RECURSIVE",
                })
                .ReservedTopLevelWordsNoIndent(new List<string>
                {
                    "EXCEPT", "EXCEPT ALL", "INTERSECT", "INTERSECT ALL", "UNION", "UNION ALL",
                    "UNION BY NAME",
                })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "ANTI JOIN", "ASOF FULL JOIN", "ASOF FULL OUTER JOIN", "ASOF INNER JOIN",
                    "ASOF JOIN", "ASOF LEFT JOIN", "ASOF LEFT OUTER JOIN", "ASOF RIGHT JOIN",
                    "ASOF RIGHT OUTER JOIN", "CROSS JOIN", "ELSE", "FULL JOIN", "FULL OUTER JOIN",
                    "INNER JOIN", "JOIN", "LEFT JOIN", "LEFT OUTER JOIN", "NATURAL FULL JOIN",
                    "NATURAL FULL OUTER JOIN", "NATURAL INNER JOIN", "NATURAL JOIN", "NATURAL LEFT JOIN",
                    "NATURAL LEFT OUTER JOIN", "NATURAL RIGHT JOIN", "NATURAL RIGHT OUTER JOIN", "OR",
                    "POSITIONAL JOIN", "RIGHT JOIN", "RIGHT OUTER JOIN", "SEMI JOIN", "WHEN",
                })
                .StringTypes(new List<string> { StringLiteral.Dollar, "''-qq", "E:''-qq-bs!", "B|X:''-raw!", "\"\"-qq" })
                .OpenParens(new List<string> { "(", "CASE", "[", "{" })
                .CloseParens(new List<string> { ")", "END", "]", "}" })
                .IndexedPlaceholderTypes(new List<string> { "?", "$" })
                .NamedPlaceholderTypes(new List<string> { "$" })
                .SpecialWordChars(new List<string> { "$" })
                .LineCommentTypes(new List<string> { "--" })
                .Operators(new List<string>
                {
                    "//", "%", "**", "^", "!", "&", "|", "~", "<<", ">>", "::", "==", "->", "->>", ":",
                    "&&", "<->", "<=>", "<@", "@>", ":=", "=>", "~~", "!~~", "~~*", "!~~*", "~~~", "~",
                    "!~", "~*", "!~*", "^@", "||", ">>=", "<<=",
                })
                .Build();
        }
    }
}
