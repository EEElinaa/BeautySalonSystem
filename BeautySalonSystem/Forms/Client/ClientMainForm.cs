using BeautySalonSystem.Data;
using BeautySalonSystem.Models;
using System;
using System.Windows.Forms;

namespace BeautySalonSystem.Forms.Client
{
   
    public partial class ClientMainForm : Form
    {
        private ServiceRepository _serviceRepo = new ServiceRepository();
        public ClientMainForm()
        {
            InitializeComponent();

            if (Session.CurrentClient != null)
            {
                lblWelcome.Text = $"Добро пожаловать, {Session.CurrentClient.FullName}!";
            }
            else
            {
                lblWelcome.Text = "Вы вошли как Гость. Записи не сохранятся.";
            }

            LoadServices();
        }



        private void LoadServices()
        {
            dgvServices.DataSource = null;
            dgvServices.DataSource = _serviceRepo.GetAllServices();

            // Прячем ID, настраиваем заголовки
            if (dgvServices.Columns["Id"] != null) dgvServices.Columns["Id"].Visible = false;
            if (dgvServices.Columns["Name"] != null) dgvServices.Columns["Name"].HeaderText = "Услуга";
            if (dgvServices.Columns["Price"] != null) dgvServices.Columns["Price"].HeaderText = "Цена (руб.)";
            if (dgvServices.Columns["Description"] != null) dgvServices.Columns["Description"].HeaderText = "Описание";
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите услугу из таблицы.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Берем ID выбранной услуги и передаем в форму записи
            int selectedServiceId = Convert.ToInt32(dgvServices.CurrentRow.Cells["Id"].Value);

            // Открываем форму записи (ее мы сделаем на следующем шаге)
            BookingForm booking = new BookingForm(selectedServiceId);
            booking.Show();
            this.Hide();

        }

        private void btnMyAppointments_Click(object sender, EventArgs e)
        {
            MyAppointmentsForm myApps = new MyAppointmentsForm();
            myApps.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentClient = null; // Очищаем память о клиенте
            BeautySalonSystem.Forms.Common.StartForm start = new BeautySalonSystem.Forms.Common.StartForm();
            start.Show();
            this.Hide();
        }
    }
}
