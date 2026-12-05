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
    public partial class AdminMainForm : Form
    {
        private AppointmentRepository _appRepo = new AppointmentRepository();
        public AdminMainForm()
        {
            InitializeComponent();
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = _appRepo.GetAllAppointments();

            if (dgvAppointments.Columns["Id"] != null) dgvAppointments.Columns["Id"].Visible = false;
            if (dgvAppointments.Columns["ClientName"] != null) dgvAppointments.Columns["ClientName"].HeaderText = "Клиент";
            if (dgvAppointments.Columns["MasterName"] != null) dgvAppointments.Columns["MasterName"].HeaderText = "Мастер";
            if (dgvAppointments.Columns["ServiceName"] != null) dgvAppointments.Columns["ServiceName"].HeaderText = "Услуга";
            if (dgvAppointments.Columns["Status"] != null) dgvAppointments.Columns["Status"].HeaderText = "Статус";
            if (dgvAppointments.Columns["DateTimeStr"] != null) dgvAppointments.Columns["DateTimeStr"].HeaderText = "Дата и время";
        }

        private void AdminMainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnManageCatalog_Click(object sender, EventArgs e)
        {
            ManageCatalogForm catalogForm = new ManageCatalogForm();
            catalogForm.Show();
            this.Hide(); 
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            StartForm startForm = new StartForm();
            startForm.Show();
            this.Hide();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;

           
            string currentStatus = dgvAppointments.CurrentRow.Cells["Status"].Value.ToString();
            if (currentStatus == "Завершена" || currentStatus == "Отклонена")
            {
                MessageBox.Show("Нельзя изменить статус выполненной или отклоненной записи!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["Id"].Value);
            _appRepo.UpdateStatus(id, "Подтверждена");
            LoadAppointments();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;

            // ПРОВЕРКА: Если запись уже завершена или отклонена - не даем менять
            string currentStatus = dgvAppointments.CurrentRow.Cells["Status"].Value.ToString();
            if (currentStatus == "Завершена" || currentStatus == "Отклонена")
            {
                MessageBox.Show("Нельзя изменить статус выполненной или отклоненной записи!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["Id"].Value);
            _appRepo.UpdateStatus(id, "Отклонена");
            LoadAppointments();
        }


    }
}
