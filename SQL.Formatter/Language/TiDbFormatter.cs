using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class TiDbFormatter : AbstractFormatter
    {
        public TiDbFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ALL", "ANALYZE", "ARRAY", "AS", "ASC", "BETWEEN", "BIGINT", "BINARY", "BIT", "BLOB",
                    "BOOL", "BOOLEAN", "BOTH", "BY", "CALL", "CASCADE", "CHAR", "CHARACTER",
                    "CHARACTER SET", "CHECK", "COLLATE", "COLUMN", "CONSTRAINT", "CONTINUE", "CONVERT",
                    "CREATE", "CROSS", "CURRENT_DATE", "CURRENT_ROLE", "CURRENT_TIME",
                    "CURRENT_TIMESTAMP", "CURRENT_USER", "CURSOR", "DATABASE", "DATABASES", "DATE",
                    "DATETIME", "DAY_HOUR", "DAY_MICROSECOND", "DAY_MINUTE", "DAY_SECOND", "DEC",
                    "DECIMAL", "DEFAULT", "DELAYED", "DELETE", "DESC", "DISTINCT", "DISTINCTROW", "DIV",
                    "DOUBLE", "DOUBLE PRECISION", "DUAL", "ELSEIF", "ENCLOSED", "ENUM", "ESCAPED",
                    "EXCEPT", "EXISTS", "EXIT", "FALSE", "FETCH", "FIXED", "FOR", "FORCE", "FOREIGN",
                    "FULLTEXT", "GENERATED", "GROUP", "GROUPS", "HIGH_PRIORITY", "HOUR_MICROSECOND",
                    "HOUR_MINUTE", "HOUR_SECOND", "IDENTIFIED BY", "IF", "IGNORE", "ILIKE", "IN", "INDEX",
                    "INFILE", "INNER", "INOUT", "INT", "INT1", "INT2", "INT3", "INT4", "INT8", "INTEGER",
                    "INTERSECT", "INTERVAL", "INTO", "IS", "ITERATE", "KEY", "KEYS", "LEADING", "LEAVE",
                    "LEFT", "LIKE", "LINEAR", "LINES", "LOAD", "LOCALTIME", "LOCALTIMESTAMP", "LOCK",
                    "LONG", "LONGBLOB", "LONGTEXT", "LOW_PRIORITY", "MATCH", "MAXVALUE", "MEDIUMBLOB",
                    "MEDIUMINT", "MIDDLEINT", "MINUTE_MICROSECOND", "MINUTE_SECOND", "MOD",
                    "NATIONAL CHAR", "NATIONAL VARCHAR", "NATURAL", "NOT", "NO_WRITE_TO_BINLOG", "NULL",
                    "NUMERIC", "OF", "ON", "ON DELETE", "ON DELETE SET NULL", "ON UPDATE",
                    "ON UPDATE SET NULL", "OPTIMIZE", "OPTION", "OPTIONALLY", "ORDER", "OUT", "OUTER",
                    "OUTFILE", "OVER", "PARTITION", "PRECISION", "PRIMARY", "PROCEDURE", "RANGE",
                    "RANGE BETWEEN", "READ", "RECURSIVE", "REFERENCES", "REGEXP", "RELEASE", "REPEAT",
                    "REQUIRE", "RESTRICT", "RIGHT", "RLIKE", "ROW", "ROWS", "ROWS BETWEEN",
                    "SECOND_MICROSECOND", "SMALLINT", "SPATIAL", "SQL", "SQLEXCEPTION", "SQLSTATE",
                    "SQLWARNING", "SQL_BIG_RESULT", "SQL_CALC_FOUND_ROWS", "SQL_SMALL_RESULT", "SSL",
                    "STARTING", "STATS_EXTENDED", "STORED", "TABLESAMPLE", "TERMINATED", "TEXT", "THEN",
                    "TIDB_CURRENT_TSO", "TIME", "TIMESTAMP", "TINYBLOB", "TINYINT", "TINYTEXT", "TO",
                    "TRAILING", "TRIGGER", "TRUE", "UNIQUE", "UNLOCK", "UNSIGNED", "UNTIL", "USAGE",
                    "USING", "UTC_DATE", "UTC_TIME", "UTC_TIMESTAMP", "VARBINARY", "VARCHAR",
                    "VARCHARACTER", "VARYING", "VIRTUAL", "WHILE", "WRITE", "XOR", "YEAR", "YEAR_MONTH",
                    "ZEROFILL",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ADD", "ADD COLUMN", "ALTER", "ALTER COLUMN", "ALTER DATABASE", "ALTER INSTANCE",
                    "ALTER RESOURCE GROUP", "ALTER SEQUENCE", "ALTER TABLE", "ALTER USER", "ALTER VIEW",
                    "ANALYZE TABLE", "CHANGE", "CHANGE COLUMN", "CHECK TABLE", "CHECKSUM TABLE", "COMMIT",
                    "CREATE DATABASE", "CREATE INDEX", "CREATE OR REPLACE SQL SECURITY DEFINER VIEW",
                    "CREATE OR REPLACE SQL SECURITY DEFINER VIEW IF NOT EXISTS",
                    "CREATE OR REPLACE SQL SECURITY INVOKER VIEW",
                    "CREATE OR REPLACE SQL SECURITY INVOKER VIEW IF NOT EXISTS", "CREATE OR REPLACE VIEW",
                    "CREATE OR REPLACE VIEW IF NOT EXISTS", "CREATE RESOURCE GROUP", "CREATE ROLE",
                    "CREATE SEQUENCE", "CREATE SQL SECURITY DEFINER VIEW",
                    "CREATE SQL SECURITY DEFINER VIEW IF NOT EXISTS", "CREATE SQL SECURITY INVOKER VIEW",
                    "CREATE SQL SECURITY INVOKER VIEW IF NOT EXISTS", "CREATE TABLE",
                    "CREATE TABLE IF NOT EXISTS", "CREATE TEMPORARY TABLE",
                    "CREATE TEMPORARY TABLE IF NOT EXISTS", "CREATE USER", "CREATE VIEW",
                    "CREATE VIEW IF NOT EXISTS", "DEALLOCATE PREPARE", "DELETE FROM",
                    "DELETE IGNORE FROM", "DELETE LOW_PRIORITY FROM", "DELETE LOW_PRIORITY IGNORE FROM",
                    "DELETE LOW_PRIORITY QUICK FROM", "DELETE LOW_PRIORITY QUICK IGNORE FROM",
                    "DELETE QUICK FROM", "DELETE QUICK IGNORE FROM", "DESCRIBE", "DROP", "DROP COLUMN",
                    "DROP DATABASE", "DROP DEFAULT", "DROP INDEX", "DROP RESOURCE GROUP", "DROP ROLE",
                    "DROP TABLE", "DROP TABLE IF EXISTS", "DROP TABLESPACE", "DROP TEMPORARY TABLE",
                    "DROP TEMPORARY TABLE IF EXISTS", "DROP USER", "DROP VIEW", "EXPLAIN", "FLUSH",
                    "FROM", "GRANT", "GROUP BY", "HAVING", "IMPORT TABLE", "INSERT", "INSERT DELAYED",
                    "INSERT DELAYED IGNORE", "INSERT DELAYED IGNORE INTO", "INSERT DELAYED INTO",
                    "INSERT HIGH_PRIORITY", "INSERT HIGH_PRIORITY IGNORE",
                    "INSERT HIGH_PRIORITY IGNORE INTO", "INSERT HIGH_PRIORITY INTO", "INSERT IGNORE",
                    "INSERT IGNORE INTO", "INSERT INTO", "INSERT LOW_PRIORITY",
                    "INSERT LOW_PRIORITY IGNORE", "INSERT LOW_PRIORITY IGNORE INTO",
                    "INSERT LOW_PRIORITY INTO", "INSTALL COMPONENT", "INSTALL PLUGIN", "KILL", "LIMIT",
                    "LOAD DATA", "LOCK INSTANCE FOR BACKUP", "LOCK TABLES", "MODIFY", "MODIFY COLUMN",
                    "OFFSET", "ON DUPLICATE KEY UPDATE", "OPTIMIZE TABLE", "ORDER BY", "PARTITION BY",
                    "PREPARE", "RELEASE SAVEPOINT", "RENAME", "RENAME AS", "RENAME COLUMN",
                    "RENAME TABLE", "RENAME TO", "RENAME USER", "REPAIR TABLE", "REPLACE",
                    "REPLACE DELAYED", "REPLACE DELAYED INTO", "REPLACE INTO", "REPLACE LOW_PRIORITY",
                    "REPLACE LOW_PRIORITY INTO", "RESET", "REVOKE", "ROLLBACK", "ROLLBACK TO SAVEPOINT",
                    "SAVEPOINT", "SELECT", "SELECT ALL", "SELECT DISTINCT", "SELECT DISTINCTROW", "SET",
                    "SET CHARACTER SET", "SET DEFAULT", "SET DEFAULT ROLE", "SET NAMES", "SET PASSWORD",
                    "SET RESOURCE GROUP", "SET ROLE", "SET TRANSACTION", "SHOW", "SHOW BINARY LOGS",
                    "SHOW BINLOG EVENTS", "SHOW CHARACTER SET", "SHOW COLLATION", "SHOW COLUMNS",
                    "SHOW CREATE DATABASE", "SHOW CREATE TABLE", "SHOW CREATE USER", "SHOW CREATE VIEW",
                    "SHOW DATABASES", "SHOW ENGINE", "SHOW ENGINES", "SHOW ERRORS", "SHOW EVENTS",
                    "SHOW GRANTS", "SHOW INDEX", "SHOW MASTER STATUS", "SHOW OPEN TABLES", "SHOW PLUGINS",
                    "SHOW PRIVILEGES", "SHOW PROCESSLIST", "SHOW PROFILE", "SHOW PROFILES", "SHOW STATUS",
                    "SHOW TABLE STATUS", "SHOW TABLES", "SHOW TRIGGERS", "SHOW VARIABLES",
                    "SHOW WARNINGS", "TABLE", "TRUNCATE", "TRUNCATE TABLE", "UNINSTALL COMPONENT",
                    "UNINSTALL PLUGIN", "UNLOCK INSTANCE", "UNLOCK TABLES", "UPDATE", "UPDATE IGNORE",
                    "UPDATE LOW_PRIORITY", "UPDATE LOW_PRIORITY IGNORE", "USE", "VALUES", "WHERE",
                    "WINDOW", "WITH", "WITH RECURSIVE",
                })
                .ReservedTopLevelWordsNoIndent(new List<string> { "UNION", "UNION ALL", "UNION DISTINCT" })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "CROSS JOIN", "ELSE", "INNER JOIN", "JOIN", "LEFT JOIN", "LEFT OUTER JOIN",
                    "NATURAL INNER JOIN", "NATURAL JOIN", "NATURAL LEFT JOIN", "NATURAL LEFT OUTER JOIN",
                    "NATURAL RIGHT JOIN", "NATURAL RIGHT OUTER JOIN", "OR", "RIGHT JOIN",
                    "RIGHT OUTER JOIN", "STRAIGHT_JOIN", "WHEN",
                })
                .StringTypes(new List<string> { "\"\"", "N:''-qq-bs", "B|X:''-raw!", "``" })
                .OpenParens(new List<string> { "(", "CASE" })
                .CloseParens(new List<string> { ")", "END" })
                .IndexedPlaceholderTypes(new List<string> { "?" })
                .SpecialWordChars(new List<string> { "$" })
                .LineCommentTypes(new List<string> { "--", "#" })
                .LineCommentsAllowCarriageReturn(true)
                .Operators(new List<string>
                {
                    "%", ":=", "&", "|", "^", "~", "<<", ">>", "<=>", "->", "->>", "&&", "||", "!", "*.*",
                })
                .Build();
        }
    }
}
