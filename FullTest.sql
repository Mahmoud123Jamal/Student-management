USE test;
GO

SET NOCOUNT ON;

DECLARE @expected INT;
DECLARE @got INT;
DECLARE @gotText NVARCHAR(100);
DECLARE @expectedText NVARCHAR(100);
DECLARE @passedCount INT = 0;
DECLARE @failedCount INT = 0;
DECLARE @line NVARCHAR(300);
DECLARE @testStudent INT = 2099001;
DECLARE @testDoctor INT;
DECLARE @testSubject INT;
DECLARE @testAssistant INT;

PRINT '============================================================';
PRINT ' Student Management System - full test';
PRINT '============================================================';

-- ---------- 1. connection and structure ----------
SET @expectedText = N'test';
SELECT @gotText = DB_NAME();
IF @gotText = @expectedText
BEGIN
    SET @passedCount = @passedCount + 1;
    SET @line = N'CHECK 01 | connected database | expected test | got ' + @gotText + N' | PASS';
END
ELSE
BEGIN
    SET @failedCount = @failedCount + 1;
    SET @line = N'CHECK 01 | connected database | expected test | got ' + @gotText + N' | FAIL';
END
PRINT @line;

SET @expected = 9;
SELECT @got = COUNT(*) FROM sys.tables
WHERE name IN ('Users','Students','Doctors','Assistants','Subjects','Registrations','Results','GradeScale','Submissions');
SET @line = N'CHECK 02 | the nine tables exist | expected 9 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = @expected THEN N'PASS' ELSE N'FAIL' END;
IF @got = @expected SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SET @expected = 1;
SELECT @got = COUNT(*) FROM sys.views WHERE name = 'StudentGradeSummary';
SET @line = N'CHECK 03 | the GPA view exists | expected 1 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = @expected THEN N'PASS' ELSE N'FAIL' END;
IF @got = @expected SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- ---------- 2. the demo data that should be there ----------
SELECT @got = COUNT(*) FROM dbo.Students;
SET @line = N'CHECK 04 | students loaded | expected 200 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 200 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 200 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Doctors;
SET @line = N'CHECK 05 | doctors loaded | expected 6 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 6 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 6 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Assistants;
SET @line = N'CHECK 06 | assistants loaded | expected 3 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 3 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 3 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Subjects;
SET @line = N'CHECK 07 | subjects loaded | expected 188 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 188 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 188 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Results;
SET @line = N'CHECK 08 | results loaded | expected 3696 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 3696 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 3696 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Subjects WHERE DoctorId IS NOT NULL;
SET @line = N'CHECK 09 | subjects that have a doctor | expected 188 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 188 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 188 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- ---------- 3. the pass rule ----------
SELECT @got = COUNT(*) FROM dbo.Results WHERE FinalScore >= 30 AND TotalScore >= 50 AND IsPassed = 0;
SET @line = N'CHECK 10 | pass rule never broken (passed marks marked failed) | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Results WHERE (FinalScore < 30 OR TotalScore < 50) AND IsPassed = 1;
SET @line = N'CHECK 11 | pass rule never broken (failed marks marked passed) | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- ---------- 4. insert, update and delete, inside a transaction ----------
BEGIN TRANSACTION;

INSERT INTO dbo.Students (StudentId, FullName, Department, AcademicYear, PasswordHash)
VALUES (@testStudent, N'Test Student', N'Computer Science', 1, N'0000000000000000000000000000000000000000000000000000000000000000');

SELECT @got = COUNT(*) FROM dbo.Students WHERE StudentId = @testStudent;
SET @line = N'CHECK 12 | insert a student | expected 1 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 1 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 1 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

UPDATE dbo.Students SET FullName = N'Test Student Renamed' WHERE StudentId = @testStudent;
SET @gotText = (SELECT FullName FROM dbo.Students WHERE StudentId = @testStudent);
SET @line = N'CHECK 13 | update a student | expected Test Student Renamed | got ' + @gotText + N' | ' + CASE WHEN @gotText = N'Test Student Renamed' THEN N'PASS' ELSE N'FAIL' END;
IF @gotText = N'Test Student Renamed' SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

INSERT INTO dbo.Doctors (FullName, Department, PasswordHash)
VALUES (N'Test Doctor', N'Computer Science', N'0000000000000000000000000000000000000000000000000000000000000000');
SELECT @testDoctor = DoctorId FROM dbo.Doctors WHERE FullName = N'Test Doctor';
SET @line = N'CHECK 14 | insert a doctor | expected an id above 0 | got ' + CAST(@testDoctor AS NVARCHAR(10)) + N' | ' + CASE WHEN @testDoctor > 0 THEN N'PASS' ELSE N'FAIL' END;
IF @testDoctor > 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

INSERT INTO dbo.Assistants (FullName, Department, DoctorId, PasswordHash)
VALUES (N'Test Assistant', N'Computer Science', @testDoctor, N'0000000000000000000000000000000000000000000000000000000000000000');
SELECT @testAssistant = AssistantId FROM dbo.Assistants WHERE FullName = N'Test Assistant';
SET @line = N'CHECK 15 | insert an assistant under a doctor | expected an id above 0 | got ' + CAST(@testAssistant AS NVARCHAR(10)) + N' | ' + CASE WHEN @testAssistant > 0 THEN N'PASS' ELSE N'FAIL' END;
IF @testAssistant > 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- the Courses column of Manage Doctors: it counts the subjects of the doctor
SELECT @testSubject = MIN(SubjectId) FROM dbo.Subjects;
UPDATE dbo.Subjects SET DoctorId = @testDoctor WHERE SubjectId = @testSubject;
SELECT @got = COUNT(*) FROM dbo.Subjects WHERE DoctorId = @testDoctor;
SET @line = N'CHECK 16 | assign a subject to a doctor, then count his courses | expected 1 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 1 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 1 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

