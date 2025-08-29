using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
//using static adminFile.admin;
//use oracle.dataaccess.client;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;


using System;
namespace hospital
{
    //oracle connection
    public class connection
    {
        //public static string connectionString = "User Id=HM_DATABASE;Password=1234film;Data Source=localhost:1521/xe;";
        // public static string connectionString = @"DATA SOURCE = localhost:1521/xe; USER ID=KERT; PASSWORD=1234film";
        //  public static string connectionString = @"DATA SOURCE=localhost:1521/xe; USER ID=kert; PASSWORD=1234film";
        //  public static string connectionString = "USER ID=kert;Password=1234film;DATA SOURCE=LOCALHOST:1521/xe;Connection Timeout=60;";
        public static string connectionString = @"DATA SOURCE=localhost:1521/xe;USER ID=22F-3331;Password=22F-3331";
        public static OracleConnection con = new OracleConnection(connectionString);
       // public static OracleCommand cmd = new OracleCommand();
        
        public static void openConnection()
        {

            //con.Open();
            try
            {
                con.Open();
               // Console.WriteLine("Connection Opened");
                MessageBox.Show("Connection Opened");

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    // Define the Users class
    public class Users
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public int UserPower { get; set; }
    }

    // Define the Person class
    public class Person : Users
    {
        public string CNIC { get; set; }
        public string Name { get; set; }
        public string PhoneNo { get; set; }
        public string Address { get; set; }
        public string Username { get; set; }
    }

    // Define the Patient class, inheriting from Person
    public class Patient : Person
    {
        public int PatientID { get; set; }
        public decimal Dues { get; set; }
        public string CurrentPatient { get; set; }
    }

    // Define the Staff class, inheriting from Person
    public class Staff : Person
    {
        public int StaffID { get; set; }
        public string Attendance { get; set; }
        public string Job { get; set; }
        public string Tasks { get; set; }
    }

    // Define the Appointment class
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int StaffID { get; set; }
        public string Status { get; set; }
        public DateTime AppointmentDate { get; set; }
    }

    // Define the Prescription class
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public int PatientID { get; set; }
        public int StaffID { get; set; }
        public DateTime Date { get; set; }
        public string Dosage { get; set; }
    }

    // Define the Salary class
    public class Salary
    {
        public int StaffID { get; set; }
        public decimal Amount { get; set; }
        public DateTime SalaryDate { get; set; }
    }

    // Define the Tasks class
    public class Tasks
    {
        public int TaskID { get; set; }
        public int StaffID { get; set; }
        public DateTime TaskDate { get; set; }
        public string TaskName { get; set; }
        public string Status { get; set; }
    }

    // Define the Revenue class
    public class Revenue
    {
        public int TransactionID { get; set; }
        public string Purpose { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
    }

    // Define the MedicalRecord class
    public class MedicalRecord
    {
        public int PatientID { get; set; }
        public string PastRecords { get; set; }
        public string CurrentIssues { get; set; }
        public string Tests { get; set; }
    }

    // Define the CustomerSupport class
    public class CustomerSupport
    {
        public int SupportID { get; set; }
        public int PatientID { get; set; }
        public int StaffID { get; set; }
        public string Inquiry { get; set; }
        public string Status { get; set; }
        public DateTime SupportDate { get; set; }
    }

    

    // Define the Seat class
    public class Seat
    {
        public int SeatNo { get; set; }
        public int PatientID { get; set; }
    }
}