namespace BeautySalonSystem.Forms.Master
{
    partial class MasterSelectForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MasterSelectForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbMasterSelect = new System.Windows.Forms.ComboBox();
            this.txtMasterPassword = new System.Windows.Forms.TextBox();
            this.btnMasterLogin = new System.Windows.Forms.Button();
            this.btnBackMaster = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Thistle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(238, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Вход в панель мастера";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(108, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(330, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Выберите себя из списка:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(108, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Введите пароль:";
            // 
            // cmbMasterSelect
            // 
            this.cmbMasterSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMasterSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbMasterSelect.FormattingEnabled = true;
            this.cmbMasterSelect.Location = new System.Drawing.Point(513, 116);
            this.cmbMasterSelect.Name = "cmbMasterSelect";
            this.cmbMasterSelect.Size = new System.Drawing.Size(213, 33);
            this.cmbMasterSelect.TabIndex = 3;
            // 
            // txtMasterPassword
            // 
            this.txtMasterPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtMasterPassword.Location = new System.Drawing.Point(513, 167);
            this.txtMasterPassword.Name = "txtMasterPassword";
            this.txtMasterPassword.Size = new System.Drawing.Size(131, 30);
            this.txtMasterPassword.TabIndex = 4;
            this.txtMasterPassword.UseSystemPasswordChar = true;
            // 
            // btnMasterLogin
            // 
            this.btnMasterLogin.BackColor = System.Drawing.Color.Pink;
            this.btnMasterLogin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMasterLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMasterLogin.Location = new System.Drawing.Point(93, 259);
            this.btnMasterLogin.Name = "btnMasterLogin";
            this.btnMasterLogin.Size = new System.Drawing.Size(98, 39);
            this.btnMasterLogin.TabIndex = 5;
            this.btnMasterLogin.Text = "Войти";
            this.btnMasterLogin.UseVisualStyleBackColor = false;
            this.btnMasterLogin.Click += new System.EventHandler(this.btnMasterLogin_Click);
            // 
            // btnBackMaster
            // 
            this.btnBackMaster.BackColor = System.Drawing.Color.Pink;
            this.btnBackMaster.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBackMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBackMaster.Location = new System.Drawing.Point(21, 369);
            this.btnBackMaster.Name = "btnBackMaster";
            this.btnBackMaster.Size = new System.Drawing.Size(150, 32);
            this.btnBackMaster.TabIndex = 6;
            this.btnBackMaster.Text = "<< Назад";
            this.btnBackMaster.UseVisualStyleBackColor = false;
            this.btnBackMaster.Click += new System.EventHandler(this.btnBackMaster_Click);
            // 
            // MasterSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBackMaster);
            this.Controls.Add(this.btnMasterLogin);
            this.Controls.Add(this.txtMasterPassword);
            this.Controls.Add(this.cmbMasterSelect);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MasterSelectForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Панель входа для мастера";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbMasterSelect;
        private System.Windows.Forms.TextBox txtMasterPassword;
        private System.Windows.Forms.Button btnMasterLogin;
        private System.Windows.Forms.Button btnBackMaster;
    }
}