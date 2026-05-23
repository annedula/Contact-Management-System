Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Form1
    Dim con As New MySqlConnection(
    "server=localhost;
     userid=root;
     password=ekcb123;
     database=ContactDB")

    Dim selectedID As Integer

    Sub LoadData()
        Try

            Dim cmd As New MySqlCommand(
            "SELECT * FROM contact", con)

            Dim da As New MySqlDataAdapter(cmd)

            Dim dt As New DataTable()

            da.Fill(dt)

            DataGridView1.DataSource = dt

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnAdd_Click.Click
        Try
            con.Open()

            Dim cmd As New MySqlCommand(
                "INSERT INTO contact
                (Name, Email, Phone)
                VALUES
                (@Name, @Email, @Phone)", con)

            cmd.Parameters.AddWithValue(
                "@Name", txtName.Text)

            cmd.Parameters.AddWithValue(
                "@Email", txtEmail.Text)

            cmd.Parameters.AddWithValue(
                "@Phone", txtPhone.Text)

            cmd.ExecuteNonQuery()

            con.Close()

            MessageBox.Show("Contact Added")
            LoadData()

        Catch ex As Exception

            MessageBox.Show(ex.Message)
            con.Close()

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnView_Click.Click
        LoadData()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnUpdate_Click.Click
        Try

            If selectedID = 0 Then

                MessageBox.Show("Select a record first!")
                Exit Sub

            End If

            con.Open()

            Dim cmd As New MySqlCommand(
        "UPDATE contact
        SET Name=@Name,
        Email=@Email,
        Phone=@Phone
        WHERE ID=@ID", con)

            cmd.Parameters.AddWithValue(
            "@Name", txtName.Text)

            cmd.Parameters.AddWithValue(
            "@Email", txtEmail.Text)

            cmd.Parameters.AddWithValue(
            "@Phone", txtPhone.Text)

            cmd.Parameters.AddWithValue(
            "@ID", selectedID)

            cmd.ExecuteNonQuery()

            con.Close()

            MessageBox.Show("Contact Updated!")

            LoadData()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

            con.Close()

        End Try

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnDel_Click.Click
        Try

            If selectedID = 0 Then
                MessageBox.Show("Select a record first!")
                Exit Sub
            End If

            Dim result As DialogResult

            result = MessageBox.Show(
                "Delete this contact?",
                "Confirm",
                MessageBoxButtons.YesNo)

            If result = DialogResult.Yes Then

                con.Open()

                Dim cmd As New MySqlCommand(
                "DELETE FROM contact WHERE ID=@ID", con)

                cmd.Parameters.AddWithValue("@ID", selectedID)

                cmd.ExecuteNonQuery()

                con.Close()

                MessageBox.Show("Contact Deleted!")

                ' RESET VALUES
                selectedID = 0

                txtName.Clear()
                txtEmail.Clear()
                txtPhone.Clear()

                LoadData()

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

            con.Close()

        End Try

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnClear_Click.Click
        txtName.Clear()
        txtEmail.Clear()
        txtPhone.Clear()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then

            selectedID = Convert.ToInt32(
        DataGridView1.Rows(e.RowIndex).Cells(0).Value)

            MessageBox.Show(selectedID.ToString())

            txtName.Text =
        DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

            txtEmail.Text =
        DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString()

            txtPhone.Text =
        DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString()

        End If
    End Sub
End Class
