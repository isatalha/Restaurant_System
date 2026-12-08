namespace Restorant_Management
{
    partial class userCart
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
            pictureShow = new PictureBox();
            lblName = new Label();
            lblPrice = new Label();
            lblQuantitiy = new Label();
            btnPlus = new Button();
            btnMinus = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureShow).BeginInit();
            SuspendLayout();
            // 
            // pictureShow
            // 
            pictureShow.BackColor = Color.FromArgb(234, 230, 223);
            pictureShow.BorderStyle = BorderStyle.FixedSingle;
            pictureShow.Location = new Point(8, 10);
            pictureShow.Name = "pictureShow";
            pictureShow.Size = new Size(46, 46);
            pictureShow.SizeMode = PictureBoxSizeMode.Zoom;
            pictureShow.TabIndex = 0;
            pictureShow.TabStop = false;
            pictureShow.Click += picture_Click;
            // 
            // lblName
            // 
            lblName.BackColor = Color.White;
            lblName.ForeColor = Color.FromArgb(20, 20, 20);
            lblName.Location = new Point(60, 8);
            lblName.Name = "lblName";
            lblName.Size = new Size(104, 50);
            lblName.TabIndex = 1;
            lblName.Text = "urunun adi";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPrice
            // 
            lblPrice.BackColor = Color.White;
            lblPrice.ForeColor = Color.FromArgb(217, 56, 30);
            lblPrice.Location = new Point(276, 17);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(74, 34);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "50,00 ₺";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblQuantitiy
            // 
            lblQuantitiy.BackColor = Color.FromArgb(234, 230, 223);
            lblQuantitiy.ForeColor = Color.FromArgb(20, 20, 20);
            lblQuantitiy.Location = new Point(204, 17);
            lblQuantitiy.Name = "lblQuantitiy";
            lblQuantitiy.Size = new Size(34, 34);
            lblQuantitiy.TabIndex = 3;
            lblQuantitiy.Text = "5x";
            lblQuantitiy.TextAlign = ContentAlignment.MiddleCenter;
            lblQuantitiy.Click += lblQuantitiy_Click;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.FromArgb(226, 221, 213);
            btnPlus.FlatStyle = FlatStyle.Flat;
            btnPlus.ForeColor = Color.FromArgb(20, 20, 20);
            btnPlus.Location = new Point(240, 17);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(34, 34);
            btnPlus.TabIndex = 4;
            btnPlus.Text = "+1";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.FromArgb(226, 221, 213);
            btnMinus.FlatStyle = FlatStyle.Flat;
            btnMinus.ForeColor = Color.FromArgb(20, 20, 20);
            btnMinus.Location = new Point(168, 17);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(34, 34);
            btnMinus.TabIndex = 5;
            btnMinus.Text = "-1";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += btnMinus_Click;
            // 
            // userCart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnMinus);
            Controls.Add(btnPlus);
            Controls.Add(lblQuantitiy);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Controls.Add(pictureShow);
            Name = "userCart";
            Size = new Size(360, 68);
            ((System.ComponentModel.ISupportInitialize)pictureShow).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureShow;
        private Label lblName;
        private Label lblPrice;
        private Label lblQuantitiy;
        private Button btnPlus;
        private Button btnMinus;
    }
}
