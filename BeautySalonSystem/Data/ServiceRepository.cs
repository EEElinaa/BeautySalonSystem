using System.Collections.Generic;
using System.Data.SQLite;
using BeautySalonSystem.Models;

namespace BeautySalonSystem.Data
{
    public class ServiceRepository
    {
        // Получить список услуг
        public List<Service> GetAllServices()
        {
            var services = new List<Service>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Name, Description, Price FROM Services";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        services.Add(new Service
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Price = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return services;
        }

        // Добавить услугу
        public void AddService(string name, string description, decimal price)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Services (Name, Description, Price) VALUES (@name, @desc, @price)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удалить услугу
        public void DeleteService(int id)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Services WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateService(int id, string name, string description, decimal price)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Services SET Name = @name, Description = @desc, Price = @price WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}