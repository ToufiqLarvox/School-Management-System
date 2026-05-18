# Git Setup Instructions for School Management System

## Complete GitHub Deployment Guide

Run these commands in order from the project root directory:

### Step 1: Initialize Git Repository
```bash
cd c:\Users\Maizied\Downloads\SchoolManagementSystem\SchoolManagementSystem
git init
```

### Step 2: Configure Git (One-time only)
```bash
git config user.name "Your Name"
git config user.email "your.email@example.com"
```

### Step 3: Add All Files
```bash
git add .
```

### Step 4: Make Initial Commit
```bash
git commit -m "Initial commit: School Management System

- Complete Windows Forms desktop application
- Student, teacher, course management
- Marks and schedule tracking
- Admin, teacher, student dashboards
- Secure authentication with SHA256
- Database integration with SQL Server
- Bug fixes and code improvements"
```

### Step 5: Create Main Branch
```bash
git branch -M main
```

### Step 6: Add Remote Repository
```bash
git remote add origin https://github.com/ToufiqLarvox/School-Management-System.git
```

### Step 7: Verify Remote Configuration
```bash
git remote -v
```

### Step 8: Push to GitHub
```bash
git push -u origin main
```

---

## Alternative: Single Command Setup

If you want to run all commands at once:

```bash
cd "c:\Users\Maizied\Downloads\SchoolManagementSystem\SchoolManagementSystem" && ^
git init && ^
git add . && ^
git commit -m "Initial commit: School Management System" && ^
git branch -M main && ^
git remote add origin https://github.com/ToufiqLarvox/School-Management-System.git && ^
git push -u origin main
```

---

## Troubleshooting

### Git not found
- Install Git for Windows: https://git-scm.com/download/win
- Restart your terminal/PowerShell after installation

### Authentication Failed
- Use GitHub Personal Access Token instead of password
- Generate at: https://github.com/settings/tokens
- Paste token when prompted for password

### Remote origin already exists
```bash
git remote remove origin
git remote add origin https://github.com/ToufiqLarvox/School-Management-System.git
```

### Force push (if needed)
```bash
git push -u origin main --force
```

---

## After Pushing to GitHub

1. Verify on GitHub: https://github.com/ToufiqLarvox/School-Management-System
2. Check that all files are present
3. Verify README.md is displayed on main page
4. Check that .gitignore is working (bin/, obj/ not included)

---

## Files Created/Modified

### New Files Created:
- `PasswordUtils.cs` - Centralized password hashing utility
- `WindowManager.cs` - Proper window lifecycle management
- `README.md` - Comprehensive documentation
- `.gitignore` - Exclude build artifacts

### Files Modified:
- `Database.cs` - Improved error handling
- `Login.cs` - Use PasswordUtils, better exception handling
- `ManageStudents.cs` - Remove duplicate HashPassword, use PasswordUtils
- `TeacherRegistration.cs` - Use PasswordUtils, WindowManager for navigation
- `Program.cs` - Can be enhanced with global error handling

### Bug Fixes Applied:
✅ Window management - Prevent multiple windows
✅ Resource disposal - Proper using statements
✅ Exception handling - Comprehensive try-catch blocks
✅ Code duplication - Extracted password hashing
✅ Error messages - User-friendly feedback

---

## Project Status

**Ready for GitHub Upload**: ✅ Complete

- All code refactored and bug fixes applied
- Comprehensive README with setup instructions
- .gitignore configured for C# projects
- All files ready for version control
- Database schema documentation included
