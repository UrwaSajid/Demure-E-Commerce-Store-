#include"FMS.h"
//void Administrator::setFName(string fName) {
//	this->fName = fName;
//}
// SysLogin MOdule
// 
// 
SysLogin::SysLogin() {
	userName = "user";
	password = "pass";
}
SysLogin::SysLogin(string userName, string password) {
	this->userName = userName;
	this->password = password;
}
void SysLogin::setUserName(string userName) {
	this->userName = userName;
}
void SysLogin::setPassword(string password) {
	this->password = password;
}
string SysLogin::getUserName() {
	return userName;
}
string SysLogin::getPassword() {
	return password;
}


//PERSON MODULE
// 
// 
Person::Person() {
	fName = "no-name";
	lName = "no-name";
	gender = "N/A";
	contactNo = "0000-0000000";
	
}
void Person::setFName(string fName) {
	this->fName = fName;
}
void Person::setLName(string lName) {
	this->lName = lName;
}
void Person::setGender(string gender) {
	this->gender = gender;
}
void Person::setContactNo(string contactNo) {
	this->contactNo = contactNo;
}

void Person::setQualification(string qualification) {
	this->qualification = qualification;
}
string Person::getFName() {
	return fName;
}
string Person::getLName() {
	return lName;
}
string Person::getGender() {
	return gender;
}
string Person::getContactNo() {
	return contactNo;
}

string Person::getQualification() {
	return qualification;
}


Person::~Person() {
}
//STUDENTS MODULE
//
void Student::viewAttendance() {
	//cout << "Attendance\n";
}

void Student::viewMarks() {
	//cout << "Marks\n";
	//cout<<course[0].marks.getMid1Marks();
}
void Student::viewGrade() {
	//cout << "Grade\n";
}
void Student::viewFeeStatus() {
	//cout << "Fee Status\n";
}
void Student::viewRegisteredCourses() {
	//cout << "Registered Courses\n";
}
void Student::setRollNo(string rollNo) {
	this->rollNo = rollNo;
}
void Student::setGpa(float gpa) {
	this->gpa = gpa;
}
void Student::setSection(string section) {
	this->section = section;
}
void Student::setDepartment(string department) {
	this->department = department;
}
void Student::setCourse(Course* course) {
	this->course = course;
}
Course* Student::getCourse() {
	return course;
}
string Student::getRollNo() {
	return rollNo;
}
float Student::getGpa() {
	return gpa;
}
string Student::getSection() {
	return section;
}
string Student::getDepartment() {
	return department;
}
Student::Student() {
	
	rollNo = "18F-0000";
	gpa = 0.0;
	section = "A";
	course = nullptr;
}

///// ADMINISTRATOR MODULE
//
Administrator::Administrator() {

}
void Administrator::addCourse() {
	//cout << "Course Added\n";
}
void Administrator::addStudent() {
	//cout << "Student Added\n";
}
//void Administrator::addHOD() {
//	cout << "HOD Added\n";
//}
void Administrator::addTeacher() {
//	cout << "Teacher Added\n";
}
void Administrator::viewStudent() {
	//cout << "Student Viewed\n";
}
void Administrator::viewTeacher() {
	//cout << "Teacher Viewed\n";
}
void Administrator::editStudent(Student&) {
//	cout << "Student Edited\n";
}
void Administrator::editTeacher() {
	//cout << "Teacher Edited\n";
}
///////TEACHER MODULE
//
Teacher::Teacher() {

}
void Teacher::teacherTimetable()
{
	//cout << "Teacher Timetable" << endl;
}
void Teacher::assignMarks()
{
	//cout << "Assign Marks" << endl;
}
void Teacher::assignGrade()
{
	//cout << "Assign Grade" << endl;
}
void Teacher::markAttendance()
{
	//cout << "Mark Attendance" << endl;
}
//void Teacher::viewAttendance()
//{
//	cout << "View Attendance" << endl;
//}
///HOD MODULE
//
HOD::HOD(){
	
}
void HOD::setTeacher(Teacher* t) {
	//cout<<"Teacher Assigned\n";
}
//ATTENDANCE //////////////////////
//
Attendance::Attendance() {
	date = "00-00-0000";
	status = false;
}
void Attendance::setDate(string date) {
	this->date = date;
}
void Attendance::setStatus(bool status) {
	this->status = status;
}
string Attendance::getDate() {
	return date;
}
bool Attendance::getStatus() {
	return status;
}
/////COURSE////////
//
void Course::setCourseCode(string courseCode) {
	this->courseCode = courseCode;
}
void Course::setCourseName(string courseName) {
	this->courseName = courseName;
}
void Course::setCourseInstructor(string courseInstructor) {
	this->courseInstructor = courseInstructor;
}
void Course::setCourseSection(string courseSection) {
	this->courseSection = courseSection;
}
void Course::setGrade(char) {
	this->grade = grade;
}
string Course::getCourseCode() {
	return courseCode;
}
string Course::getCourseName() {
	return courseName;
}
string Course::getCourseInstructor() {
	return courseInstructor;
}
string Course::getCourseSection() {
	return courseSection;
}
char Course::getGrade() {
	return grade;
}
void Course::viewMarks() {
	/*for (int i = 0; i < marks.getTotQuiz(); ++i)
		cout << "Quiz " << i + 1 << ": " << marks.getQuiz(i) <<endl;
	for (int i = 0; i < marks.getTotAssignment(); ++i)
		cout << "Assignment " << i + 1 << ": " << marks.getAssignment(i) << endl;*/
}

//////MARKS//////
// 
int Marks::totQuiz = 0;
int Marks::totAssignment = 0;
void Marks::setQuizMarks(float marks, int index) {
	quiz[index-1] = marks;
}

void Marks::setAssignmentMarks(float marks, int index) {
	assignment[index-1] = marks;
}
void Marks::setMid1Marks(float marks) {
	mid[0] = marks;
}
void Marks::setMid2Marks(float marks) {
	mid[1] = marks;
}
void Marks::setFinalMarks(float marks) {
	final = marks;
}
float Marks::getQuizMarks(int index) {
	return quiz[index];
}
float Marks::getAssignmentMarks(int index) {
	return assignment[index];
}
void Marks::addQuiz() {
	totQuiz++;
}
void Marks::addAssignment() {
	totAssignment++;
}
float Marks::getMid1Marks() {
	return mid[0];
}
float Marks::getMid2Marks() {
	return mid[1];
}
float Marks::getFinalMarks() {
	return final;
}
int Marks::getTotQuiz() const {
	return totQuiz;
}
int Marks::getTotAssignment() const {
	return totAssignment;
}
Marks::Marks() {
	for (int i = 0; i < 5; i++) {
		quiz[i] = 0.0;
		assignment[i] = 0.0;
	}
	mid[0] = 0.0;
	mid[1] = 0.0;
	final = 0.0;
}

////SIGN IN TO SYSTEM MODULE
//
//int signIntoSystem(fstream& fin) {
//	string userName = "admin", password = "admin";
//	cout << "Pleae input username: ";
//	cin >> userName;
//	cout << "Please input password: ";
//	cin >> password;
//	///we inputed from file
//	
//	if (userName == "admin" && password == "admin") {
//		return 1;
//	}
//	else if (userName == "hod" && password == "hod") {
//		return 2;
//	}
//	else if (userName == "teacher" && password == "teacher") {
//		return 3;
//	}
//	else if (userName == "student" && password == "student") {
//		return 4;
//	}
//	else {
//		return 0;
//	}
//}