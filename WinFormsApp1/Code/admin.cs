//using Newtonsoft.Json;
//using StudentManagementSystem;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Runtime.InteropServices;
//using System.Text;
//using System.Threading.Tasks;

//using System.Threading.Tasks;
//using System.Windows.Forms;
//using WinFormsApp1;

//namespace adminFile
//{
//    public class writer
//    {
//        public static string path;
        
//        public static int operator +(writer s, string[] data)// operator overloading for writing to file
//        {
//            admin.writeToTxt(data, path);
//            return 0;
//        }
//    }

//    public class admin
//    {
//        /// <summary>
//        /// using path combine to make the path flexible
//        /// </summary>
//        //public static string Studentpath = Path.Combine("data", "students.json");
//        //public static string Teacherpath = Path.Combine("data", "teachers.json");
//        //public static string pathLogin = Path.Combine("data", "login.txt");
//        //public static string timetablePath = Path.Combine("data", "TimeTables\\");
//        public static string Studentpath = "D:\\VS Projects\\FMS_FINAL_PROJECT\\WinFormsApp1\\data\\students.json";
//        public static string Teacherpath = "D:\\VS Projects\\FMS_FINAL_PROJECT\\WinFormsApp1\\data\\teachers.json";
//        public static string pathLogin = ("E:\\Assignments\\DS LAB\\FMS_FINAL_PROJECT-master\\WinFormsApp1\\data\\login.txt");
//        public static string timetablePath = "D:\\VS Projects\\FMS_FINAL_PROJECT\\WinFormsApp1\\data\\TimeTables\\";
//        public static void writeToTxt(string[] data, string path)
//        {
//            using (StreamWriter writer = new StreamWriter(@path, true)) //true to append data to the file
//            {
//                writer.WriteLine(string.Join(",", data));
//            }
//        }

        
//        public static List<T> ReadJsonFile<T>(string filePath)
//        {
//            if (!File.Exists(filePath))
//            {
//                MessageBox.Show("File not found", "ERROR");
//                Environment.Exit(0);
//            }

//            string fileContents = File.ReadAllText(filePath);
//            List<T> deserializedObjects = JsonConvert.DeserializeObject<List<T>>(fileContents);

//            return deserializedObjects;
//        }
//        //public static void WriteStudent(List<Student> deserializedStudent)
//        //{
//        //    string path = "D:\\VS Projects\\FMS_FINAL_PROJECT\\WinFormsApp1\\data\\students.json";
//        //    var json = JsonConvert.SerializeObject(deserializedStudent);
//        //    // string json = JsonConvert.SerializeObject(s1);
//        //    System.IO.File.WriteAllText(path, json);

//        //}
//        public static void WriteJsonFile<T>(List<T> data, string filePath)
//        {
//            string json = JsonConvert.SerializeObject(data);
//            File.WriteAllText(filePath, json);
//        }
       
//        public static Student getSpecificStudent(string roll)
//        {
//            List<Student> students = ReadJsonFile<Student>(Studentpath);
           
//            Student student = students.FirstOrDefault(s => s.RollNo == roll.ToUpper());
//            return student;
//        }
//        public static Teacher getSpecificTeacher(string TID)
//        {
//            List<Teacher> Teachers = ReadJsonFile<Teacher>(Teacherpath);

//            Teacher Teacher = Teachers.FirstOrDefault(s => s.tid == TID.ToUpper());
//            return Teacher;
//        }

       
//    }
//}
