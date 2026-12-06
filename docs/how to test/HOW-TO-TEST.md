============================================================
Student Management System
Step-by-Step Testing Guide
============================================================

Before you start, make sure the environment is set up and the database is
created. See SETUP-Environment.txt if you have not done that yet.

------------------------------------------------------------
DEMO LOGIN CREDENTIALS
------------------------------------------------------------
Admin:
   Username: admin
   Password: admin123

Doctor:
   Full Name: Ahmed Samir
   Password:  doctor123

Assistant:
   Full Name: Yasmin Samy
   Password:  assistant123

Student:
   Student Number: 2024001
   Password:       123456
   (This student is Nourhan Helal, Computer Science, third year)

Note: in the demo data every doctor's password is doctor123, every
assistant's is assistant123, and every student's is 123456.

------------------------------------------------------------
TEST 1: START SCREEN
------------------------------------------------------------
1. Run the application.
2. Expected: a maximized screen with four buttons:
   Admin / Doctor / Student / Assistant
3. Maximize the window from the window's maximize button.
   Expected: the content scales with the window and stays centered, and the
   buttons do not overlap.

------------------------------------------------------------
TEST 2: ADMIN LOGIN
------------------------------------------------------------
1. Click Admin.
2. Enter Username: admin and a wrong Password, then click Login.
   Expected: an error message, and no login.
3. Enter admin / admin123.
   Expected: the dashboard opens with counts of subjects, doctors, students
   and assistants.
4. Compare the numbers with the demo data:
   Subjects = 188, Doctors = 6, Assistants = 3, Students = 200

------------------------------------------------------------
TEST 3: STUDENT MANAGEMENT (ADMIN)
------------------------------------------------------------
1. From the dashboard click Manage Students.
2. Expected: a grid with all students.
3. Type 2024001 in the search box.
   Expected: it filters to Nourhan Helal.
4. Click Add and insert a new student:
   Number:     2029999
   Name:       Test Student
   Department: Computer Science
   Year:       1
   Password:   123456
   Expected: the student appears in the grid.
5. Select the student, click Edit and change the name to Test Student Edited.
   Expected: the grid updates.
6. Select the student and click Delete.
   Expected: it disappears from the grid.
7. Click Back.
   Expected: you return to the dashboard.

Edge case: try adding a student with year 5.
Expected: the database rejects it (CHECK constraint between 1 and 4).

------------------------------------------------------------
TEST 4: DOCTOR AND ASSISTANT MANAGEMENT (ADMIN)
------------------------------------------------------------
1. From the dashboard click Manage Doctors.
2. Add a doctor: Full Name = Test Doctor, Department = Information Systems,
   Password = doctor123.
   Expected: it appears in the grid.
3. Try adding the same name again.
   Expected: rejected, because the doctor full name is UNIQUE.
4. Delete the doctor you just added.
5. Go back and click Manage Assistants.
6. Add an assistant: Test Assistant, Software Engineering, with supervisor
   Khaled Fouad.
   Expected: it appears in the grid with the correct supervisor name.

------------------------------------------------------------
TEST 5: STATISTICS (ADMIN)
------------------------------------------------------------
1. From the dashboard click Statistics.
2. Expected:
   - the number of doctors in each of the four departments
   - a list of doctors with their names and departments
   - the number of students in each academic year
3. Click the Back button.
   Expected: the Back button is centered, and it returns to the dashboard.

------------------------------------------------------------
TEST 6: RETURNING TO THE START SCREEN
------------------------------------------------------------
1. From the dashboard click Return to Start Screen.
   Expected: you are back on the start screen with the four buttons, and the
   application is still running.

2. From the admin screen click Exit.
   Expected: the screen closes and returns to the start screen - it does not
   close the whole application.

------------------------------------------------------------
TEST 7: DOCTOR LOGIN AND GRADING
------------------------------------------------------------
1. From the start screen click Doctor.
2. Enter a wrong name and click Login.
   Expected: the message "Wrong doctor name or password."
