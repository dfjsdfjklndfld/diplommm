using System;
using System.IO;
using MySql.Data.MySqlClient;

namespace Quality.Data
{
    public static class DatabaseInitializer
    {
        private const string DatabaseName = "quality_db";

        public static void Initialize()
        {
            CreateDatabaseIfNotExists();

            using (var connection = Db.Open())
            {
                ExecuteSqlFile(connection, "init.sql");
                ExecuteSqlFile(connection, "seed.sql");
                EnsureDefaultAdmin(connection);
                EnsureOptionalColumns(connection);
            }
        }

        private static void CreateDatabaseIfNotExists()
        {
            using (var connection = new MySqlConnection(Db.ServerConnection))
            {
                connection.Open();
                using (var command = new MySqlCommand(
                    $"CREATE DATABASE IF NOT EXISTS {DatabaseName} CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
                    connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void ExecuteSqlFile(MySqlConnection connection, string fileName)
        {
            var path = FindScriptPath(fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException("Не найден SQL-файл инициализации: " + path);

            var sql = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(sql)) return;

            var script = new MySqlScript(connection, sql);
            script.Execute();
        }

        private static string FindScriptPath(string fileName)
        {
            var baseDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Scripts", fileName);
            if (File.Exists(baseDirPath)) return baseDirPath;

            var current = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (current != null)
            {
                var candidate = Path.Combine(current.FullName, "Scripts", fileName);
                if (File.Exists(candidate)) return candidate;
                current = current.Parent;
            }

            return baseDirPath;
        }

        private static void EnsureDefaultAdmin(MySqlConnection connection)
        {
            const string sql = @"
INSERT IGNORE INTO users
(id, username, password, full_name, role, department_id, phone, email, is_active)
VALUES
(1, 'admin', 'admin', 'Администратор системы', 'admin', NULL, '+7 900 000-00-01', 'admin@quality.local', 1);";

            using (var command = new MySqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void EnsureOptionalColumns(MySqlConnection connection)
        {
            AddColumnIfMissing(connection, "corrective_actions", "result", "TEXT NULL");
            AddColumnIfMissing(connection, "patients", "gender", "VARCHAR(20) NULL");
            AddColumnIfMissing(connection, "patients", "email", "VARCHAR(120) NULL");
            AddColumnIfMissing(connection, "patients", "policy_number", "VARCHAR(40) NULL");
            AddColumnIfMissing(connection, "patients", "snils", "VARCHAR(20) NULL");
            AddColumnIfMissing(connection, "patients", "passport", "VARCHAR(40) NULL");
        }

        private static void AddColumnIfMissing(MySqlConnection connection, string tableName, string columnName, string definition)
        {
            const string existsSql = @"SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table AND COLUMN_NAME = @column;";
            using (var check = new MySqlCommand(existsSql, connection))
            {
                check.Parameters.AddWithValue("@table", tableName);
                check.Parameters.AddWithValue("@column", columnName);
                var exists = Convert.ToInt32(check.ExecuteScalar()) > 0;
                if (exists) return;
            }

            using (var alter = new MySqlCommand($"ALTER TABLE {tableName} ADD COLUMN {columnName} {definition}", connection))
            {
                alter.ExecuteNonQuery();
            }
        }
    }
}
