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
            flwActiveOrders.AutoScroll = true;
            flwActiveOrders.BackColor = Color.FromArgb(234, 230, 223);
            flwActiveOrders.BorderStyle = BorderStyle.FixedSingle;
            flwActiveOrders.Location = new Point(24, 68);
            flwActiveOrders.Name = "flwActiveOrders";
            flwActiveOrders.Size = new Size(1345, 786);
            flwActiveOrders.TabIndex = 0;
            // 
            // WaiterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1393, 878);
            Controls.Add(flwActiveOrders);
            Name = "WaiterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Garson Takip";
            Load += WaiterForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flwActiveOrders;
    }
}