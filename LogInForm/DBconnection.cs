using System;
using MySql.Data.MySqlClient;

namespace LogInForm
{
    public class DBconnection
    {
        //private string connectionString = "Data source=localhost;Database=login_system;User id=root;password=;";
        private string server = "Data source=localhost";
        private string database = "Database=login_system";
        private string uid = "User Id=root";
        private string password = "Password=";

        public MySqlConnection GetConnection()
        {
            string connectionString = server + ";" + database + ";" + uid + ";" + password + ";";
            return new MySqlConnection(connectionString);
        }
    }
}
