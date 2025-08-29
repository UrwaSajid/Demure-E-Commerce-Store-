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
    public partial class logIn_signUp : Form
    {
        public logIn_signUp()
        {
            InitializeComponent();
        }

        private void logIn_signUp_Load(object sender, EventArgs e)
        {

        }

        private void logInbutton_Click(object sender, EventArgs e)
        {
            login form2 = new login();
            form2.Show();
            this.Hide();
        }

        private void signUpbutton_Click(object sender, EventArgs e)
        {
            signup form2 = new signup();
            form2.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
