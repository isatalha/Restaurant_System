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
    public partial class addProduct : Form
    {
        private string? imagePath;

        public addProduct()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }

        private void foodPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void addProduct_Load(object sender, EventArgs e)
        {

        }

        private void addProd_Click(object sender, EventArgs e)
        {
            DatabaseConnection db = new DatabaseConnection();
            int typeId = 0;

            db.connection.Open();
            string addProductQuery = "INSERT INTO products (Name, Price, Type, Code, ImagePath) VALUES (@productName, @productPrice, @productType, @productCode, @picturePath)";
            db.command = new Microsoft.Data.SqlClient.SqlCommand(addProductQuery, db.connection);

            db.command.Parameters.AddWithValue("@productName", foodName.Text);
            db.command.Parameters.AddWithValue("@productPrice", foodPrice.Text);
            db.command.Parameters.AddWithValue("@productCode", textBox1.Text);
            db.command.Parameters.AddWithValue("@picturePath", string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);

            if (type.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz.");
                return;
            }
            else if (type.SelectedItem.ToString() == "yiyecek")
            {
                typeId = 1;
            }
            else if (type.SelectedItem?.ToString() == "icecek")
            {
                typeId = 2;
            }
            else if (type.SelectedItem?.ToString() == "tatli")
            {
                typeId = 3;
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir kategori seçiniz.");
                return;
            }

            db.command.Parameters.AddWithValue("@productType", typeId);
            db.command.ExecuteNonQuery();
            db.connection.Close();
            MessageBox.Show("Ürün başarıyla eklendi.");

            this.Close();

        }

        private void addPicture_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Urun Resmini Seciniz";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string choosenPathWay = ofd.FileName;

                    if (!string.IsNullOrEmpty(choosenPathWay) && File.Exists(choosenPathWay))
                    {
                        string hedefKlasor = Path.Combine(Application.StartupPath, "ProductImages");
                        if (!Directory.Exists(hedefKlasor))
                        {
                            Directory.CreateDirectory(hedefKlasor);
                        }

                        string extansion = Path.GetExtension(choosenPathWay);
                        string newFileName = Guid.NewGuid().ToString() + extansion;
                        string exactWay = Path.Combine(hedefKlasor, newFileName);

                        File.Copy(choosenPathWay, exactWay, true);

                        imagePath = Path.Combine("ProductImages", newFileName);


                    }
                }

                
            }
        }
    }
}
