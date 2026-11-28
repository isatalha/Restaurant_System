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
            orderNumber.AutoSize = true;
            orderNumber.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            orderNumber.Location = new Point(23, 18);
            orderNumber.Name = "orderNumber";
            orderNumber.Size = new Size(254, 46);
            orderNumber.TabIndex = 0;
            orderNumber.Text = "orderNumber";
            // 
            // accept
            // 
            accept.Location = new Point(338, 16);
            accept.Name = "accept";
            accept.Size = new Size(201, 66);
            accept.TabIndex = 1;
            accept.Text = "Kabul Et";
            accept.UseVisualStyleBackColor = true;
            accept.Click += accept_Click;
            // 
            // reject
            // 
            reject.Location = new Point(338, 89);
            reject.Name = "reject";
            reject.Size = new Size(200, 66);
            reject.TabIndex = 2;
            reject.Text = "Reddet";
            reject.UseVisualStyleBackColor = true;
            reject.Click += reject_Click;
            // 
            // orderDetails
            // 
            orderDetails.AutoSize = true;
            orderDetails.Font = new Font("Microsoft Sans Serif", 24F);
            orderDetails.Location = new Point(36, 91);
            orderDetails.Name = "orderDetails";
            orderDetails.Size = new Size(166, 46);
            orderDetails.TabIndex = 3;
            orderDetails.Text = "Fis NO :";
            // 
            // KitchenOrderTracker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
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
