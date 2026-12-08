namespace Restorant_Management
{
    partial class loginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            userName = new TextBox();
            password = new TextBox();
            login = new Button();
            passwordReset = new Button();
            btnGuest = new Button();
            register = new Button();
            SuspendLayout();
            // 
            // userName
            // 
            userName.AcceptsTab = true;
            userName.BackColor = Color.White;
            userName.BorderStyle = BorderStyle.FixedSingle;
            userName.ForeColor = Color.FromArgb(20, 20, 20);
            userName.Location = new Point(250, 92);
            userName.Name = "userName";
            userName.PlaceholderText = "Kullanici Adi";
            userName.Size = new Size(300, 27);
            userName.TabIndex = 0;
            // 
            // password
            // 
            password.AcceptsTab = true;
            password.BackColor = Color.White;
            password.BorderStyle = BorderStyle.FixedSingle;
            password.ForeColor = Color.FromArgb(20, 20, 20);
            password.Location = new Point(250, 133);
            password.Name = "password";
            password.PlaceholderText = "Sifre";
            password.Size = new Size(300, 27);
            password.TabIndex = 1;
            password.UseSystemPasswordChar = true;
            // 
            // login
            // 
            login.BackColor = Color.FromArgb(217, 56, 30);
            login.FlatStyle = FlatStyle.Flat;
            login.ForeColor = Color.White;
            login.Location = new Point(250, 178);
            login.Name = "login";
            login.Size = new Size(300, 42);
            login.TabIndex = 2;
            login.Text = "Giris Yap";
            login.UseVisualStyleBackColor = false;
            login.Click += login_Click;
            // 
            // passwordReset
            // 
            passwordReset.BackColor = Color.FromArgb(226, 221, 213);
            passwordReset.FlatStyle = FlatStyle.Flat;
            passwordReset.ForeColor = Color.FromArgb(20, 20, 20);
            passwordReset.Location = new Point(250, 278);
            passwordReset.Name = "passwordReset";
            passwordReset.Size = new Size(300, 36);
            passwordReset.TabIndex = 3;
            passwordReset.Text = "Sifremi Unuttum";
            passwordReset.UseVisualStyleBackColor = false;
            passwordReset.Click += passwordReset_Click;
            // 
            // btnGuest
            // 
            btnGuest.BackColor = Color.FromArgb(226, 221, 213);
            btnGuest.FlatStyle = FlatStyle.Flat;
            btnGuest.ForeColor = Color.FromArgb(20, 20, 20);
            btnGuest.Location = new Point(250, 324);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(300, 36);
            btnGuest.TabIndex = 4;
            btnGuest.Text = "Misafir Girisi";
            btnGuest.UseVisualStyleBackColor = false;
            btnGuest.Click += btnGuest_Click;
            // 
            // register
            // 
            register.BackColor = Color.FromArgb(226, 221, 213);
            register.FlatStyle = FlatStyle.Flat;
            register.ForeColor = Color.FromArgb(20, 20, 20);
            register.Location = new Point(250, 232);
            register.Name = "register";
            register.Size = new Size(300, 36);
            register.TabIndex = 5;
            register.Text = "Kayit Ol";
            register.UseVisualStyleBackColor = false;
            register.Click += register_Click;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(800, 450);
            Controls.Add(register);
            Controls.Add(btnGuest);
            Controls.Add(passwordReset);
            Controls.Add(login);
            Controls.Add(password);
            Controls.Add(userName);
            Name = "loginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restoran Yonetim - Giris";
            Load += loginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox userName;
        private TextBox password;
        private Button login;
        private Button passwordReset;
        private Button btnGuest;
        private Button register;
    }
}
