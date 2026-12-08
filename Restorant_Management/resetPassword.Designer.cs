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
            rstEmail.BackColor = Color.White;
            rstEmail.BorderStyle = BorderStyle.FixedSingle;
            rstEmail.ForeColor = Color.FromArgb(20, 20, 20);
            rstEmail.Location = new Point(250, 78);
            rstEmail.Name = "rstEmail";
            rstEmail.PlaceholderText = "Email Adresinizi Giriniz";
            rstEmail.Size = new Size(300, 27);
            rstEmail.TabIndex = 0;
            // 
            // btnResetPsw
            // 
            btnResetPsw.BackColor = Color.FromArgb(226, 221, 213);
            btnResetPsw.FlatStyle = FlatStyle.Flat;
            btnResetPsw.ForeColor = Color.FromArgb(20, 20, 20);
            btnResetPsw.Location = new Point(250, 117);
            btnResetPsw.Name = "btnResetPsw";
            btnResetPsw.Size = new Size(300, 36);
            btnResetPsw.TabIndex = 1;
            btnResetPsw.Text = "Kod Gonder";
            btnResetPsw.UseVisualStyleBackColor = false;
            btnResetPsw.Click += btnResetPsw_Click;
            // 
            // txtCode
            // 
            txtCode.BackColor = Color.White;
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.ForeColor = Color.FromArgb(20, 20, 20);
            txtCode.Location = new Point(250, 171);
            txtCode.Name = "txtCode";
            txtCode.PlaceholderText = "Kodu Giriniz";
            txtCode.Size = new Size(300, 27);
            txtCode.TabIndex = 2;
            // 
            // btnCheckCode
            // 
            btnCheckCode.BackColor = Color.FromArgb(226, 221, 213);
            btnCheckCode.FlatStyle = FlatStyle.Flat;
            btnCheckCode.ForeColor = Color.FromArgb(20, 20, 20);
            btnCheckCode.Location = new Point(250, 210);
            btnCheckCode.Name = "btnCheckCode";
            btnCheckCode.Size = new Size(300, 36);
            btnCheckCode.TabIndex = 3;
            btnCheckCode.Text = "Dogrula";
            btnCheckCode.UseVisualStyleBackColor = false;
            btnCheckCode.Click += btnCheckCode_Click;
            // 
            // txtNewPsw
            // 
            txtNewPsw.BackColor = Color.White;
            txtNewPsw.BorderStyle = BorderStyle.FixedSingle;
            txtNewPsw.ForeColor = Color.FromArgb(20, 20, 20);
            txtNewPsw.Location = new Point(250, 264);
            txtNewPsw.Name = "txtNewPsw";
            txtNewPsw.PlaceholderText = "Yeni Sifrenizi Giriniz";
            txtNewPsw.Size = new Size(300, 27);
            txtNewPsw.TabIndex = 4;
            // 
            // btnChangePsw
            // 
            btnChangePsw.BackColor = Color.FromArgb(217, 56, 30);
            btnChangePsw.FlatStyle = FlatStyle.Flat;
            btnChangePsw.ForeColor = Color.White;
            btnChangePsw.Location = new Point(250, 344);
            btnChangePsw.Name = "btnChangePsw";
            btnChangePsw.Size = new Size(300, 40);
            btnChangePsw.TabIndex = 5;
            btnChangePsw.Text = "Onayla";
            btnChangePsw.UseVisualStyleBackColor = false;
            btnChangePsw.Click += btnChangePsw_Click;
            // 
            // txtNewPsw2
            // 
            txtNewPsw2.BackColor = Color.White;
            txtNewPsw2.BorderStyle = BorderStyle.FixedSingle;
            txtNewPsw2.ForeColor = Color.FromArgb(20, 20, 20);
            txtNewPsw2.Location = new Point(250, 303);
            txtNewPsw2.Name = "txtNewPsw2";
            txtNewPsw2.PlaceholderText = "Sifre Tekrar";
            txtNewPsw2.Size = new Size(300, 27);
            txtNewPsw2.TabIndex = 6;
            // 
            // resetPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(800, 450);
            Controls.Add(txtNewPsw2);
            Controls.Add(btnChangePsw);
            Controls.Add(txtNewPsw);
            Controls.Add(btnCheckCode);
            Controls.Add(txtCode);
            Controls.Add(btnResetPsw);
            Controls.Add(rstEmail);
            Name = "resetPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sifre Sifirlama";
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