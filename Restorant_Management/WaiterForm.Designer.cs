namespace Restorant_Management
{
    partial class WaiterForm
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
            flwActiveOrders = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flwActiveOrders
            // 
            flwActiveOrders.Location = new Point(12, 27);
            flwActiveOrders.Name = "flwActiveOrders";
            flwActiveOrders.Size = new Size(712, 817);
            flwActiveOrders.TabIndex = 0;
            // 
            // WaiterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1393, 878);
            Controls.Add(flwActiveOrders);
            Name = "WaiterForm";
            Text = "WaiterForm";
            Load += WaiterForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flwActiveOrders;
    }
}