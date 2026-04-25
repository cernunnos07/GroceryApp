using System;
using System.Linq;
using System.Windows.Forms;
using GroceryListEdrick.Models;

namespace GroceryListEdrick
{
    public partial class Form1 : Form
    {
        private GroceryDbContext db;

        public Form1()
        {
            InitializeComponent();
            db = new GroceryDbContext();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Check if username exists
            var user = db.UsersT.FirstOrDefault(u => u.UserName == username);

            if (user == null)
            {
                MessageBox.Show("No users found!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();
            }
            else
            {
                // Check password match
                if (user.Password == password)
                {
                    MessageBox.Show("Login Successful! Welcome " + user.FirstName + "!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open Grocery Form
                    Form2 groceryForm = new Form2();
                    groceryForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}