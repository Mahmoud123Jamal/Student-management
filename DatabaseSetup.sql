USE test;
GO

-- ---------- 1. Drop existing objects (children first) ----------
IF OBJECT_ID('dbo.StudentGradeSummary', 'V') IS NOT NULL DROP VIEW dbo.StudentGradeSummary;
IF OBJECT_ID('dbo.Submissions', 'U') IS NOT NULL DROP TABLE dbo.Submissions;
IF OBJECT_ID('dbo.Results', 'U') IS NOT NULL DROP TABLE dbo.Results;
IF OBJECT_ID('dbo.Registrations', 'U') IS NOT NULL DROP TABLE dbo.Registrations;
IF OBJECT_ID('dbo.GradeScale', 'U') IS NOT NULL DROP TABLE dbo.GradeScale;
IF OBJECT_ID('dbo.Subjects', 'U') IS NOT NULL DROP TABLE dbo.Subjects;
IF OBJECT_ID('dbo.Assistants', 'U') IS NOT NULL DROP TABLE dbo.Assistants;
IF OBJECT_ID('dbo.Doctors', 'U') IS NOT NULL DROP TABLE dbo.Doctors;
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- ---------- 2. Users: the admin account that opens the system ----------
CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL,
    Username     NVARCHAR(50)      NOT NULL,
    PasswordHash NVARCHAR(64)      NOT NULL,
    FullName     NVARCHAR(100)     NOT NULL,
    CreatedAt    DATETIME          NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username)
);
GO

-- ---------- 3. Students ----------
CREATE TABLE dbo.Students
(
    StudentId    INT           NOT NULL,              -- the student number, for example 2024001
    FullName     NVARCHAR(100) NOT NULL,
    Department   NVARCHAR(60)  NOT NULL,
    AcademicYear INT           NOT NULL,              -- 1 to 4
    PasswordHash NVARCHAR(64)  NOT NULL,
    CreatedAt    DATETIME      NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Students PRIMARY KEY (StudentId),
    CONSTRAINT CK_Students_Year CHECK (AcademicYear BETWEEN 1 AND 4),
    CONSTRAINT CK_Students_Department CHECK (Department IN
        ('Computer Science', 'Information Systems', 'Software Engineering', 'Information Technology'))
);
GO

-- ---------- 4. Doctors ----------
CREATE TABLE dbo.Doctors
(
    DoctorId     INT IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(100)     NOT NULL,
    Department   NVARCHAR(60)      NOT NULL,
    PasswordHash NVARCHAR(64)      NOT NULL,
    CreatedAt    DATETIME          NOT NULL CONSTRAINT DF_Doctors_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Doctors PRIMARY KEY (DoctorId),
    CONSTRAINT UQ_Doctors_FullName UNIQUE (FullName),
    CONSTRAINT CK_Doctors_Department CHECK (Department IN
        ('Computer Science', 'Information Systems', 'Software Engineering', 'Information Technology'))
);
GO

-- ---------- 5. Teaching assistants (each one follows a doctor) ----------
CREATE TABLE dbo.Assistants
(
    AssistantId  INT IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(100)     NOT NULL,
    Department   NVARCHAR(60)      NOT NULL,
    DoctorId     INT               NULL,              -- the doctor who supervises the assistant
    PasswordHash NVARCHAR(64)      NOT NULL,
    CreatedAt    DATETIME          NOT NULL CONSTRAINT DF_Assistants_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Assistants PRIMARY KEY (AssistantId),
    CONSTRAINT CK_Assistants_Department CHECK (Department IN
        ('Computer Science', 'Information Systems', 'Software Engineering', 'Information Technology')),
    CONSTRAINT FK_Assistants_Doctors FOREIGN KEY (DoctorId)
        REFERENCES dbo.Doctors (DoctorId) ON DELETE SET NULL
);
GO

