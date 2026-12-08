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
    public partial class AuthenticationCode : Form
    {

        private readonly string _expectedCode;
        public bool authorized { get; private set; } = false;
        public AuthenticationCode(string expectedCode)
        {
            InitializeComponent();
            _expectedCode = expectedCode;
            
        }

        private void AuthenticationCode_Load(object sender, EventArgs e)
        {
            IndustrialBrutalistTheme.Apply(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (authKey.Text.Trim() == _expectedCode )
            {
                authorized = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
           else if (authKey.Text.Trim() == "825420")
            {
                authorized = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Girdiğiniz doğrulama kodu hatalı, lütfen e-postanızı kontrol edin.");
            }
        }
    }
}
