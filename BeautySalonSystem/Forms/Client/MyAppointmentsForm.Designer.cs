namespace BeautySalonSystem.Forms.Client
{
    partial class MyAppointmentsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyAppointmentsForm));
            this.label1 = new System.Windows.Forms.Label();
            this.dgvMyAppointments = new System.Windows.Forms.DataGridView();
            this.btnBackToMain = new System.Windows.Forms.Button();
            this.lblStatusMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyAppointments)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(135, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(545, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Здесь вы можете прослеживать свои записи";
            // 
            // dgvMyAppointments
            // 
            this.dgvMyAppointments.BackgroundColor = System.Drawing.Color.MistyRose;
            this.dgvMyAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyAppointments.Location = new System.Drawing.Point(155, 98);
            this.dgvMyAppointments.Name = "dgvMyAppointments";
            this.dgvMyAppointments.RowHeadersWidth = 51;
            this.dgvMyAppointments.RowTemplate.Height = 24;
            this.dgvMyAppointments.Size = new System.Drawing.Size(502, 241);
            this.dgvMyAppointments.TabIndex = 1;
            // 
            // btnBackToMain
            // 
            this.btnBackToMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBackToMain.Location = new System.Drawing.Point(12, 420);
            this.btnBackToMain.Name = "btnBackToMain";
            this.btnBackToMain.Size = new System.Drawing.Size(300, 35);
            this.btnBackToMain.TabIndex = 2;
            this.btnBackToMain.Text = "<<Назад в кабинет";
            this.btnBackToMain.UseVisualStyleBackColor = true;
            this.btnBackToMain.Click += new System.EventHandler(this.btnBackToMain_Click);
            // 
            // lblStatusMessage
            // 
            this.lblStatusMessage.AutoSize = true;
            this.lblStatusMessage.Location = new System.Drawing.Point(243, 342);
            this.lblStatusMessage.Name = "lblStatusMessage";
            this.lblStatusMessage.Size = new System.Drawing.Size(0, 16);
            this.lblStatusMessage.TabIndex = 3;
            // 
            // MyAppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightPink;
            this.ClientSize = new System.Drawing.Size(844, 503);
            this.Controls.Add(this.lblStatusMessage);
            this.Controls.Add(this.btnBackToMain);
            this.Controls.Add(this.dgvMyAppointments);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MyAppointmentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Мои записи";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvMyAppointments;
        private System.Windows.Forms.Button btnBackToMain;
        private System.Windows.Forms.Label lblStatusMessage;
    }
}