-- ---------- 6. Subjects (courses) ----------
CREATE TABLE dbo.Subjects
(
    SubjectId           INT IDENTITY(1,1) NOT NULL,
    SubjectName         NVARCHAR(120)     NOT NULL,
    CreditHours         INT               NOT NULL,   -- normally 3, the graduation project is 6
    AcademicYear        INT               NOT NULL,   -- which year the subject belongs to
    TermNumber          INT               NOT NULL,   -- 1 = first term, 2 = second term
    Department          NVARCHAR(60)      NOT NULL,
    DoctorId            INT               NULL,       -- the doctor who teaches the subject
    IsGraduationProject BIT               NOT NULL CONSTRAINT DF_Subjects_IsGraduationProject DEFAULT (0),
    CONSTRAINT PK_Subjects PRIMARY KEY (SubjectId),
    CONSTRAINT CK_Subjects_Year CHECK (AcademicYear BETWEEN 1 AND 4),
    CONSTRAINT CK_Subjects_Term CHECK (TermNumber IN (1, 2)),
    CONSTRAINT CK_Subjects_Hours CHECK (CreditHours BETWEEN 1 AND 6),
    CONSTRAINT CK_Subjects_Department CHECK (Department IN
        ('Computer Science', 'Information Systems', 'Software Engineering', 'Information Technology')),
    CONSTRAINT FK_Subjects_Doctors FOREIGN KEY (DoctorId)
        REFERENCES dbo.Doctors (DoctorId) ON DELETE SET NULL
);
GO

-- ---------- 7. Grade scale ----------
-- The score bands and the points used for the GPA.
CREATE TABLE dbo.GradeScale
(
    GradeScaleId INT IDENTITY(1,1) NOT NULL,
    MinScore     INT               NOT NULL,
    MaxScore     INT               NOT NULL,
    LetterGrade  NVARCHAR(5)       NOT NULL,
    GradeName    NVARCHAR(30)      NOT NULL,
    Points       DECIMAL(3,2)      NOT NULL,
    CONSTRAINT PK_GradeScale PRIMARY KEY (GradeScaleId),
    CONSTRAINT CK_GradeScale_Range CHECK (MinScore <= MaxScore)
);
GO

INSERT INTO dbo.GradeScale (MinScore, MaxScore, LetterGrade, GradeName, Points) VALUES
    (90, 100, 'A', 'Excellent',        4.00),
    (80,  89, 'B', 'Very Good',        3.00),
    (65,  79, 'C', 'Good',             2.00),
    (50,  64, 'D', 'Pass',             1.00),
    ( 0,  49, 'F', 'Fail',             0.00);
GO

