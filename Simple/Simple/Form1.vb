Imports System.Data.SqlClient
Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'StddbDataSet1.Table_1' table. You can move, or remove it, as needed.
        Me.Table_1TableAdapter.Fill(Me.StddbDataSet1.Table_1)
        Dim mycon As SqlConnection
        Dim mycmd As SqlCommand
        Dim myrd As SqlDataReader
        Dim strcon As String
        strcon = "Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=stddb;Integrated Security=True"
        mycon = New SqlConnection(strcon)
        mycon.Open()
        mycmd = New SqlCommand("select *from Table_1", mycon)
        myrd = mycmd.ExecuteReader
        While myrd.Read
            ListBox1.Items.Add(myrd(0))
            ListBox2.Items.Add(myrd(1))
            ListBox3.Items.Add(myrd(2))
        End While
        myrd.Close()
        mycon.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim mycon As SqlConnection = New SqlConnection("Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=stddb;Integrated Security=True")
        Dim mycmd As SqlCommand = New SqlCommand("INSERT INTO [dbo].[Table_1]
           ([Name]
           ,[Class]
           ,[Roll_No])
     VALUES
           ('" + TextBox1.Text + "' , '" + TextBox2.Text + "' , '" + TextBox3.Text + "')", mycon)
        mycon.Open()
        mycmd.ExecuteNonQuery()
        MsgBox("Student Informtion Inseret successful")
        mycon.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim mycon As SqlConnection = New SqlConnection("Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=stddb;Integrated Security=True")
        Dim mycmd As SqlCommand = New SqlCommand("UPDATE [dbo].[Table_1]
   SET [Name] = '" + TextBox1.Text + "' ,[Class] = '" + TextBox2.Text + "',[Roll_No] = '" + TextBox3.Text + "' WHERE [Roll_No]='" + TextBox3.Text + "'", mycon)
        mycon.Open()
        mycmd.ExecuteNonQuery()
        MsgBox("Student Informtion Updated successful")
        mycon.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim mycon As SqlConnection = New SqlConnection("Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=stddb;Integrated Security=True")
        Dim mycmd As SqlCommand = New SqlCommand("DELETE FROM [dbo].[Table_1]
      WHERE [Roll_No]='" + TextBox3.Text + "'", mycon)
        mycon.Open()
        mycmd.ExecuteNonQuery()
        MsgBox("Student Informtion Deleted successful")
        mycon.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim mycon As SqlConnection = New SqlConnection("Data Source=ARVINDPC\ARVINDPC931026;Initial Catalog=stddb;Integrated Security=True")
        mycon.Open()
        Dim mycmd As SqlCommand = New SqlCommand("SELECT *FROM [dbo].[Table_1] ", mycon)
        mycmd.ExecuteNonQuery()
        mycon.Close()
    End Sub
End Class
