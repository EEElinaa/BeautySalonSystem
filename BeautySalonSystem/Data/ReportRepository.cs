using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace BeautySalonSystem.Data
{
    public class ReportRepository
    {
        // Считает общую выручку салона (сумма всех выполненных услуг)
        public decimal GetTotalRevenue()
        {
            decimal total = 0;
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT SUM(s.Price) 
                    FROM Appointments a
                    JOIN Services s ON a.ServiceId = s.Id
                    WHERE a.Status = 'Завершена'";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        total = Convert.ToDecimal(result);
                    }
                }
            }
            return total;
        }

        // Получает список всех выполненных услуг для таблицы
        public List<dynamic> GetCompletedServices()
        {
            var list = new List<dynamic>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                // Связываем записи, услуги и мастеров, чтобы вытащить имена
                string sql = @"
                    SELECT a.AppointmentDateTime, c.FullName AS ClientName, m.FullName AS MasterName, 
                           s.Name AS ServiceName, s.Price
                    FROM Appointments a
                    LEFT JOIN Clients c ON a.ClientId = c.Id
                    JOIN Masters m ON a.MasterId = m.Id
                    JOIN Services s ON a.ServiceId = s.Id
                    WHERE a.Status = 'Завершена'
                    ORDER BY a.AppointmentDateTime DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Date = reader.GetString(0),
                            Client = reader.IsDBNull(1) ? "Гость" : reader.GetString(1),
                            Master = reader.GetString(2),
                            Service = reader.GetString(3),
                            Price = reader.GetDecimal(4)
                        });
                    }
                }
            }
            return list;
        }
    }
}