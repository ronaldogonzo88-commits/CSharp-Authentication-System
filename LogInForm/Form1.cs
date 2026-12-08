using System;
using System.Windows.Forms;

using MySql.Data.MySqlClient;

namespace LogInForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            DBconnection db = new DBconnection();
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM users WHERE username = '" + txtUsername.Text + "' AND `password` = '" + txtPassword.Text + "'";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    int result = Convert.ToInt32(cmd.ExecuteScalar());

                    if (result > 0)
                    {
                        MessageBox.Show("Login successfully!");
                        txtPassword.Clear();
                        txtUsername.Clear();

                        //open new windowform dashboard
                        userDashboard userDash = new userDashboard();
                        this.Hide();
                        userDash.Show();
                    }
                    else
                    {
                        var answer = MessageBox.Show("Invalid User.\nDo you want to register?",
                            "Register",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Error);

                        if (answer == DialogResult.Yes)
                        {
                            userRegisteration regForm = new userRegisteration();
                            this.Hide();
                            regForm.Show();

                        }
                        else
                        {
                            txtPassword.Clear();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
