using System.Data;
using MySql.Data.MySqlClient;
using Quality.Data;

namespace Quality.Services
{
    public class CrudService
    {
        public DataTable Query(string sql)
        {
            using var cn = Db.Open();
            using var da = new MySqlDataAdapter(sql, cn);
            var dt = new DataTable(); da.Fill(dt); return dt;
        }
        public int Execute(string sql, params MySqlParameter[] ps)
        {
            using var cn = Db.Open();
            using var cmd = new MySqlCommand(sql, cn);
            if (ps != null) cmd.Parameters.AddRange(ps);
            return cmd.ExecuteNonQuery();
        }
    }
}
