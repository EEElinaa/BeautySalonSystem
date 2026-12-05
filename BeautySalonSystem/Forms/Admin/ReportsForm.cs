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
    public partial class ReportsForm : Form
    {
        private ReportRepository _reportRepo = new ReportRepository();
        public ReportsForm()
        {
            InitializeComponent();
            LoadReports();
        }

        private void LoadReports()
        {
            // 1. Общая выручка
            decimal total = _reportRepo.GetTotalRevenue();
            lblTotalRevenue.Text = $"{total:N2} руб.";

            // 2. Таблица выполненных услуг
            dgvCompletedServices.DataSource = null;
            dgvCompletedServices.DataSource = _reportRepo.GetCompletedServices();

            // Настраиваем заголовки колонок для красоты
            if (dgvCompletedServices.Columns["Date"] != null) dgvCompletedServices.Columns["Date"].HeaderText = "Дата и время";
            if (dgvCompletedServices.Columns["Client"] != null) dgvCompletedServices.Columns["Client"].HeaderText = "Клиент";
            if (dgvCompletedServices.Columns["Master"] != null) dgvCompletedServices.Columns["Master"].HeaderText = "Мастер";
            if (dgvCompletedServices.Columns["Service"] != null) dgvCompletedServices.Columns["Service"].HeaderText = "Услуга";
            if (dgvCompletedServices.Columns["Price"] != null) dgvCompletedServices.Columns["Price"].HeaderText = "Стоимость (руб.)";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
            MessageBox.Show("Данные обновлены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBackReports_Click(object sender, EventArgs e)
        {
            AdminMainForm main = new AdminMainForm();
            main.Show();
            this.Hide();
        }

        private void btnBackReports_Click_1(object sender, EventArgs e)
        {
            AdminMainForm main = new AdminMainForm();
            main.Show();
            this.Hide();
        }
    }
}
