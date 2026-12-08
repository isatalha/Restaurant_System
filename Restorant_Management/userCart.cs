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
    public partial class userCart : UserControl
    {
        DatabaseConnection db = new DatabaseConnection  ();
        public event EventHandler QuantityChanged;
        public string ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        private int _quantity = 1;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                lblQuantitiy.Text = _quantity.ToString() + "x";
                lblPrice.Text = (UnitPrice * _quantity).ToString("0.00") + " ₺";
            }
        }

        public decimal TotalPrice => _quantity * UnitPrice;

        public void modeUser()
        {
            
        }
        public void modeKitchen()
        {
            btnMinus.Visible = false;
            btnPlus.Visible = false;

        }

        public string ProductName
        {
            get { return lblName.Text; }
            set { lblName.Text = value; }
        }

        public Image pictureBox
        {
            get { return pictureShow.Image; }
            set { pictureShow.Image = value; }
        }
        public userCart()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }



        private void lblQuantitiy_Click(object sender, EventArgs e)
        {

        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            Quantity++;
            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (Quantity > 1)
            {
                Quantity--;
                QuantityChanged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                this.Parent?.Controls.Remove(this);
            }
            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        private void picture_Click(object sender, EventArgs e)
        {

        }

        private void completeOrder_Click(object sender, EventArgs e)
        {
            
        }
    }
}
