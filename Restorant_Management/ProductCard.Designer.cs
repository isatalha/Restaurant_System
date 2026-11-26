namespace Restorant_Management
{
    partial class ProductCard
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
            lblName = new Label();
            lblPrice = new Label();
            btnAdd = new Button();
            productPicture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)productPicture).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(96, 89);
            lblName.Name = "lblName";
            lblName.Size = new Size(96, 38);
            lblName.TabIndex = 0;
            lblName.Text = "label1";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrice.Location = new Point(98, 137);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(96, 38);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "label1";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(69, 213);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(145, 40);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Sepete Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // productPicture
            // 
            productPicture.Location = new Point(115, 40);
            productPicture.Name = "productPicture";
            productPicture.Size = new Size(46, 46);
            productPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            productPicture.TabIndex = 4;
            productPicture.TabStop = false;
            productPicture.Click += productPicture_Click;
            // 
            // ProductCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(productPicture);
            Controls.Add(btnAdd);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Name = "ProductCard";
            Size = new Size(300, 300);
            Load += ProductCard_Load;
            ((System.ComponentModel.ISupportInitialize)productPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblPrice;
        private Button btnAdd;
        private PictureBox productPicture;
    }
}
