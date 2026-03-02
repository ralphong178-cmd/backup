using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sdadsa
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //Get username and password from the textbox, remove extra spaces
            string username = txtName.Text.Trim();
            string password = txtPass.Text.Trim();
            //check if username and password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password");
                return; // stop the login process/program
            }
            //call db connection string
            DBconnect1 db = new DBconnect1();
            try
            {
                db.Open();//open data base connection
                //sql query to count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE" +
                    "username=@username AND password=@password";
                //create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                //execute query amd get result 
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {
                    //if 1 record found , login successful
                    MessageBox.Show("login Successful!");
                    //open dash board
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    //no match found
                    MessageBox.Show("Invalid Username and Password");
                }
            }    //main code
            catch (Exception ex){ 
                MessageBox.Show(ex.Message);
            }     // show error message if something goes wrong
            finally{
                db.Close();// Close data base connection
            }     //
        }
    }
}