3. Enter Ahmed Samir / doctor123.
   Expected: the student projects screen opens for the subjects this doctor
   teaches.
4. Expected columns: student, subject, project title, file, and grade
   (empty if not graded yet).
5. Select a project and click Open File.
   Expected: the project file opens.
6. Give a grade of 70 and save.
   Expected: the grade is stored and appears in the grid.
7. Try a grade of 120.
   Expected: rejected. The grade is 0 to 100 only.
8. Enter the subject marks: midterm (0-20), practical (0-20), final (0-60),
   and save.
   Expected: the total score updates, and the pass/fail status is calculated
   automatically.

------------------------------------------------------------
TEST 8: STUDENT LOGIN
------------------------------------------------------------
1. From the start screen click Student.
2. Type letters instead of a number, for example: abc
   Expected: the message "The student number must be a number, for example
   2024001." The application must not crash or close.
3. Enter 9999999 / 123456
   Expected: an error message, no login.
4. Enter 2024001 / 123456
   Expected: the student screen opens showing:
   name, student number, department, year, GPA, passed / failed / remaining
   courses, and registered credit hours.

5. Confirm that the project grade is not part of the GPA calculation.
   The GPA is calculated from subject marks only (dbo.Results).

------------------------------------------------------------
TEST 9: COURSE REGISTRATION
------------------------------------------------------------
1. From the student screen click Course Registration.
2. Expected: the current term's courses (Fall 2026) for the student's year and
   department, with the hour limit shown (18 hours).
3. Select courses until you reach the maximum.
   Expected: the application prevents going above 18 credit hours.

Edge case: a student whose GPA is below 1.9
   Expected: the hour limit drops to 15 credit hours instead of 18.
   (The value lives in AcademicTerm.cs if you want to change it)

4. Save the registration.
   Expected: the registration is stored, and if one subject fails nothing is
   saved (transaction).

------------------------------------------------------------
TEST 10: PROJECT UPLOAD
------------------------------------------------------------
1. From the student screen click Submit Project.
2. Choose the subject and type the project title.
3. Click Browse and pick any file from the machine.
4. Click Submit.
   Expected: the project is stored and appears in the "My Submissions" list
   with the same title and file.

5. Sign in as the doctor for that subject.
   Expected: the project you uploaded appears on their screen, ready to grade.

------------------------------------------------------------
TEST 11: ASSISTANT LOGIN
------------------------------------------------------------
1. From the start screen click Assistant.
2. Enter Yasmin Samy / assistant123
   Expected: a screen showing:
   Name:       Yasmin Samy
   Department: Software Engineering
   Supervisor: Khaled Fouad
   and the students in the department.

3. Expected: there is no grading on the assistant screen - profile data only.

------------------------------------------------------------
TEST 12: PASS AND FAIL RULES
------------------------------------------------------------
This is the most important rule in the system, so test it directly:

- Midterm 16 + practical 18 + final 40 = 74, and the final is above 30
  Expected: PASS

- Midterm 20 + practical 20 + final 25 = 65, and the final is below 30
  Expected: FAIL, even though the total is above 50
  (the rule is: final at least 30 AND total at least 50)

- Midterm 10 + practical 10 + final 25 = 45
  Expected: FAIL

These rules are enforced inside the database as computed columns, so even if
someone edits a mark directly in SSMS, the pass/fail status is still correct.

------------------------------------------------------------
QUICK CHECKLIST
------------------------------------------------------------
[ ] The application opens on the start screen with four buttons
[ ] Admin logs in and sees the correct counts
[ ] Add / edit / delete student all work
[ ] Search by student number works
[ ] Statistics show correct numbers
[ ] Doctor logs in by name and grades a project
[ ] Doctor saves subject marks
[ ] Student logs in by number and sees their grades
[ ] Student registers courses within the 18 hour limit
[ ] Student uploads a project
[ ] Assistant logs in and sees profile data only
[ ] Pass and fail rules are correct in the edge cases
[ ] Every screen scales with the window with no overlap
