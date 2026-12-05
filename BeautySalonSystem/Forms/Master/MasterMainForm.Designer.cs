namespace BeautySalonSystem.Forms.Master
{
    partial class MasterMainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MasterMainForm));
            this.label1 = new System.Windows.Forms.Label();
            this.lblMasterName = new System.Windows.Forms.Label();
            this.dgvMasterAppointments = new System.Windows.Forms.DataGridView();
            this.btnCompleteService = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnMasterLogout = new System.Windows.Forms.Button();
            this.lblMasterEarnings = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasterAppointments)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(31, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Добро пожаловать!";
            // 
            // lblMasterName
            // 
            this.lblMasterName.AutoSize = true;
            this.lblMasterName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMasterName.Location = new System.Drawing.Point(352, 19);
            this.lblMasterName.Name = "lblMasterName";
            this.lblMasterName.Size = new System.Drawing.Size(0, 32);
            this.lblMasterName.TabIndex = 1;
            this.lblMasterName.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvMasterAppointments
            // 
            this.dgvMasterAppointments.BackgroundColor = System.Drawing.Color.Azure;
            this.dgvMasterAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMasterAppointments.Location = new System.Drawing.Point(61, 118);
            this.dgvMasterAppointments.Name = "dgvMasterAppointments";
            this.dgvMasterAppointments.RowHeadersWidth = 51;
            this.dgvMasterAppointments.RowTemplate.Height = 24;
            this.dgvMasterAppointments.Size = new System.Drawing.Size(504, 245);
            this.dgvMasterAppointments.TabIndex = 2;
            this.dgvMasterAppointments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMasterAppointments_CellContentClick);
            // 
            // btnCompleteService
            // 
            this.btnCompleteService.BackColor = System.Drawing.Color.Pink;
            this.btnCompleteService.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCompleteService.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCompleteService.Location = new System.Drawing.Point(473, 389);
            this.btnCompleteService.Name = "btnCompleteService";
            this.btnCompleteService.Size = new System.Drawing.Size(173, 70);
            this.btnCompleteService.TabIndex = 3;
            this.btnCompleteService.Text = "Услуга выполнена";
            this.btnCompleteService.UseVisualStyleBackColor = false;
            this.btnCompleteService.Click += new System.EventHandler(this.btnCompleteService_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.MistyRose;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(32, 388);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(389, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Нажмите, если услуга оказана";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.MistyRose;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(70, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(185, 29);
            this.label3.TabIndex = 5;
            this.label3.Text = "Записи к вам:";
            // 
            // btnMasterLogout
            // 
            this.btnMasterLogout.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMasterLogout.Location = new System.Drawing.Point(21, 518);
            this.btnMasterLogout.Name = "btnMasterLogout";
            this.btnMasterLogout.Size = new System.Drawing.Size(157, 36);
            this.btnMasterLogout.TabIndex = 6;
            this.btnMasterLogout.Text = "<< Выйти";
            this.btnMasterLogout.UseVisualStyleBackColor = true;
            this.btnMasterLogout.Click += new System.EventHandler(this.btnMasterLogout_Click);
            // 
            // lblMasterEarnings
            // 
            this.lblMasterEarnings.AutoSize = true;
            this.lblMasterEarnings.BackColor = System.Drawing.Color.MistyRose;
            this.lblMasterEarnings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblMasterEarnings.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMasterEarnings.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblMasterEarnings.Location = new System.Drawing.Point(629, 73);
            this.lblMasterEarnings.Name = "lblMasterEarnings";
            this.lblMasterEarnings.Size = new System.Drawing.Size(283, 29);
            this.lblMasterEarnings.TabIndex = 7;
            this.lblMasterEarnings.Text = "Ваш заработок: 0 руб.";
            // 
            // MasterMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BeautySalonSystem.Properties.Resources.background2;
            this.ClientSize = new System.Drawing.Size(1038, 584);
            this.Controls.Add(this.lblMasterEarnings);
            this.Controls.Add(this.btnMasterLogout);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCompleteService);
            this.Controls.Add(this.dgvMasterAppointments);
            this.Controls.Add(this.lblMasterName);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MasterMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главная форма мастера";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasterAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMasterName;
        private System.Windows.Forms.DataGridView dgvMasterAppointments;
        private System.Windows.Forms.Button btnCompleteService;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnMasterLogout;
        private System.Windows.Forms.Label lblMasterEarnings;
    }
}