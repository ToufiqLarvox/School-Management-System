# 📚 School Management System

<div align="center">
  <img src="SchoolManagementSystem/logo.svg" alt="School Management System Logo" width="200" height="200">
  
  **A Professional Educational Institution Management Platform**
  
  [![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
  [![C#](https://img.shields.io/badge/C%23-11.0-239120)](https://learn.microsoft.com/en-us/dotnet/csharp/)
  [![Windows Forms](https://img.shields.io/badge/Windows%20Forms-Desktop-0078D4)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
  [![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927)](https://www.microsoft.com/en-us/sql-server/)
  [![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
  [![GitHub](https://img.shields.io/badge/GitHub-ToufiqLarvox-181717)](https://github.com/ToufiqLarvox/School-Management-System)
  
  [Features](#-features) • [Architecture](#-system-architecture) • [Installation](#-installation) • [Documentation](#-documentation) • [Contributing](#-contributing)
</div>

---

## ✨ Features

- **User Authentication**: Role-based login system (Admin, Teacher, Student)
- **Student Management**: Add, update, delete, and search student records
- **Teacher Management**: Manage teacher information and class assignments
- **Course Management**: Create and manage courses for different classes
- **Marks Management**: Record and manage student marks/grades
- **Class Scheduling**: View and manage class schedules
- **Admin Dashboard**: Overview of all students, teachers, and courses
- **Secure Passwords**: SHA256 password hashing for security
- **Database Transactions**: ACID compliance for data integrity

## Technology Stack

- **Language**: C# (.NET 10.0)
- **UI Framework**: Windows Forms
- **Database**: SQL Server (LocalDB)
- **Authentication**: SHA256 Password Hashing
- **Data Access**: ADO.NET with SqlClient

## System Requirements

- Windows 10 or higher
- .NET Runtime 10.0 or higher
- SQL Server LocalDB (or SQL Server 2019+)
- Visual Studio 2022 (for development)

## Installation

### 1. Prerequisites
- Install [.NET Runtime 10.0](https://dotnet.microsoft.com/download)
- Install [Visual Studio 2022](https://visualstudio.microsoft.com/vs/)
- SQL Server LocalDB is typically installed with Visual Studio

### 2. Clone the Repository
```bash
git clone https://github.com/ToufiqLarvox/School-Management-System.git
cd SchoolManagementSystem
```

### 3. Open in Visual Studio
```bash
# Open the solution file
start SchoolManagementSystem.slnx
```

### 4. Restore Dependencies
- Visual Studio will automatically restore NuGet packages
- Key dependencies:
  - Microsoft.Data.SqlClient (7.0.1)
  - MySql.Data (9.7.0)

### 5. Database Setup

The application uses SQL Server LocalDB. The database schema needs to be created before first use.

**Option A: Using SQL Server Management Studio**
1. Run SQL Server Management Studio
2. Connect to: `(localdb)\MSSQLLocalDB`
3. Run the database setup script (create the following tables):

```sql
-- Users Table
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Admin', 'Teacher', 'Student'))
);

-- Students Table
CREATE TABLE Students (
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    Class NVARCHAR(20) NOT NULL,
    GuardianName NVARCHAR(100),
    GuardianPhone NVARCHAR(20),
    Relationship NVARCHAR(50),
    FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);

-- Teachers Table
CREATE TABLE Teachers (
    TeacherID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    Gender NVARCHAR(10),
    DateOfBirth DATE,
    Subject NVARCHAR(100),
    Designation NVARCHAR(50),
    Experience NVARCHAR(50),
    FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);

-- Courses Table
CREATE TABLE Courses (
    CourseID INT PRIMARY KEY IDENTITY(1,1),
    CourseName NVARCHAR(100) NOT NULL,
    Class NVARCHAR(20) NOT NULL,
    Subject NVARCHAR(100) NOT NULL,
    TeacherID INT,
    FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID)
);

-- Marks Table
CREATE TABLE Marks (
    MarkID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT NOT NULL,
    TeacherID INT NOT NULL,
    Subject NVARCHAR(100),
    Mid INT DEFAULT 0,
    Final INT DEFAULT 0,
    Overall INT DEFAULT 0,
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID) ON DELETE CASCADE,
    FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID)
);

-- TeacherClassAssignments Table
CREATE TABLE TeacherClassAssignments (
    AssignmentID INT PRIMARY KEY IDENTITY(1,1),
    TeacherID INT NOT NULL,
    ClassName NVARCHAR(20) NOT NULL,
    FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID) ON DELETE CASCADE
);

-- ClassSchedule Table
CREATE TABLE ClassSchedule (
    ScheduleID INT PRIMARY KEY IDENTITY(1,1),
    ClassName NVARCHAR(20) NOT NULL,
    TeacherID INT,
    TimeSlot NVARCHAR(50),
    Day NVARCHAR(20),
    FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID)
);
```

### 6. Insert Sample Data (Optional)
```sql
-- Insert Admin User
INSERT INTO Users (Username, Password, Role) VALUES 
('admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Admin');
-- Password: admin (SHA256)

-- Insert Teacher User
INSERT INTO Users (Username, Password, Role) VALUES 
('teacher1', 'b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9', 'Teacher');
-- Password: teacher1 (SHA256)

-- Insert Student User
INSERT INTO Users (Username, Password, Role) VALUES 
('student1', '6e340b9cffb37a989ca544e6bb780a2c78901d3fb33738768511a30617afa01d', 'Student');
-- Password: student1 (SHA256)
```

### 7. Build and Run
```bash
# Build the project
dotnet build

# Run the application
dotnet run
```

## Usage

### Login
1. Start the application
2. Enter credentials:
   - **Admin**: Username: `admin`, Password: `admin`
   - **Teacher**: Username: `teacher1`, Password: `teacher1`
   - **Student**: Username: `student1`, Password: `student1`
3. Click "Login"

### Admin Dashboard
- View total students, teachers, and courses
- Manage students, teachers, and courses
- Assign teachers to classes
- View class schedules

### Teacher Dashboard
- View assigned classes
- Record and manage student marks
- View class schedules
- Update personal information

### Student Dashboard
- View enrolled courses
- View marks and grades
- View personal information
- View class schedule

## Project Structure

```
SchoolManagementSystem/
├── SchoolManagementSystem/
│   ├── Login.cs                      # User authentication form
│   ├── AdminDashboard.cs             # Admin dashboard form
│   ├── ManageStudents.cs             # Student management form
│   ├── ManageTeachers.cs             # Teacher management form
│   ├── ManageCourses.cs              # Course management form
│   ├── MarksManagement.cs            # Marks management form
│   ├── ClassSchedule.cs              # Schedule management form
│   ├── TeacherRegistration.cs        # Teacher registration form
│   ├── Database.cs                   # Database connection manager
│   ├── PasswordUtils.cs              # Password hashing utility
│   ├── WindowManager.cs              # Window lifecycle management
│   ├── StudentDashboard.cs           # Student dashboard form
│   ├── TeacherDashboard.cs           # Teacher dashboard form
│   ├── AllStudents.cs                # Student list view
│   └── Properties/                   # Project properties and resources
├── database/                         # Database files
├── SchoolManagementSystem.slnx       # Solution file
└── README.md                         # This file
```

## Bug Fixes & Improvements Made

✅ **Window Management**: Implemented proper form closing to prevent memory leaks  
✅ **Code Refactoring**: Extracted password hashing to centralized PasswordUtils class  
✅ **Resource Disposal**: Added proper using statements for SqlConnection/SqlCommand  
✅ **Error Handling**: Comprehensive exception handling with user-friendly messages  
✅ **Database Improvements**: Better connection handling and validation  

## Security Considerations

- Passwords are hashed using SHA256
- SQL parameterized queries prevent SQL injection
- Database transactions ensure data integrity
- Role-based access control implemented

## Contributing

Contributions are welcome! Please follow these steps:
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/YourFeature`)
3. Commit your changes (`git commit -m 'Add YourFeature'`)
4. Push to the branch (`git push origin feature/YourFeature`)
5. Open a Pull Request

## License

This project is open source and available under the MIT License.

## Support

For issues, questions, or suggestions, please [open an issue](https://github.com/ToufiqLarvox/School-Management-System/issues) on GitHub.

## Changelog

### Version 1.0 (Initial Release)
- Complete school management system
- Student, teacher, and course management
- Marks and schedule management
- Admin, teacher, and student dashboards
- Secure authentication
- Bug fixes and code improvements
