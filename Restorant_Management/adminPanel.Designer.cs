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
            salesDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            salesDetails.Location = new Point(12, 12);
            salesDetails.Name = "salesDetails";
            salesDetails.RowHeadersWidth = 51;
            salesDetails.Size = new Size(898, 513);
            salesDetails.TabIndex = 0;
            // 
            // refreshData
            // 
            refreshData.Location = new Point(264, 561);
            refreshData.Name = "refreshData";
            refreshData.Size = new Size(245, 49);
            refreshData.TabIndex = 1;
            refreshData.Text = "Yenile";
            refreshData.UseVisualStyleBackColor = true;
            refreshData.Click += refreshData_Click;
            // 
            // totalRevenueLabel
            // 
            totalRevenueLabel.AutoSize = true;
            totalRevenueLabel.Location = new Point(633, 561);
            totalRevenueLabel.Name = "totalRevenueLabel";
            totalRevenueLabel.Size = new Size(50, 20);
            totalRevenueLabel.TabIndex = 2;
            totalRevenueLabel.Text = "label1";
            // 
            // addUser
            // 
            addUser.Location = new Point(985, 27);
            addUser.Name = "addUser";
            addUser.Size = new Size(248, 64);
            addUser.TabIndex = 3;
            addUser.Text = "KULLANICI EKLE";
            addUser.UseVisualStyleBackColor = true;
            addUser.Click += addUser_Click;
            // 
            // adminPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 17, 17);
            ClientSize = new Size(1280, 760);
            Controls.Add(addUser);
            Controls.Add(totalRevenueLabel);
            Controls.Add(refreshData);
            Controls.Add(salesDetails);
            Name = "adminPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RESTORAN SISTEMI // YONETIM PANELI";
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