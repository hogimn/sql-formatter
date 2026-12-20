using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class SQLiteFormatter : AbstractFormatter
    {
        public SQLiteFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ABORT", "ACTION", "AFTER", "ALL", "ALTER", "ALWAYS", "ANALYZE", "ANY", "ARE",
                    "ARRAY", "AS", "ASC", "ATTACH", "AUTOINCREMENT", "BEFORE", "BEGIN", "BETWEEN", "BLOB",
                    "BY", "CASCADE", "CAST", "CHARACTER", "CHECK", "COLLATE", "COLUMN", "COMMIT",
                    "CONFLICT", "CONSTRAINT", "CREATE", "CROSS", "CURRENT", "CURRENT_DATE",
                    "CURRENT_TIME", "CURRENT_TIMESTAMP", "DATABASE", "DECIMAL", "DEFAULT", "DEFERRABLE",
                    "DEFERRED", "DELETE", "DESC", "DETACH", "DISTINCT", "DO", "DO UPDATE", "EACH",
                    "ESCAPE", "EXCLUDE", "EXCLUSIVE", "EXISTS", "EXPLAIN", "FAIL", "FILTER", "FIRST",
                    "FOLLOWING", "FOR", "FOREIGN", "FULL", "GENERATED", "GLOB", "GROUP", "GROUPS BETWEEN",
                    "IF", "IGNORE", "IMMEDIATE", "IN", "INDEX", "INDEXED", "INITIALLY", "INNER", "INSERT",
                    "INSTEAD", "INT", "INTEGER", "INTO", "IS", "ISNULL", "KEY", "LAST", "LEFT", "LIKE",
                    "MATCH", "MATERIALIZED", "NATIVE CHARACTER", "NATURAL", "NCHAR", "NO", "NOT",
                    "NOTHING", "NOTNULL", "NULL", "NULLS", "NUMERIC", "NVARCHAR", "OF", "ON", "ON DELETE",
                    "ON DELETE SET DEFAULT", "ON DELETE SET NULL", "ON UPDATE", "ON UPDATE SET DEFAULT",
                    "ON UPDATE SET NULL", "ONLY", "OPEN", "ORDER", "OTHERS", "OUTER", "OVER", "PARTITION",
                    "PLAN", "PRAGMA", "PRECEDING", "PRIMARY", "QUERY", "RAISE", "RANGE", "RANGE BETWEEN",
                    "REAL", "RECURSIVE", "REFERENCES", "REGEXP", "REINDEX", "RELEASE", "REPLACE",
                    "RESTRICT", "RIGHT", "ROLLBACK", "ROW", "ROWS", "ROWS BETWEEN", "SAVEPOINT", "TABLE",
                    "TEMP", "TEMPORARY", "TEXT", "THEN", "TIES", "TO", "TRANSACTION", "TRIGGER",
                    "UNBOUNDED", "UNIQUE", "USING", "VACUUM", "VARCHAR", "VARYING CHARACTER", "VIEW",
                    "VIRTUAL", "WITHOUT",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ADD", "ADD COLUMN", "ALTER TABLE", "CREATE TABLE", "CREATE TABLE IF NOT EXISTS",
                    "CREATE TEMP TABLE", "CREATE TEMP TABLE IF NOT EXISTS", "CREATE TEMP VIEW",
                    "CREATE TEMP VIEW IF NOT EXISTS", "CREATE TEMPORARY TABLE",
                    "CREATE TEMPORARY TABLE IF NOT EXISTS", "CREATE TEMPORARY VIEW",
                    "CREATE TEMPORARY VIEW IF NOT EXISTS", "CREATE VIEW", "CREATE VIEW IF NOT EXISTS",
                    "DELETE FROM", "DROP", "DROP COLUMN", "DROP TABLE", "DROP TABLE IF EXISTS", "FROM",
                    "GROUP BY", "HAVING", "INSERT INTO", "INSERT OR ABORT INTO", "INSERT OR FAIL INTO",
                    "INSERT OR IGNORE INTO", "INSERT OR REPLACE INTO", "INSERT OR ROLLBACK INTO", "LIMIT",
                    "OFFSET", "ON CONFLICT", "ORDER BY", "PARTITION BY", "RENAME", "RENAME COLUMN",
                    "RENAME TO", "REPLACE INTO", "RETURNING", "SELECT", "SELECT ALL", "SELECT DISTINCT",
                    "SET", "SET SCHEMA", "UPDATE", "UPDATE OR ABORT", "UPDATE OR FAIL",
                    "UPDATE OR IGNORE", "UPDATE OR REPLACE", "UPDATE OR ROLLBACK", "VALUES", "WHERE",
                    "WINDOW", "WITH", "WITH RECURSIVE",
                })
                .ReservedTopLevelWordsNoIndent(new List<string> { "EXCEPT", "INTERSECT", "UNION", "UNION ALL" })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "CROSS JOIN", "ELSE", "FULL JOIN", "FULL OUTER JOIN", "INNER JOIN", "JOIN",
                    "LEFT JOIN", "LEFT OUTER JOIN", "NATURAL FULL JOIN", "NATURAL FULL OUTER JOIN",
                    "NATURAL INNER JOIN", "NATURAL JOIN", "NATURAL LEFT JOIN", "NATURAL LEFT OUTER JOIN",
                    "NATURAL RIGHT JOIN", "NATURAL RIGHT OUTER JOIN", "OR", "RIGHT JOIN",
                    "RIGHT OUTER JOIN", "WHEN",
                })
                .StringTypes(new List<string> { "''-qq", "X:''-raw!", "\"\"-qq", "``", "[]" })
                .OpenParens(new List<string> { "(", "CASE" })
                .CloseParens(new List<string> { ")", "END" })
                .IndexedPlaceholderTypes(new List<string> { "?" })
                .NamedPlaceholderTypes(new List<string> { ":", "@", "$" })
                .LineCommentTypes(new List<string> { "--" })
                .LineCommentsAllowCarriageReturn(true)
                .Operators(new List<string>
                {
                    "%", "~", "&", "|", "<<", ">>", "==", "->", "->>", "||",
                })
                .Build();
        }
    }
}
