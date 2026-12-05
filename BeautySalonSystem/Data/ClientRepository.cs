using System.Data.SQLite;
using BeautySalonSystem.Models;

namespace BeautySalonSystem.Data
{
    public class ClientRepository
    {
        // Проверка входа
        public Client Authenticate(string login, string password)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, FullName, Phone, Login FROM Clients WHERE Login = @login AND Password = @password";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Client
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Login = reader.GetString(3)
                            };
                        }
                    }
                }
            }
            return null; 
        }

        // Регистрация
        public bool Register(string fullName, string phone, string login, string password)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                // Сначала проверим, нет ли такого логина
                string checkSql = "SELECT COUNT(*) FROM Clients WHERE Login = @login";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@login", login);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0) return false; // Логин занят
                }

                // Если свободен - добавляем
                string sql = "INSERT INTO Clients (FullName, Phone, Login, Password) VALUES (@name, @phone, @login, @pass)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }
    }
}