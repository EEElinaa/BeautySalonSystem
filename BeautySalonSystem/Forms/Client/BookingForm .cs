using BeautySalonSystem.Data;
using BeautySalonSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautySalonSystem.Forms.Client
{
    public partial class BookingForm : Form
    {
        private int _serviceId;
        private ServiceRepository _serviceRepo = new ServiceRepository();
        private MasterRepository _masterRepo = new MasterRepository();
        public BookingForm(int serviceId)
        {
            InitializeComponent();
            _serviceId = serviceId;

            LoadServiceInfo();
            LoadMasters();
            LoadTimeSlots();
        }
        private void LoadServiceInfo()
        {
            var service = _serviceRepo.GetAllServices().Find(s => s.Id == _serviceId);
            if (service != null)
            {
                lblServiceName.Text = $"Услуга: {service.Name} | Цена: {service.Price} руб.";
            }
        }

        private void LoadMasters()
        {
            cmbMasters.DataSource = null;
            cmbMasters.DataSource = _masterRepo.GetAllMasters();
            cmbMasters.DisplayMember = "FullName"; // Показываем ФИО
            cmbMasters.ValueMember = "Id";         // А внутри храним ID
        }

        private void LoadTimeSlots()
        {
            for (int i = 10; i <= 19; i++)
            {
                cmbTime.Items.Add($"{i:00}:00");
            }
            cmbTime.SelectedIndex = 0;
        }

        private void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            if (cmbMasters.SelectedItem == null || cmbTime.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите мастера и время.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int masterId = (int)cmbMasters.SelectedValue;
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            string time = cmbTime.SelectedItem.ToString();
            string dateTime = $"{date} {time}";

            // Сохраняем запись в базу
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Appointments (ClientId, MasterId, ServiceId, Status, AppointmentDateTime) 
                    VALUES (@clientId, @masterId, @serviceId, 'Ожидает', @dateTime)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    // Если клиент гость (null), то в базу запишется пустота (NULL)
                    if (Session.CurrentClient != null)
                        cmd.Parameters.AddWithValue("@clientId", Session.CurrentClient.Id);
                    else
                        cmd.Parameters.AddWithValue("@clientId", DBNull.Value);

                    cmd.Parameters.AddWithValue("@masterId", masterId);
                    cmd.Parameters.AddWithValue("@serviceId", _serviceId);
                    cmd.Parameters.AddWithValue("@dateTime", dateTime);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Вы успешно записаны! Ожидайте подтверждения от администратора.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Возвращаемся в кабинет клиента
            ClientMainForm main = new ClientMainForm();
            main.Show();
            this.Hide();
        }

        private void btnBackBooking_Click(object sender, EventArgs e)
        {
            ClientMainForm main = new ClientMainForm();
            main.Show();
            this.Hide();
        }
    }
}
