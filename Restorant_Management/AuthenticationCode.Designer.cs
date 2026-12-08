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
            authKey.Location = new Point(57, 65);
            authKey.Name = "authKey";
            authKey.PlaceholderText = "Dogrulama Kodu";
            authKey.Size = new Size(125, 27);
            authKey.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(69, 108);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "DOGRULA";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // AuthenticationCode
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(560, 360);
            Controls.Add(button1);
            Controls.Add(authKey);
            Name = "AuthenticationCode";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RESTORAN SISTEMI // DOGRULAMA";
            Load += AuthenticationCode_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox authKey;
        private Button button1;
    }
}
