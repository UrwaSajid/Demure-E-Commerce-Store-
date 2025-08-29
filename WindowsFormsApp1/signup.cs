using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    
    public partial class signup : Form
    {
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public signup()
        {
            InitializeComponent();
        }

        private void signup_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //private void ClearFields()
        //{
        //    textBox1.Text = string.Empty;
        //    textBox2.Text = string.Empty;
        //    textBox3.Text = string.Empty;
        //    textBox4.Text = string.Empty;
        //    textBox5.Text = string.Empty;
        //    radioButton1.Checked = false;
        //    radioButton2.Checked = false;
        //    radioButton3.Checked = false;
        //}

        private void button1_Click(object sender, EventArgs e)
        {
           // Retrieve user inputs
                string firstname = textBox1.Text;
                string lastname = textBox2.Text;
                string email = textBox3.Text;
                string password = textBox4.Text;
                string confirm_password = textBox5.Text;
                string username = textBox6.Text.ToLower();

            // Check if any required fields are empty
            if (string.IsNullOrEmpty(firstname) ||
                    string.IsNullOrEmpty(lastname) ||
                    string.IsNullOrEmpty(email) ||
                    string.IsNullOrEmpty(password) ||
                    string.IsNullOrEmpty(username) ||
                    string.IsNullOrEmpty(confirm_password) ||
                    (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked))
                {
                    MessageBox.Show("Please fill in all fields and select an option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Invalid email format. Please enter a valid email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if passwords match
            if (password != confirm_password)
                {
                    MessageBox.Show("Passwords do not match. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            Estore estore = new Estore();
            string gender = radioButton1.Checked ? "Male" :
                 radioButton2.Checked ? "Female" :
                 radioButton3.Checked ? "Others" : "none";
            string country = comboBox1.SelectedItem.ToString();

            estore.Signup(username, password, "Customer", firstname, lastname, country, gender, email);

            // If all validations pass, proceed to the login page
            MessageBox.Show("Signed in successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Redirect to the login form
                login form2 = new login(); 
                form2.Show();
                this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            logIn_signUp form2 = new logIn_signUp();
            form2.Show();
            this.Hide();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
