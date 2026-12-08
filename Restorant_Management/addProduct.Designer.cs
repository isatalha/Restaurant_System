namespace Restorant_Management
{
    partial class addProduct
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
            foodName = new TextBox();
            foodPrice = new TextBox();
            type = new ComboBox();
            textBox1 = new TextBox();
            addProd = new Button();
            addPicture = new Button();
            SuspendLayout();
            // 
            // foodName
            // 
            foodName.Location = new Point(143, 68);
            foodName.Name = "foodName";
            foodName.PlaceholderText = "Urunun Adi";
            foodName.Size = new Size(154, 27);
            foodName.TabIndex = 0;
            // 
            // foodPrice
            // 
            foodPrice.Location = new Point(143, 101);
            foodPrice.Name = "foodPrice";
            foodPrice.PlaceholderText = "Urunun Fiyati";
            foodPrice.Size = new Size(154, 27);
            foodPrice.TabIndex = 1;
            foodPrice.TextChanged += foodPrice_TextChanged;
            // 
            // type
            // 
            type.FormattingEnabled = true;
            type.Items.AddRange(new object[] { "yiyecek", "icecek", "tatli" });
            type.Location = new Point(143, 134);
            type.Name = "type";
            type.Size = new Size(154, 28);
            type.TabIndex = 3;
            type.Text = "Kategori Seciniz";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(143, 168);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Urun Kodu";
            textBox1.Size = new Size(154, 27);
            textBox1.TabIndex = 4;
            // 
            // addProd
            // 
            addProd.Location = new Point(143, 210);
            addProd.Name = "addProd";
            addProd.Size = new Size(154, 30);
            addProd.TabIndex = 5;
            addProd.Text = "Urun Ekle";
            addProd.UseVisualStyleBackColor = true;
            addProd.Click += addProd_Click;
            // 
            // addPicture
            // 
            addPicture.Location = new Point(171, 246);
            addPicture.Name = "addPicture";
            addPicture.Size = new Size(94, 29);
            addPicture.TabIndex = 6;
            addPicture.Text = "GORSEL SEC";
            addPicture.UseVisualStyleBackColor = true;
            addPicture.Click += addPicture_Click;
            // 
            // addProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(920, 620);
            Controls.Add(addPicture);
            Controls.Add(addProd);
            Controls.Add(textBox1);
            Controls.Add(type);
            Controls.Add(foodPrice);
            Controls.Add(foodName);
            Name = "addProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RESTORAN SISTEMI // URUN EKLE";
            Load += addProduct_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox foodName;
        private TextBox foodPrice;
        private ComboBox type;
        private TextBox textBox1;
        private Button addProd;
        private Button addPicture;
    }
}