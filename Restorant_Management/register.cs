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
    public partial class register : Form
    {

        DatabaseConnection db = new DatabaseConnection();
        public register()
        {
            InitializeComponent();
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            int accessLevel = 0;
            db.connection.Open();
            string addUserQuery = "INSERT INTO loginCheck (username, password, access) VALUES (@username, @password, @access)";
            db.command = new Microsoft.Data.SqlClient.SqlCommand(addUserQuery, db.connection);

            db.command.Parameters.AddWithValue("@username", username.Text);
            db.command.Parameters.AddWithValue("@password", password.Text);

            if (access.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir yetki seçiniz.");
                return;
            }
            else if (access.SelectedItem.ToString() == "yonetici")
            {
                accessLevel = 1;
            }
            else if (access.SelectedItem?.ToString() == "calisan")
            {
                accessLevel = 2;
            }
            else if (access.SelectedItem?.ToString() == "musteri")
            {
                accessLevel = 3;
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir yetki seçiniz.");
                return;
            }
            db.command.Parameters.AddWithValue("@access", accessLevel);

            db.command.ExecuteNonQuery();
            db.connection.Close();
            MessageBox.Show("Kullanıcı başarıyla eklendi.");
            this.Close();
        }
    }
}
