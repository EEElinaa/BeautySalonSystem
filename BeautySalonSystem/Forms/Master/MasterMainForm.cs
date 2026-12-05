using BeautySalonSystem.Data;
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

namespace BeautySalonSystem.Forms.Master
{
    public partial class MasterMainForm : Form
    {
        private AppointmentRepository _appRepo = new AppointmentRepository();
        public MasterMainForm()
        {
            InitializeComponent();
            if (Session.CurrentMaster != null)
            {
                lblMasterName.Text = $"Мастер: {Session.CurrentMaster.FullName} (Ваш %: {Session.CurrentMaster.Percent})";
                LoadAppointments();
            }
            else
            {
                MessageBox.Show("Ошибка сессии.");
                this.Close();
            }
        }

        private void LoadAppointments()
        {
            dgvMasterAppointments.DataSource = null;
            dgvMasterAppointments.DataSource = _appRepo.GetMasterAppointments(Session.CurrentMaster.Id);

            if (dgvMasterAppointments.Columns["Id"] != null) dgvMasterAppointments.Columns["Id"].Visible = false;
            if (dgvMasterAppointments.Columns["ClientName"] != null) dgvMasterAppointments.Columns["ClientName"].HeaderText = "Клиент";
            if (dgvMasterAppointments.Columns["ServiceName"] != null) dgvMasterAppointments.Columns["ServiceName"].HeaderText = "Услуга";
            if (dgvMasterAppointments.Columns["Price"] != null) dgvMasterAppointments.Columns["Price"].HeaderText = "Цена";
            if (dgvMasterAppointments.Columns["Status"] != null) dgvMasterAppointments.Columns["Status"].HeaderText = "Статус";
            if (dgvMasterAppointments.Columns["DateTimeStr"] != null) dgvMasterAppointments.Columns["DateTimeStr"].HeaderText = "Дата";

            // Считаем заработок мастера 
            decimal totalEarned = 0;
            foreach (DataGridViewRow row in dgvMasterAppointments.Rows)
            {
                if (row.Cells["Status"].Value?.ToString() == "Завершена")
                {
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    totalEarned += price * Session.CurrentMaster.Percent / 100m;

                    row.DefaultCellStyle.BackColor = Color.LightGray; // Выполненные серые
                }
                else if (row.Cells["Status"].Value?.ToString() == "Подтверждена")
                {
                    row.DefaultCellStyle.BackColor = Color.Turquoise; // Ждем клиента - бирюзовый
                }
                else if (row.Cells["Status"].Value?.ToString() == "Ожидает")
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }

            lblMasterEarnings.Text = $"Ваш заработок: {totalEarned:N2} руб.";
        }








        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCompleteService_Click(object sender, EventArgs e)
        {
            if (dgvMasterAppointments.CurrentRow == null) return;

            string currentStatus = dgvMasterAppointments.CurrentRow.Cells["Status"].Value.ToString();
            if (currentStatus != "Подтверждена")
            {
                MessageBox.Show("Вы можете завершить только ПОДТВЕРЖДЕННУЮ запись.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvMasterAppointments.CurrentRow.Cells["Id"].Value);

            // Меняем статус на "Завершена"
            _appRepo.UpdateStatus(id, "Завершена");
            LoadAppointments(); // Перезагружаем таблицу

            MessageBox.Show("Услуга отмечена как выполненная! Деньги зачислены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMasterLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentMaster = null;
            BeautySalonSystem.Forms.Common.StartForm start = new BeautySalonSystem.Forms.Common.StartForm();
            start.Show();
            this.Hide();
        }

        private void dgvMasterAppointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
