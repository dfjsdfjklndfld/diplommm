using MySql.Data.MySqlClient;
using Quality.Data;

namespace Quality.Services
{
    public class AuditService
    {
        public void Log(int? userId, string action, string entity, string details)
        {
            using var cn = Db.Open();
            using var cmd = new MySqlCommand("INSERT INTO audit_log(user_id,action,entity,details,created_at) VALUES(@u,@a,@e,@d,NOW())", cn);
            cmd.Parameters.AddWithValue("@u", (object)userId ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@a", action);
            cmd.Parameters.AddWithValue("@e", entity);
            cmd.Parameters.AddWithValue("@d", details);
            cmd.ExecuteNonQuery();
        }
    }
}
