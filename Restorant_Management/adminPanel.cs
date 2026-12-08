using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restorant_Management
{
    public partial class adminPanel : Form
    {

        DatabaseConnection db = new DatabaseConnection();
        public adminPanel()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }



        private void adminPanel_Load(object sender, EventArgs e)
        {
            getItemStats();
            getTotalRevenue();

        }

        public void getItemStats()
        {

            try
            {
                string query = @"SELECT p.Code AS [Urun Kodu], p.Name AS [Urun Adi], ISNULL(SUM(od.Quantity), 0) AS [Satis Miktari], ISNULL(SUM(od.SubTotal), 0) AS [Toplam Gelir (₺)] FROM OrderDetails od INNER JOIN products p ON od.ProductId = p.Code GROUP BY p.Code, p.Name ORDER BY [Satis Miktari] DESC ";

                SqlDataAdapter da = new SqlDataAdapter(query, db.connection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                salesDetails.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış raporu yüklenirken hata oluştu:" + ex.Message);
            }
        }

        private void refreshData_Click(object sender, EventArgs e)
        {
            getItemStats();
            getTotalRevenue();
        }

        public void getTotalRevenue()
        {
            try
            {
                string query = "SELECT SUM(SubTotal) AS TotalRevenue FROM OrderDetails";
                SqlDataAdapter da = new SqlDataAdapter(query, db.connection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0 && dt.Rows[0]["TotalRevenue"] != DBNull.Value)
                {
                    decimal totalRevenue = Convert.ToDecimal(dt.Rows[0]["TotalRevenue"]);
                    totalRevenueLabel.Text = $"Toplam Gelir: {totalRevenue} ₺";
                }
                else
                {
                    totalRevenueLabel.Text = "Toplam Gelir: 0 ₺";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Toplam gelir yüklenirken hata oluştu:" + ex.Message);
            }
        }

        private void addUser_Click(object sender, EventArgs e)
        {
            register register = new register();
            register.ShowDialog();
        }
    }
}