-- ---------- 8. Registrations: which student took which subject ----------
CREATE TABLE dbo.Registrations
(
    RegistrationId INT IDENTITY(1,1) NOT NULL,
    StudentId      INT               NOT NULL,
    SubjectId      INT               NOT NULL,
    AcademicYear   INT               NOT NULL,
    TermNumber     INT               NOT NULL,
    RegisteredAt   DATETIME          NOT NULL CONSTRAINT DF_Registrations_RegisteredAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Registrations PRIMARY KEY (RegistrationId),
    CONSTRAINT UQ_Registrations_Student_Subject UNIQUE (StudentId, SubjectId, AcademicYear, TermNumber),
    CONSTRAINT FK_Registrations_Students FOREIGN KEY (StudentId)
        REFERENCES dbo.Students (StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_Registrations_Subjects FOREIGN KEY (SubjectId)
        REFERENCES dbo.Subjects (SubjectId) ON DELETE CASCADE
);
GO

-- ---------- 9. Results: the marks of a registered subject ----------
-- Midterm is out of 20, practical out of 20, final out of 60.
-- A student passes only when the final is 30 or more AND the
-- total is 50 or more. Both rules are kept as computed columns
-- so no screen can store a mark that breaks them.
CREATE TABLE dbo.Results
(
    ResultId      INT IDENTITY(1,1) NOT NULL,
    StudentId     INT               NOT NULL,
    SubjectId     INT               NOT NULL,
    AcademicYear  INT               NOT NULL,
    TermNumber    INT               NOT NULL,
    MidtermScore  INT               NOT NULL CONSTRAINT DF_Results_Midterm DEFAULT (0),
    PracticalScore INT              NOT NULL CONSTRAINT DF_Results_Practical DEFAULT (0),
    FinalScore    INT               NOT NULL CONSTRAINT DF_Results_Final DEFAULT (0),
    TotalScore    AS (MidtermScore + PracticalScore + FinalScore) PERSISTED,
    IsPassed      AS (CASE WHEN FinalScore >= 30 AND (MidtermScore + PracticalScore + FinalScore) >= 50
                          THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END) PERSISTED,
    RecordedAt    DATETIME          NOT NULL CONSTRAINT DF_Results_RecordedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Results PRIMARY KEY (ResultId),
    CONSTRAINT UQ_Results_Student_Subject UNIQUE (StudentId, SubjectId),
    CONSTRAINT CK_Results_Midterm CHECK (MidtermScore BETWEEN 0 AND 20),
    CONSTRAINT CK_Results_Practical CHECK (PracticalScore BETWEEN 0 AND 20),
    CONSTRAINT CK_Results_Final CHECK (FinalScore BETWEEN 0 AND 60),
    CONSTRAINT FK_Results_Students FOREIGN KEY (StudentId)
        REFERENCES dbo.Students (StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_Results_Subjects FOREIGN KEY (SubjectId)
        REFERENCES dbo.Subjects (SubjectId) ON DELETE CASCADE
);
GO

-- ---------- 10. Submissions: the student uploads a project, the doctor grades it ----------
CREATE TABLE dbo.Submissions
(
    SubmissionId  INT IDENTITY(1,1) NOT NULL,
    StudentId     INT               NOT NULL,
    SubjectId     INT               NOT NULL,
    ProjectTitle  NVARCHAR(150)     NOT NULL,
    FilePath      NVARCHAR(300)     NOT NULL,
    SubmittedAt   DATETIME          NOT NULL CONSTRAINT DF_Submissions_SubmittedAt DEFAULT (GETDATE()),
    Grade         INT               NULL,             -- filled by the doctor, 0 to 100
    GradedAt      DATETIME          NULL,
    GradedByDoctorId INT            NULL,
    CONSTRAINT PK_Submissions PRIMARY KEY (SubmissionId),
    CONSTRAINT CK_Submissions_Grade CHECK (Grade IS NULL OR Grade BETWEEN 0 AND 100),
    CONSTRAINT FK_Submissions_Students FOREIGN KEY (StudentId)
        REFERENCES dbo.Students (StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_Submissions_Subjects FOREIGN KEY (SubjectId)
        REFERENCES dbo.Subjects (SubjectId) ON DELETE CASCADE,
    CONSTRAINT FK_Submissions_Doctors FOREIGN KEY (GradedByDoctorId)
        REFERENCES dbo.Doctors (DoctorId) ON DELETE SET NULL
);
GO

-- ---------- 11. The GPA view ----------
-- The GPA is the sum of (points x credit hours) divided by the
-- credit hours the student has been graded on. A failed subject
-- adds its hours to the bottom and zero points to the top, which
-- is the usual way a GPA is calculated.
CREATE VIEW dbo.StudentGradeSummary
AS
SELECT
    s.StudentId,
    s.FullName,
    s.Department,
    s.AcademicYear,
    COUNT(r.ResultId)                                             AS GradedCourses,
    COALESCE(SUM(CASE WHEN r.IsPassed = 1 THEN 1 ELSE 0 END), 0)   AS PassedCourses,
    COALESCE(SUM(CASE WHEN r.IsPassed = 0 THEN 1 ELSE 0 END), 0)   AS FailedCourses,
    COALESCE(SUM(sub.CreditHours), 0)                              AS AttemptedHours,
    COALESCE(SUM(CASE WHEN r.IsPassed = 1 THEN sub.CreditHours ELSE 0 END), 0) AS EarnedHours,
    CAST(CASE WHEN COALESCE(SUM(sub.CreditHours), 0) = 0 THEN 0
              ELSE SUM(CASE WHEN r.IsPassed = 1 THEN gs.Points * sub.CreditHours ELSE 0 END)
                   / SUM(sub.CreditHours)
         END AS DECIMAL(4,2))                                     AS Gpa
FROM dbo.Students AS s
LEFT JOIN dbo.Results  AS r   ON r.StudentId = s.StudentId
LEFT JOIN dbo.Subjects AS sub ON sub.SubjectId = r.SubjectId
LEFT JOIN dbo.GradeScale AS gs ON r.TotalScore BETWEEN gs.MinScore AND gs.MaxScore
GROUP BY s.StudentId, s.FullName, s.Department, s.AcademicYear;
GO

PRINT 'Database setup finished. Now run DemoData.sql.';
GO
