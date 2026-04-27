using MySql.Data.MySqlClient;
using Quality.Data;
using Quality.Models;

namespace Quality.Services
{
    public class AuthService
    {
        public CurrentUser Login(string username, string password)
        {
            using var cn = Db.Open();
            using var cmd = new MySqlCommand("SELECT id,username,full_name,role,department_id FROM users WHERE username=@u AND password=@p AND is_active=1", cn);
            cmd.Parameters.AddWithValue("@u", username.Trim());
            cmd.Parameters.AddWithValue("@p", password.Trim());
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new CurrentUser { Id = r.GetInt32(0), Username = r.GetString(1), FullName = r.GetString(2), Role = r.GetString(3), DepartmentId = r.IsDBNull(4) ? null : r.GetInt32(4) };
        }
    }
}
