//#include"FMS.h"
//#include <iomanip>
//#include<conio.h>
//bool goBack();
//using namespace std;
//void administratorMenu(Administrator&);
//void studentMenu(Student&);
//void teacherMenu(Teacher&);
//void hodMenu(HOD&);
//int main()
//{
//    fstream file;
//    char choice;    
//    choice = 48 + signIntoSystem(file);
//    if(choice != 0)
//        cout << "Signed In\n";
//    system("pause");
//    bool flag;
//    do
//    {
//        flag = false;
//        switch (choice)
//        {
//        case '1':
//        {
//            cout << "sdsd";
//            Administrator admin;
//            administratorMenu(admin);
//            break;
//        }
//        case '2':
//        {
//            HOD hod;
//            hodMenu(hod);
//            flag = goBack();
//            break;
//        }
//        case '3':
//        {
//
//            Teacher teacher;
//            teacherMenu(teacher);
//            flag = goBack();
//            break;
//        }
//        case '4':
//        {
//            Student student;
//            studentMenu(student);
//            flag = goBack();
//            break;
//        }
//        case '5':
//        {
//            
//            flag = goBack();
//            break;
//        }
//        case '6':
//        {
//            cout << "Exiting the program...\n";
//            flag = false;
//            break;
//        }
//        default:
//        {
//            cout << "Wrong input..." << "\nplease try again!\n";
//            flag = true;
//        }
//        }
//    } while (flag);
//    
//   
//    system("pause");
//    return 0;
//}
//void administratorMenu(Administrator& admin)
//{
//    bool flag;
//    char choice;
//    do
//    {
//        flag = false;
//        cin.clear();
//        system("cls");
//        cout << setw(42) << "***************************\n";
//        cout << setw(38) << "Adminisitrator Menu\n";
//        cout << setw(44) << "***************************\n\n\n";
//        cout << "1) Add Course\n"
//            << "2) Add New Student\n"
//            << "3) Edit Student\n"
//            << "4) Add New Teacher\n"
//            << "5) Edit Teacher\n"
//            << "6) Print Students\n"
//            << "7) Print Teachers\n"
//            << "8) Exit\n"
//            << "\n\nChoose one: ";
//        cin >> choice;
//        cin.ignore();
//        switch (choice)
//        {
//        case '1':
//        {
//            admin.addCourse();
//            flag = goBack();
//            break;
//        }
//        case '2':
//        {
//            admin.addStudent();
//            flag = goBack();
//            break;
//        }
//        case '3':
//        {
//            Student student;
//            admin.editStudent(student);
//            flag = goBack();
//            break;
//        }
//        case '4':
//        { admin.addTeacher();
//        flag = goBack();
//        break;
//        }
//        case '5':
//        {
//            admin.editTeacher();
//            flag = goBack();
//            break;
//        }
//        case '6':
//        {
//            admin.viewStudent();
//            flag = goBack();
//            break;
//        }
//        case '7':
//        {
//            admin.viewTeacher();
//            flag = goBack();
//            break;
//        }
//        case '8':
//        {
//            cout << "Exiting the program...\n";
//            flag = false;
//            break;
//        }
//        default:
//        {
//            cout << "Wrong input..." << "\nplease try again!\n";
//            flag = true;
//        }
//        }
//        
//    } while (flag);
//}
//void studentMenu(Student& std)
//{
//    bool flag;
//    char choice;
//    do
//    {
//        flag = false;
//        cin.clear();
//        system("cls");
//        cout << setw(42) << "***************************\n";
//        cout << setw(34) << "Student Menu\n";
//        cout << setw(44) << "***************************\n\n\n";
//        cout << "1) View Attendance\n"
//            << "2) View Marks\n"
//            << "3) View Grades\n"
//            << "4) View Registered Courses\n"
//            << "5) View Fee Status\n"            
//            << "6) Exit\n"
//            << "\n\nChoose one: ";
//        cin >> choice;
//        cin.ignore();
//        switch (choice)
//        {
//        case '1':
//        {
//            std.viewAttendance();
//            flag = goBack();
//            break;
//        }
//        case '2':
//        {
//            std.viewMarks();
//            flag = goBack();
//            break;
//        }
//        case '3':
//        {
//            std.viewGrade();
//            flag = goBack();
//            break;
//        }
//        case '4':
//        { std.viewRegisteredCourses();
//        flag = goBack();
//        break;
//        }
//        case '5':
//        {
//            std.viewFeeStatus();
//            flag = goBack();
//            break;
//        }
//        
//        case '6':
//        {
//            cout << "Exiting the program...\n";
//            flag = false;
//            break;
//        }
//        default:
//        {
//            cout << "Wrong input..." << "\nplease try again!\n";
//            flag = true;
//        }
//        }
//
//    } while (flag);
//}
//void teacherMenu(Teacher& teacher)
//{
//    bool flag;
//    char choice;
//    do
//    {
//        flag = false;
//        cin.clear();
//        system("cls");
//        cout << setw(42) << "***************************\n";
//        cout << setw(34) << "Teacher Menu\n";
//        cout << setw(44) << "***************************\n\n\n";
//        cout << "1) Assign Marks\n"
//            << "2) Assign Grade\n"
//            << "3) Mark Attendance\n"
//            << "4) View Teacher Timetabe\n"        
//            << "5) Exit\n"
//            << "\n\nChoose one: ";
//        cin >> choice;
//        cin.ignore();
//        switch (choice)
//        {
//        case '1':
//        {
//            teacher.assignMarks();
//            flag = goBack();
//            break;
//        }
//        case '2':
//        {
//            teacher.assignGrade();
//            flag = goBack();
//            break;
//        }
//        case '3':
//        {
//            teacher.markAttendance();
//            flag = goBack();
//            break;
//        }
//        case '4':
//        {
//        teacher.teacherTimetable();
//        flag = goBack();
//        break;
//        }        
//
//        case '5':
//        {
//            cout << "Exiting the program...\n";
//            flag = false;
//            break;
//        }
//        default:
//        {
//            cout << "Wrong input..." << "\nplease try again!\n";
//            flag = true;
//        }
//        }
//
//    } while (flag);
//}
//void hodMenu(HOD& hod)
//{
//    bool flag;
//    char choice;
//    do
//    {
//        flag = false;
//        cin.clear();
//        system("cls");
//        cout << setw(42) << "***************************\n";
//        cout << setw(33) << "HOD Menu\n";
//        cout << setw(44) << "***************************\n\n\n";
//        cout << "1) Make HOD a Teacher\n"           
//            <<"2) Open Student Module\n"
//            << "3) Open Teacher Module\n"
//            << "4) View Students\n"
//            << "5) View Teachers\n"            
//            << "6) Exit\n"
//            << "\n\nChoose one: ";
//        cin >> choice;
//        cin.ignore();
//        switch (choice)
//        {
//        case '1':
//        {
//            ///teacher will be retrieved from a file and then constructed.
//            Teacher teacher;
//            Teacher *t = &teacher;
//            hod.setTeacher(t);
//            flag = goBack();
//            break;
//        }
//        case '2':
//        {
//            studentMenu(hod);
//            flag = goBack();
//            break;
//        }
//        case '3':
//        {
//            teacherMenu(hod);
//            flag = goBack();
//            break;
//        }
//        case '4':
//        {
//            hod.viewStudent();
//            flag = goBack();
//            break;
//        }
//        case '5':
//        {
//            hod.viewTeacher();
//            flag = goBack();
//            break;
//        }
//        case '6':
//        {
//            cout << "Exiting the program...\n";
//            flag = false;
//            break;
//        }
//        default:
//        {
//            cout << "Wrong input..." << "\nplease try again!\n";
//            flag = true;
//        }
//        }
//
//    } while (flag);
//}
//// GO BACK TO MAIN MENU
//bool goBack()
//{
//    char press;
//    bool flag = false;
//    cout << "\nIf you want to go back press any button \nTo exit press 0\n";
//    press = _getch();
//    if (press != '0')
//    {
//        flag = true;
//    }
//
//    return flag;
//}