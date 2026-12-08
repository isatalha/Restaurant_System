namespace Restorant_Management
{
    partial class homeScreen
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
            products = new FlowLayoutPanel();
            addProduct = new Button();
            cart = new FlowLayoutPanel();
            lblTotPrice = new Label();
            btnConfirmOrder = new Button();
            label1 = new Label();
            lblUser = new Label();
            adminPanel = new Button();
            tableNo = new NumericUpDown();
            getAll = new Button();
            getFoods = new Button();
            getDeserts = new Button();
            getBvg = new Button();
            ((System.ComponentModel.ISupportInitialize)tableNo).BeginInit();
            SuspendLayout();
            // 
            // products
            // 
            products.AutoScroll = true;
            products.BackColor = Color.FromArgb(234, 230, 223);
            products.BorderStyle = BorderStyle.FixedSingle;
            products.Location = new Point(20, 114);
            products.Name = "products";
            products.Size = new Size(1036, 696);
            products.TabIndex = 0;
            products.Paint += products_Paint;
            // 
            // addProduct
            // 
            addProduct.BackColor = Color.FromArgb(226, 221, 213);
            addProduct.FlatStyle = FlatStyle.Flat;
            addProduct.ForeColor = Color.FromArgb(20, 20, 20);
            addProduct.Location = new Point(1080, 610);
            addProduct.Name = "addProduct";
            addProduct.Size = new Size(404, 46);
            addProduct.TabIndex = 1;
            addProduct.Text = "Urun Ekle";
            addProduct.UseVisualStyleBackColor = false;
            addProduct.Click += addProduct_Click;
            // 
            // cart
            // 
            cart.AutoScroll = true;
            cart.BackColor = Color.White;
            cart.BorderStyle = BorderStyle.FixedSingle;
            cart.FlowDirection = FlowDirection.TopDown;
            cart.Location = new Point(1080, 64);
            cart.Name = "cart";
            cart.Size = new Size(404, 360);
            cart.TabIndex = 2;
            cart.WrapContents = false;
            cart.Paint += cart_Paint;
            // 
            // lblTotPrice
            // 
            lblTotPrice.ForeColor = Color.FromArgb(217, 56, 30);
            lblTotPrice.Location = new Point(1264, 442);
            lblTotPrice.Name = "lblTotPrice";
            lblTotPrice.Size = new Size(220, 32);
            lblTotPrice.TabIndex = 3;
            lblTotPrice.Text = "0,00 ₺";
            lblTotPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnConfirmOrder
            // 
            btnConfirmOrder.BackColor = Color.FromArgb(217, 56, 30);
            btnConfirmOrder.FlatStyle = FlatStyle.Flat;
            btnConfirmOrder.ForeColor = Color.White;
            btnConfirmOrder.Location = new Point(1080, 488);
            btnConfirmOrder.Name = "btnConfirmOrder";
            btnConfirmOrder.Size = new Size(404, 48);
            btnConfirmOrder.TabIndex = 4;
            btnConfirmOrder.Text = "Siparisi Gonder";
            btnConfirmOrder.UseVisualStyleBackColor = false;
            btnConfirmOrder.Click += btnConfirmOrder_Click;
            // 
            // label1
            // 
            label1.ForeColor = Color.FromArgb(87, 84, 78);
            label1.Location = new Point(1180, 442);
            label1.Name = "label1";
            label1.Size = new Size(80, 32);
            label1.TabIndex = 5;
            label1.Text = "Tutar :";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            lblUser.BackColor = Color.FromArgb(234, 230, 223);
            lblUser.ForeColor = Color.FromArgb(20, 20, 20);
            lblUser.Location = new Point(1080, 560);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(404, 36);
            lblUser.TabIndex = 6;
            lblUser.Text = "Active User";
            lblUser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // adminPanel
            // 
            adminPanel.BackColor = Color.FromArgb(226, 221, 213);
            adminPanel.FlatStyle = FlatStyle.Flat;
            adminPanel.ForeColor = Color.FromArgb(20, 20, 20);
            adminPanel.Location = new Point(1080, 668);
            adminPanel.Name = "adminPanel";
            adminPanel.Size = new Size(404, 46);
            adminPanel.TabIndex = 7;
            adminPanel.Text = "Yonetim Paneli";
            adminPanel.UseVisualStyleBackColor = false;
            adminPanel.Click += adminPanel_Click;
            // 
            // tableNo
            // 
            tableNo.BackColor = Color.White;
            tableNo.BorderStyle = BorderStyle.FixedSingle;
            tableNo.ForeColor = Color.FromArgb(20, 20, 20);
            tableNo.Location = new Point(1080, 444);
            tableNo.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            tableNo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            tableNo.Name = "tableNo";
            tableNo.Size = new Size(84, 27);
            tableNo.TabIndex = 8;
            tableNo.TextAlign = HorizontalAlignment.Center;
            tableNo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // getAll
            // 
            getAll.BackColor = Color.FromArgb(226, 221, 213);
            getAll.FlatStyle = FlatStyle.Flat;
            getAll.ForeColor = Color.FromArgb(20, 20, 20);
            getAll.Location = new Point(20, 64);
            getAll.Name = "getAll";
            getAll.Size = new Size(120, 38);
            getAll.TabIndex = 9;
            getAll.Text = "Hepsi";
            getAll.UseVisualStyleBackColor = false;
            getAll.Click += getAll_Click;
            // 
            // getFoods
            // 
            getFoods.BackColor = Color.FromArgb(226, 221, 213);
            getFoods.FlatStyle = FlatStyle.Flat;
            getFoods.ForeColor = Color.FromArgb(20, 20, 20);
            getFoods.Location = new Point(152, 64);
            getFoods.Name = "getFoods";
            getFoods.Size = new Size(130, 38);
            getFoods.TabIndex = 10;
            getFoods.Text = "Yemekler";
            getFoods.UseVisualStyleBackColor = false;
            getFoods.Click += getFoods_Click_1;
            // 
            // getDeserts
            // 
            getDeserts.BackColor = Color.FromArgb(226, 221, 213);
            getDeserts.FlatStyle = FlatStyle.Flat;
            getDeserts.ForeColor = Color.FromArgb(20, 20, 20);
            getDeserts.Location = new Point(294, 64);
            getDeserts.Name = "getDeserts";
            getDeserts.Size = new Size(130, 38);
            getDeserts.TabIndex = 11;
            getDeserts.Text = "Tatlılar";
            getDeserts.UseVisualStyleBackColor = false;
            getDeserts.Click += getDeserts_Click;
            // 
            // getBvg
            // 
            getBvg.BackColor = Color.FromArgb(226, 221, 213);
            getBvg.FlatStyle = FlatStyle.Flat;
            getBvg.ForeColor = Color.FromArgb(20, 20, 20);
            getBvg.Location = new Point(436, 64);
            getBvg.Name = "getBvg";
            getBvg.Size = new Size(130, 38);
            getBvg.TabIndex = 12;
            getBvg.Text = "İçecekler";
            getBvg.UseVisualStyleBackColor = false;
            getBvg.Click += getBvg_Click;
            // 
            // homeScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1508, 835);
            Controls.Add(getBvg);
            Controls.Add(getDeserts);
            Controls.Add(getFoods);
            Controls.Add(getAll);
            Controls.Add(tableNo);
            Controls.Add(adminPanel);
            Controls.Add(lblUser);
            Controls.Add(label1);
            Controls.Add(btnConfirmOrder);
            Controls.Add(lblTotPrice);
            Controls.Add(cart);
            Controls.Add(addProduct);
            Controls.Add(products);
            Name = "homeScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POS - Ana Ekran";
            Load += homeScreen_Load;
            ((System.ComponentModel.ISupportInitialize)tableNo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel products;
        private Button addProduct;
        private FlowLayoutPanel cart;
        private Label lblTotPrice;
        private Button btnConfirmOrder;
        private Button button1;
        private Label label1;
        private Label lblUser;
        private Button adminPanel;
        private NumericUpDown tableNo;
        private Button getAll;
        private Button getFoods;
        private Button getDeserts;
        private Button getBvg;
    }
}