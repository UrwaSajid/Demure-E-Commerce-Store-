using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Runtime.Remoting.Lifetime;

namespace WindowsFormsApp1
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Username = textBox2.Text.ToLower();
            string Password = textBox1.Text;

            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Please fill ALL fields.");
                return; // Stop further execution
            }

            Authentication authentication = new Authentication();
            var (Role, UserId) = authentication.Login(Username, Password);
            if (Role == "Admin")
            {
                Admin admin = new Admin();
                admin.Show();
                this.Hide();
            }
            else if (Role == "Customer")
            {
               customer form1 = new customer();
                form1.Show();
                this.Hide();
            }
            else if (Role == "Employee")
            {
               Manager manager = new Manager();
                manager.Show();
                this.Hide();
            }
            else if (Role == "Manager")
            {
                Manager manager = new Manager();
                manager.Show();
                this.Hide();
            }
            else if (Role == "Delivery")
            {
                Delivery delivery = new Delivery();
                delivery.Show();
                this.Hide();
            }
            else if (Role == "Cashier")
            {
                Cashier cashier = new Cashier();
                cashier.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            logIn_signUp form2 = new logIn_signUp();
            form2.Show();
            this.Hide();
        }
    }
}
