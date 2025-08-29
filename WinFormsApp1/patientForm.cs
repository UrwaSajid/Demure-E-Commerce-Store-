using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using hospital;
using Oracle.ManagedDataAccess.Client;

namespace WinFormsApp1
{
    public partial class patientForm : Form
    {
        public string username = null;
        public int patientid = 0;
        public OracleConnection con;
        public patientForm()
        {
            InitializeComponent();

        }
        public patientForm(string username, OracleConnection con)
        {
            InitializeComponent();
            this.username = username;
            this.con = con;

        }
        public void loadHomePage()
        {

        }


        private void studentForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = (char)Keys.Enter;
            this.Close();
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


        private void patientForm_Load(object sender, EventArgs e)
        {
            //fetch all the details of patient using username from the database and display it in the form
            //create a command
            OracleCommand cmd = con.CreateCommand();
            //use join to get the details of the patient person 
            cmd.CommandText = "select * from patient join person p ON patient.cnic = p.cnic where username = \'" + username + "\'";
            OracleDataReader reader = cmd.ExecuteReader();
            //read using string index not int index
            if (reader.Read())
            {
                //set the values of the textboxes
                NameBoxPatient.Text = reader.GetString("name");
                cnicBoxPatient.Text = reader.GetString("cnic");
                usernameBoxPatient.Text = reader.GetString("username");
                ContactBoxPatient.Text = reader.GetString("phoneno");
                addressBoxPatient.Text = reader.GetString("address");
                statusBoxPatient.Text = reader.GetString("currentpatient");
                patientid = reader.GetInt32("patientid");
            }





        }

        private void bookBtn_Click(object sender, EventArgs e)
        {
            //books an appointment for the patient
            int staffid = int.Parse(doctorsBox.Text.Split(' ')[0]);
            //create a command
            OracleCommand cmd = con.CreateCommand();
            //check if the patient has already booked an appointment with the same doctor
            cmd.CommandText = "select * from appointment where patientid = " + patientid + " and staffid = " + staffid + " and status = \'pending\'";
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                MessageBox.Show("You have already booked an appointment with this doctor");
                return;
            }
            //check if the date is in the past
            if (dateBoxBook.Value < DateTime.Now)
            {
                MessageBox.Show("Please select a valid date");
                return;
            }
            //create appointment id
            int appointmentid = 0;
            //get the max appointment id
            cmd.CommandText = "select max(appointmentid) from appointment";
            reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                if (!reader.IsDBNull(0))
                    appointmentid = reader.GetInt32(0);
            }
            appointmentid++;

            //insert the appointment in the appointment table

            cmd.CommandText = "insert into appointment values (" + appointmentid + ", " + patientid + ", " + staffid + ", \'pending\', to_date(\'" + dateBoxBook.Value.ToString("dd-MM-yyyy") + "\', \'dd-mm-yyyy\'))";
            cmd.ExecuteNonQuery();
            MessageBox.Show("Appointment Booked");




        }

        private void bookAppointment_Enter(object sender, EventArgs e)
        {
            //loads the doctors in doctor dropdown combo box
            //create a command
            OracleCommand cmd = con.CreateCommand();
            //get the staff with job title Medical Officer
            cmd.CommandText = "select staffid, name from staff join person p ON staff.cnic = p.cnic where job = \'Medical Officer\'";
            OracleDataReader reader = cmd.ExecuteReader();
            //read the staff ids and name and add them to the combo box
            while (reader.Read())
            {
                doctorsBox.Items.Add(reader.GetString("staffid") + " " + reader.GetString("name"));
            }

        }

        private void gradeGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void viewPastAppointments_Enter(object sender, EventArgs e)
        {
            // load the past appointments of the patient
            //create a command
            OracleCommand cmd = con.CreateCommand();
            //get the past appointments of the patient
            cmd.CommandText = "select * from appointment where patientid = " + patientid + " and status = \'completed\'";
            OracleDataReader reader = cmd.ExecuteReader();
            //create a datatable
            DataTable dt = new DataTable();
            dt.Load(reader);
            //set the datasource of the grid to the datatable
            pastAppointmentGrid.DataSource = dt;


        }

        private void viewAttendance_Click(object sender, EventArgs e)
        {

        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            //submit the query of the patient to customer support table
            //create a command
            OracleCommand cmd = con.CreateCommand();
            //create a query id
            int queryid = 0;
            //get the max query id
            cmd.CommandText = "select max(queryid) from customerSupport";
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                if (!reader.IsDBNull(0))
                    queryid = reader.GetInt32(0);
            }
            queryid++;
            //insert the query in the customer support table
            string date = DateTime.Now.ToString("dd-MM-yyyy");
            cmd.CommandText = "insert into customerSupport values (" + patientid + ", \'" + queryBox.Text + "\', \'pending\', to_date(\'" + date + "\', \'dd-mm-yyyy\'), " + queryid + ")";
            cmd.ExecuteNonQuery();
            MessageBox.Show("Query Submitted", "Success");
        }

        private void trackAppointment_Enter(object sender, EventArgs e)
        {
            //load the pending appointments of the patient
            //create a command
            OracleCommand cmd = con.CreateCommand();
            //get the pending appointments of the patient
            cmd.CommandText = "select p.name as \"DOCTOR NAME\", a.appointmentdate, a.status from appointment a join staff s on a.staffid = s.staffid join person p on s.cnic = p.cnic where a.patientid = " + patientid + " and a.status = \'pending\'";
            OracleDataReader reader = cmd.ExecuteReader();
            //create a datatable
            DataTable dt = new DataTable();
            dt.Load(reader);
            //set the datasource of the grid to the datatable
            trackAppointmentGrid.DataSource = dt;
        }
    }
}
