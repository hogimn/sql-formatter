using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class SingleStoreDbFormatter : AbstractFormatter
    {
        public SingleStoreDbFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ALL", "ALTER", "ANALYZE", "AS", "ASC", "ASENSITIVE", "BEFORE", "BETWEEN", "BIGINT",
                    "BINARY", "BIT", "BLOB", "BOTH", "BY", "CASCADE", "CHAR", "CHARACTER",
                    "CHARACTER SET", "CHECK", "COLLATE", "COLUMN", "CONDITION", "CONSTRAINT", "CONTINUE",
                    "CONVERT", "CREATE", "CROSS", "CURRENT_DATE", "CURRENT_TIME", "CURRENT_TIMESTAMP",
                    "CURRENT_USER", "CURSOR", "DATABASE", "DATABASES", "DATETIME", "DAY_HOUR",
                    "DAY_MICROSECOND", "DAY_MINUTE", "DAY_SECOND", "DEC", "DECIMAL", "DECLARE", "DEFAULT",
                    "DELAYED", "DESC", "DETERMINISTIC", "DISTINCT", "DISTINCTROW", "DIV", "DOUBLE",
                    "DOUBLE PRECISION", "DUAL", "EACH", "ELSEIF", "ENCLOSED", "ENUM", "ESCAPED", "EXISTS",
                    "EXIT", "EXTRA_JOIN", "FALSE", "FETCH", "FIXED", "FLOAT", "FLOAT4", "FLOAT8", "FOR",
                    "FORCE_COMPILED_MODE", "FORCE_INTERPRETER_MODE", "FOREIGN", "FULL", "FULLTEXT",
                    "GROUP", "HEARTBEAT_NO_LOGGING", "HIGH_PRIORITY", "HOUR_MICROSECOND", "HOUR_MINUTE",
                    "HOUR_SECOND", "IDENTIFIED BY", "IF", "IGNORE", "IN", "INDEX", "INFILE", "INNER",
                    "INOUT", "INSENSITIVE", "INT", "INT1", "INT2", "INT3", "INT4", "INT8", "INTEGER",
                    "INTERVAL", "INTO", "KEY", "KEYS", "KILL", "LEADING", "LEFT", "LIKE", "LINES", "LOAD",
                    "LOCALTIME", "LOCALTIMESTAMP", "LOCK", "LONG", "LONGBLOB", "LONGTEXT", "LOW_PRIORITY",
                    "MATCH", "MAXVALUE", "MEDIUMBLOB", "MEDIUMINT", "MEDIUMTEXT", "MIDDLEINT",
                    "MINUTE_MICROSECOND", "MINUTE_SECOND", "MOD", "MODIFIES", "NATIONAL CHAR",
                    "NATIONAL VARCHAR", "NATURAL", "NOT", "NO_QUERY_REWRITE", "NO_WRITE_TO_BINLOG",
                    "NULL", "NUMERIC", "ON", "ON DELETE", "ON UPDATE", "OPTIMIZE", "OPTION", "OPTIONALLY",
                    "ORDER", "OUT", "OUTER", "OUTFILE", "OVER", "PRECISION", "PRIMARY", "PROCEDURE",
                    "PURGE", "RANGE", "RANGE BETWEEN", "READ", "READS", "REAL", "REFERENCES", "REGEXP",
                    "RELEASE", "REQUIRE", "RESTRICT", "RIGHT", "RIGHT_ANTI_JOIN", "RIGHT_SEMI_JOIN",
                    "RIGHT_STRAIGHT_JOIN", "RLIKE", "ROWS BETWEEN", "SCHEMA", "SCHEMAS",
                    "SECOND_MICROSECOND", "SEMI_JOIN", "SENSITIVE", "SEPARATOR", "SIGNAL", "SMALLINT",
                    "SPATIAL", "SPECIFIC", "SQL", "SQLEXCEPTION", "SQLSTATE", "SQLWARNING",
                    "SQL_BIG_RESULT", "SQL_BUFFER_RESULT", "SQL_CACHE", "SQL_CALC_FOUND_ROWS",
                    "SQL_NO_CACHE", "SQL_NO_LOGGING", "SQL_SMALL_RESULT", "TABLE", "TERMINATED", "TEXT",
                    "THEN", "TIME", "TIMESTAMP", "TINYBLOB", "TINYINT", "TINYTEXT", "TO", "TRAILING",
                    "TRIGGER", "TRUE", "UNBOUNDED", "UNDO", "UNIQUE", "UNLOCK", "UNSIGNED", "USAGE",
                    "USING", "UTC_DATE", "UTC_TIME", "UTC_TIMESTAMP", "VARBINARY", "VARCHAR",
                    "VARCHARACTER", "WINDOW", "WITHIN", "WRITE", "XOR", "YEAR", "YEAR_MONTH", "ZEROFILL",
                    "_BINARY", "_INTERNAL_DYNAMIC_TYPECAST", "_UTF8",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ADD", "ADD AGGREGATOR", "ADD COLUMN", "ADD INDEX", "ADD KEY", "ADD LEAF",
                    "ADD UNIQUE INDEX", "ADD UNIQUE KEY", "AGGREGATOR SET AS MASTER", "ALTER DATABASE",
                    "ALTER ONLINE TABLE", "ALTER PIPELINE", "ALTER RESOURCE POOL", "ALTER TABLE",
                    "ALTER USER", "ALTER VIEW", "ANALYZE TABLE", "ATTACH DATABASE", "ATTACH LEAF",
                    "ATTACH LEAF ALL", "BACKUP DATABASE", "BINLOG", "BOOTSTRAP AGGREGATOR", "CACHE INDEX",
                    "CALL", "CHANGE", "CHANGE MASTER TO", "CHANGE REPLICATION FILTER",
                    "CHANGE REPLICATION SOURCE TO", "CHECK BLOB CHECKSUM", "CHECK TABLE",
                    "CHECKSUM TABLE", "CLEAR ORPHAN DATABASES", "CLONE", "COMMIT", "CREATE DATABASE",
                    "CREATE EXTERNAL FUNCTION", "CREATE FUNCTION", "CREATE GLOBAL TEMPORARY TABLE",
                    "CREATE GLOBAL TEMPORARY TABLE IF NOT EXISTS", "CREATE GROUP", "CREATE INDEX",
                    "CREATE LINK", "CREATE MILESTONE", "CREATE OR REPLACE EXTERNAL FUNCTION",
                    "CREATE OR REPLACE FUNCTION", "CREATE OR REPLACE PROCEDURE",
                    "CREATE OR REPLACE PROCEDURE IF NOT EXISTS", "CREATE OR REPLACE TEMPORARY PROCEDURE",
                    "CREATE OR REPLACE TEMPORARY PROCEDURE IF NOT EXISTS", "CREATE PIPELINE",
                    "CREATE PROCEDURE", "CREATE PROCEDURE IF NOT EXISTS", "CREATE REFERENCE TABLE",
                    "CREATE REFERENCE TABLE IF NOT EXISTS", "CREATE RESOURCE POOL", "CREATE ROLE",
                    "CREATE ROWSTORE GLOBAL TEMPORARY TABLE",
                    "CREATE ROWSTORE GLOBAL TEMPORARY TABLE IF NOT EXISTS",
                    "CREATE ROWSTORE REFERENCE TABLE", "CREATE ROWSTORE REFERENCE TABLE IF NOT EXISTS",
                    "CREATE ROWSTORE TABLE", "CREATE ROWSTORE TABLE IF NOT EXISTS",
                    "CREATE ROWSTORE TEMPORARY TABLE", "CREATE ROWSTORE TEMPORARY TABLE IF NOT EXISTS",
                    "CREATE TABLE", "CREATE TABLE IF NOT EXISTS", "CREATE TEMPORARY PROCEDURE",
                    "CREATE TEMPORARY PROCEDURE IF NOT EXISTS", "CREATE TEMPORARY TABLE",
                    "CREATE TEMPORARY TABLE IF NOT EXISTS", "CREATE USER", "CREATE VIEW",
                    "DEALLOCATE PREPARE", "DELETE", "DELETE FROM", "DESCRIBE", "DETACH DATABASE",
                    "DETACH PIPELINE", "DROP", "DROP COLUMN", "DROP DATABASE", "DROP FUNCTION",
                    "DROP INDEX", "DROP LINK", "DROP PIPELINE", "DROP PROCEDURE", "DROP RESOURCE POOL",
                    "DROP ROLE", "DROP TABLE", "DROP TABLE IF EXISTS", "DROP TEMPORARY TABLE",
                    "DROP TEMPORARY TABLE IF EXISTS", "DROP USER", "DROP VIEW", "EXECUTE", "EXPLAIN",
                    "FLUSH", "FORCE", "FROM", "GRANT", "GROUP BY", "HANDLER", "HAVING", "HELP", "INSERT",
                    "INSERT IGNORE", "INSERT IGNORE INTO", "INSERT INTO", "ITERATE", "KILL CONNECTION",
                    "KILLALL QUERIES", "LEAVE", "LIMIT", "LOAD DATA", "LOAD INDEX INTO CACHE", "LOAD XML",
                    "LOCK INSTANCE FOR BACKUP", "LOCK TABLES", "LOOP", "MASTER_POS_WAIT", "MODIFY",
                    "MODIFY COLUMN", "OFFSET", "ON DUPLICATE KEY UPDATE", "OPTIMIZE TABLE", "ORDER BY",
                    "PARTITION BY", "PREPARE", "PURGE BINARY LOGS", "REBALANCE PARTITIONS",
                    "RELEASE SAVEPOINT", "REMOVE AGGREGATOR", "REMOVE LEAF", "RENAME", "RENAME AS",
                    "RENAME TO", "REPAIR TABLE", "REPEAT", "REPLACE", "REPLACE INTO",
                    "REPLICATE DATABASE", "RESET", "RESET MASTER", "RESET PERSIST", "RESET REPLICA",
                    "RESET SLAVE", "RESTART", "RESTORE DATABASE", "RESTORE REDUNDANCY", "RETURN",
                    "REVOKE", "ROLLBACK", "ROLLBACK TO SAVEPOINT", "SAVEPOINT", "SELECT", "SELECT ALL",
                    "SELECT DISTINCT", "SELECT DISTINCTROW", "SET", "SET CHARACTER SET",
                    "SET DEFAULT ROLE", "SET NAMES", "SET PASSWORD", "SET RESOURCE GROUP", "SET ROLE",
                    "SET TRANSACTION", "SHOW", "SHOW CHARACTER SET", "SHOW COLLATION", "SHOW COLUMNS",
                    "SHOW CREATE DATABASE", "SHOW CREATE FUNCTION", "SHOW CREATE PIPELINE",
                    "SHOW CREATE PROCEDURE", "SHOW CREATE TABLE", "SHOW CREATE USER", "SHOW CREATE VIEW",
                    "SHOW DATABASES", "SHOW ENGINE", "SHOW ENGINES", "SHOW ERRORS", "SHOW FUNCTION CODE",
                    "SHOW FUNCTION STATUS", "SHOW GRANTS", "SHOW INDEX", "SHOW MASTER STATUS",
                    "SHOW OPEN TABLES", "SHOW PLUGINS", "SHOW PRIVILEGES", "SHOW PROCEDURE CODE",
                    "SHOW PROCEDURE STATUS", "SHOW PROCESSLIST", "SHOW PROFILE", "SHOW PROFILES",
                    "SHOW RELAYLOG EVENTS", "SHOW REPLICA STATUS", "SHOW REPLICAS", "SHOW SLAVE",
                    "SHOW SLAVE HOSTS", "SHOW STATUS", "SHOW TABLE STATUS", "SHOW TABLES",
                    "SHOW VARIABLES", "SHOW WARNINGS", "SHUTDOWN", "SNAPSHOT DATABASE", "SOURCE_POS_WAIT",
                    "START GROUP_REPLICATION", "START PIPELINE", "START REPLICA", "START SLAVE",
                    "START TRANSACTION", "STOP GROUP_REPLICATION", "STOP PIPELINE", "STOP REPLICA",
                    "STOP REPLICATING", "STOP SLAVE", "TEST PIPELINE", "TRUNCATE", "TRUNCATE TABLE",
                    "UNLOCK INSTANCE", "UNLOCK TABLES", "UPDATE", "USE", "VALUES", "WHERE", "WHILE",
                    "WITH", "XA",
                })
                .ReservedTopLevelWordsNoIndent(new List<string> { "EXCEPT", "INTERSECT", "MINUS", "UNION", "UNION ALL", "UNION DISTINCT" })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "CROSS JOIN", "ELSE", "FULL JOIN", "FULL OUTER JOIN", "INNER JOIN", "JOIN",
                    "LEFT JOIN", "LEFT OUTER JOIN", "NATURAL LEFT JOIN", "NATURAL LEFT OUTER JOIN",
                    "NATURAL RIGHT JOIN", "NATURAL RIGHT OUTER JOIN", "OR", "RIGHT JOIN",
                    "RIGHT OUTER JOIN", "STRAIGHT_JOIN", "WHEN",
                })
                .StringTypes(new List<string> { "\"\"", "''", "B|X:''-raw!", "``" })
                .OpenParens(new List<string> { "(", "CASE" })
                .CloseParens(new List<string> { ")", "END" })
                .SpecialWordChars(new List<string> { "$" })
                .LineCommentTypes(new List<string> { "--", "#" })
                .Operators(new List<string>
                {
                    "%", ":=", "&", "|", "^", "~", "<<", ">>", "<=>", "&&", "||", "::", "::$", "::%",
                    ":>", "!:>", "*.*",
                })
                .Build();
        }
    }
}
