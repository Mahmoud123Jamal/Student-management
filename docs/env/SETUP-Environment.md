============================================================
Student Management System
Environment Setup From Scratch
============================================================

These steps are written for Windows, from a fresh machine to a running
application.

------------------------------------------------------------
STEP 1: Download the requirements
------------------------------------------------------------
You need four things, all of them free:

1) .NET 10 SDK
   From: https://dotnet.microsoft.com/download
   Choose ".NET 10 SDK" for Windows.

2) Visual Studio 2022 (latest update) or newer
   From: https://visualstudio.microsoft.com/downloads/
   The free Community edition is enough.
   During installation select the workload:
   ".NET desktop development"
   This is what brings in Windows Forms.

3) SQL Server Express
   From: https://www.microsoft.com/sql-server/sql-server-downloads
   Choose the free "Express" edition.

4) SQL Server Management Studio (SSMS) - optional but strongly recommended
   From: https://aka.ms/ssms
   It gives you a proper interface for running the database scripts.

------------------------------------------------------------
STEP 2: Install SQL Server Express
------------------------------------------------------------
1. Run the installer and choose "Basic".
2. Keep the instance name as SQLEXPRESS.
   (This matters: the application looks for .\SQLEXPRESS)
3. Choose Authentication Mode: Mixed Mode, and set a password for the sa
   account.
4. Finish the installation.

To confirm the server is running:
- Press Windows + R and type services.msc
- Find the service named: SQL Server (SQLEXPRESS)
- It must be Running.

------------------------------------------------------------
STEP 3: Create the database
------------------------------------------------------------
1. Open SSMS.
2. On the connection screen:
   Server name:    .\SQLEXPRESS
   Authentication: Windows Authentication
   Click Connect.
3. Click New Query.
4. Type the following and run it (F5):

   CREATE DATABASE test;
   GO

   Important: the scripts themselves start with USE test, so the database
   must exist before you run them.

5. From File > Open > File, open DatabaseSetup.sql and run it (F5).
   This creates all tables, the view, and the grade scale.

6. Then open DemoData.sql and run it (F5).
   This inserts the demo data:
   1 admin, 6 doctors, 3 assistants, 188 subjects, 200 students, 3696 results,
   798 registrations.

   (Optional) FullTest.sql contains extra database-level checks.

The order matters: DatabaseSetup.sql first, then DemoData.sql.

------------------------------------------------------------
STEP 4: Open and run the project
------------------------------------------------------------
1. Open Visual Studio.
2. Choose Open a project or solution.
3. Select the file: StudentManagement.csproj
4. Wait a moment while Visual Studio restores the packages
   (System.Data.SqlClient comes from NuGet automatically).
5. Press F5 or the Start button.

The start screen opens with four buttons: Admin, Doctor, Student, Assistant.

------------------------------------------------------------
STEP 5: The database connection string
------------------------------------------------------------
The connection string lives in DatabaseConnection.cs:

   Data Source=.\SQLEXPRESS;Initial Catalog=test;Integrated Security=True

What each part means:
- Data Source: the server name. If you renamed the instance, change it here.
- Initial Catalog: the database name, which is test.
- Integrated Security=True: the application connects with the permissions of
  the Windows account running it, with no password.

If you are running on a machine with a different SQL Server edition (LocalDB,
for example), change only this line. No other file needs to change.

------------------------------------------------------------
COMMON PROBLEMS AND FIXES
------------------------------------------------------------
Problem: Cannot open database "test" requested by the login
Fix: The database does not exist. Go back to Step 3 and run
     CREATE DATABASE test.

Problem: A network-related or instance-specific error occurred
Fix: The SQL Server (SQLEXPRESS) service is stopped, or the server name is
     wrong. Open services.msc and start the service, and confirm the name is
     .\SQLEXPRESS

Problem: Login failed for user
Fix: The application uses Windows Authentication, so it must run under an
     account that has access to the instance (a local Administrator is the
     simplest case).

Problem: Windows Forms is missing in Visual Studio
Fix: The ".NET desktop development" workload is not installed. Run the Visual
     Studio Installer and add it.

Problem: The target framework is not supported
Fix: The .NET 10 SDK is not installed. Download it from the link in Step 1.

Problem: NuGet cannot find System.Data.SqlClient
Fix: Make sure the network connection is working, then run
     Build > Restore NuGet Packages

------------------------------------------------------------
RUNNING ON ANOTHER MACHINE
------------------------------------------------------------
If you hand the project to a different machine, that machine needs:
1. .NET 10 Desktop Runtime (or the .NET 10 SDK if it will open the code)
2. SQL Server Express with the same instance name
3. The test database, created with the same scripts

Alternatively, publish from Visual Studio:
Build > Publish > Folder, which produces a ready-to-run build.
