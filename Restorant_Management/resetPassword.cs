using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restorant_Management
{
    public partial class resetPassword : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private string generatedCode = "";
        private string userEmail = "";

        public resetPassword()
        {
            InitializeComponent();
        }

        private void resetPassword_Load(object sender, EventArgs e)
        {
            txtCode.Visible = false;
            btnChangePsw.Visible = false;
            txtNewPsw.Visible = false;
            btnCheckCode.Visible = false;
            txtNewPsw2.Visible = false;

            IndustrialBrutalistTheme.Apply(this);
        }

        private void btnResetPsw_Click(object sender, EventArgs e)
        {
            userEmail = rstEmail.Text.Trim();
            if (string.IsNullOrEmpty(userEmail))
            {
                MessageBox.Show("Lütfen e-posta adresinizi girin.");
                return;
            }

            db.connection.Open();

            string checkEmailQuery = "SELECT COUNT (*) FROM loginCheck WHERE email=@email";
            db.command = new Microsoft.Data.SqlClient.SqlCommand(checkEmailQuery, db.connection);

            db.command.Parameters.AddWithValue("@email", userEmail);
            int userExists = Convert.ToInt32(db.command.ExecuteScalar());
            db.connection.Close();

            if (userExists == 0)
            {
                MessageBox.Show("Bu e-posta adresi ile kayıtlı bir kullanıcı bulunamadı.");
                return;
            }

            generatedCode = Random.Shared.Next(100000, 999999).ToString();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                @private user = new @private();
                smtp.Credentials = new System.Net.NetworkCredential(user.email, user.password);

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(user.email, "Restoran Yonetim Sistemi");
                mail.To.Add(userEmail);
                mail.Subject = "Şifre Sıfırlama Kodu";
                mail.Body = $"Şifre sıfırlama kodunuz: {generatedCode}";

                smtp.Send(mail);
                MessageBox.Show("Şifre sıfırlama kodu e-posta adresinize gönderildi.");
            }
            catch (Exception ex)
            {
                string detay = ex.InnerException != null ? "\nDetay: " + ex.InnerException.Message : "";
                MessageBox.Show("Hata: " + ex.Message + detay);
            }

            txtCode.Visible = true;
            btnCheckCode.Visible = true;


        }





        private void btnCheckCode_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() != generatedCode || string.IsNullOrEmpty(generatedCode))
            {
                MessageBox.Show("Girdiğiniz doğrulama kodu hatalı!");
                return;
            }
            if (txtCode.Text.Trim() == generatedCode)
            {

                txtNewPsw.Visible = true;
                btnChangePsw.Visible = true;
                txtNewPsw2.Visible = true;


            }
        }

        private void btnChangePsw_Click(object sender, EventArgs e)
        {
            if (txtNewPsw.Text == txtNewPsw2.Text)
                {
                db.connection.Open();
                try
                {
                    string updateQuery = "UPDATE loginCheck SET password=@newPassword WHERE email=@userEmail";
                    db.command = new Microsoft.Data.SqlClient.SqlCommand(updateQuery, db.connection);
                    db.command.Parameters.AddWithValue("@newPassword", txtNewPsw.Text.Trim());
                    db.command.Parameters.AddWithValue("@userEmail", userEmail);
                    db.command.ExecuteNonQuery();

                    generatedCode = "";
                    MessageBox.Show("Şifreniz başarıyla değiştirildi.");
                    this.Close();
                }
                finally
                {
                    db.connection.Close();
                }
              
            }
            else 
            {
                MessageBox.Show("Yeni şifreler eşleşmiyor. Lütfen tekrar deneyin.");
            }
        }
    }
}
