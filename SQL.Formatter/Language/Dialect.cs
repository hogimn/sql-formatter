using System;
using System.Collections.Generic;
using System.Linq;
using SQL.Formatter.Core;

namespace SQL.Formatter.Language
{
    public class Dialect
    {
        public static readonly Dialect Db2 = new Dialect(cfg => new Db2Formatter(cfg), "Db2");
        public static readonly Dialect MariaDb = new Dialect(cfg => new MariaDbFormatter(cfg), "MariaDb");
        public static readonly Dialect MySql = new Dialect(cfg => new MySqlFormatter(cfg), "MySql");
        public static readonly Dialect N1ql = new Dialect(cfg => new N1qlFormatter(cfg), "N1ql");
        public static readonly Dialect PlSql = new Dialect(cfg => new PlSqlFormatter(cfg), "PlSql", "pl/sql");
        public static readonly Dialect PostgreSql = new Dialect(cfg => new PostgreSqlFormatter(cfg), "PostgreSql");
        public static readonly Dialect Redshift = new Dialect(cfg => new RedshiftFormatter(cfg), "Redshift");
        public static readonly Dialect SparkSql = new Dialect(cfg => new SparkSqlFormatter(cfg), "SparkSql", "spark");
        public static readonly Dialect StandardSql = new Dialect(cfg => new StandardSqlFormatter(cfg), "StandardSql", "sql");
        public static readonly Dialect TSql = new Dialect(cfg => new TSqlFormatter(cfg), "TSql", "transactsql");

        public static readonly Dialect BigQuery = new Dialect(cfg => new BigQueryFormatter(cfg), "BigQuery");
        public static readonly Dialect ClickHouse = new Dialect(cfg => new ClickHouseFormatter(cfg), "ClickHouse");
        public static readonly Dialect Db2i = new Dialect(cfg => new Db2iFormatter(cfg), "Db2i");
        public static readonly Dialect DuckDb = new Dialect(cfg => new DuckDbFormatter(cfg), "DuckDb");
        public static readonly Dialect Hive = new Dialect(cfg => new HiveFormatter(cfg), "Hive");
        public static readonly Dialect SingleStoreDb = new Dialect(cfg => new SingleStoreDbFormatter(cfg), "SingleStoreDb");
        public static readonly Dialect Snowflake = new Dialect(cfg => new SnowflakeFormatter(cfg), "Snowflake");
        public static readonly Dialect SQLite = new Dialect(cfg => new SQLiteFormatter(cfg), "SQLite");
        public static readonly Dialect TiDb = new Dialect(cfg => new TiDbFormatter(cfg), "TiDb");
        public static readonly Dialect Trino = new Dialect(cfg => new TrinoFormatter(cfg), "Trino");

        public static IEnumerable<Dialect> Values
        {
            get
            {
                yield return Db2;
                yield return MariaDb;
                yield return MySql;
                yield return N1ql;
                yield return PlSql;
                yield return PostgreSql;
                yield return Redshift;
                yield return SparkSql;
                yield return StandardSql;
                yield return TSql;
                yield return BigQuery;
                yield return ClickHouse;
                yield return Db2i;
                yield return DuckDb;
                yield return Hive;
                yield return SingleStoreDb;
                yield return Snowflake;
                yield return SQLite;
                yield return TiDb;
                yield return Trino;
            }
        }

        public readonly string Name;
        public readonly Func<FormatConfig, AbstractFormatter> Func;
        public readonly List<string> Aliases;
        internal readonly Lazy<Tokenizer> Tokenizer;

        private Dialect(Func<FormatConfig, AbstractFormatter> func, string name, params string[] aliases)
        {
            Func = func;
            Name = name;
            Aliases = new List<string>(aliases);
            Tokenizer = new Lazy<Tokenizer>(() =>
                new Tokenizer(func(FormatConfig.Builder().Build()).DoDialectConfig(), partitionReservedWords: true));
        }

        private bool Matches(string name)
        {
            return string.Equals(Name, name, StringComparison.OrdinalIgnoreCase)
                || Aliases.Contains(name, StringComparer.OrdinalIgnoreCase);
        }

        public static Dialect NameOf(string name)
        {
            var dialects = Values.Where(d => d.Matches(name));

            if (!dialects.Any())
            {
                return null;
            }

            return dialects.First();
        }
    }
}
