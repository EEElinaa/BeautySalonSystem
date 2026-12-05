using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautySalonSystem.Forms.Common
{
    public partial class StartForm : Form
    {

        public StartForm()
        {
            InitializeComponent();
        }

 

        private void btnMaster_Click(object sender, EventArgs e)
        {
            var masterSelect = new BeautySalonSystem.Forms.Master.MasterSelectForm();
            masterSelect.ShowDialog();
            this.Hide();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            BeautySalonSystem.Forms.Client.ClientLoginForm clientLogin = new BeautySalonSystem.Forms.Client.ClientLoginForm();
            clientLogin.ShowDialog();
            this.Hide();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            var adminLogin = new BeautySalonSystem.Forms.Admin.AdminLoginForm();
            adminLogin.ShowDialog();
            this.Hide();
        }
    }
}
