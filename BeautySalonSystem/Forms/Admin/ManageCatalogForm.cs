using BeautySalonSystem.Data;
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
    public partial class ManageCatalogForm : Form
    {
        private ServiceRepository _serviceRepo = new ServiceRepository();
        private MasterRepository _masterRepo = new MasterRepository();
        public ManageCatalogForm()
        {
            InitializeComponent();
            LoadServices();
            LoadMasters();
        }

        private void LoadServices()
        {
            dgvServices.DataSource = null;
            dgvServices.DataSource = _serviceRepo.GetAllServices();

            // Скрываем колонку с ID (она не нужна пользователю)
            if (dgvServices.Columns["Id"] != null)
                dgvServices.Columns["Id"].Visible = false;

            if (dgvServices.Columns["Name"] != null)
                dgvServices.Columns["Name"].HeaderText = "Название услуги";

            if (dgvServices.Columns["Price"] != null)
                dgvServices.Columns["Price"].HeaderText = "Цена (руб.)";

            if (dgvServices.Columns["Description"] != null)
                dgvServices.Columns["Description"].HeaderText = "Описание";
        }

        private void LoadMasters()
        {
            dgvMasters.DataSource = null;
            dgvMasters.DataSource = _masterRepo.GetAllMasters();

            // Скрываем колонку с ID
            if (dgvMasters.Columns["Id"] != null)
                dgvMasters.Columns["Id"].Visible = false;

            if (dgvMasters.Columns["Password"] != null)
                dgvMasters.Columns["Password"].Visible = false;

            if (dgvMasters.Columns["FullName"] != null)
                dgvMasters.Columns["FullName"].HeaderText = "ФИО мастера";

            if (dgvMasters.Columns["Percent"] != null)
                dgvMasters.Columns["Percent"].HeaderText = "Процент (%)";
        }





        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvServices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            string name = txtServiceName.Text.Trim();
            string desc = txtServiceDescription.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название услуги.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtServicePrice.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену (только цифры).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _serviceRepo.AddService(name, desc, price);
            LoadServices(); // Обновляем таблицу

            // Очищаем поля
            txtServiceName.Clear();
            txtServiceDescription.Clear();
            txtServicePrice.Clear();
        }

        private void btnDeleteService_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvServices.CurrentRow.Cells["Id"].Value);
                var result = MessageBox.Show("Вы уверены, что хотите удалить эту услугу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _serviceRepo.DeleteService(id);
                    LoadServices();
                }
            }
            else
            {
                MessageBox.Show("Выберите услугу для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddMaster_Click(object sender, EventArgs e)
        {
            string name = txtMasterName.Text.Trim();
            string password = txtMasterPassword.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите ФИО мастера.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль для мастера.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMasterPercent.Text, out int percent))
            {
                MessageBox.Show("Введите корректный процент (число).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _masterRepo.AddMaster(name, percent, password);
            LoadMasters(); // Обновляем таблицу

            // Очищаем поля
            txtMasterName.Clear();
            txtMasterPercent.Clear();
            txtMasterPassword.Clear();
            txtMasterPassword.Enabled = true;
        }


        private void btnDeleteMaster_Click(object sender, EventArgs e)
        {
            if (dgvMasters.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvMasters.CurrentRow.Cells["Id"].Value);
                var result = MessageBox.Show("Вы уверены, что хотите удалить этого мастера?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _masterRepo.DeleteMaster(id);
                    LoadMasters();
                }
            }
            else
            {
                MessageBox.Show("Выберите мастера для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminMainForm main = new AdminMainForm();
            main.Show();
            this.Hide();
        }

        private void btnEditService_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvServices.CurrentRow.Cells["Id"].Value);
            string name = txtServiceName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название услуги.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtServicePrice.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _serviceRepo.UpdateService(id, name, txtServiceDescription.Text.Trim(), price);
            LoadServices();
            MessageBox.Show("Услуга успешно обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnEditMaster_Click(object sender, EventArgs e)
        {
            if (dgvMasters.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvMasters.CurrentRow.Cells["Id"].Value);
            string name = txtMasterName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите ФИО мастера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMasterPercent.Text, out int percent))
            {
                MessageBox.Show("Введите корректный процент.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Вызываем обновление БЕЗ пароля (пароль в базе останется старым)
            _masterRepo.UpdateMaster(id, name, percent);
            LoadMasters();
            MessageBox.Show("Данные мастера обновлены!\n(Пароль остался прежним)", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvServices.Rows[e.RowIndex];
                txtServiceName.Text = row.Cells["Name"].Value.ToString();
                txtServicePrice.Text = row.Cells["Price"].Value.ToString();
                txtServiceDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void dgvMasters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMasterName.Text = dgvMasters.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
                txtMasterPercent.Text = dgvMasters.Rows[e.RowIndex].Cells["Percent"].Value.ToString();

                // Очищаем и БЛОКИРУЕМ поле пароля
                txtMasterPassword.Clear();
                txtMasterPassword.Enabled = false;
            }
        }
    }
}
