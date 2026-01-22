using System.Data;
using System.Data.Odbc;

namespace StockDamageApp.Data
{
    public class DbOdbc
    {
        private readonly string _cs;
        public DbOdbc(string connectionString) => _cs = connectionString;

        public DataTable Query(string sql, params OdbcParameter[] p)
        {
            using var con = new OdbcConnection(_cs);
            using var cmd = new OdbcCommand(sql, con);
            if (p != null && p.Length > 0) cmd.Parameters.AddRange(p);

            using var da = new OdbcDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public object? Scalar(string sql, params OdbcParameter[] p)
        {
            using var con = new OdbcConnection(_cs);
            using var cmd = new OdbcCommand(sql, con);
            if (p != null && p.Length > 0) cmd.Parameters.AddRange(p);

            con.Open();
            return cmd.ExecuteScalar();
        }
    }
}
