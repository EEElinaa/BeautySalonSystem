using BeautySalonSystem.Data;
using BeautySalonSystem.Forms.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautySalonSystem.Forms.Admin
{
    public partial class AdminLoginForm : Form
    {
        private AdminRepository _adminRepo = new AdminRepository();
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ищем админа в базе
            var admin = _adminRepo.Authenticate(login, password);

            if (admin != null)
            {
                // Если нашли — пускаем в систему
                MessageBox.Show("Добро пожаловать, Администратор!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем панель админа
                AdminMainForm adminMain = new AdminMainForm();
                adminMain.Show();

                // Прячем окно входа
                this.Hide();
            }
            else
            {
                // Если не нашли — ругаемся
                MessageBox.Show("Неверный логин или пароль.\nПопробуйте еще раз.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Очищаем поле пароля и ставим туда курсор
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StartForm start = new StartForm();
            start.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