INSERT INTO dbo.Registrations (StudentId, SubjectId, AcademicYear, TermNumber)
VALUES (@testStudent, @testSubject, 1, 1);
SELECT @got = COUNT(*) FROM dbo.Registrations WHERE StudentId = @testStudent;
SET @line = N'CHECK 17 | register a student in a subject | expected 1 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 1 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 1 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- 40 coursework + 10 final = 50 total, but the final is under 30, so this must fail
INSERT INTO dbo.Results (StudentId, SubjectId, AcademicYear, TermNumber, MidtermScore, PracticalScore, FinalScore)
VALUES (@testStudent, @testSubject, 1, 1, 20, 20, 10);
SELECT @got = IsPassed FROM dbo.Results WHERE StudentId = @testStudent AND SubjectId = @testSubject;
SET @line = N'CHECK 18 | 40 coursework + 10 final must fail | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- the same 50 total with a final of 30 must pass
UPDATE dbo.Results SET MidtermScore = 10, PracticalScore = 10, FinalScore = 30
WHERE StudentId = @testStudent AND SubjectId = @testSubject;
SELECT @got = IsPassed FROM dbo.Results WHERE StudentId = @testStudent AND SubjectId = @testSubject;
SET @line = N'CHECK 19 | 20 coursework + 30 final must pass | expected 1 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 1 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 1 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- a good final but a total under 50 must fail
UPDATE dbo.Results SET MidtermScore = 2, PracticalScore = 2, FinalScore = 40
WHERE StudentId = @testStudent AND SubjectId = @testSubject;
SELECT @got = IsPassed FROM dbo.Results WHERE StudentId = @testStudent AND SubjectId = @testSubject;
SET @line = N'CHECK 20 | final 40 with total 44 must fail | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

-- the GPA view must show the row and a GPA between 0 and 4
UPDATE dbo.Results SET MidtermScore = 18, PracticalScore = 18, FinalScore = 54
WHERE StudentId = @testStudent AND SubjectId = @testSubject;
SELECT @got = COUNT(*) FROM dbo.StudentGradeSummary WHERE StudentId = @testStudent;
SET @line = N'CHECK 21 | the GPA view shows the student | expected 1 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 1 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 1 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @gotText = CAST(Gpa AS NVARCHAR(10)) FROM dbo.StudentGradeSummary WHERE StudentId = @testStudent;
SET @line = N'CHECK 22 | GPA of a 90 percent result | expected 4.00 | got ' + ISNULL(@gotText, N'null') + N' | ' + CASE WHEN @gotText = N'4.00' THEN N'PASS' ELSE N'FAIL' END;
IF @gotText = N'4.00' SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

DELETE FROM dbo.Results WHERE StudentId = @testStudent;
SELECT @got = COUNT(*) FROM dbo.Results WHERE StudentId = @testStudent;
SET @line = N'CHECK 23 | delete a result | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

DELETE FROM dbo.Assistants WHERE AssistantId = @testAssistant;
SELECT @got = COUNT(*) FROM dbo.Assistants WHERE AssistantId = @testAssistant;
SET @line = N'CHECK 24 | delete an assistant | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

DELETE FROM dbo.Doctors WHERE DoctorId = @testDoctor;
SELECT @got = COUNT(*) FROM dbo.Subjects WHERE DoctorId = @testDoctor;
SET @line = N'CHECK 25 | delete a doctor, his subjects stay without a doctor | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

DELETE FROM dbo.Students WHERE StudentId = @testStudent;
SELECT @got = COUNT(*) FROM dbo.Students WHERE StudentId = @testStudent;
SET @line = N'CHECK 26 | delete a student | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Registrations WHERE StudentId = @testStudent;
SET @line = N'CHECK 27 | deleting a student also removes his registrations | expected 0 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 0 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 0 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

ROLLBACK TRANSACTION;

-- ---------- 5. the database is unchanged after the test ----------
SELECT @got = COUNT(*) FROM dbo.Students;
SET @line = N'CHECK 28 | test data rolled back, students back to 200 | expected 200 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 200 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 200 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

SELECT @got = COUNT(*) FROM dbo.Doctors;
SET @line = N'CHECK 29 | test data rolled back, doctors back to 6 | expected 6 | got ' + CAST(@got AS NVARCHAR(10)) + N' | ' + CASE WHEN @got = 6 THEN N'PASS' ELSE N'FAIL' END;
IF @got = 6 SET @passedCount = @passedCount + 1; ELSE SET @failedCount = @failedCount + 1;
PRINT @line;

PRINT '============================================================';
PRINT ' Checks passed: ' + CAST(@passedCount AS NVARCHAR(10));
PRINT ' Checks failed: ' + CAST(@failedCount AS NVARCHAR(10));
IF @failedCount = 0
    PRINT ' RESULT: everything works.';
ELSE
    PRINT ' RESULT: read the FAIL lines above.';
PRINT '============================================================';
GO
