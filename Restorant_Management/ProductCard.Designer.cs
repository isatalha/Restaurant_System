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
            lblName.BackColor = Color.White;
            lblName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(20, 20, 20);
            lblName.Location = new Point(16, 164);
            lblName.Name = "lblName";
            lblName.Size = new Size(268, 34);
            lblName.TabIndex = 0;
            lblName.Text = "Urun Adi";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPrice
            // 
            lblPrice.BackColor = Color.White;
            lblPrice.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrice.ForeColor = Color.FromArgb(217, 56, 30);
            lblPrice.Location = new Point(16, 200);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(268, 32);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "0,00 ₺";
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(226, 221, 213);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Consolas", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.FromArgb(20, 20, 20);
            btnAdd.Location = new Point(20, 242);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(260, 42);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Sepete Ekle";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // productPicture
            // 
            productPicture.BackColor = Color.FromArgb(234, 230, 223);
            productPicture.BorderStyle = BorderStyle.FixedSingle;
            productPicture.Location = new Point(20, 16);
            productPicture.Name = "productPicture";
            productPicture.Size = new Size(260, 134);
            productPicture.SizeMode = PictureBoxSizeMode.Zoom;
            productPicture.TabIndex = 4;
            productPicture.TabStop = false;
            productPicture.Click += productPicture_Click;
            // 
            // ProductCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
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
