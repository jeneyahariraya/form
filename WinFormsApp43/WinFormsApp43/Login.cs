using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp43
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM student_management where username=Value and password=@passwordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("@passwordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Wrong username or password");

                }
                else
                {
                    MessageBox.Show("Login successfully!");
                    new Dashboard().Show();
                    this.Hide();
                }
            }
            catch
            {
                MessageBox.Show("Something went wrong!");
            }
            finally
            {
                db.Close();
            }


        }
    }
}
