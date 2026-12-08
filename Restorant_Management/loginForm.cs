using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace Restorant_Management
{
    public partial class loginForm : Form
    {

        DatabaseConnection db = new DatabaseConnection();

        public loginForm()
        {
            InitializeComponent();
            IndustrialBrutalistTheme.Apply(this);
        }

        private void loginForm_Load(object sender, EventArgs e)
        {


        }



        private void login_Click(object sender, EventArgs e)
        {
            db.connection.Open();
            string query = "SELECT * FROM loginCheck WHERE username=@username AND password=@password";
            SqlCommand command = new SqlCommand(query, db.connection);
            command.Parameters.AddWithValue("@username", userName.Text);
            command.Parameters.AddWithValue("@password", password.Text);
            
            db.dataReader = command.ExecuteReader();

            if (db.dataReader.Read())
            {
                ActiveUser.username = db.dataReader["username"].ToString();
                ActiveUser.role = Convert.ToInt32(db.dataReader["access"]);

                MessageBox.Show("Giris Basarili");

                homeScreen homeScreen = new homeScreen();
                homeScreen.Show();

            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");


            }
            db.dataReader.Close();
            db.connection.Close();




        }

        private void passwordReset_Click(object sender, EventArgs e)
        {
            resetPassword resetPassword = new resetPassword();
            resetPassword.Show();
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            db.connection.Open();
            try
            {
                // 1. Veritabanında kaç tane Guest kaydı var say ve sıradaki numarayı bul
                string countQuery = "SELECT COUNT(*) FROM loginCheck WHERE username LIKE 'Guest%'";
                db.command = new SqlCommand(countQuery, db.connection);
                int existingGuests = Convert.ToInt32(db.command.ExecuteScalar());

                string createdUsername = "Guest" + (existingGuests + 1);

                // 2. Yeni misafir kullanıcısını veritabanına ekle ve çalıştır
                string addQuery = "INSERT INTO loginCheck (username, password, access) VALUES (@username, @password, @access)";
                db.command = new SqlCommand(addQuery, db.connection);
                db.command.Parameters.AddWithValue("@username", createdUsername);
                db.command.Parameters.AddWithValue("@password", "default");
                db.command.Parameters.AddWithValue("@access", 3);
                db.command.ExecuteNonQuery();

                // 3. Aktif kullanıcıyı doğrudan oluşturulan değişkenden ata (tekrar SELECT yapmaya gerek yok)
                ActiveUser.username = createdUsername;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Misafir girişi sırasında hata oluştu: " + ex.Message);
                return;
            }
            finally
            {
                db.connection.Close();
            }

            homeScreen homeScreen = new homeScreen();
            homeScreen.Show();
            this.Hide();
        }

        private void register_Click(object sender, EventArgs e)
        {
            register registerForm = new register();
            registerForm.Show();
        }
    }
}
