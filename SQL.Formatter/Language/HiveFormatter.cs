using System.Collections.Generic;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class HiveFormatter : AbstractFormatter
    {
        public HiveFormatter(FormatConfig cfg) : base(cfg)
        {
        }

        // Dialect vocabulary adapted from sql-formatter 15.10.0 (MIT).
        public override DialectConfig DoDialectConfig()
        {
            return DialectConfig.Builder()
                .ReservedWords(new List<string>
                {
                    "ABORT", "ADD", "ADMIN", "AFTER", "ALL", "ANALYZE", "ARCHIVE", "ARRAY", "AS", "ASC",
                    "AUTHORIZATION", "AUTOCOMMIT", "AVRO", "BEFORE", "BETWEEN", "BIGINT", "BINARY",
                    "BOOLEAN", "BOTH", "BUCKET", "BUCKETS", "BY", "CACHE", "CASCADE", "CAST", "CHANGE",
                    "CHAR", "CLUSTER", "CLUSTERED", "CLUSTERSTATUS", "COLLECTION", "COLUMN", "COLUMNS",
                    "COMMENT", "COMMIT", "COMPACT", "COMPACTIONS", "COMPUTE", "CONCATENATE", "CONF",
                    "CONSTRAINT", "CONTINUE", "CROSS", "CSV", "CUBE", "CURRENT", "CURRENT_DATE",
                    "CURRENT_TIMESTAMP", "CURSOR", "DATA", "DATABASE", "DATABASES", "DATE", "DATETIME",
                    "DAY", "DAYOFWEEK", "DAYS", "DBPROPERTIES", "DECIMAL", "DEFERRED", "DEFINED",
                    "DELETE", "DELIMITED", "DEPENDENCY", "DESC", "DETAIL", "DIRECTORIES", "DIRECTORY",
                    "DISABLE", "DISTINCT", "DISTRIBUTE", "DOUBLE", "DOW", "ELEM_TYPE", "ENABLE",
                    "ESCAPED", "EXCHANGE", "EXCLUSIVE", "EXISTS", "EXPLAIN", "EXPORT", "EXPRESSION",
                    "EXTENDED", "EXTERNAL", "EXTRACT", "FALSE", "FIELDS", "FILE", "FILEFORMAT", "FIRST",
                    "FLOAT", "FLOOR", "FOLLOWING", "FOR", "FOREIGN", "FORMAT", "FORMATTED", "FULL",
                    "FUNCTION", "FUNCTIONS", "GRANT", "GROUP", "GROUPING", "HOLD_DDLTIME", "HOUR",
                    "HOURS", "IDXPROPERTIES", "IF", "IGNORE", "IMPORT", "IN", "INDEX", "INDEXES", "INNER",
                    "INPATH", "INPUTDRIVER", "INPUTFORMAT", "INT", "INTEGER", "INTERSECT", "INTERVAL",
                    "INTO", "IS", "ISOLATION", "ITEMS", "JAR", "JSONFILE", "KEY", "KEYS", "KEY_TYPE",
                    "LAST", "LATERAL", "LEFT", "LESS", "LEVEL", "LIKE", "LINES", "LOAD", "LOCAL",
                    "LOCATION", "LOCK", "LOCKS", "LOGICAL", "LONG", "MACRO", "MAP", "MAPJOIN",
                    "MATERIALIZED", "METADATA", "MINUS", "MINUTE", "MINUTES", "MONTH", "MONTHS", "MORE",
                    "MSCK", "NONE", "NORELY", "NOSCAN", "NOT", "NOVALIDATE", "NO_DROP", "NULL", "NULLS",
                    "NUMERIC", "OF", "OFFLINE", "OFFSET", "ON", "ONLY", "OPERATOR", "OPTION", "ORC",
                    "ORDER", "OUT", "OUTER", "OUTPUTDRIVER", "OUTPUTFORMAT", "OVER", "OVERWRITE", "OWNER",
                    "PARQUET", "PARTIALSCAN", "PARTITION", "PARTITIONED", "PARTITIONS", "PERCENT", "PLUS",
                    "PRECEDING", "PRECISION", "PRESERVE", "PRETTY", "PRIMARY", "PRINCIPALS", "PROCEDURE",
                    "PROTECTION", "PURGE", "QUARTER", "RANGE", "RANGE BETWEEN", "RCFILE", "READ",
                    "READONLY", "READS", "REBUILD", "RECORDREADER", "RECORDWRITER", "REDUCE",
                    "REFERENCES", "REGEXP", "RELOAD", "RELY", "RENAME", "REPAIR", "REPLACE",
                    "REPLICATION", "RESTRICT", "REVOKE", "REWRITE", "RIGHT", "RLIKE", "ROLE", "ROLES",
                    "ROLLBACK", "ROLLUP", "ROW", "ROWS", "ROWS BETWEEN", "SCHEMA", "SCHEMAS", "SECOND",
                    "SECONDS", "SEMI", "SEQUENCEFILE", "SERDE", "SERDEPROPERTIES", "SERVER", "SETS",
                    "SHARED", "SHOW_DATABASE", "SKEWED", "SMALLINT", "SNAPSHOT", "SORT", "SORTED", "SSL",
                    "START", "STATISTICS", "STORED", "STREAMTABLE", "STRING", "STRUCT", "SUMMARY", "SYNC",
                    "TABLE", "TABLES", "TABLESAMPLE", "TBLPROPERTIES", "TEMPORARY", "TERMINATED",
                    "TEXTFILE", "THEN", "TIME", "TIMESTAMP", "TIMESTAMPTZ", "TINYINT", "TO", "TOUCH",
                    "TRANSACTION", "TRANSACTIONS", "TRANSFORM", "TRIGGER", "TRUE", "TSV", "UNARCHIVE",
                    "UNBOUNDED", "UNDO", "UNIONTYPE", "UNIQUEJOIN", "UNLOCK", "UNSET", "UNSIGNED", "URI",
                    "USER", "USING", "UTC", "UTCTIMESTAMP", "UTC_TMESTAMP", "VALIDATE", "VALUE_TYPE",
                    "VARCHAR", "VECTORIZATION", "VIEW", "VIEWS", "WEEK", "WEEKS", "WHILE", "WORK",
                    "WRITE", "YEAR", "YEARS", "ZONE",
                })
                .ReservedTopLevelWords(new List<string>
                {
                    "ALTER", "ALTER TABLE", "CLUSTER BY", "CREATE", "CREATE EXTERNAL TABLE",
                    "CREATE EXTERNAL TABLE IF NOT EXISTS", "CREATE MATERIALIZED VIEW",
                    "CREATE MATERIALIZED VIEW IF NOT EXISTS", "CREATE TABLE",
                    "CREATE TABLE IF NOT EXISTS", "CREATE TEMPORARY EXTERNAL TABLE",
                    "CREATE TEMPORARY EXTERNAL TABLE IF NOT EXISTS", "CREATE TEMPORARY TABLE",
                    "CREATE TEMPORARY TABLE IF NOT EXISTS", "CREATE VIEW", "CREATE VIEW IF NOT EXISTS",
                    "DELETE FROM", "DESCRIBE", "DISTRIBUTE BY", "DROP", "DROP TABLE",
                    "DROP TABLE IF EXISTS", "FETCH", "FROM", "GROUP BY", "HAVING", "INSERT",
                    "INSERT INTO", "INSERT INTO TABLE", "INSERT OVERWRITE DIRECTORY",
                    "INSERT OVERWRITE LOCAL DIRECTORY", "INSERT VALUES", "INTO TABLE", "LIMIT",
                    "LOAD DATA INPATH", "LOAD DATA LOCAL INPATH", "MERGE INTO", "ORDER BY",
                    "OVERWRITE INTO TABLE", "PARTITION BY", "RENAME TO", "ROW FORMAT", "SELECT",
                    "SELECT ALL", "SELECT DISTINCT", "SET", "SHOW", "SORT BY", "STORED AS", "STORED BY",
                    "TRUNCATE", "TRUNCATE TABLE", "UPDATE", "UPDATE SET", "USE", "VALUES", "WHEN MATCHED",
                    "WHEN MATCHED THEN", "WHEN NOT MATCHED", "WHEN NOT MATCHED THEN", "WHERE", "WINDOW",
                    "WITH",
                })
                .ReservedTopLevelWordsNoIndent(new List<string> { "UNION", "UNION ALL", "UNION DISTINCT" })
                .ReservedNewlineWords(new List<string>
                {
                    "AND", "CROSS JOIN", "ELSE", "FULL JOIN", "FULL OUTER JOIN", "INNER JOIN", "JOIN",
                    "LEFT JOIN", "LEFT OUTER JOIN", "LEFT SEMI JOIN", "OR", "RIGHT JOIN",
                    "RIGHT OUTER JOIN", "WHEN",
                })
                .StringTypes(new List<string> { "\"\"", "''", "``" })
                .OpenParens(new List<string> { "(", "CASE", "[" })
                .CloseParens(new List<string> { ")", "END", "]" })
                .LineCommentTypes(new List<string> { "--" })
                .Operators(new List<string>
                {
                    "%", "~", "^", "|", "&", "<=>", "==", "!", "||",
                })
                .Build();
        }
    }
}
