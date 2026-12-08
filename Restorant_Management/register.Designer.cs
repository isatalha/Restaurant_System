namespace Restorant_Management
{
    partial class register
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
            username = new TextBox();
            password = new TextBox();
            access = new ComboBox();
            registerButton = new Button();
            maill = new TextBox();
            SuspendLayout();
            // 
            // username
            // 
            username.Location = new Point(265, 77);
            username.Name = "username";
            username.PlaceholderText = "Kullanici Adi";
            username.Size = new Size(151, 27);
            username.TabIndex = 0;
            // 
            // password
            // 
            password.Location = new Point(265, 110);
            password.Name = "password";
            password.PlaceholderText = "Sifre";
            password.Size = new Size(151, 27);
            password.TabIndex = 1;
            // 
            // access
            // 
            access.FormattingEnabled = true;
            access.Items.AddRange(new object[] { "yonetici", "calisan", "musteri" });
            access.Location = new Point(265, 198);
            access.Name = "access";
            access.Size = new Size(151, 28);
            access.TabIndex = 2;
            access.Text = "yetki seciniz";
            // 
            // registerButton
            // 
            registerButton.Location = new Point(286, 241);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(94, 29);
            registerButton.TabIndex = 3;
            registerButton.Text = "Kayit Et";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            // 
            // maill
            // 
            maill.Location = new Point(265, 149);
            maill.Name = "maill";
            maill.PlaceholderText = "Mail";
            maill.Size = new Size(151, 27);
            maill.TabIndex = 4;
            // 
            // register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(920, 620);
            Controls.Add(maill);
            Controls.Add(registerButton);
            Controls.Add(access);
            Controls.Add(password);
            Controls.Add(username);
            Name = "register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RESTORAN SISTEMI // KAYIT";
            Load += register_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox username;
        private TextBox password;
        private ComboBox access;
        private Button registerButton;
        private TextBox maill;
    }
}