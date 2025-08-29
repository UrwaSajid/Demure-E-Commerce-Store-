using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsApp1
{
    public static class Session
    {
        public static string userID;
    }
    class Connection
    {
        public static string connectionString = "User Id=DBPROJECT;Password=project123;Data Source = localhost:1521/xe;";
    }

    public class Authentication
    {
        public (string Role, string UserId) Login(string inputName, string inputPassword)
        {
            OracleConnection con = new OracleConnection(Connection.connectionString);
            string role = "";
            string userId = "";
            try
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT ROLE, USERID FROM USERS WHERE USERNAME = :inputName AND PASSWORD = :inputPassword", con);
                cmd.Parameters.Add("inputName", inputName);
                cmd.Parameters.Add("inputPassword", inputPassword);
                OracleDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    role = dr["ROLE"] != DBNull.Value ? dr["ROLE"].ToString() : "";
                    userId = dr["USERID"] != DBNull.Value ? dr["USERID"].ToString() : "";
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

            return (role, userId);
        }
    }

    public class Estore
    {
        public void Signup(string username, string password , string role, string firstname, string lastname, string country, string gender, string email)
        {
            OracleConnection con = new OracleConnection(Connection.connectionString);
            try
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("INSERT INTO USERS (USERNAME, PASSWORD, ROLE, FIRSTNAME, LASTNAME, COUNTRY, GENDER, EMAIL ) VALUES (:username, :password, :role, :firstname, :lastname, :country, :gender, :email)", con);
                cmd.Parameters.Add("username", username);
                cmd.Parameters.Add("password", password);
                cmd.Parameters.Add("role", role);
                cmd.Parameters.Add("firstname", firstname);
                cmd.Parameters.Add("lastname", lastname);
                cmd.Parameters.Add("country", country);
                cmd.Parameters.Add("gender", gender);
                cmd.Parameters.Add("email", email);
                cmd.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }



    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new logIn_signUp());
        }
    }
}
