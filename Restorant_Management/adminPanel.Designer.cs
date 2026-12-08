namespace Restorant_Management
{
    partial class adminPanel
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
            salesDetails = new DataGridView();
            refreshData = new Button();
            totalRevenueLabel = new Label();
            addUser = new Button();
            ((System.ComponentModel.ISupportInitialize)salesDetails).BeginInit();
            SuspendLayout();
            // 
            // salesDetails
            // 
            salesDetails.BackgroundColor = Color.White;
            salesDetails.BorderStyle = BorderStyle.FixedSingle;
            salesDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            salesDetails.ColumnHeadersHeight = 40;
            salesDetails.Location = new Point(24, 68);
            salesDetails.Name = "salesDetails";
            salesDetails.RowHeadersVisible = false;
            salesDetails.RowHeadersWidth = 51;
            salesDetails.Size = new Size(940, 540);
            salesDetails.TabIndex = 0;
            // 
            // refreshData
            // 
            refreshData.BackColor = Color.FromArgb(226, 221, 213);
            refreshData.FlatStyle = FlatStyle.Flat;
            refreshData.ForeColor = Color.FromArgb(20, 20, 20);
            refreshData.Location = new Point(990, 176);
            refreshData.Name = "refreshData";
            refreshData.Size = new Size(312, 52);
            refreshData.TabIndex = 1;
            refreshData.Text = "Yenile";
            refreshData.UseVisualStyleBackColor = false;
            refreshData.Click += refreshData_Click;
            // 
            // totalRevenueLabel
            // 
            totalRevenueLabel.BackColor = Color.White;
            totalRevenueLabel.ForeColor = Color.FromArgb(20, 20, 20);
            totalRevenueLabel.Location = new Point(990, 68);
            totalRevenueLabel.Name = "totalRevenueLabel";
            totalRevenueLabel.Size = new Size(312, 88);
            totalRevenueLabel.TabIndex = 2;
            totalRevenueLabel.Text = "Toplam Gelir: 0 ₺";
            totalRevenueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addUser
            // 
            addUser.BackColor = Color.FromArgb(226, 221, 213);
            addUser.FlatStyle = FlatStyle.Flat;
            addUser.ForeColor = Color.FromArgb(20, 20, 20);
            addUser.Location = new Point(990, 244);
            addUser.Name = "addUser";
            addUser.Size = new Size(312, 52);
            addUser.TabIndex = 3;
            addUser.Text = "Kullanici Ekle";
            addUser.UseVisualStyleBackColor = false;
            addUser.Click += addUser_Click;
            // 
            // adminPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 242, 237);
            ClientSize = new Size(1326, 716);
            Controls.Add(addUser);
            Controls.Add(totalRevenueLabel);
            Controls.Add(refreshData);
            Controls.Add(salesDetails);
            Name = "adminPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yonetim Paneli";
            Load += adminPanel_Load;
            ((System.ComponentModel.ISupportInitialize)salesDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView salesDetails;
        private Button refreshData;
        private Label totalRevenueLabel;
        private Button addUser;
    }
}