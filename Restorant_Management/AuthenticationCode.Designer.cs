namespace Restorant_Management
{
    partial class AuthenticationCode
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            authKey = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // authKey
            // 
            authKey.BackColor = Color.White;
            authKey.BorderStyle = BorderStyle.FixedSingle;
            authKey.ForeColor = Color.FromArgb(20, 20, 20);
            authKey.Location = new Point(40, 88);
            authKey.Name = "authKey";
            authKey.PlaceholderText = "Dogrulama Kodu";
            authKey.Size = new Size(280, 27);
            authKey.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(217, 56, 30);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(40, 134);
            button1.Name = "button1";
            button1.Size = new Size(280, 40);
            button1.TabIndex = 1;
            button1.Text = "Dogrula";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AuthenticationCode
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(360, 240);
            Controls.Add(button1);
            Controls.Add(authKey);
            Name = "AuthenticationCode";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dogrulama Kodu";
            Load += AuthenticationCode_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox authKey;
        private Button button1;
    }
}
