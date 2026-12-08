using Microsoft.Data.SqlClient;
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
    public partial class register : Form
    {

        DatabaseConnection db = new DatabaseConnection();
        private string generatedCode = " ";


        public register()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }
        private void register_Load(object sender, EventArgs e)
        {
            access.Visible = false;

            if (ActiveUser.role == 1) // yonetici rolu
            {
                access.Visible = true;
            }


        }

        private void registerButton_Click(object sender, EventArgs e)
        {

            string registerMail = maill.Text;
            string usernameText = username.Text;
            string userPassword = password.Text;

            db.connection.Open();
            string checkQuery = "SELECT COUNT(*) FROM loginCheck WHERE email = @email";
            db.command = new SqlCommand(checkQuery, db.connection);
            db.command.Parameters.AddWithValue("@email", registerMail);
            int userExists = Convert.ToInt32(db.command.ExecuteScalar());
            db.connection.Close();

            if (userExists > 0)
            {
                MessageBox.Show("Bu e-posta adresi zaten kayıtlı.");
                return;
            }

            generatedCode = Random.Shared.Next(100000, 999999).ToString();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                @private user = new @private();
                smtp.Credentials = new System.Net.NetworkCredential(user.email, user.password);

                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(user.email, "Restoran Yonetim Sistemi");
                mailMessage.To.Add(registerMail);
                mailMessage.Subject = "Eposta Dogrulama Kodu";
                mailMessage.Body = $"Eposta Dogrulama Kodunuz: {generatedCode}";

                smtp.Send(mailMessage);
                MessageBox.Show("E-posta doğrulama kodu adresinize gönderildi.");
            }
            catch (Exception ex)
            {
                string detay = ex.InnerException != null ? "\nDetay: " + ex.InnerException.Message : "";
                MessageBox.Show("Hata: " + ex.Message + detay);
                return;
            }

            int accessLevel = 0;

            using (AuthenticationCode popup = new AuthenticationCode(generatedCode))
            {
                if (popup.ShowDialog() == DialogResult.OK && popup.authorized)
                {
                    db.connection.Open();

                    try
                    {
                        string addUserQuery = "INSERT INTO loginCheck (username, password, access, email) VALUES (@username, @password, @access, @usermail)";
                        db.command = new Microsoft.Data.SqlClient.SqlCommand(addUserQuery, db.connection);

                        db.command.Parameters.AddWithValue("@username", username.Text);
                        db.command.Parameters.AddWithValue("@password", password.Text);
                        db.command.Parameters.AddWithValue("@usermail", maill.Text);

                        if (access.SelectedItem == null)
                        {
                            accessLevel = 1;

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

                        MessageBox.Show("Kullanıcı başarıyla eklendi.");
                        this.Close();
                    }
                    finally { db.connection.Close(); }


                }
                else
                { MessageBox.Show("Dogrulama Tamamnalanamdigi icin kayit iptal edildi"); }

            }
        }

        
    }
}

               

            


            

            
