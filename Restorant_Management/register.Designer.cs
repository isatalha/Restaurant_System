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
            username.BackColor = Color.White;
            username.BorderStyle = BorderStyle.FixedSingle;
            username.ForeColor = Color.FromArgb(20, 20, 20);
            username.Location = new Point(250, 92);
            username.Name = "username";
            username.PlaceholderText = "Kullanici Adi";
            username.Size = new Size(300, 27);
            username.TabIndex = 0;
            // 
            // password
            // 
            password.BackColor = Color.White;
            password.BorderStyle = BorderStyle.FixedSingle;
            password.ForeColor = Color.FromArgb(20, 20, 20);
            password.Location = new Point(250, 134);
            password.Name = "password";
            password.PlaceholderText = "Sifre";
            password.Size = new Size(300, 27);
            password.TabIndex = 1;
            // 
            // access
            // 
            access.BackColor = Color.White;
            access.FlatStyle = FlatStyle.Flat;
            access.ForeColor = Color.FromArgb(20, 20, 20);
            access.FormattingEnabled = true;
            access.Items.AddRange(new object[] { "yonetici", "calisan", "musteri" });
            access.Location = new Point(250, 218);
            access.Name = "access";
            access.Size = new Size(300, 28);
            access.TabIndex = 2;
            access.Text = "yetki seciniz";
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.FromArgb(217, 56, 30);
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.ForeColor = Color.White;
            registerButton.Location = new Point(250, 270);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(300, 42);
            registerButton.TabIndex = 3;
            registerButton.Text = "Kayit Et";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // maill
            // 
            maill.BackColor = Color.White;
            maill.BorderStyle = BorderStyle.FixedSingle;
            maill.ForeColor = Color.FromArgb(20, 20, 20);
            maill.Location = new Point(250, 176);
            maill.Name = "maill";
            maill.PlaceholderText = "Mail";
            maill.Size = new Size(300, 27);
            maill.TabIndex = 4;
            // 
            // register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(800, 450);
            Controls.Add(maill);
            Controls.Add(registerButton);
            Controls.Add(access);
            Controls.Add(password);
            Controls.Add(username);
            Name = "register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kayit Ol";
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