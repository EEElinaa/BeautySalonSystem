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

namespace BeautySalonSystem.Forms.Client
{
    public partial class MyAppointmentsForm : Form
    {
        private AppointmentRepository _appRepo = new AppointmentRepository();

        public MyAppointmentsForm()
        {
            InitializeComponent();
            dgvMyAppointments.CellFormatting += dgvMyAppointments_CellFormatting;
            LoadMyAppointments();

        }


        private void LoadMyAppointments()
        {
            if (Session.CurrentClient == null)
            {
                MessageBox.Show("Вы вошли как Гость. История записей недоступна.\nПожалуйста, зарегистрируйтесь.",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Вместо this.Close() делаем возврат в кабинет
                ClientMainForm main = new ClientMainForm();
                main.Show();
                this.Hide();
                return; // Выходим из метода
            }

            dgvMyAppointments.DataSource = null;
            dgvMyAppointments.DataSource = _appRepo.GetClientAppointments(Session.CurrentClient.Id);

            // Настраиваем заголовки
            if (dgvMyAppointments.Columns["Id"] != null) dgvMyAppointments.Columns["Id"].Visible = false;
            if (dgvMyAppointments.Columns["MasterName"] != null) dgvMyAppointments.Columns["MasterName"].HeaderText = "Мастер";
            if (dgvMyAppointments.Columns["ServiceName"] != null) dgvMyAppointments.Columns["ServiceName"].HeaderText = "Услуга";
            if (dgvMyAppointments.Columns["Status"] != null) dgvMyAppointments.Columns["Status"].HeaderText = "Статус";
            if (dgvMyAppointments.Columns["DateTimeStr"] != null) dgvMyAppointments.Columns["DateTimeStr"].HeaderText = "Дата и время";
            if (dgvMyAppointments.Columns["Price"] != null) dgvMyAppointments.Columns["Price"].HeaderText = "Цена (руб.)";

            // Убираем надпись внизу, чтобы не путала
            lblStatusMessage.Text = "";
        }


        private void dgvMyAppointments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMyAppointments.Columns[e.ColumnIndex].Name == "Status")
            {
                string status = e.Value?.ToString();

                if (status == "Ожидает")
                {
                    e.CellStyle.BackColor = Color.LightYellow;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "Подтверждена")
                {
                    e.CellStyle.BackColor = Color.Turquoise;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "Отклонена")
                {
                    e.CellStyle.BackColor = Color.IndianRed;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (status == "Завершена")
                {
                    e.CellStyle.BackColor = Color.LightGray;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void btnBackToMain_Click(object sender, EventArgs e)
        {
            ClientMainForm main = new ClientMainForm();
            main.Show();
            this.Hide();
        }
    }
}
