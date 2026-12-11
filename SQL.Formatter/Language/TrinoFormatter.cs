using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class TrinoFormatter : AbstractFormatter
    {
        public TrinoFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ABSENT", "ADD", "ADMIN", "AFTER", "ALL", "ALTER", "ANY", "ARRAY", "AS", "ASC", "AT",
                    "AUTHORIZATION", "BERNOULLI", "BETWEEN", "BIGINT", "BOOLEAN", "BOTH", "BY", "CALL",
                    "CASCADE", "CATALOGS", "CHAR", "CODEPOINTS", "COLOR", "COLUMN", "COLUMNS", "COMMENT",
                    "COMMIT", "COMMITTED", "CONDITIONAL", "CONSTRAINT", "COPARTITION", "CREATE", "CROSS",
                    "CUBE", "CURRENT", "CURRENT_PATH", "CURRENT_ROLE", "DATA", "DATE", "DEALLOCATE",
                    "DECIMAL", "DEFAULT", "DEFINER", "DELETE", "DENY", "DESC", "DESCRIBE", "DESCRIPTOR",
                    "DISTINCT", "DISTRIBUTED", "DOUBLE", "DROP", "EMPTY", "ENCODING", "ERROR", "ESCAPE",
                    "EXCLUDING", "EXISTS", "FALSE", "FETCH", "FINAL", "FIRST", "FOLLOWING", "FOR", "FULL",
                    "FUNCTION", "FUNCTIONS", "GEOMETRY", "GRANT", "GRANTED", "GRANTS", "GRAPHVIZ",
                    "GROUP", "GROUPING", "GROUPS", "GROUPS BETWEEN", "HYPERLOGLOG", "IGNORE", "IN",
                    "INCLUDING", "INITIAL", "INNER", "INPUT", "INSERT", "INT", "INTEGER", "INTERVAL",
                    "INTO", "INVOKER", "IO", "IPADDRESS", "IS", "IS DISTINCT FROM",
                    "IS NOT DISTINCT FROM", "ISOLATION", "JONIREGEXP", "JSON", "JSON2016", "JSONPATH",
                    "JSON_ARRAY", "JSON_OBJECT", "KEEP", "KEY", "KEYS", "LAST", "LATERAL", "LEADING",
                    "LEFT", "LEVEL", "LIKE", "LIKEPATTERN", "LOCAL", "LOGICAL", "MAP", "MATCH", "MATCHED",
                    "MATCHES", "MATERIALIZED", "NATURAL", "NEXT", "NFC", "NFD", "NFKC", "NFKD", "NO",
                    "NONE", "NOT", "NULL", "NULLS", "OBJECT", "OF", "OMIT", "ON", "ONE", "ONLY", "OPTION",
                    "ORDER", "ORDINALITY", "OUTER", "OUTPUT", "OVER", "OVERFLOW", "P4HYPERLOGLOG",
                    "PARTITION", "PARTITIONS", "PASSING", "PAST", "PATH", "PER", "PERMUTE", "PRECEDING",
                    "PRECISION", "PREPARE", "PRIVILEGES", "PROPERTIES", "PRUNE", "QDIGEST", "QUOTES",
                    "RANGE", "RANGE BETWEEN", "RE2JREGEXP", "READ", "REAL", "RECURSIVE", "REFRESH",
                    "RENAME", "REPEATABLE", "RESET", "RESPECT", "RESTRICT", "RETURNING", "REVOKE",
                    "RIGHT", "ROLE", "ROLES", "ROLLBACK", "ROLLUP", "ROW", "ROWS", "ROWS BETWEEN",
                    "RUNNING", "SCALAR", "SCHEMA", "SCHEMAS", "SECURITY", "SEEK", "SERIALIZABLE",
                    "SESSION", "SETDIGEST", "SETS", "SHOW", "SKIP", "SMALLINT", "SOME", "START", "STATS",
                    "STRING", "SYSTEM", "TABLE", "TABLES", "TABLESAMPLE", "TDIGEST", "TEXT", "THEN",
                    "TIES", "TIME", "TIME WITH TIME ZONE", "TIME WITHOUT TIME ZONE", "TIMESTAMP",
                    "TIMESTAMP WITH TIME ZONE", "TIMESTAMP WITHOUT TIME ZONE", "TINYINT", "TO",
                    "TRAILING", "TRANSACTION", "TRUE", "TYPE", "UESCAPE", "UNBOUNDED", "UNCOMMITTED",
                    "UNCONDITIONAL", "UNIQUE", "UNKNOWN", "UNMATCHED", "UNNEST", "USER", "USING", "UTF16",
                    "UTF32", "UTF8", "UUID", "VALIDATE", "VALUE", "VARBINARY", "VARCHAR", "VERBOSE",
                    "VIEW", "WITH TIME ZONE", "WITHIN", "WITHOUT", "WITHOUT TIME ZONE", "WORK", "WRAPPER",
                    "WRITE", "ZONE",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ADD COLUMN", "ADD COLUMN IF NOT EXISTS", "AFTER MATCH", "ALL ROWS PER MATCH",
                    "ALTER MATERIALIZED VIEW", "ALTER SCHEMA", "ALTER TABLE", "ALTER TABLE IF EXISTS",
                    "ALTER VIEW", "ANALYZE", "CREATE MATERIALIZED VIEW",
                    "CREATE OR REPLACE MATERIALIZED VIEW", "CREATE OR REPLACE VIEW", "CREATE ROLE",
                    "CREATE SCHEMA", "CREATE TABLE", "CREATE TABLE IF NOT EXISTS", "CREATE VIEW",
                    "DEFINE", "DELETE FROM", "DESCRIBE INPUT", "DESCRIBE OUTPUT", "DROP COLUMN",
                    "DROP COLUMN IF EXISTS", "DROP MATERIALIZED VIEW", "DROP ROLE", "DROP SCHEMA",
                    "DROP TABLE", "DROP TABLE IF EXISTS", "DROP VIEW", "EXECUTE", "EXPLAIN",
                    "EXPLAIN ANALYZE", "EXPLAIN ANALYZE VERBOSE", "FETCH FIRST", "FETCH NEXT", "FROM",
                    "GROUP BY", "GROUP BY ALL", "GROUP BY DISTINCT", "HAVING", "INSERT INTO", "LIMIT",
                    "MATCH_RECOGNIZE", "MEASURES", "OFFSET", "ONE ROW PER MATCH", "ORDER BY",
                    "PARTITION BY", "PATTERN", "REFRESH MATERIALIZED VIEW", "RENAME COLUMN",
                    "RENAME COLUMN IF EXISTS", "RENAME TO", "RESET SESSION", "SELECT", "SELECT ALL",
                    "SELECT DISTINCT", "SET", "SET AUTHORIZATION", "SET AUTHORIZATION ROLE",
                    "SET AUTHORIZATION USER", "SET PATH", "SET PROPERTIES", "SET SESSION",
                    "SET TIME ZONE", "SHOW CATALOGS", "SHOW COLUMNS", "SHOW CREATE MATERIALIZED VIEW",
                    "SHOW CREATE SCHEMA", "SHOW CREATE TABLE", "SHOW CREATE VIEW", "SHOW CURRENT ROLES",
                    "SHOW FUNCTIONS", "SHOW GRANTS", "SHOW ROLE GRANTS", "SHOW ROLES", "SHOW SCHEMAS",
                    "SHOW SESSION", "SHOW STATS FOR", "SHOW TABLES", "SUBSET", "TRUNCATE TABLE", "UPDATE",
                    "USE", "VALUES", "WHERE", "WINDOW", "WITH", "WITH RECURSIVE",
                })
                .ReservedTopLevelWordsNoIndent(new List<string>
                {
                    "EXCEPT", "EXCEPT ALL", "EXCEPT ALL CORRESPONDING", "EXCEPT CORRESPONDING",
                    "EXCEPT DISTINCT", "EXCEPT DISTINCT CORRESPONDING", "INTERSECT", "INTERSECT ALL",
                    "INTERSECT ALL CORRESPONDING", "INTERSECT CORRESPONDING", "INTERSECT DISTINCT",
                    "INTERSECT DISTINCT CORRESPONDING", "UNION", "UNION ALL", "UNION ALL CORRESPONDING",
                    "UNION CORRESPONDING", "UNION DISTINCT", "UNION DISTINCT CORRESPONDING",
                })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "CROSS JOIN", "ELSE", "FULL JOIN", "FULL OUTER JOIN", "INNER JOIN", "JOIN",
                    "LEFT JOIN", "LEFT OUTER JOIN", "NATURAL FULL JOIN", "NATURAL FULL OUTER JOIN",
                    "NATURAL INNER JOIN", "NATURAL JOIN", "NATURAL LEFT JOIN", "NATURAL LEFT OUTER JOIN",
                    "NATURAL RIGHT JOIN", "NATURAL RIGHT OUTER JOIN", "OR", "RIGHT JOIN",
                    "RIGHT OUTER JOIN", "WHEN",
                })
                .StringTypes(new List<string> { "U&:''-qq", "X:''-raw!", "\"\"-qq" })
                .OpenParens(new List<string> { "(", "CASE", "[", "{" })
                .CloseParens(new List<string> { ")", "END", "]", "}" })
                .IndexedPlaceholderTypes(new List<string> { "?" })
                .LineCommentTypes(new List<string> { "--" })
                .Operators(new List<string>
                {
                    "%", "->", "=>", ":", "||", "|", "^", "$",
                })
                .Build();
        }
    }
}
