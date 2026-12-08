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
    public partial class homeScreen : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        int category = 0;


        private void homeScreen_Load(object sender, EventArgs e)
        {
            getItems();
            lblUser.Text = ActiveUser.username;

            if (ActiveUser.role == 1) // yonetici rolu
            {
                addProduct.Visible = true;

            }
            else if (ActiveUser.role == 2) // calisan rolu
            {
                addProduct.Visible = false;
                adminPanel.Visible = false;
            }
            else if (ActiveUser.role == 3) // genel rol
            {
                addProduct.Visible = false;
                adminPanel.Visible = false;
            }

            IndustrialBrutalistTheme.Apply(this);
        }

        private void getAll_Click(object sender, EventArgs e)
        {

            getItems();
        }

        private void getFoods_Click_1(object sender, EventArgs e)
        {
            category = 1;

            getCategory(category);
        }

        private void getDeserts_Click(object sender, EventArgs e)
        {
            category = 2;

            getCategory(category);
        }

        private void getBvg_Click(object sender, EventArgs e)
        {
            category = 3;

            getCategory(category);
        }


        private void item_OnSelect(object sender, EventArgs e)
        {
            ProductCard secilenUrun = (ProductCard)sender;

            // 1. Sağdaki 'cart' panelinde bu üründen zaten var mı kontrol et
            foreach (Control ctrl in cart.Controls)
            {
                if (ctrl is userCart mevcutKart && mevcutKart.ProductId == secilenUrun.ProductId)
                {
                    mevcutKart.Quantity++;
                    GenelToplamiHesapla();
                    return;
                }
            }

            // 2. Sepette yoksa yeni bir CartItemCard oluşturup 'cart' paneline ekle
            userCart yeniSepetKarti = new userCart();
            yeniSepetKarti.ProductId = secilenUrun.ProductId;
            yeniSepetKarti.ProductName = secilenUrun.ProductName;
            yeniSepetKarti.UnitPrice = secilenUrun.PriceValue;
            yeniSepetKarti.Quantity = 1;
            yeniSepetKarti.Width = cart.ClientSize.Width - 25;
            yeniSepetKarti.Margin = new Padding(3);
            yeniSepetKarti.pictureBox = secilenUrun.pictureShow;

            // Kart içindeki + ve - butonlarına basıldığında toplam tutarı güncelle
            yeniSepetKarti.QuantityChanged += (s, args) => GenelToplamiHesapla();

            cart.Controls.Add(yeniSepetKarti);
            GenelToplamiHesapla();

        }
        private void GenelToplamiHesapla()
        {
            decimal toplam = 0;

            foreach (Control ctrl in cart.Controls)
            {
                if (ctrl is userCart kart)
                {
                    toplam += kart.TotalPrice;
                }
            }

            // Formundaki toplam tutar Label'ının adını buraya yaz (örneğin lblToplamTutar)
            lblTotPrice.Text = toplam.ToString("0.00") + " ₺";
        }

        public homeScreen()
        {
            InitializeComponent();
        }





        private void getItems()
        {


            products.Controls.Clear();

            db.connection.Open();
            string query = "SELECT Code, Name, Price, ImagePath  FROM products";
            db.command = new Microsoft.Data.SqlClient.SqlCommand(query, db.connection);
            db.dataReader = db.command.ExecuteReader();

            while (db.dataReader.Read())
            {
                ProductCard item = new ProductCard();



                item.ProductName = db.dataReader["Name"].ToString();
                item.ProductPrice = db.dataReader["Price"].ToString() + " ₺";
                item.PriceValue = Convert.ToDecimal(db.dataReader["Price"]);
                item.ProductId = db.dataReader["Code"].ToString();
                item.imagePath = db.dataReader["ImagePath"].ToString();

                if (!string.IsNullOrEmpty(item.imagePath))
                {
                    string fullImagePath = Path.Combine(Application.StartupPath, item.imagePath);
                    if (File.Exists(fullImagePath))
                    {
                        item.pictureShow = System.Drawing.Image.FromFile(fullImagePath);
                    }
                }

                item.OnSelect += item_OnSelect;

                item.Margin = new Padding(10);
                products.Controls.Add(item);
            }

            db.dataReader.Close();
            db.connection.Close();
        }

        private void getCategory(int category)
        {


            products.Controls.Clear();

            db.connection.Open();
            string query = "SELECT Code, Name, Price, ImagePath  FROM products WHERE @category = Type";
            db.command = new Microsoft.Data.SqlClient.SqlCommand(query, db.connection);
            db.command.Parameters.AddWithValue("@category", category);
            db.dataReader = db.command.ExecuteReader();

            while (db.dataReader.Read())
            {
                ProductCard item = new ProductCard();



                item.ProductName = db.dataReader["Name"].ToString();
                item.ProductPrice = db.dataReader["Price"].ToString() + " ₺";
                item.PriceValue = Convert.ToDecimal(db.dataReader["Price"]);
                item.ProductId = db.dataReader["Code"].ToString();
                item.imagePath = db.dataReader["ImagePath"].ToString();

                if (!string.IsNullOrEmpty(item.imagePath))
                {
                    string fullImagePath = Path.Combine(Application.StartupPath, item.imagePath);
                    if (File.Exists(fullImagePath))
                    {
                        item.pictureShow = System.Drawing.Image.FromFile(fullImagePath);
                    }
                }

                item.OnSelect += item_OnSelect;

                item.Margin = new Padding(10);
                products.Controls.Add(item);
            }

            db.dataReader.Close();
            db.connection.Close();
        }

        private void cart_Paint(object sender, PaintEventArgs e)
        {

        }

        private void products_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (cart.Controls.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş. Lütfen ürün ekleyin.");
                return;
            }

            decimal totalAmount = 0;
            foreach (Control ctrl in cart.Controls)
            {
                if (ctrl is userCart item)
                {
                    totalAmount += item.TotalPrice;
                }
            }
            int tableNumber = Convert.ToInt32(tableNo.Value);

            db.connection.Open();
            SqlTransaction transaction = db.connection.BeginTransaction();

            try
            {
                string orderQuery = @"INSERT INTO Orders (OrderDate, TotalAmount, CreatedBy, TableNo) 
                              OUTPUT INSERTED.Id
                              VALUES (@orderDate, @totalAmount, @createdBy, @tablenumber);";
                SqlCommand orderCommand = new SqlCommand(orderQuery, db.connection, transaction);
                orderCommand.Parameters.AddWithValue("@orderDate", DateTime.Now);
                orderCommand.Parameters.AddWithValue("@totalAmount", totalAmount);
                orderCommand.Parameters.AddWithValue("@createdBy", ActiveUser.username); // Replace with actual user info if available
                orderCommand.Parameters.AddWithValue("@tablenumber", tableNumber);

                int newOrderId = Convert.ToInt32(orderCommand.ExecuteScalar());

                string detailQuery = @"INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, Subtotal, TableNo) 
                               VALUES (@orderId, @productId, @quantity, @unitPrice, @subTotal, @tablenumber);";

                foreach (Control ctrl in cart.Controls)
                {
                    if (ctrl is userCart item)
                    {
                        SqlCommand detailCommand = new SqlCommand(detailQuery, db.connection, transaction);
                        detailCommand.Parameters.AddWithValue("@orderId", newOrderId);
                        detailCommand.Parameters.AddWithValue("@productId", item.ProductId);
                        detailCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                        detailCommand.Parameters.AddWithValue("@unitPrice", item.UnitPrice);
                        detailCommand.Parameters.AddWithValue("@subTotal", item.TotalPrice);
                        detailCommand.Parameters.AddWithValue("@tablenumber", tableNumber);
                        detailCommand.ExecuteNonQuery();
                    }
                }

                transaction.Commit();

                cart.Controls.Clear();
                lblTotPrice.Text = "0.00 ₺";
                MessageBox.Show("Sipariş başarıyla gönderildi! " + newOrderId + " Siparis Numaranizdir");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Sipariş gönderilirken bir hata oluştu: " + ex.Message);
            }
            finally
            {
                db.connection.Close();

            }
        }

        private void addProduct_Click(object sender, EventArgs e)
        {
            addProduct addProductForm = new addProduct();
            addProductForm.ShowDialog();
            getItems();
        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void adminPanel_Click(object sender, EventArgs e)
        {
            adminPanel adminPanelForm = new adminPanel();
            adminPanelForm.ShowDialog();
            this.Hide();
        }

        
    }
}
