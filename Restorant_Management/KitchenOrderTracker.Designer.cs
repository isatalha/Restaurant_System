namespace Restorant_Management
{
    partial class KitchenOrderTracker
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
            orderNumber = new Label();
            accept = new Button();
            reject = new Button();
            orderDetails = new Label();
            SuspendLayout();
            // 
            // orderNumber
            // 
            orderNumber.BackColor = Color.White;
            orderNumber.Font = new Font("Consolas", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            orderNumber.ForeColor = Color.FromArgb(20, 20, 20);
            orderNumber.Location = new Point(20, 18);
            orderNumber.Name = "orderNumber";
            orderNumber.Size = new Size(360, 42);
            orderNumber.TabIndex = 0;
            orderNumber.Text = "orderNumber";
            orderNumber.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // accept
            // 
            accept.BackColor = Color.FromArgb(217, 56, 30);
            accept.FlatStyle = FlatStyle.Flat;
            accept.ForeColor = Color.White;
            accept.Location = new Point(404, 24);
            accept.Name = "accept";
            accept.Size = new Size(204, 70);
            accept.TabIndex = 1;
            accept.Text = "Kabul Et";
            accept.UseVisualStyleBackColor = false;
            accept.Click += accept_Click;
            // 
            // reject
            // 
            reject.BackColor = Color.FromArgb(166, 28, 28);
            reject.FlatStyle = FlatStyle.Flat;
            reject.ForeColor = Color.White;
            reject.Location = new Point(404, 112);
            reject.Name = "reject";
            reject.Size = new Size(204, 70);
            reject.TabIndex = 2;
            reject.Text = "Reddet";
            reject.UseVisualStyleBackColor = false;
            reject.Click += reject_Click;
            // 
            // orderDetails
            // 
            orderDetails.BackColor = Color.White;
            orderDetails.Font = new Font("Segoe UI", 10F);
            orderDetails.ForeColor = Color.FromArgb(87, 84, 78);
            orderDetails.Location = new Point(20, 68);
            orderDetails.Name = "orderDetails";
            orderDetails.Size = new Size(360, 118);
            orderDetails.TabIndex = 3;
            orderDetails.Text = "Fis NO :";
            // 
            // KitchenOrderTracker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(orderDetails);
            Controls.Add(reject);
            Controls.Add(accept);
            Controls.Add(orderNumber);
            Name = "KitchenOrderTracker";
            Size = new Size(631, 207);
            Load += KitchenOrderTracker_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label orderNumber;
        private Button accept;
        private Button reject;
        private Label orderDetails;
    }
}
