using System;
using System.Data.SQLite;

namespace BeautySalonSystem.Data
{
    /// <summary>
    /// Класс для управления подключением и инициализацией базы данных SQLite.
    /// </summary>
    public static class DbHelper
    {
        private static readonly string ConnectionString = "Data Source=salon.db;Version=3;";

        /// <summary>
        /// Возвращает новое подключение к базе данных.
        /// </summary>
        /// <returns>Объект SQLiteConnection.</returns>
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        /// <summary>
        /// Создает базу данных, таблицы и базовые записи, если они еще не существуют.
        /// </summary>
        public static void InitializeDatabase()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // SQL-скрипт для создания всех таблиц
                string sql = @"
                    -- Таблица администраторов
                    CREATE TABLE IF NOT EXISTS Admins (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Login TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL
                    );

                    -- Таблица клиентов
                    CREATE TABLE IF NOT EXISTS Clients (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Phone TEXT,
                        Login TEXT UNIQUE,
                        Password TEXT
                    );

                    -- Таблица мастеров
                    CREATE TABLE IF NOT EXISTS Masters (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Percent INTEGER DEFAULT 40,
                        Password TEXT DEFAULT '123'
                    );

                    -- Таблица услуг
                    CREATE TABLE IF NOT EXISTS Services (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Description TEXT,
                        Price REAL NOT NULL
                    );

                    -- Таблица записей
                    CREATE TABLE IF NOT EXISTS Appointments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ClientId INTEGER,
                        MasterId INTEGER NOT NULL,
                        ServiceId INTEGER NOT NULL,
                        Status TEXT DEFAULT 'Ожидает',
                        AppointmentDateTime TEXT NOT NULL,
                        FOREIGN KEY(ClientId) REFERENCES Clients(Id),
                        FOREIGN KEY(MasterId) REFERENCES Masters(Id),
                        FOREIGN KEY(ServiceId) REFERENCES Services(Id)
                    );

                    -- Таблица отзывов
                    CREATE TABLE IF NOT EXISTS Reviews (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AppointmentId INTEGER NOT NULL,
                        Text TEXT,
                        Rating INTEGER,
                        CreatedAt TEXT NOT NULL,
                        FOREIGN KEY(AppointmentId) REFERENCES Appointments(Id)
                    );

                    -- Таблица оплат
                    CREATE TABLE IF NOT EXISTS Payments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AppointmentId INTEGER NOT NULL,
                        TotalAmount REAL NOT NULL,
                        MasterShare REAL NOT NULL,
                        SalonShare REAL NOT NULL,
                        PaymentDate TEXT NOT NULL,
                        FOREIGN KEY(AppointmentId) REFERENCES Appointments(Id)
                    );
                ";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }




                // Добавляем администратора по умолчанию, если таблица Admins пуста
                string checkAdminSql = "SELECT COUNT(*) FROM Admins";
                using (var cmdCheck = new SQLiteCommand(checkAdminSql, conn))
                {
                    long count = (long)cmdCheck.ExecuteScalar();
                    if (count == 0)
                    {
                        // Логин: admin, Пароль: 123
                        string insertAdminSql = "INSERT INTO Admins (Login, Password) VALUES ('admin', '123')";
                        using (var cmdInsert = new SQLiteCommand(insertAdminSql, conn))
                        {
                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }
                // 7. ДОБАВЛЯЕМ СТАРТОВЫЕ УСЛУГИ (если таблица пуста)
                string checkServices = "SELECT COUNT(*) FROM Services";
                using (var cmdCheck = new SQLiteCommand(checkServices, conn))
                {
                    long count = (long)cmdCheck.ExecuteScalar();
                    if (count == 0)
                    {
                        string insertServices = @"
                            INSERT INTO Services (Name, Description, Price) VALUES 
                            ('Стрижка женская', 'Классическая стрижка с укладкой', 1500),
                            ('Маникюр', 'Аппаратный маникюр с покрытием', 2000),
                            ('Окрашивание', 'Окрашивание волос в один тон', 4000);
                        ";
                        using (var cmdInsert = new SQLiteCommand(insertServices, conn)) { cmdInsert.ExecuteNonQuery(); }
                    }
                }

                // 8. ДОБАВЛЯЕМ СТАРТОВЫХ МАСТЕРОВ (если таблица пуста)
                string checkMasters = "SELECT COUNT(*) FROM Masters";
                using (var cmdCheck = new SQLiteCommand(checkMasters, conn))
                {
                    long count = (long)cmdCheck.ExecuteScalar();
                    if (count == 0)
                    {
                        string insertMasters = @"
                            INSERT INTO Masters (FullName, Percent, Password) VALUES 
                            ('Иванова Анна', 40, '123'),
                            ('Петрова Мария', 50, '123');
                        ";
                        using (var cmdInsert = new SQLiteCommand(insertMasters, conn)) { cmdInsert.ExecuteNonQuery(); }
                    }
                }
            }
        }
    }
}