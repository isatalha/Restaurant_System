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
            products.Location = new Point(12, 57);
            products.Name = "products";
            products.Size = new Size(1024, 655);
            products.TabIndex = 0;
            products.Paint += products_Paint;
            // 
            // addProduct
            // 
            addProduct.Location = new Point(1206, 629);
            addProduct.Name = "addProduct";
            addProduct.Size = new Size(149, 52);
            addProduct.TabIndex = 1;
            addProduct.Text = "Urun Ekle";
            addProduct.UseVisualStyleBackColor = true;
            addProduct.Click += addProduct_Click;
            // 
            // cart
            // 
            cart.AutoScroll = true;
            cart.FlowDirection = FlowDirection.TopDown;
            cart.Location = new Point(1097, 28);
            cart.Name = "cart";
            cart.Size = new Size(383, 306);
            cart.TabIndex = 2;
            cart.WrapContents = false;
            cart.Paint += cart_Paint;
            // 
            // lblTotPrice
            // 
            lblTotPrice.AutoSize = true;
            lblTotPrice.Location = new Point(1444, 360);
            lblTotPrice.Name = "lblTotPrice";
            lblTotPrice.Size = new Size(36, 20);
            lblTotPrice.TabIndex = 3;
            lblTotPrice.Text = "0,00";
            // 
            // btnConfirmOrder
            // 
            btnConfirmOrder.Location = new Point(1173, 345);
            btnConfirmOrder.Name = "btnConfirmOrder";
            btnConfirmOrder.Size = new Size(197, 51);
            btnConfirmOrder.TabIndex = 4;
            btnConfirmOrder.Text = "Sıparısı Gonder";
            btnConfirmOrder.UseVisualStyleBackColor = true;
            btnConfirmOrder.Click += btnConfirmOrder_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1376, 360);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 5;
            label1.Text = "Tutar :";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(1250, 585);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(83, 20);
            lblUser.TabIndex = 6;
            lblUser.Text = "Active User";
            // 
            // adminPanel
            // 
            adminPanel.Location = new Point(1186, 696);
            adminPanel.Name = "adminPanel";
            adminPanel.Size = new Size(196, 51);
            adminPanel.TabIndex = 7;
            adminPanel.Text = "Kullanici Ekle";
            adminPanel.UseVisualStyleBackColor = true;
            adminPanel.Click += adminPanel_Click;
            // 
            // tableNo
            // 
            tableNo.Location = new Point(1097, 358);
            tableNo.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            tableNo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            tableNo.Name = "tableNo";
            tableNo.Size = new Size(70, 27);
            tableNo.TabIndex = 8;
            tableNo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // getAll
            // 
            getAll.Location = new Point(22, 22);
            getAll.Name = "getAll";
            getAll.Size = new Size(94, 29);
            getAll.TabIndex = 9;
            getAll.Text = "Hepsi";
            getAll.UseVisualStyleBackColor = true;
            getAll.Click += getAll_Click;
            // 
            // getFoods
            // 
            getFoods.Location = new Point(134, 22);
            getFoods.Name = "getFoods";
            getFoods.Size = new Size(94, 29);
            getFoods.TabIndex = 10;
            getFoods.Text = "Yemekler";
            getFoods.UseVisualStyleBackColor = true;
            getFoods.Click += getFoods_Click_1;
            // 
            // getDeserts
            // 
            getDeserts.Location = new Point(256, 22);
            getDeserts.Name = "getDeserts";
            getDeserts.Size = new Size(94, 29);
            getDeserts.TabIndex = 11;
            getDeserts.Text = "Tatlılar";
            getDeserts.UseVisualStyleBackColor = true;
            getDeserts.Click += getDeserts_Click;
            // 
            // getBvg
            // 
            getBvg.Location = new Point(378, 22);
            getBvg.Name = "getBvg";
            getBvg.Size = new Size(94, 29);
            getBvg.TabIndex = 12;
            getBvg.Text = "İçecekler";
            getBvg.UseVisualStyleBackColor = true;
            getBvg.Click += getBvg_Click;
            // 
            // homeScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(1460, 860);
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
            Text = "RESTORAN SISTEMI // POS TERMINALI";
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