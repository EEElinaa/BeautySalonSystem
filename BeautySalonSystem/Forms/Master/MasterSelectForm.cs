using BeautySalonSystem.Data;
using BeautySalonSystem.Forms.Common;
using BeautySalonSystem.Models;
using System;
using System.Windows.Forms;

namespace BeautySalonSystem.Forms.Master
{
    public partial class MasterSelectForm : Form
    {
        private MasterRepository _masterRepo = new MasterRepository();

        public MasterSelectForm()
        {
            InitializeComponent();
            LoadMasters();
        }

        private void LoadMasters()
        {
            cmbMasterSelect.DataSource = null;
            cmbMasterSelect.DataSource = _masterRepo.GetAllMasters();
            cmbMasterSelect.DisplayMember = "FullName"; // Показываем ФИО
            cmbMasterSelect.ValueMember = "Id";         // Внутри храним ID
        }


        private void btnMasterLogin_Click(object sender, EventArgs e)
        {
            if (cmbMasterSelect.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера из списка.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string password = txtMasterPassword.Text.Trim();
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int masterId = (int)cmbMasterSelect.SelectedValue;

            // Проверяем пароль в базе через репозиторий
            var master = _masterRepo.Authenticate(masterId, password);

            if (master != null)
            {
                // Сохраняем мастера в сессию, чтобы его панель знала, кто вошел
                Session.CurrentMaster = master;

                MessageBox.Show($"Добро пожаловать, {master.FullName}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MasterMainForm main = new MasterMainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMasterPassword.Clear();
            }
        }

        private void btnBackMaster_Click(object sender, EventArgs e)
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
