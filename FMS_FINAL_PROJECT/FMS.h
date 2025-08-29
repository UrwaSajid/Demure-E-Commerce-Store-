#include<iostream>
#include<string>
#include<fstream>

using namespace std;
//#define CLASS_DECLSPEC __declspec(dllexport)

/// <summary>
/// /////////////PERSON ABSTRACT CLASS////////////////
/// </summary>
class /*CLASS_DECLSPEC */SysLogin
{
	string userName, password;
	public:
		SysLogin();
		SysLogin(string, string);
		void setUserName(string);
		void setPassword(string);
		string getUserName();
		string getPassword();
};
class /*CLASS_DECLSPEC*/ Person : public SysLogin
{
	//friend void signIntoSystem(fstream&);
public:
	Person();

	string fName;
	string lName;
	string gender;
	string contactNo;
	
	string qualification;
	virtual ~Person() = 0;
	void setFName(string);
	void setLName(string);
	void setGender(string);
	void setContactNo(string);
	
	void setQualification(string);
	string getFName();
	string getLName();
	string getGender();
	string getContactNo();
	
	string getQualification();

};

class/* CLASS_DECLSPEC */Marks {

	float quiz[10];
	float assignment[5];
	float mid[2];
	float final;
	float total;
	static int totQuiz;
	static int totAssignment;
	//virtual	~Marks() = 0;
public:
	Marks();
	void setQuizMarks(float marks, int index);
	void setAssignmentMarks(float marks, int index);
	void setMid1Marks(float marks);
	void setMid2Marks(float marks);
	void setFinalMarks(float marks);
	void addQuiz();
	void addAssignment();
	float getMid1Marks();
	float getMid2Marks();
	float getFinalMarks();
	int getTotQuiz() const;
	int getTotAssignment() const;
	float getQuizMarks(int index);
	float getAssignmentMarks(int index);
};
class /*CLASS_DECLSPEC*/ Attendance {
	string date;
	bool status;
	public:
		Attendance();
		void setDate(string);
		void setStatus(bool);
		string getDate();
		bool getStatus();
};
//int signIntoSystem(fstream&);
class /*CLASS_DECLSPEC*/ Course {
	string courseName;
	string courseCode;
	string courseInstructor;
	string courseSection;
	char grade;
	Marks marks;
public:
	Attendance attendance;
	void setCourseName(string);
	void setCourseCode(string);
	void setCourseInstructor(string);
	void setCourseSection(string);
	void setGrade(char);
	string getCourseName();
	string getCourseCode();
	string getCourseInstructor();
	string getCourseSection();
	char getGrade();
	//void viewMarks();

};
/// <summary>
/// /////////////STUDENT CLASS////////////////
/// 
class /*CLASS_DECLSPEC*/ Student : public Person
{
	//friend int signIntoSystem(fstream&);
private:
	string rollNo;
	float gpa;
	string section;
	string department;
	Course *course;


public:
	Student();
	//methods to view attendance, marks, grade, registered courses
	//void viewAttendance();
	//void viewMarks();
	//void viewGrade();
	//void viewFeeStatus();
	//void viewRegisteredCourses();
	//getters and setters
	void setRollNo(string);
	void setGpa(float);
	void setSection(string);
	void setDepartment(string);
	void setCourse(Course*);
	string getRollNo();
	float getGpa();
	string getSection();
	string getDepartment();
	Course* getCourse();
	//getters and setters

};
/// <summary>
/// ///////////////TEACHER CLASS////////////////
/// 
class /* CLASS_DECLSPEC*/ Teacher : public Person
{
	//friend int signIntoSystem(fstream&);
	string department;
public:
	Teacher();
	/*void teacherTimetable();
	void assignMarks();
	void assignGrade();
	void markAttendance();*/
	
	
};
/// <summary>
/// //////////////ADMINISTRATOR CLASS///////////
/// </summary>
class/* CLASS_DECLSPEC*/ Administrator : public Person
{
	//friend int signIntoSystem(fstream&);
	
public:
	Administrator();
	/*void addCourse();
	void addStudent();
	void addTeacher();
	void editStudent(Student&);
	void editTeacher();
	void viewStudent();
	void viewTeacher();*/
	~Administrator(){}
};
/// <summary>
/// ///////////////HOD CLASS////////////////
/// 
class/* CLASS_DECLSPEC*/ HOD :virtual public Student,virtual public Teacher,virtual public Administrator
{
	//friend int signIntoSystem(fstream&);
public:
	HOD();
	Teacher* teacher;
	void setTeacher(Teacher*);
};
/// <summary>
