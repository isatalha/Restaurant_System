using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restorant_Management
{
    internal class functions
    {
    }
    public class ActiveUser
    {
        public static string username { get; set; }
        public static string password { get; set; }
        public static int role {get ; set; }
    }
    public class DatabaseConnection
    {    
            public SqlConnection connection = new SqlConnection(@"server=.\SQLEXPRESS;Initial Catalog=restorant_management;Integrated Security=SSPI;TrustServerCertificate=True");
            public SqlCommand command;
            public SqlDataAdapter dataAdapter;
            public SqlDataReader dataReader;
            public string conn = @"server=.\SQLEXPRESS;Initial Catalog=restorant_management;Integrated Security=SSPI;TrustServerCertificate=True";
    }
}
