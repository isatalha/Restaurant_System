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
            userName.Location = new Point(258, 72);
            userName.Name = "userName";
            userName.PlaceholderText = "Kullanici Adi";
            userName.Size = new Size(125, 27);
            userName.TabIndex = 0;
            // 
            // password
            // 
            password.AcceptsTab = true;
            password.Location = new Point(258, 114);
            password.Name = "password";
            password.PlaceholderText = "Sifre";
            password.Size = new Size(125, 27);
            password.TabIndex = 1;
            password.UseSystemPasswordChar = true;
            // 
            // login
            // 
            login.Location = new Point(258, 164);
            login.Name = "login";
            login.Size = new Size(125, 26);
            login.TabIndex = 2;
            login.Text = "Giris Yap";
            login.UseVisualStyleBackColor = true;
            login.Click += login_Click;
            // 
            // passwordReset
            // 
            passwordReset.Location = new Point(258, 196);
            passwordReset.Name = "passwordReset";
            passwordReset.Size = new Size(125, 29);
            passwordReset.TabIndex = 3;
            passwordReset.Text = "Sifremi Unuttum";
            passwordReset.UseVisualStyleBackColor = true;
            passwordReset.Click += passwordReset_Click;
            // 
            // btnGuest
            // 
            btnGuest.Location = new Point(258, 271);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(125, 29);
            btnGuest.TabIndex = 4;
            btnGuest.Text = "Misafir Girisi";
            btnGuest.UseVisualStyleBackColor = true;
            btnGuest.Click += btnGuest_Click;
            // 
            // register
            // 
            register.Location = new Point(258, 231);
            register.Name = "register";
            register.Size = new Size(125, 29);
            register.TabIndex = 5;
            register.Text = "Kayit Ol";
            register.UseVisualStyleBackColor = true;
            register.Click += register_Click;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(920, 620);
            Controls.Add(register);
            Controls.Add(btnGuest);
            Controls.Add(passwordReset);
            Controls.Add(login);
            Controls.Add(password);
            Controls.Add(userName);
            Name = "loginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RESTORAN SISTEMI // GIRIS";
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
