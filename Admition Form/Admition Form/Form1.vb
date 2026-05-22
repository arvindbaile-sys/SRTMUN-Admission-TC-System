Imports System.Data.SqlClient
Public Class Admision_Form
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim mycon As SqlConnection
        Dim mycmd As SqlCommand
        Dim strcon As String
        strcon = "Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=Admition_Form;Integrated Security=True"
        mycon = New SqlConnection(strcon)
        mycon.Open()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If CheckBox1.Checked = True Then
            CheckBox1.Text = "Yes"
        Else
            CheckBox1.Text = "No"

        End If
        If CheckBox2.Checked = True Then
            CheckBox2.Text = "Yes"
        Else
            CheckBox2.Text = "No"

        End If
        If CheckBox3.Checked = True Then
            CheckBox3.Text = "Yes"
        Else
            CheckBox3.Text = "No"

        End If
        If CheckBox4.Checked = True Then
            CheckBox4.Text = "Yes"
        Else
            CheckBox4.Text = "No"

        End If
        If CheckBox5.Checked = True Then
            CheckBox5.Text = "Yes"
        Else
            CheckBox5.Text = "No"

        End If


        Dim mycon As SqlConnection = New SqlConnection("Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=Admition_Form;Integrated Security=True")
        mycon.Open()
        Dim mycmd As SqlCommand = New SqlCommand("INSERT INTO [dbo].[Form_Admision]
           ([Sr_No]
           ,[Addmision_No]
           ,[Student_Name]
           ,[Father_Name]
           ,[Address]
           ,[P_Address]
           ,[Date_Of_Birth]
           ,[Whether]
           ,[Cast]
           ,[Voter_Id_Addar_No]
           ,[Incom]
           ,[College_Name]
           ,[Previous_Exam]
           ,[Set_No]
           ,[Total_Mark]
           ,[Percentage]
           ,[Class]
           ,[Division]
           ,[Year_of_Passing]
           ,[Work_Experiance]
           ,[Admision_Class]
           ,[Elig_No]
           ,[Mark_Memo]
           ,[T_C]
           ,[Incom_certificate]
           ,[Cast_Certificate]
           ,[Eligibility])
     VALUES
           ('" + TextBox23.Text + "' , '" + TextBox21.Text + "' , '" + TextBox1.Text + "' , '" + TextBox3.Text + "' , '" + TextBox4.Text + "' ,
           '" + TextBox22.Text + "' , '" + DateTimePicker1.Value + "' , '" + ComboBox2.Text + "', '" + ComboBox3.Text + "' , '" + TextBox15.Text + "' , 
           '" + TextBox2.Text + "' , '" + TextBox13.Text + "' , '" + TextBox5.Text + "' , '" + TextBox12.Text + "' , '" + TextBox9.Text + "' , 
           '" + TextBox7.Text + "' , '" + TextBox8.Text + "' , '" + TextBox10.Text + "' , '" + TextBox6.Text + "' , '" + TextBox14.Text + "' ,
           '" + ComboBox1.Text + "' , '" + TextBox18.Text + "' , '" + CheckBox1.Text + "' , '" + CheckBox2.Text + "' , '" + CheckBox3.Text + "' ,
           '" + CheckBox4.Text + "' , '" + CheckBox5.Text + "')", mycon)

        mycmd.ExecuteNonQuery()
        MsgBox("Student Informtion Inseret successful")
        mycon.Close()


    End Sub
End Class
