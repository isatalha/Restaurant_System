namespace Restorant_Management
{
    partial class resetPassword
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
            rstEmail = new TextBox();
            btnResetPsw = new Button();
            txtCode = new TextBox();
            btnCheckCode = new Button();
            txtNewPsw = new TextBox();
            btnChangePsw = new Button();
            txtNewPsw2 = new TextBox();
            SuspendLayout();
            // 
            // rstEmail
            // 
            rstEmail.Location = new Point(243, 63);
            rstEmail.Name = "rstEmail";
            rstEmail.PlaceholderText = "Email Adresinizi Giriniz";
            rstEmail.Size = new Size(188, 27);
            rstEmail.TabIndex = 0;
            // 
            // btnResetPsw
            // 
            btnResetPsw.Location = new Point(283, 108);
            btnResetPsw.Name = "btnResetPsw";
            btnResetPsw.Size = new Size(94, 29);
            btnResetPsw.TabIndex = 1;
            btnResetPsw.Text = "Kod Gonder";
            btnResetPsw.UseVisualStyleBackColor = true;
            btnResetPsw.Click += btnResetPsw_Click;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(265, 164);
            txtCode.Name = "txtCode";
            txtCode.PlaceholderText = "Kodu Giriniz";
            txtCode.Size = new Size(125, 27);
            txtCode.TabIndex = 2;
            // 
            // btnCheckCode
            // 
            btnCheckCode.Location = new Point(283, 212);
            btnCheckCode.Name = "btnCheckCode";
            btnCheckCode.Size = new Size(94, 29);
            btnCheckCode.TabIndex = 3;
            btnCheckCode.Text = "dogrula";
            btnCheckCode.UseVisualStyleBackColor = true;
            btnCheckCode.Click += btnCheckCode_Click;
            // 
            // txtNewPsw
            // 
            txtNewPsw.Location = new Point(254, 259);
            txtNewPsw.Name = "txtNewPsw";
            txtNewPsw.PlaceholderText = "Yeni Sifrenizi Giriniz";
            txtNewPsw.Size = new Size(150, 27);
            txtNewPsw.TabIndex = 4;
            // 
            // btnChangePsw
            // 
            btnChangePsw.Location = new Point(283, 327);
            btnChangePsw.Name = "btnChangePsw";
            btnChangePsw.Size = new Size(94, 29);
            btnChangePsw.TabIndex = 5;
            btnChangePsw.Text = "onayla";
            btnChangePsw.UseVisualStyleBackColor = true;
            btnChangePsw.Click += btnChangePsw_Click;
            // 
            // txtNewPsw2
            // 
            txtNewPsw2.Location = new Point(254, 294);
            txtNewPsw2.Name = "txtNewPsw2";
            txtNewPsw2.PlaceholderText = "sifre tekrar";
            txtNewPsw2.Size = new Size(150, 27);
            txtNewPsw2.TabIndex = 6;
            // 
            // resetPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(920, 660);
            Controls.Add(txtNewPsw2);
            Controls.Add(btnChangePsw);
            Controls.Add(txtNewPsw);
            Controls.Add(btnCheckCode);
            Controls.Add(txtCode);
            Controls.Add(btnResetPsw);
            Controls.Add(rstEmail);
            Name = "resetPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RESTORAN SISTEMI // SIFRE SIFIRLAMA";
            Load += resetPassword_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox rstEmail;
        private Button btnResetPsw;
        private TextBox txtCode;
        private Button btnCheckCode;
        private TextBox txtNewPsw;
        private Button btnChangePsw;
        private TextBox txtNewPsw2;
    }
}