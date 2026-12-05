using System.Collections.Generic;
using System.Data.SQLite;
using BeautySalonSystem.Models;

namespace BeautySalonSystem.Data
{
    public class MasterRepository
    {
        
        public List<Master> GetAllMasters()
        {
            var list = new List<Master>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, FullName, Percent FROM Masters";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Master
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Percent = reader.GetInt32(2)
                        });
                    }
                }
            }
            return list;
        }

        
        public void AddMaster(string fullName, int percent, string password)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Masters (FullName, Percent, Password) VALUES (@name, @percent, @pass)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@percent", percent);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.ExecuteNonQuery();
                }
            }
        }

      
        public void UpdateMaster(int id, string fullName, int percent)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Masters SET FullName = @name, Percent = @percent WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@percent", percent);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMaster(int id)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Masters WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Master Authenticate(int id, string password)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, FullName, Percent FROM Masters WHERE Id = @id AND Password = @pass";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@pass", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Master
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Percent = reader.GetInt32(2)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}