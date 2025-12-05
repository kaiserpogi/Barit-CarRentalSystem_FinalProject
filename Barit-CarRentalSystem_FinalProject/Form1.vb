Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Public Class Form1
    Private connectionString As String = "Server=localhost;Database=car_rental_system_db;Uid=root;Pwd=root;"

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtBoxRenterName.Text) Or String.IsNullOrEmpty(txtBoxCarModel.Text) Then
            MessageBox.Show("Please fill Renter Name and Car Model.")
            Return
        End If

        Dim query As String = "INSERT INTO transactions_tbl (car_model, renter_name, start_date, end_date, is_deleted) VALUES (@car_model, @renter_name, @start_date, @end_date, 0)"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@car_model", txtBoxCarModel.Text)
                    cmd.Parameters.AddWithValue("@renter_name", txtBoxRenterName.Text)
                    cmd.Parameters.AddWithValue("@start_date", DateTimePickerStart.Value)
                    cmd.Parameters.AddWithValue("@end_date", DateTimePickerEnd.Value)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Record added successfully!")
                ClearFields()
                btnRead_Click(Nothing, Nothing) ' Refresh grid
            Catch ex As Exception
                MessageBox.Show("Error adding record: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
        Dim query As String = "SELECT Id, car_model, renter_name, start_date, end_date FROM transactions_tbl WHERE is_deleted = 0"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvTransactions.DataSource = dt
            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrEmpty(txtBoxID.Text) Or String.IsNullOrEmpty(txtBoxRenterName.Text) Or String.IsNullOrEmpty(txtBoxCarModel.Text) Then
            MessageBox.Show("Please fill ID, Renter Name, and Car Model.")
            Return
        End If

        Dim query As String = "UPDATE transactions_tbl SET car_model = @car_model, renter_name = @renter_name, start_date = @start_date, end_date = @end_date WHERE Id = @id AND is_deleted = 0"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtBoxID.Text))
                    cmd.Parameters.AddWithValue("@car_model", txtBoxCarModel.Text)
                    cmd.Parameters.AddWithValue("@renter_name", txtBoxRenterName.Text)
                    cmd.Parameters.AddWithValue("@start_date", DateTimePickerStart.Value)
                    cmd.Parameters.AddWithValue("@end_date", DateTimePickerEnd.Value)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Record updated successfully!")
                    Else
                        MessageBox.Show("No record found with that ID.")
                    End If
                End Using
                ClearFields()
                btnRead_Click(Nothing, Nothing) ' Refresh grid
            Catch ex As Exception
                MessageBox.Show("Error updating record: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrEmpty(txtBoxID.Text) Then
            MessageBox.Show("Please enter ID to delete.")
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Dim query As String = "UPDATE transactions_tbl SET is_deleted = 1 WHERE Id = @id AND is_deleted = 0"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtBoxID.Text))
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Record deleted successfully!")
                    Else
                        MessageBox.Show("No record found with that ID.")
                    End If
                End Using
                ClearFields()
                btnRead_Click(Nothing, Nothing) ' Refresh grid
            Catch ex As Exception
                MessageBox.Show("Error deleting record: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub ClearFields()
        txtBoxID.Clear()
        txtBoxRenterName.Clear()
        txtBoxCarModel.Clear()
        DateTimePickerStart.Value = DateTime.Now
        DateTimePickerEnd.Value = DateTime.Now
    End Sub
    Private Sub dgvTransactions_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransactions.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTransactions.Rows(e.RowIndex)
            txtBoxID.Text = row.Cells("Id").Value.ToString()
            txtBoxCarModel.Text = row.Cells("car_model").Value.ToString()
            txtBoxRenterName.Text = row.Cells("renter_name").Value.ToString()
            DateTimePickerStart.Value = Convert.ToDateTime(row.Cells("start_date").Value)
            DateTimePickerEnd.Value = Convert.ToDateTime(row.Cells("end_date").Value)
        End If
    End Sub
End Class
