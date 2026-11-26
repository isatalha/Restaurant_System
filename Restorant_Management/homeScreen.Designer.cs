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
            SuspendLayout();
            // 
            // products
            // 
            products.AutoScroll = true;
            products.Location = new Point(24, 28);
            products.Name = "products";
            products.Size = new Size(1056, 655);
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
            cart.Location = new Point(1137, 28);
            cart.Name = "cart";
            cart.Size = new Size(343, 306);
            cart.TabIndex = 2;
            cart.WrapContents = false;
            cart.Paint += cart_Paint;
            // 
            // lblTotPrice
            // 
            lblTotPrice.AutoSize = true;
            lblTotPrice.Location = new Point(1398, 349);
            lblTotPrice.Name = "lblTotPrice";
            lblTotPrice.Size = new Size(50, 20);
            lblTotPrice.TabIndex = 3;
            lblTotPrice.Text = "label1";
            // 
            // btnConfirmOrder
            // 
            btnConfirmOrder.Location = new Point(1164, 345);
            btnConfirmOrder.Name = "btnConfirmOrder";
            btnConfirmOrder.Size = new Size(197, 51);
            btnConfirmOrder.TabIndex = 4;
            btnConfirmOrder.Text = "Sıparısı Gonder";
            btnConfirmOrder.UseVisualStyleBackColor = true;
            btnConfirmOrder.Click += btnConfirmOrder_Click;
            // 
            // homeScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1508, 835);
            Controls.Add(btnConfirmOrder);
            Controls.Add(lblTotPrice);
            Controls.Add(cart);
            Controls.Add(addProduct);
            Controls.Add(products);
            Name = "homeScreen";
            Text = "homeScreen";
            Load += homeScreen_Load;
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
    }
}