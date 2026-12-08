using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogInForm
{
    public partial class userRegisteration : Form
    {
        public userRegisteration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //check if fields are empty
            if (txtUsernameReg.Text == "" || txtPasswordReg.Text == "")
            {
                MessageBox.Show("Please fill in all fields.", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //connect to db
            DBconnection db = new DBconnection();
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, `password`) VALUES ('" + txtUsernameReg.Text + "','" + txtPasswordReg.Text + "')";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registeration Successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPasswordReg.Clear();
                    txtUsernameReg.Clear();

                    //close reg to login
                    this.Close();
                    Application.OpenForms["Form1"]?.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:" + ex.Message);
                }
            }
        }
    }
}
