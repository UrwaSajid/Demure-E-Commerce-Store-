using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Text.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Reflection;
//using WinFormsApp1.config;
//using static adminFile.admin;
//using static adminFile.writer;
using System.Diagnostics.Eventing.Reader;
//using adminFile;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;
using System.Diagnostics.Metrics;
using System.Numerics;
using Oracle.ManagedDataAccess.Client;
using hospital;
using System.Reflection.PortableExecutable;
using iText;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;

namespace WinFormsApp1
{
    public partial class adminForm : Form
    {

        //oracle connection
        OracleConnection con;
        public adminForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(30, 30, 30);
            con = new OracleConnection("DATA SOURCE=localhost:1521/xe;USER ID=hm_database;Password=1234film");
            try { con.Open(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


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

        private void viewProfAdminTab_Click(object sender, EventArgs e)
        {

        }

        private void bloodBoxStd_TextChanged(object sender, EventArgs e)
        {

        }
        protected int generateStaffID()
        {
            OracleCommand cmd = con.CreateCommand();
            cmd.CommandText = "select StaffId from staff order by StaffId desc";
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int id = reader.GetInt32(0);
                id++;
                return id;
            }
            //if no staff exists
            else
            {
                return 1;
            }
        }

        private void addBtnStaff_Click(object sender, EventArgs e)
        {
            //checks if any field is empty
            if (nameBoxStaff.Text == "" || cnicBoxStaff.Text == "" || jobBoxStaff.Text == "" || emailBoxStaff.Text == "" || contactBoxStaff.Text == "" || addressBoxStaff.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            //check if cnic is valid
            if (!Regex.IsMatch(cnicBoxStaff.Text, @"^\d{5}-\d{7}-\d{1}$"))
            {
                MessageBox.Show("Invalid CNIC");
                return;
            }
            //check if email is valid
            if (!Regex.IsMatch(emailBoxStaff.Text, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
            {
                MessageBox.Show("Invalid Email");
                return;
            }
            //check if phone number is valid (11 digits)
            if (!Regex.IsMatch(contactBoxStaff.Text, @"^\d{11}$"))
            {
                MessageBox.Show("Invalid Phone Number");
                return;
            }

            //add staff
            string name = nameBoxStaff.Text;
            string cnic = cnicBoxStaff.Text;
            string job = jobBoxStaff.Text;
            string email = emailBoxStaff.Text;
            string phone = contactBoxStaff.Text;
            string address = addressBoxStaff.Text;
            int staffId = generateStaffID();
            //make username like staffxxx three decimal places
            string username = "staff" + staffId.ToString("D3");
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
            cmd.CommandText = "insert into staff values(" + staffId + ",\'" + job + "\',\'" + cnic + "\')";
            cmd.ExecuteNonQuery();

            MessageBox.Show("Staff Added Successfully\n" + "Username: " + username.ToUpper() + "\nPassword: " + password);

            //clear fields
            nameBoxStaff.Text = "";
            cnicBoxStaff.Text = "";
            jobBoxStaff.Text = "";
            emailBoxStaff.Text = "";
            contactBoxStaff.Text = "";
            addressBoxStaff.Text = "";


        }

        private void addEmp_Click(object sender, EventArgs e)
        {

        }
        protected DataTable showStaff()
        {
            OracleCommand cmd = con.CreateCommand();
            //join staff and person table and no column is repeated



            cmd.CommandText = "SELECT DISTINCT * FROM staff join person ON staff.cnic = person.cnic";
            //  cmd.CommandText = "select * from staff ";
            OracleDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();

            dt.Load(reader);

            return dt;
        }
        private void showBtn_Click(object sender, EventArgs e)
        {
            //show staff there are two cases to show staff
            //1. show all staff
            //2. show staff by staff id
            DataTable dt = new DataTable();

            if (viewStaffBox.SelectedIndex == 0)
            {
                dt = showStaff();
            }
            else
            {
                //show staff by staff id
                if (idBoxView.Text == "")
                {
                    MessageBox.Show("Please enter a staff id");
                    return;
                }
                //check if its a valid int
                if (!int.TryParse(idBoxView.Text, out int n))
                {
                    MessageBox.Show("Invalid Staff ID");
                    return;
                }

                int staffId = Convert.ToInt32(idBoxView.Text);
                OracleCommand cmd = con.CreateCommand();
                //join staff and person table
                cmd.CommandText = "select * from staff join person on staff.cnic = person.cnic where staffId = " + staffId;

                //cmd.CommandText = "select * from staff where staffId = " + staffId;
                OracleDataReader reader = cmd.ExecuteReader();


                dt.Load(reader);
            }
            dt.Columns.Remove("cnic1");
            viewStaffGrid.DataSource = dt;
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No Staff Found");
                return;
            }


        }

        private void viewStaffBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (viewStaffBox.SelectedIndex == 1)
            {
                viewByIdPnl.Visible = true;
                showBtn.Location = new Point(294, 80);
            }
        }

        private void enterBtnEdit_Click(object sender, EventArgs e)
        {
            //check if staff id is valid
            if (idBoxEditStaff.Text == "")
            {
                MessageBox.Show("Please enter a staff id");
                return;
            }
            //check if its a valid int
            if (!int.TryParse(idBoxEditStaff.Text, out int n))
            {
                MessageBox.Show("Invalid Staff ID");
                return;
            }
            int staffId = Convert.ToInt32(idBoxEditStaff.Text);
            OracleCommand cmd = con.CreateCommand();
            //join staff, person and users table
            cmd.CommandText = "select * from staff join person on staff.cnic = person.cnic join users on person.username = users.username where staffId = " + staffId;
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                //fill the fields with the data
                nameBoxEditStaff.Text = reader.GetString("name");
                passBoxEditStaff.Text = reader.GetString("password");
                contactBoxEditStaff.Text = reader.GetString("phoneno");
                addressBoxEditStaff.Text = reader.GetString("address");
            }
            else
            {
                MessageBox.Show("Staff not found");
            }

        }

        private void updateBtnEdit_Click(object sender, EventArgs e)
        {
            //update staff details in database
            if (nameBoxEditStaff.Text == "" || passBoxEditStaff.Text == "" || contactBoxEditStaff.Text == "" || addressBoxEditStaff.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            //check if staff id is valid
            if (idBoxEditStaff.Text == "")
            {
                MessageBox.Show("Please enter a staff id");
                return;
            }
            //check if its a valid int
            if (!int.TryParse(idBoxEditStaff.Text, out int n))
            {
                MessageBox.Show("Invalid Staff ID");
                return;
            }
            //confirm dialog box to update
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to update?", "Update Staff", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No)
            {
                return;
            }
            int staffId = Convert.ToInt32(idBoxEditStaff.Text);
            OracleCommand cmd = con.CreateCommand();
            //update person table
            cmd.CommandText = "update person set name = \'" + nameBoxEditStaff.Text + "\', phoneno = \'" + contactBoxEditStaff.Text + "\', address = \'" + addressBoxEditStaff.Text + "\' where username = (select p.username from person p join staff s ON p.cnic = s.cnic where s.staffId = " + staffId + ")";
            cmd.ExecuteNonQuery();
            //update users table first join staff with person and then return username and update users table
            cmd.CommandText = "update users set password = \'" + passBoxEditStaff.Text + "\' where username = (select p.username from person p join staff s ON p.cnic = s.cnic where s.staffId = " + staffId + ")";

            cmd.ExecuteNonQuery();
            MessageBox.Show("Staff Updated Successfully");
            //clear fields
            nameBoxEditStaff.Text = "";
            passBoxEditStaff.Text = "";
            contactBoxEditStaff.Text = "";
            addressBoxEditStaff.Text = "";
            idBoxEditStaff.Text = "";

        }
        protected int generateTaskID()
        {
            OracleCommand cmd = con.CreateCommand();
            cmd.CommandText = "select taskId from tasks order by taskId desc";
            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int id = reader.GetInt32(0);
                id++;
                return id;
            }
            //if no task exists
            else
            {
                return 1;
            }
        }
        private void assignBtnAdmin_Click(object sender, EventArgs e)
        {
            //check if staff id is valid
            if (idBoxAssign.Text == "")
            {
                MessageBox.Show("Please enter a staff id");
                return;
            }
            //check if its a valid int
            if (!int.TryParse(idBoxAssign.Text, out int n))
            {
                MessageBox.Show("Invalid Staff ID");
                return;
            }
            int staffId = Convert.ToInt32(idBoxAssign.Text);
            OracleCommand cmd = con.CreateCommand();
            //check if staff id exists
            cmd.CommandText = "select * from staff where staffId = " + staffId;
            OracleDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                MessageBox.Show("Staff not found");
                return;
            }
            //check if date is yet to come
            if (dateBoxAssign.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Invalid Date");
                return;
            }
            //assign task
            int taskId = generateTaskID();
            int status = 1;
            string task = taskNameBox.Text;
            string date = dateBoxAssign.Value.Date.ToString("dd-MM-yyyy");

            cmd.CommandText = "insert into tasks values(" + taskId + "," + staffId + ",to_date(\'" + date + "\',\'dd-mm-yyyy\'),\'" + task + "\'," + status + ")";

            cmd.ExecuteNonQuery();
            MessageBox.Show("Task Assigned Successfully", "Success");

        }

        
        private void genRepBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //create report in pdf format on Revenue table
                using (OracleCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM revenue WHERE transactiondate BETWEEN TO_DATE('" + dateBoxFromRep.Value.Date.ToString("dd/MM/yyyy") + "\', \'dd/mm/yyyy\') AND TO_DATE('" + dateBoxToRep.Value.Date.ToString("dd/MM/yyyy") + "\', \'dd/mm/yyyy\')";

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            //create a pdf file
                            Document doc = new iTextSharp.text.Document();
                            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream("D:\\RevenueReport.pdf", System.IO.FileMode.Create));
                            doc.Open();
                            iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph("Revenue Report\n\n");
                            doc.Add(p);
                            PdfPTable table = new PdfPTable(4);
                            table.AddCell("Transaction ID");
                            table.AddCell("Purpose");
                            table.AddCell("Amount");
                            table.AddCell("Transaction Date");
                            int n = 0;
                            while (reader.Read())
                            {
                                ++n;
                                table.AddCell(reader.GetInt32("TransactionID").ToString());
                                table.AddCell(reader.GetString("Purpose"));
                                table.AddCell(reader.GetDecimal("Amount").ToString());
                                table.AddCell(reader.GetDateTime("TransactionDate").ToString());
                            }
                            MessageBox.Show("Report generated successfully with " + n + " rows", "Success");
                            doc.Add(table);
                            doc.Close();
                            //open the pdf file
                            //  Process.Start(@".\D:\RevenueReport.pdf");
                        }
                        else
                        {
                            // No data found within the specified date range including the from and to dates
                            MessageBox.Show("No data found within the specified date range from: " + dateBoxFromRep.Value.Date.ToString("dd-MM-yyyy"), "No Data Found");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void paySalBtn_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(idBoxSal.Text);
            int amount = Convert.ToInt32(amountBoxSal.Text);
            DateTime date = DateTime.Now;
            OracleCommand cmd = con.CreateCommand();
            //check if staff id exists
            cmd.CommandText = "select * from staff where staffId = " + id;
            OracleDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                MessageBox.Show("Staff not found");
                return;
            }
            //check if amount is valid
            if (amount <= 0)
            {
                MessageBox.Show("Invalid Amount");
                return;
            }
            //generate salary id
            cmd.CommandText = "select max(salaryId) from salary";
            reader = cmd.ExecuteReader();
            int salaryId = 1;
            if (reader.Read())
            {
                if (!reader.IsDBNull(0))
                {
                    salaryId = reader.GetInt32(0);
                    salaryId++;
                }
            }

            //pay salary
            cmd.CommandText = "insert into salary values("+ salaryId +", " + id + "," + amount + ",to_date(\'" + date.ToString("dd-MM-yyyy") + "\',\'dd-mm-yyyy\'))";
            cmd.ExecuteNonQuery();
            MessageBox.Show("Salary Paid Successfully", "Success");
        }
    }

}
