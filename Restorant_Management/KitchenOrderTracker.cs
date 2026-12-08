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
    public partial class KitchenOrderTracker : UserControl

    {
        DatabaseConnection db = new DatabaseConnection();
        public int OrderId { get; private set; }

        public event EventHandler OnOrderCompleted;
        public KitchenOrderTracker(int orderId, string urunler)
        {
            InitializeComponent();
            orderId = orderId;
            orderNumber.Text = "Sipariş Numarası: " + orderId.ToString();
            orderDetails.Text = urunler;
            IndustrialBrutalistTheme.Apply(this);
        }

        private void KitchenOrderTracker_Load(object sender, EventArgs e)
        {
            IndustrialBrutalistTheme.Apply(this);
        }

        private void accept_Click(object sender, EventArgs e)
        {
            db.connection.Open();
            try
            {
                string query = "UPDATE orders SET OrderStatus = 'Kabul Edildi' WHERE orderId = @orderId";
                db.command = new Microsoft.Data.SqlClient.SqlCommand(query, db.connection);
                db.command.Parameters.AddWithValue("@orderId", OrderId);
                db.command.ExecuteNonQuery();

            }
            finally
            {
                db.connection.Close();
            }

            OnOrderCompleted?.Invoke(this, EventArgs.Empty);

        }

        private void reject_Click(object sender, EventArgs e)
        {
            db.connection.Open();

            try
            {
                string query = "UPDATE orders SET OrderStatus = 'Red Edildi' WHERE orderId = @orderId";
                db.command = new Microsoft.Data.SqlClient.SqlCommand(query, db.connection);
                db.command.Parameters.AddWithValue("@orderId", OrderId);
                db.command.ExecuteNonQuery();

            }
            finally { db.connection.Close(); }
            
            
        }
    }
}
