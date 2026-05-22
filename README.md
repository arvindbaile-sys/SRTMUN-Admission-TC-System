# 🎓 SRTMUN Admission & TC Management System

> This is a **Windows Forms** application built with VB.NET / WinForms. It allows student admission registration, Transfer Certificate (TC) generation, and printing of both forms.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue) ![VB.NET](https://img.shields.io/badge/Language-VB.NET-green) ![Database](https://img.shields.io/badge/Database-SQL%20Server-orange) ![Status](https://img.shields.io/badge/Status-Stable-brightgreen)

---

## 📌 Features

- **Splash Screen** – smooth loading with progress bar.
- **Login System** – authenticate using username & password stored in SQL Server; includes "Show Password" option.
- **Choose One** – two options: **Admission Form** or **TC Form**.
- **Student Admission Form**:
  - Student name, father's name, address, date of birth, caste, income, previous exam details, marks, percentage, class, etc.
  - Checkboxes for attached documents (Mark Memo, TC, Income Certificate, Caste Certificate, Eligibility).
  - All data saved to SQL Server database.
- **TC (Transfer Certificate) Form**:
  - Fetch student details by PR No. or Class.
  - Fill in leaving reason, dues, conduct, attendance, subjects appeared, etc.
  - Record TC issuance in `TC_Issued` table.
- **Printing** – Print any form or save as PDF; select printer, landscape mode supported.
- **Database Tables** – `student_record`, `Login_Form`, `TC_Issued`.

---

## 🖼️ Screenshots (examples)

| Splash Screen | Login Page |
|:---:|:---:|
| ![Splash](Screenshot%202024-04-10%20152737.png) | ![Login](Screenshot%202024-04-10%20152856.png) |

| Admission Form | TC Form |
|:---:|:---:|
| ![Admission](Screenshot%202024-04-10%20153151.png) | ![TC](Screenshot%202024-04-10%20153306.png) |

> Screenshots are included in the project folder.

---

## 🛠️ Requirements

| Software | Version / Notes |
|----------|----------------|
| **Windows** | 7/8/10/11 (32/64 bit) |
| **Visual Studio** | 2017, 2019, 2022 (any edition) |
| **.NET Framework** | 4.7.2 or higher |
| **SQL Server** | 2012+ (Express/Developer/Standard) |
| **SQL Server Management Studio (SSMS)** | optional but recommended |

---

## 💾 Database Setup (Important)

1. Create a database named `Admition_Form` in your SQL Server:

```sql
CREATE DATABASE Admition_Form;
GO
USE Admition_Form;
Create the required tables:

Table 1 – student_record
sql
CREATE TABLE student_record (
    PR_No nchar(10) PRIMARY KEY,
    Student_Name varchar(50),
    Father_Name varchar(50),
    Address nvarchar(MAX),
    P_Address nvarchar(MAX),
    Date_Birth date,
    Whether nvarchar(50),
    Cast_sub nvarchar(50),
    Voter_Id_Addar_No nvarchar(50),
    Incom nvarchar(50),
    College_Name nvarchar(MAX),
    Previous_Exam nvarchar(MAX),
    Set_No nvarchar(50),
    Total_Mark nvarchar(50),
    Percentage nchar(10),
    Class nvarchar(50),
    Division nchar(10),
    Year_of_Passing nvarchar(50),
    Work_Experience nchar(10),
    Addmission_Class nvarchar(50),
    Elig_No nvarchar(MAX),
    Mark_Memo text,
    T_C text,
    Incom_certificate text,
    Cast_Certificate text,
    Eligibility text,
    Addmission_Date date
);
Table 2 – Login_Form
sql
CREATE TABLE Login_Form (
    User_Id nvarchar(50),
    Password nvarchar(50)
);
-- Insert a sample user
INSERT INTO Login_Form VALUES ('admin', 'admin123');
Table 3 – TC_Issued
sql
CREATE TABLE TC_Issued (
    PR_No nchar(10),
    Student_Name varchar(50),
    Class nvarchar(50),
    Tc nvarchar(50),
    Date date
);
Update connection string – In every .vb file (e.g., Login_Form.vb, Admision_Form.vb, TC_Form.vb, Admission_Form1.vb, TC.vb) change:

vb.net
"Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=Admition_Form;Integrated Security=True"
➡ Replace Data Source with your SQL Server name (e.g., localhost\SQLEXPRESS or .).

🚀 How to Run
Open Visual Studio.

Open SPLASH_SCREEN.sln (or SPLASH_SCREEN.vbproj).

In Solution Explorer, right-click on SPLASH_SCREEN project → Set as StartUp Project.

Press F5 or click Start.

Login screen appears. Use default credentials: admin / admin123 (as inserted in the Login_Form table).

After successful login, the Choose_One form appears:

Admission Form – for student admission.

Go To Generate TC Form – for TC generation.

Printing: In both forms, click Choose The Printer to select a printer, then Print to print or save as PDF. Printer settings are saved in App.config.

❗ Common Errors & Solutions
Error	Solution
SqlException connection error	Ensure your SQL Server name is correct and the service is running.
Login failed for user	Use Windows Authentication and grant your Windows user access to the database.
Application doesn't start	Install .NET Framework 4.7.2.
Landscape printing not working	Check that PrintDocument1.DefaultPageSettings.Landscape = True is set.
Checkbox values not saved as "Yes"/"No"	Instead of changing the checkbox Text, directly pass "Yes" or "No" based on CheckBox.Checked in the SQL command.
📁 Project Structure
text
SPLASH_SCREEN/
├─ Splash.vb /.Designer.vb          // Splash screen
├─ Login_Form.vb /.Designer.vb      // Login page
├─ Choose_One.vb /.Designer.vb      // Main menu
├─ Admission_Form1.vb /.Designer.vb // Extended admission form
├─ TC_Form.vb /.Designer.vb         // TC form
├─ TC.vb /.Designer.vb              // Another TC form variant
├─ Print.vb /.Designer.vb           // Printer selection dialog
├─ App.config                       // Settings (printer name)
├─ Resources/                       // All images (logos, screenshots)
└─ My Project/                      // Project settings
Note: Simple, Admition Form, college manegement system are older or test projects. Only SPLASH_SCREEN is the main project.

🧑‍💻 Developer Information
Developer: Baile Arvind M.

Year: 2024

University: Swami Ramanand Teerth Marathwada University, Sub Campus Latur

Purpose: Academic project – digital admission and TC management.

🤝 Contributing
This project is free to use. Feel free to open a Pull Request on GitHub for improvements.

📜 License
MIT License – use, modify, and share freely.

✨ Credits
Visual Studio Community Edition

.NET Framework

SQL Server

Thanks to all testers!

🙏 Feedback is welcome. For any questions, open an issue on GitHub.

text

---

## How to use this README

1. Copy the entire content above.
2. Save it as `README.md` in the **root folder** of your repository (where the `.sln` or `SPLASH_SCREEN` folder is located).
3. Commit and push to GitHub. The README will automatically display on your repository's home page.

If you need any modifications, just let me know!
