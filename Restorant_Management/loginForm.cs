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

                
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                
                homeScreen homeScreen = new homeScreen();
                homeScreen.Show();
            }
            db.connection.Close();




        }

        private void passwordReset_Click(object sender, EventArgs e)
        {

        }
    }
}
