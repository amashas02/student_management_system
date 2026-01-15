CREATE DATABASE StudentMdb;
GO
USE StudentMdb;
CREATE TABLE Admin (
    Username NVARCHAR(50) PRIMARY KEY,
    Password NVARCHAR(255) NOT NULL
);

-- Insert Default Admin Credentials
INSERT INTO Admin (Username, Password)
VALUES ('admin', 'admin123');
CREATE TABLE Student (
    StudentID INT IDENTITY(1,1) PRIMARY KEY, -- Auto-incrementing primary key
    FirstName NVARCHAR(50) NOT NULL,          -- First name
    LastName NVARCHAR(50) NOT NULL,           -- Last name
    ContactNumber NVARCHAR(15) NOT NULL,      -- Contact number
    Address NVARCHAR(255) NOT NULL,           -- Address
    DateOfBirth DATE NOT NULL,                -- Date of birth
    Gender NVARCHAR(10) NOT NULL,             -- Gender (e.g., "Male", "Female", "Other")
    AcademicYear NVARCHAR(20) NOT NULL,       -- Academic year (e.g., "1st Year", "2nd Year")
    CourseName NVARCHAR(100) NOT NULL,        -- Course name
    EnrollmentStatus NVARCHAR(20) NOT NULL    -- Enrollment status (e.g., "Active", "Inactive")
);
INSERT INTO Student (FirstName, LastName, ContactNumber, Address, DateOfBirth, Gender, AcademicYear, CourseName, EnrollmentStatus)
VALUES 
('John', 'Doe', '1234567890', '123 Main St, City', '2000-01-01', 'Male', '1st Year', 'Computer Science', 'Active'),
('Jane', 'Smith', '0987654321', '456 Oak St, City', '1999-05-15', 'Female', '2nd Year', 'Mathematics', 'Inactive');


SELECT * FROM Student;
INSERT INTO Student (FirstName, LastName, ContactNumber, Address, DateOfBirth, Gender, AcademicYear, CourseName, EnrollmentStatus)
VALUES 
('John', 'Doe', '1234567890', '123 Main St', '2000-01-01', 'Male', '1st Year', 'Computer Science', 'Active'),
('Jane', 'Smith', '0987654321', '456 Elm St', '1999-05-15', 'Female', '2nd Year', 'Mechanical Engineering', 'Active'),
('Alice', 'Johnson', '1122334455', '789 Oak St', '2001-03-22', 'Female', '1st Year', 'Electrical Engineering', 'Active');

DROP TABLE Attendance;

CREATE TABLE Attendance (
    AttendanceID INT PRIMARY KEY IDENTITY(1,1), -- Auto-increment ID
    StudentID INT NOT NULL,                     -- Reference to Students table
    Date DATE NOT NULL,                         -- Attendance date
    Status NVARCHAR(10) NOT NULL,              -- Present/Absent
    FOREIGN KEY (StudentID) REFERENCES Student(StudentID) -- Foreign key
);
INSERT INTO Attendance (StudentID, Date, Status)
VALUES
(1, '2025-01-07', 'Present'),
(2, '2025-01-07', 'Absent'),
(3, '2025-01-07', 'Present');

CREATE TABLE Fees (
    FeeID INT PRIMARY KEY IDENTITY(1,1),       -- Auto-increment ID
    StudentID INT NOT NULL,                    -- Reference to Students table
    Amount DECIMAL(10, 2) NOT NULL,            -- Fee amount
    PaymentDate DATE NOT NULL,                 -- Date of payment
    FOREIGN KEY (StudentID) REFERENCES Student(StudentID) -- Foreign key
);
SELECT * FROM Attendance;




