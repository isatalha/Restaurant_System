using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Restorant_Management
{
    public partial class ProductCard : UserControl
    {
        public event EventHandler OnSelect;
        public string imagePath = "";
        public ProductCard()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }
        public string ProductName
        {
            get { return lblName.Text; }
            set { lblName.Text = value; }
        }

        public string ProductPrice
        {
            get { return lblPrice.Text; }
            set { lblPrice.Text = value; }
        }
        public string ProductCode { get; set; }
        public string ProductId { get; set; }
        public decimal PriceValue { get; set; }
        public System.Drawing.Image pictureShow
        {
            get { return productPicture.Image; }
            set { productPicture.Image = value; }
        }


        private void ProductCard_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (OnSelect != null)
            {
                OnSelect(this, e);
            }
        }

        private void selectPic_Click(object sender, EventArgs e)
        {


        }

        private void productPicture_Click(object sender, EventArgs e)
        {

        }
    }
}
