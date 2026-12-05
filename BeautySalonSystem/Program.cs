using System;
using System.Windows.Forms;
using BeautySalonSystem.Data; // Не забудьте добавить этот using

namespace BeautySalonSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. ИНИЦИАЛИЗАЦИЯ БАЗЫ ДАННЫХ (СОЗДАНИЕ ТАБЛИЦ)
            DbHelper.InitializeDatabase(); 

            // 2. Запуск главной формы
            Application.Run(new Forms.Common.StartForm()); 
        }
    }
}