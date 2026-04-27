using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace Quality.Data
{
    public static class Db
    {
        private const string DefaultConnectionString = "server=localhost;user id=root;password=root;database=quality_db;charset=utf8mb4;SslMode=None;";

        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["QualityDb"]?.ConnectionString;
                return string.IsNullOrWhiteSpace(cs) ? DefaultConnectionString : cs;
            }
        }

        public static string ServerConnection
        {
            get
            {
                var builder = new MySqlConnectionStringBuilder(ConnectionString);
                builder.Database = string.Empty;
                return builder.ConnectionString;
            }
        }

        public static MySqlConnection Open()
        {
            var cn = new MySqlConnection(ConnectionString);
            cn.Open();
            return cn;
        }
    }
}
