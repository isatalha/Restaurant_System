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
            foodName.BackColor = Color.White;
            foodName.BorderStyle = BorderStyle.FixedSingle;
            foodName.ForeColor = Color.FromArgb(20, 20, 20);
            foodName.Location = new Point(250, 90);
            foodName.Name = "foodName";
            foodName.PlaceholderText = "Urunun Adi";
            foodName.Size = new Size(300, 27);
            foodName.TabIndex = 0;
            // 
            // foodPrice
            // 
            foodPrice.BackColor = Color.White;
            foodPrice.BorderStyle = BorderStyle.FixedSingle;
            foodPrice.ForeColor = Color.FromArgb(20, 20, 20);
            foodPrice.Location = new Point(250, 132);
            foodPrice.Name = "foodPrice";
            foodPrice.PlaceholderText = "Urunun Fiyati";
            foodPrice.Size = new Size(300, 27);
            foodPrice.TabIndex = 1;
            foodPrice.TextChanged += foodPrice_TextChanged;
            // 
            // type
            // 
            type.BackColor = Color.White;
            type.FlatStyle = FlatStyle.Flat;
            type.ForeColor = Color.FromArgb(20, 20, 20);
            type.FormattingEnabled = true;
            type.Items.AddRange(new object[] { "yiyecek", "icecek", "tatli" });
            type.Location = new Point(250, 174);
            type.Name = "type";
            type.Size = new Size(300, 28);
            type.TabIndex = 3;
            type.Text = "Kategori Seciniz";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.ForeColor = Color.FromArgb(20, 20, 20);
            textBox1.Location = new Point(250, 217);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Urun Kodu";
            textBox1.Size = new Size(300, 27);
            textBox1.TabIndex = 4;
            // 
            // addProd
            // 
            addProd.BackColor = Color.FromArgb(217, 56, 30);
            addProd.FlatStyle = FlatStyle.Flat;
            addProd.ForeColor = Color.White;
            addProd.Location = new Point(250, 314);
            addProd.Name = "addProd";
            addProd.Size = new Size(300, 42);
            addProd.TabIndex = 5;
            addProd.Text = "Urun Ekle";
            addProd.UseVisualStyleBackColor = false;
            addProd.Click += addProd_Click;
            // 
            // addPicture
            // 
            addPicture.BackColor = Color.FromArgb(226, 221, 213);
            addPicture.FlatStyle = FlatStyle.Flat;
            addPicture.ForeColor = Color.FromArgb(20, 20, 20);
            addPicture.Location = new Point(250, 262);
            addPicture.Name = "addPicture";
            addPicture.Size = new Size(300, 38);
            addPicture.TabIndex = 6;
            addPicture.Text = "Resim Sec";
            addPicture.UseVisualStyleBackColor = false;
            addPicture.Click += addPicture_Click;
            // 
            // addProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(800, 450);
            Controls.Add(addPicture);
            Controls.Add(addProd);
            Controls.Add(textBox1);
            Controls.Add(type);
            Controls.Add(foodPrice);
            Controls.Add(foodName);
            Name = "addProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Urun Ekle";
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