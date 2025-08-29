using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;
using hospital;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using System.Text.RegularExpressions;

namespace WinFormsApp1
{
    public partial class staffForm : Form
    {
        protected OracleConnection con;
        public string username = null;
        public int staffID = 0;
        public staffForm()
        {
            InitializeComponent();
        }
        public staffForm(string username, OracleConnection con)
        {
            InitializeComponent();
            this.username = username;
            this.con = con;
        }



        protected void loadHomePage()
        {
            string query = "SELECT * FROM STAFF s JOIN PERSON p ON s.cnic = p.cnic WHERE USERNAME = \'" + username + "\'";
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                NameBoxStaff.Text = reader["NAME"].ToString();
                ContactBoxStaff.Text = reader["phoneno"].ToString();
                cnicBoxStaff.Text = reader["CNIC"].ToString();
                addressBoxStaff.Text = reader["ADDRESS"].ToString();
                jobBoxStaff.Text = reader["JOB"].ToString();
                usernameBoxStaff.Text = reader["USERNAME"].ToString();
                staffID = Convert.ToInt32(reader["STAFFID"]);
            }
            reader.Close();
        }
        public void logout()
        {
            this.Close();
            LoginForm1 loginForm1 = new LoginForm1();
            loginForm1.Show();
        }
        private void logOutImage_Click(object sender, EventArgs e)
        {
            logout();
        }

        private void logoutLBl_Click(object sender, EventArgs e)
        {
            logout();
        }

        private void staffForm_Load(object sender, EventArgs e)
        {
            loadHomePage();
        }

        protected DataTable loadSalaryDetails()
        {
            string query = "SELECT * FROM SALARY WHERE STAFFID = " + staffID;
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);

            return dt;
        }
        private void salaryDetailsTab_Enter(object sender, EventArgs e)
        {
            DataTable dt = loadSalaryDetails();
            salaryDetailsGrid.DataSource = dt;

        }

        private void manageTasks_Enter(object sender, EventArgs e)
        {
            //retrieve tasks from database
            string query = "SELECT Taskid as id, Taskname as Task, TASKDATE as \"Task Date\", status as Status FROM TASKS WHERE STAFFID = " + staffID;
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            //add a checkbox column where status is and 0 means unchecked 1 means checked
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("Task", typeof(string));
            dt.Columns.Add("Task Date", typeof(DateTime));
            dt.Columns.Add("Status", typeof(bool));
            while (reader.Read())
            {
                dt.Rows.Add(reader["id"], reader["Task"], reader["Task Date"], reader["Status"]);
            }
            dt.Load(reader);

            manageTasksGrid.DataSource = dt;
            //sort on id
            manageTasksGrid.Sort(manageTasksGrid.Columns["id"], ListSortDirection.Ascending);
            //   manageTasksGrid.Columns["Status"]
        }

        private void updateBtnEdit_Click(object sender, EventArgs e)
        {
            //update the task status
            int taskID = Convert.ToInt32(manageTasksGrid.CurrentRow.Cells["id"].Value);
            bool status = Convert.ToBoolean(manageTasksGrid.CurrentRow.Cells["Status"].Value);
            string query = "UPDATE TASKS SET STATUS = " + Convert.ToInt32(!status) + " WHERE TASKID = " + taskID;
        }

        private void manageTasksGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if the checkbox is clicked
            if (e.ColumnIndex == 3)
            {
                //update the task status
                int taskID = Convert.ToInt32(manageTasksGrid.CurrentRow.Cells["id"].Value);
                bool status = Convert.ToBoolean(manageTasksGrid.CurrentRow.Cells["Status"].Value);
                string query = "UPDATE TASKS SET STATUS = " + Convert.ToInt32(!status) + " WHERE TASKID = " + taskID;
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.ExecuteNonQuery();
            }

        }
        protected int generatePatientID()
        {
            string query = "SELECT MAX(PATIENTID) FROM PATIENT";
            OracleCommand cmd = new OracleCommand(query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                if(!reader.IsDBNull(0))
                    return reader.GetInt32(0) + 1;
            }
            return 1;
        }
        private void addBtnStaff_Click(object sender, EventArgs e)
        {
            //checks if any field is empty
            if (nameBoxPatient.Text == "" || cnicBoxPatient.Text == ""  || emailBoxPatient.Text == "" || contactBoxPatient.Text == "" || addressBoxPatient.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            //check if cnic is valid
            if (!Regex.IsMatch(cnicBoxPatient.Text, @"^\d{5}-\d{7}-\d{1}$"))
            {
                MessageBox.Show("Invalid CNIC");
                return;
            }
            //check if email is valid
            if (!Regex.IsMatch(emailBoxPatient.Text, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
            {
                MessageBox.Show("Invalid Email");
                return;
            }
            //check if phone number is valid (11 digits)
            if (!Regex.IsMatch(contactBoxPatient.Text, @"^\d{11}$"))
            {
                MessageBox.Show("Invalid Phone Number");
                return;
            }

            //add Patient
            string name = nameBoxPatient.Text;
            string cnic = cnicBoxPatient.Text;
          
            string email = emailBoxPatient.Text;
            string phone = contactBoxPatient.Text;
            string address = addressBoxPatient.Text;
            int PatientId = generatePatientID();
            //make username like Patientxxx three decimal places
            string username = "Patient" + PatientId.ToString("D3");
            string password = username;
            int userPower = 2;
            //add to database
            OracleCommand cmd = con.CreateCommand();
            cmd.CommandText = "insert into users values(\'" + username.ToUpper() + "\',\'" + password + "\',\'" + email + "\'," + userPower + ")";

            cmd.ExecuteNonQuery();
            //check if cnic already exists
            cmd.CommandText = "select * from person where cnic = \'" + cnic + "\'";
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                MessageBox.Show("CNIC already exists");
                return;
            }
            cmd.CommandText = "insert into person values(\'" + cnic + "\',\'" + name + "\',\'" + phone + "\',\'" + address + "\',\'" + username.ToUpper() + "\')";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "insert into Patient values(" + PatientId + ",\'" + cnic + "\')";
            cmd.ExecuteNonQuery();

            MessageBox.Show("Patient Added Successfully\n" + "Username: " + username.ToUpper() + "\nPassword: " + password);

            //clear fields
            nameBoxPatient.Text = "";
            cnicBoxPatient.Text = "";          
            emailBoxPatient.Text = "";
            contactBoxPatient.Text = "";
            addressBoxPatient.Text = "";
        }
    }
}
