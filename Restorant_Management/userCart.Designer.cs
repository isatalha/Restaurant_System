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
            picture = new PictureBox();
            lblName = new Label();
            lblPrice = new Label();
            lblQuantitiy = new Label();
            btnPlus = new Button();
            btnMinus = new Button();
            completeOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)picture).BeginInit();
            SuspendLayout();
            // 
            // picture
            // 
            picture.Location = new Point(10, 9);
            picture.Name = "picture";
            picture.Size = new Size(46, 46);
            picture.SizeMode = PictureBoxSizeMode.StretchImage;
            picture.TabIndex = 0;
            picture.TabStop = false;
            picture.Click += picture_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(62, 21);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 20);
            lblName.TabIndex = 1;
            lblName.Text = "urunun adi";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(263, 21);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(44, 20);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "50,00";
            // 
            // lblQuantitiy
            // 
            lblQuantitiy.AutoSize = true;
            lblQuantitiy.Location = new Point(224, 21);
            lblQuantitiy.Name = "lblQuantitiy";
            lblQuantitiy.Size = new Size(24, 20);
            lblQuantitiy.TabIndex = 3;
            lblQuantitiy.Text = "5x";
            lblQuantitiy.Click += lblQuantitiy_Click;
            // 
            // btnPlus
            // 
            btnPlus.Location = new Point(159, 2);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(37, 30);
            btnPlus.TabIndex = 4;
            btnPlus.Text = "+1";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnMinus
            // 
            btnMinus.Location = new Point(159, 33);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(37, 30);
            btnMinus.TabIndex = 5;
            btnMinus.Text = "-1";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += btnMinus_Click;
            // 
            // completeOrder
            // 
            completeOrder.Location = new Point(322, 17);
            completeOrder.Name = "completeOrder";
            completeOrder.Size = new Size(94, 29);
            completeOrder.TabIndex = 6;
            completeOrder.Text = "Siparisi Tamamla";
            completeOrder.UseVisualStyleBackColor = true;
            completeOrder.Click += completeOrder_Click;
            // 
            // userCart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(completeOrder);
            Controls.Add(btnMinus);
            Controls.Add(btnPlus);
            Controls.Add(lblQuantitiy);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Controls.Add(picture);
            Name = "userCart";
            Size = new Size(419, 65);
            ((System.ComponentModel.ISupportInitialize)picture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picture;
        private Label lblName;
        private Label lblPrice;
        private Label lblQuantitiy;
        private Button btnPlus;
        private Button btnMinus;
        private Button completeOrder;
    }
}
