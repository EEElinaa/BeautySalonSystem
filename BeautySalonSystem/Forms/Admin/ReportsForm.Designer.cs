namespace BeautySalonSystem.Forms.Admin
{
    partial class ReportsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsForm));
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.dgvCompletedServices = new System.Windows.Forms.DataGridView();
            this.btnBackReports = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompletedServices)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(264, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(292, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Общая выручка салона:";
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(348, 70);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(0, 16);
            this.lblTotalRevenue.TabIndex = 1;
            // 
            // dgvCompletedServices
            // 
            this.dgvCompletedServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompletedServices.GridColor = System.Drawing.Color.Pink;
            this.dgvCompletedServices.Location = new System.Drawing.Point(118, 135);
            this.dgvCompletedServices.Name = "dgvCompletedServices";
            this.dgvCompletedServices.RowHeadersWidth = 51;
            this.dgvCompletedServices.RowTemplate.Height = 24;
            this.dgvCompletedServices.Size = new System.Drawing.Size(597, 244);
            this.dgvCompletedServices.TabIndex = 2;
            // 
            // btnBackReports
            // 
            this.btnBackReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBackReports.Location = new System.Drawing.Point(12, 459);
            this.btnBackReports.Name = "btnBackReports";
            this.btnBackReports.Size = new System.Drawing.Size(127, 38);
            this.btnBackReports.TabIndex = 3;
            this.btnBackReports.Text = "<<назад";
            this.btnBackReports.UseVisualStyleBackColor = true;
            this.btnBackReports.Click += new System.EventHandler(this.btnBackReports_Click_1);
            // 
            // btnRefresh
            // 
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRefresh.Location = new System.Drawing.Point(338, 399);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(138, 63);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Обновить данные";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(879, 537);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnBackReports);
            this.Controls.Add(this.dgvCompletedServices);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Статистика финансов салона";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompletedServices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.DataGridView dgvCompletedServices;
        private System.Windows.Forms.Button btnBackReports;
        private System.Windows.Forms.Button btnRefresh;
    }
}