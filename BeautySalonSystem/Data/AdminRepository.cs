using System.Data.SQLite;
using BeautySalonSystem.Models;

namespace BeautySalonSystem.Data
{
    /// <summary>
    /// Репозиторий для работы с данными администраторов.
    /// </summary>
    public class AdminRepository
    {
        /// <summary>
        /// Проверяет учетные данные администратора в базе данных.
        /// </summary>
        /// <param name="login">Логин администратора.</param>
        /// <param name="password">Пароль администратора.</param>
        /// <returns>Объект Admin, если вход успешен, иначе null.</returns>
        public Admin Authenticate(string login, string password)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Login, Password FROM Admins WHERE Login = @login AND Password = @password";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Admin
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                Password = reader.GetString(2)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}