using BeautySalonSystem.Data;
using BeautySalonSystem.Forms.Common;
using BeautySalonSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautySalonSystem.Forms.Client
{
    public partial class ClientLoginForm : Form
    {

        private ClientRepository _clientRepo = new ClientRepository();
        public ClientLoginForm()
        {
            InitializeComponent();

        }

        private void btnLoginClient_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var client = _clientRepo.Authenticate(login, password);

            if (client != null)
            {
                // Запоминаем клиента в сессии
                Session.CurrentClient = client;
                MessageBox.Show($"Добро пожаловать, {client.FullName}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем главную форму клиента
                ClientMainForm main = new ClientMainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnGuest_Click(object sender, EventArgs e)
        {
            Session.CurrentClient = null; // Очищаем сессию, значит это гость
            MessageBox.Show("Вы вошли как Гость. Ваши записи не будут сохранены в личном кабинете.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClientMainForm main = new ClientMainForm();
            main.Show();
            this.Hide();
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtRegName.Text.Trim();
            string phone = txtRegPhone.Text.Trim();
            string login = txtRegLogin.Text.Trim();
            string password = txtRegPassword.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните ФИО, Логин и Пароль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = _clientRepo.Register(name, phone, login, password);

            if (success)
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Очищаем поля и переключаем на вкладку входа
                txtRegName.Clear(); txtRegPhone.Clear(); txtRegLogin.Clear(); txtRegPassword.Clear();
                tabControl1.SelectedIndex = 0; // Переключаем на вкладку "Вход"
            }
            else
            {
                MessageBox.Show("Этот логин уже занят. Придумайте другой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StartForm start = new StartForm();
            start.Show();
            this.Hide();
        }
    }
}
