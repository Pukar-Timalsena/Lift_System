using System;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace Lift_System
{
    public class DatabaseConnection
    {
        private string dbPath;

        public DatabaseConnection()
        {
            dbPath = "Data Source=lift_system.db;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var conn = new SqliteConnection(dbPath))
                {
                    conn.Open();

                    string createTableQuery = @"CREATE TABLE IF NOT EXISTS lift_log (
                                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                    entry_time TEXT NOT NULL,
                                                    action TEXT NOT NULL
                                                );";

                    using (var cmd = new SqliteCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void StoreData(string message)
        {
            try
            {
                using (var conn = new SqliteConnection(dbPath))
                {
                    conn.Open();

                    string insertQuery = "INSERT INTO lift_log (entry_time, action) VALUES (@time, @action)";
                    using (var cmd = new SqliteCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@action", message);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // If database fails, just log to console as fallback
                Console.WriteLine($"[LOG] {message}");
                Console.WriteLine($"[DB ERROR] {ex.Message}");
            }
        }

        public void LoadLogs(ListBox logBox)
        {
            try
            {
                if (logBox == null) return;

                logBox.Items.Clear();

                using (var conn = new SqliteConnection(dbPath))
                {
                    conn.Open();

                    string selectQuery = "SELECT entry_time, action FROM lift_log ORDER BY id DESC LIMIT 100";
                    using (var cmd = new SqliteCommand(selectQuery, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string time = reader.GetString(0);
                            string action = reader.GetString(1);
                            logBox.Items.Add($"{time} - {action}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading logs: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public int DeleteAllLogs()
        {
            try
            {
                using (var conn = new SqliteConnection(dbPath))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM lift_log";
                    using (var cmd = new SqliteCommand(deleteQuery, conn))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting logs: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public void Close()
        {
           
        }
    }
}

