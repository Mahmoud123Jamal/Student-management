============================================================
Student Management System
Project Documentation
============================================================

1. OVERVIEW
-----------
A Windows desktop application for managing student records in a computer
science faculty. It covers four departments: Computer Science, Information
Systems, Software Engineering and Information Technology.

The system manages students, doctors (professors), teaching assistants,
subjects, course registration, grades, and student projects from upload
through grading.

The application has four fully separate login entry points - Admin, Doctor,
Student and Assistant. Each role signs in through its own door and only sees
its own screens. There is no overlap in permissions between roles.

2. TECHNOLOGY STACK
-------------------
- Language:       C#
- UI framework:   Windows Forms
- Runtime:        .NET 10 (net10.0-windows)
- Database:       SQL Server Express
- Data access:    System.Data.SqlClient 4.9.1
- Password hashing: SHA-256

3. PROJECT STRUCTURE
--------------------
Program.cs                  Application entry point, opens StartForm
StartForm                   Landing screen with four role buttons
LoginForm                   Admin login
DashboardForm               Admin dashboard
ManageStudentsForm          Student management (add/edit/delete/search)
ManageDoctorsForm           Doctor management
ManageAssistantsForm        Teaching assistant management
StatisticsForm              Detailed statistics
DoctorLoginForm             Doctor login
SubmissionsGradingForm      Project review, grading and subject marks
StudentLoginForm            Student login
StudentDataForm             Student profile and grades
CourseRegistrationForm      Course registration
SubmitProjectForm           Project upload
AssistantLoginForm          Assistant login
AssistantDataForm           Assistant profile, supervisor and department students
ScreenLayout.cs             Shared window layout (maximized, centered content)
database_connection.cs      Database connection string
database_queries.cs         All database operations in one place
security_helper.cs          Password hashing
AcademicTerm.cs             Current term constants and credit hour limits
Departments.cs              The four department names in one place

Every screen is split into two files: the main file holds the logic, and the
.Designer.cs file holds the UI control definitions - the standard Visual
Studio layout.

4. DATABASE
-----------
Database name: test

Tables:
- Users         : admin account (username and hashed password)
- Students      : students; the student number is the primary key (e.g. 2024001)
- Doctors       : professors; full name is unique
- Assistants    : teaching assistants; each one is linked to a supervising doctor
- Subjects      : courses, with year, term, department, credit hours and doctor
- GradeScale    : grading scale (A/B/C/D/F with the points used for the GPA)
- Registrations : which student registered which subject, in which year and term
- Results       : subject marks (midterm 20 + practical 20 + final 60)
- Submissions   : uploaded student projects and their grade

View:
- StudentGradeSummary : for each student, the number of graded courses,
  passed and failed courses, attempted and earned credit hours, and the GPA.

Relationships: all tables are linked with foreign keys. Deleting a student or
a subject cascades to its registrations and results (ON DELETE CASCADE),
while deleting a doctor leaves the subject or assistant without a supervisor
instead of deleting them (ON DELETE SET NULL).

5. ROLES AND PERMISSIONS
------------------------
ADMIN
- Dashboard with counts of subjects, doctors, students and assistants
- Student management: add, edit, delete, search
- Doctor management: add, edit, delete
- Assistant management: add, edit, delete, and assign the supervising doctor
- Detailed statistics: doctors and students per department and per year
- Return to the start screen

DOCTOR
- Signs in with full name and password
- Sees the student projects for the subjects they teach
- Grades a project from 0 to 100
- Opens the uploaded project file
- Saves subject marks (midterm 20 + practical 20 + final 60)

STUDENT
- Signs in with student number and password
- Sees their profile, grades and GPA
- Registers for term courses (maximum 18 credit hours)
- Uploads a project and sees their own submissions

ASSISTANT
- Signs in with full name and password
- Sees their profile: name, department, supervising doctor, and the students
  in their department
- No grading on the assistant screen

6. GRADING AND GPA LOGIC
------------------------
- Subject score = midterm (20) + practical (20) + final (60) = 100
- A student passes a subject only when the final is at least 30 AND the total
  is at least 50
- This rule is enforced inside the database as computed columns, so no screen
  can store a mark that breaks it
- GPA = sum of (subject points x credit hours) / total attempted credit hours
- A failed subject adds its hours to the denominator and zero points to the
  numerator, which is the standard GPA calculation
- The project grade (dbo.Submissions.Grade) is completely separate from the
  GPA calculation. It appears only on the doctor's project screen

7. REGISTRATION HOUR LIMITS
---------------------------
- Normal limit: 18 credit hours
- If the GPA is below 1.9: the limit drops to 15 credit hours
- These constants live in AcademicTerm.cs, one place to change them

8. SECURITY
-----------
- All passwords are stored as SHA-256 hashes; no plain-text password is stored
- All queries use parameters, so there is no SQL injection surface
- Course registration runs inside a single transaction, so if one subject
  fails, nothing is saved

9. USER INTERFACE
-----------------
- Consistent orange theme across every screen
- Every screen opens maximized, and the content scales with the window on
  both axes and stays centered (all of this lives in ScreenLayout.cs)
- Every screen has a Back button that returns to the previous screen, and an
  Exit button that closes the screen itself and returns to the start screen
  (it does not close the whole application)

10. RUNNING THE PROJECT
-----------------------
See SETUP-Environment.txt for the environment setup steps, and
HOW-TO-TEST.txt for the testing steps and demo login credentials.
