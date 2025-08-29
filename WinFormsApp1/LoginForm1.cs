using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using hospital;
using Microsoft.VisualBasic.ApplicationServices;
using Oracle.ManagedDataAccess.Client;

namespace WinFormsApp1
{
    public partial class LoginForm1 : Form
    {
        OracleConnection con;
        public static int loginType = 1;
        public static bool VerifyLogin(Users user, OracleConnection con)
        {

            //read from database users table
            OracleCommand cmd = con.CreateCommand();
            // cmd.Connection = con;
            //also check for the user type and put that in logintype

            cmd.CommandText = "select userpower from users where username = \'" + user.Username + "\' and password = \'" + user.Password + "\'";
            
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                loginType = reader.GetInt32(0);
                return true;
            }
            return false;
        }
        public LoginForm1()
        {
            string conStr = @"DATA SOURCE=localhost:1521/xe;USER ID=hm_database;Password=1234film";
            con = new OracleConnection(conStr);
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void lblusername_Click(object sender, EventArgs e)
        {

        }
        private void CheckEnterKeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e) // friend function through event manager
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                loginEnter();
            }
        }
        private void btnlogin_Click(object sender, EventArgs e)
        {
            loginEnter();

        }
        public void btnlogin_Paint(object sender, PaintEventArgs e)
        {
            //  Person p1;
        }

        private void loginEnter()
        {
            Users user = new();
            user.Username = (txtusername.Text).ToUpper();
            user.Password = (txtpassword.Text);
            //string loginPath = "D:\\VS Projects\\FMS_FINAL_PROJECT\\WinFormsApp1\\data\\login.txt";
            bool check = false;
            try
            {
                if (txtusername.Text == "")
                {
                    MessageBox.Show("Please, Enter UserName !!", "Error");
                }
                else if (txtpassword.Text == "")
                {
                    MessageBox.Show("Please, Enter Password !!", "Error");

                }
                else if (VerifyLogin(user, con))
                {
                    MessageBox.Show("Login Successful", "Login");
                    string s;
                    if (loginType == 1)
                    {
                        adminForm admin = new adminForm();
                        this.Hide();
                        admin.Show();
                        ///admin module
                    }
                    else if (loginType == 2)
                    {
                        
                        this.Hide();
                        staffForm staff = new staffForm(user.Username, con);
                        staff.Show();

                    }
                    else if (loginType == 3)
                    {

                        this.Hide();
                        patientForm patient = new patientForm(user.Username, con);
                        patient.Show();
       
                    }

                }

                else
                {
                    MessageBox.Show("Invalid Username or Password", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error"); ///exception handling
            }

        }
        private void lblforgor_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact your administrator", "Forgot Password");
        }

        private void lblforgor_MouseHover(object sender, EventArgs e)
        {
            lblforgor.Cursor = Cursors.Hand;
        }

        static int i = 0;
        private void showpassword_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {

            txtpassword.PasswordChar = '\0';
            if (i == 0)
            {
                txtpassword.PasswordChar = '*';
                i = 1;
            }
            else
            {
                txtpassword.PasswordChar = '\0';
                i = 0;
            }
        }

        private void LoginForm1_Load(object sender, EventArgs e)
        {
            //make connection
            //connection.openConnection();

            //open connection
            try { con.Open(); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
