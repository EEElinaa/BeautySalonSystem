using System.Collections.Generic;
using System.Data.SQLite;

namespace BeautySalonSystem.Data
{
    public class AppointmentRepository
    {
        // Получить все записи (с именами клиентов, мастеров и услуг)
        public List<dynamic> GetAllAppointments()
        {
            var list = new List<dynamic>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                // Связываем таблицы, чтобы вытащить имена, а не ID
                string sql = @"
                    SELECT a.Id, c.FullName AS ClientName, m.FullName AS MasterName, s.Name AS ServiceName, 
                           a.Status, a.AppointmentDateTime
                    FROM Appointments a
                    LEFT JOIN Clients c ON a.ClientId = c.Id
                    LEFT JOIN Masters m ON a.MasterId = m.Id
                    LEFT JOIN Services s ON a.ServiceId = s.Id
                    ORDER BY a.AppointmentDateTime DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Id = reader.GetInt32(0),
                            ClientName = reader.IsDBNull(1) ? "Гость" : reader.GetString(1),
                            MasterName = reader.GetString(2),
                            ServiceName = reader.GetString(3),
                            Status = reader.GetString(4),
                            DateTimeStr = reader.GetString(5)
                        });
                    }
                }
            }
            return list;
        }

        public void UpdateStatus(int appointmentId, string newStatus)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Appointments SET Status = @status WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", appointmentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Получает список записей для конкретного клиента.
        /// </summary>
        public List<dynamic> GetClientAppointments(int clientId)
        {
            var list = new List<dynamic>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
            SELECT a.Id, m.FullName AS MasterName, s.Name AS ServiceName, 
                   a.Status, a.AppointmentDateTime, s.Price
            FROM Appointments a
            JOIN Masters m ON a.MasterId = m.Id
            JOIN Services s ON a.ServiceId = s.Id
            WHERE a.ClientId = @clientId
            ORDER BY a.AppointmentDateTime DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                Id = reader.GetInt32(0),
                                MasterName = reader.GetString(1),
                                ServiceName = reader.GetString(2),
                                Status = reader.GetString(3),
                                DateTimeStr = reader.GetString(4),
                                Price = reader.GetDecimal(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public List<dynamic> GetMasterAppointments(int masterId)
        {
            var list = new List<dynamic>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
            SELECT a.Id, c.FullName AS ClientName, s.Name AS ServiceName, s.Price, a.Status, a.AppointmentDateTime
            FROM Appointments a
            LEFT JOIN Clients c ON a.ClientId = c.Id
            JOIN Services s ON a.ServiceId = s.Id
            WHERE a.MasterId = @masterId
            ORDER BY a.AppointmentDateTime DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@masterId", masterId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                Id = reader.GetInt32(0),
                                ClientName = reader.IsDBNull(1) ? "Гость" : reader.GetString(1),
                                ServiceName = reader.GetString(2),
                                Price = reader.GetDecimal(3),
                                Status = reader.GetString(4),
                                DateTimeStr = reader.GetString(5)
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}