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
            addUser = new Button();
            tableNo = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)tableNo).BeginInit();
            SuspendLayout();
            // 
            // products
            // 
            products.AutoScroll = true;
            products.Location = new Point(24, 28);
            products.Name = "products";
            products.Size = new Size(1024, 655);
            products.TabIndex = 0;
            products.Paint += products_Paint;
            // 
            // addProduct
            // 
            addProduct.Location = new Point(931, 689);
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
            // addUser
            // 
            addUser.Location = new Point(1137, 458);
            addUser.Name = "addUser";
            addUser.Size = new Size(196, 51);
            addUser.TabIndex = 7;
            addUser.Text = "Kullanici Ekle";
            addUser.UseVisualStyleBackColor = true;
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
            // homeScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1508, 835);
            Controls.Add(tableNo);
            Controls.Add(addUser);
            Controls.Add(lblUser);
            Controls.Add(label1);
            Controls.Add(btnConfirmOrder);
            Controls.Add(lblTotPrice);
            Controls.Add(cart);
            Controls.Add(addProduct);
            Controls.Add(products);
            Name = "homeScreen";
            Text = "homeScreen";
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
        private Button addUser;
        private NumericUpDown tableNo;
    }
}