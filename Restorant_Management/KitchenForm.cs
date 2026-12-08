using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Restorant_Management
{
    public partial class KitchenForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public KitchenForm()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }

        private void GetOrders(int orderId)
        {
            flowKitchen.Controls.Clear();

            db.connection.Open();
            try
            {
                // NOT: 'Products' ve sütun adlarını (ProductName, Price, ProductImage) kendi veritabanı tablo adlarına göre güncelle
                string query = @"SELECT od.OrderId, od.ProductId, od.Quantity, od.TableNo,
                                        p.Name, p.Price, p.ImagePath
                                 FROM OrderDetails od
                                 LEFT JOIN Products p ON od.ProductId = p.Code
                                 WHERE od.OrderId = @orderId";

                db.command = new SqlCommand(query, db.connection);
                db.command.Parameters.AddWithValue("@orderId", orderId);
                db.dataReader = db.command.ExecuteReader();

                while (db.dataReader.Read())
                {
                    userCart orderCart = new userCart();
                    orderCart.ProductId = db.dataReader["ProductId"].ToString();
                    orderCart.ProductName = db.dataReader["Name"] != DBNull.Value
                        ? db.dataReader["Name"].ToString()
                        : "Ürün #" + orderCart.ProductId;

                    // UnitPrice ataması Quantity'den ÖNCE yapılmalı ki fiyat doğru hesaplansın
                    orderCart.UnitPrice = db.dataReader["Price"] != DBNull.Value
                        ? Convert.ToDecimal(db.dataReader["Price"])
                        : 0;

                    orderCart.Quantity = Convert.ToInt32(db.dataReader["Quantity"]);

                    if (db.dataReader["ImagePath"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])db.dataReader["ImagePath"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            orderCart.pictureBox = Image.FromStream(ms);
                        }
                    }

                    // + ve - butonlarını gizle ve panelin içine TEK SEFER ekle
                    orderCart.modeKitchen();
                    flowKitchen.Controls.Add(orderCart);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler yüklenirken hata oluştu: " + ex.Message);
            }
            finally
            {
                db.dataReader?.Close();
                db.connection.Close();
            }
        }

        private void KitchenForm_Load(object sender, EventArgs e)
        {
            GetOrders(5);
        }
    }
}