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

| Splash Screen |
|:---:|
| <img width="548" height="412" alt="Screenshot 2024-04-10 152737" src="https://github.com/user-attachments/assets/0c3c2af0-6e83-4a10-9658-01746b250bae" />
 

| Login Page |
|:---:|
| <img width="891" height="580" alt="Screenshot 2024-04-10 152856" src="https://github.com/user-attachments/assets/5dff177e-5563-4f2e-9611-b36298c67d62" />
 |

| Admission Form | 
|:---:|
| <img width="1212" height="725" alt="Screenshot 2024-04-10 153151" src="https://github.com/user-attachments/assets/c4b4f126-783f-4a07-9d70-99345ed60b10" />
 |

| TC Form |
|:---:|
| <img width="1164" height="728" alt="Screenshot 2024-04-10 153306" src="https://github.com/user-attachments/assets/039f003c-90e7-4b77-937e-c01989c4496f" />
 |

| TC Generate Form |
|:---:|
| <img width="1165" height="726" alt="Screenshot 2024-04-10 153349" src="https://github.com/user-attachments/assets/ea474692-c77d-4018-8182-1fa041c99c3d" />

|

| Data Base Connect |
|:---:|
| <img width="476" height="312" alt="Screenshot 2024-04-10 154713" src="https://github.com/user-attachments/assets/14c0ceee-67a4-4987-85d8-f720a45ccd6d" />
|

| <img width="416" height="329" alt="Screenshot 2024-04-10 154819" src="https://github.com/user-attachments/assets/51b9d1d3-591c-49cf-aec3-45eca36db5b6" />

|

| <img width="412" height="329" alt="Screenshot 2024-04-10 154921" src="https://github.com/user-attachments/assets/7cd812c0-cbc2-4f97-ad8a-845e679d9d6a" />

|

| <img width="397" height="74" alt="Screenshot 2024-04-10 155010" src="https://github.com/user-attachments/assets/8334aca2-9d37-48e5-ac2e-4e46fe6d6d16" />

|

 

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
```

Table 2 – Login_Form
```sql
CREATE TABLE Login_Form (
    User_Id nvarchar(50),
    Password nvarchar(50)
);
```

Insert a sample user
INSERT INTO Login_Form VALUES ('admin', 'admin123');
Table 3 – TC_Issued
```sql
CREATE TABLE TC_Issued (
    PR_No nchar(10),
    Student_Name varchar(50),
    Class nvarchar(50),
    Tc nvarchar(50),
    Date date
);
```

Update connection string – In every .vb file (e.g., Login_Form.vb, Admision_Form.vb, TC_Form.vb, Admission_Form1.vb, TC.vb) change:

vb.net
"Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=Admition_Form;Integrated Security=True"
➡ Replace Data Source with your SQL Server name (e.g., localhost\SQLEXPRESS or .).

## 🚀 How to Run

Step 1 :- Open Visual Studio.

Step 2 :- Open SPLASH_SCREEN.sln (or SPLASH_SCREEN.vbproj).

Step 3 :- In Solution Explorer, right-click on SPLASH_SCREEN project → Set as StartUp Project.

Step 4 :- Press F5 or click Start.

Step 5 :- Login screen appears. Use default credentials: admin / admin123 (as inserted in the Login_Form table).

Step 6 :- After successful login, the Choose_One form appears:

Step 7 :- Admission Form – for student admission.

Step 8 :- Go To Generate TC Form – for TC generation.

Step 9 :- Printing: In both forms, click Choose The Printer to select a printer, then Print to print or save as PDF. Printer settings are saved in App.config.

## ❗ Common Errors & Solutions

Error	Solution
SqlException connection error	Ensure your SQL Server name is correct and the service is running.
Login failed for user	Use Windows Authentication and grant your Windows user access to the database.
Application doesn't start	Install .NET Framework 4.7.2.
Landscape printing not working	Check that PrintDocument1.DefaultPageSettings.Landscape = True is set.
Checkbox values not saved as "Yes"/"No"	Instead of changing the checkbox Text, directly pass "Yes" or "No" based on CheckBox.Checked in the SQL command.

## 📁 Project Structure

```text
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
```
Note: Simple, Admition Form, college manegement system are older or test projects. Only SPLASH_SCREEN is the main project.


## 🧑‍💻 Developer Information

Developer: Baile Arvind M.

Year: 2024

University: Swami Ramanand Teerth Marathwada University, Sub Campus Latur

Purpose: Academic project – digital admission and TC management.


## 🤝 Contributing
This project is free to use. Feel free to open a Pull Request on GitHub for improvements.


## 📜 License
MIT License – use, modify, and share freely.


## ✨ Credits
Visual Studio Community Edition

.NET Framework

SQL Server

Thanks to all testers!


## 🙏 Feedback is welcome. For any questions, open an issue on GitHub.

text

---

## How to use this README

1. Copy the entire content above.
2. Save it as `README.md` in the **root folder** of your repository (where the `.sln` or `SPLASH_SCREEN` folder is located).
3. Commit and push to GitHub. The README will automatically display on your repository's home page.

If you need any modifications, just let me know!
