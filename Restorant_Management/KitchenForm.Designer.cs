namespace Restorant_Management
{
    partial class KitchenForm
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
            flowKitchen = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowKitchen
            // 
            flowKitchen.AutoScroll = true;
            flowKitchen.BackColor = Color.FromArgb(234, 230, 223);
            flowKitchen.BorderStyle = BorderStyle.FixedSingle;
            flowKitchen.Location = new Point(24, 68);
            flowKitchen.Name = "flowKitchen";
            flowKitchen.Size = new Size(1336, 608);
            flowKitchen.TabIndex = 0;
            // 
            // KitchenForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1384, 700);
            Controls.Add(flowKitchen);
            Name = "KitchenForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mutfak Ekrani";
            Load += KitchenForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowKitchen;
    }
}