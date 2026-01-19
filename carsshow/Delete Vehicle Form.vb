Imports System.Data.OleDb

Public Class Delete_Vehicle_Form

    ' <- CHANGE THIS to your actual DB path if needed
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    ' currently selected vehicle id (0 = none)
    Private selectedVehicleID As Integer = 0

    Private Sub Delete_Vehicle_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' initial UI state
            btnDelete.Enabled = False
            txtSearch.Clear()

            ConfigureGrid()
            LoadVehicles()
        Catch ex As Exception
            MessageBox.Show("Error during load: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigureGrid()
        Try
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvVehicles.MultiSelect = False
            dgvVehicles.ReadOnly = True
            dgvVehicles.AllowUserToAddRows = False
            dgvVehicles.AllowUserToDeleteRows = False
            dgvVehicles.RowHeadersVisible = False
            dgvVehicles.AutoGenerateColumns = True
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch
            ' ignore
        End Try
    End Sub

    ''' <summary>
    ''' Load vehicles. If filter provided, search by ID (exact numeric) OR brand/model contains (case-insensitive).
    ''' </summary>
    Private Sub LoadVehicles(Optional filter As String = "")
        Try
            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connStr)
                conn.Open()

                Dim cmd As New OleDbCommand()
                cmd.Connection = conn

                If String.IsNullOrWhiteSpace(filter) Then
                    cmd.CommandText = "SELECT vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus FROM vehicles ORDER BY vehicleID"
                Else
                    Dim trimmed = filter.Trim()
                    Dim idVal As Integer
                    If Integer.TryParse(trimmed, idVal) Then
                        ' numeric search: match vehicleID exactly OR brandmodel contains the text
                        cmd.CommandText = "SELECT vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus FROM vehicles WHERE vehicleID = ? OR UCase(brandmodel) LIKE UCase(?) ORDER BY vehicleID"
                        cmd.Parameters.AddWithValue("?", idVal)
                        cmd.Parameters.AddWithValue("?", "%" & trimmed & "%")
                    Else
                        ' text search: brandmodel or vehicletype contains text (case-insensitive)
                        cmd.CommandText = "SELECT vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus FROM vehicles WHERE UCase(brandmodel) LIKE UCase(?) OR UCase(vehicletype) LIKE UCase(?) ORDER BY vehicleID"
                        cmd.Parameters.AddWithValue("?", "%" & trimmed & "%")
                        cmd.Parameters.AddWithValue("?", "%" & trimmed & "%")
                    End If
                End If

                Using da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dgvVehicles.DataSource = dt

            ' cosmetic column adjustments if present
            If dgvVehicles.Columns.Contains("vehicleID") Then
                dgvVehicles.Columns("vehicleID").HeaderText = "Vehicle ID"
                dgvVehicles.Columns("vehicleID").Width = 90
                dgvVehicles.Columns("vehicleID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvVehicles.Columns.Contains("brandmodel") Then
                dgvVehicles.Columns("brandmodel").HeaderText = "Brand / Model"
                dgvVehicles.Columns("brandmodel").Width = 220
            End If
            If dgvVehicles.Columns.Contains("vehicleprice") Then
                dgvVehicles.Columns("vehicleprice").HeaderText = "Price"
                dgvVehicles.Columns("vehicleprice").DefaultCellStyle.Format = "N2"
                dgvVehicles.Columns("vehicleprice").Width = 100
            End If
            If dgvVehicles.Columns.Contains("vehiclestatus") Then
                dgvVehicles.Columns("vehiclestatus").HeaderText = "Status"
                dgvVehicles.Columns("vehiclestatus").Width = 100
            End If

            ' reset selection state
            selectedVehicleID = 0
            btnDelete.Enabled = False

        Catch ex As Exception
            MessageBox.Show("Error loading vehicles: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Search button click
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadVehicles(txtSearch.Text)
    End Sub

    ' Allow Enter key in search box
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadVehicles(txtSearch.Text)
        End If
    End Sub

    ' Refresh button click
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadVehicles()
    End Sub

    ' Close button click
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' When user double-clicks a grid row capture vehicleID and enable Delete
    Private Sub dgvVehicles_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvVehicles.CellDoubleClick
        Try
            If e.RowIndex < 0 Then Return
            Dim row = dgvVehicles.Rows(e.RowIndex)
            If row Is Nothing Then Return

            Dim vidObj = If(row.Cells("vehicleID").Value, Nothing)
            If vidObj Is Nothing OrElse vidObj Is DBNull.Value Then
                selectedVehicleID = 0
                btnDelete.Enabled = False
                Return
            End If

            Integer.TryParse(vidObj.ToString(), selectedVehicleID)
            btnDelete.Enabled = (selectedVehicleID > 0)

            ' optional: highlight the row (already selected)
            dgvVehicles.ClearSelection()
            dgvVehicles.Rows(e.RowIndex).Selected = True

        Catch ex As Exception
            MessageBox.Show("Error selecting row: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Delete button click — confirms then deletes inside transaction
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            ' If no explicit double-click selection, use current selected row
            If selectedVehicleID = 0 AndAlso dgvVehicles.SelectedRows.Count > 0 Then
                Dim r = dgvVehicles.SelectedRows(0)
                Dim vidObj = If(r.Cells("vehicleID").Value, Nothing)
                If vidObj IsNot Nothing Then Integer.TryParse(vidObj.ToString(), selectedVehicleID)
            End If

            If selectedVehicleID = 0 Then
                MessageBox.Show("Please select a vehicle to delete (double-click row or select and click Delete).", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim confirm = MessageBox.Show($"Are you sure you want to DELETE vehicle ID {selectedVehicleID} ? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirm <> DialogResult.Yes Then Return

            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        ' ensure vehicle still exists
                        Using cmdCheck As New OleDbCommand("SELECT vehiclestatus FROM vehicles WHERE vehicleID = ?", conn, trans)
                            cmdCheck.Parameters.AddWithValue("?", selectedVehicleID)
                            Dim obj = cmdCheck.ExecuteScalar()
                            If obj Is Nothing OrElse obj Is DBNull.Value Then
                                MessageBox.Show("Vehicle no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                trans.Rollback()
                                LoadVehicles()
                                Return
                            End If
                            ' optional: prevent deleting sold vehicles
                            Dim status = obj.ToString().Trim().ToLower()
                            If status = "sold" Then
                                MessageBox.Show("Cannot delete a vehicle with status 'Sold'.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                trans.Rollback()
                                Return
                            End If
                        End Using

                        ' delete row
                        Using cmdDel As New OleDbCommand("DELETE FROM vehicles WHERE vehicleID = ?", conn, trans)
                            cmdDel.Parameters.AddWithValue("?", selectedVehicleID)
                            Dim rowsAffected = cmdDel.ExecuteNonQuery()
                            If rowsAffected = 0 Then
                                Throw New Exception("Delete returned 0 rows affected.")
                            End If
                        End Using

                        trans.Commit()
                        MessageBox.Show("Vehicle deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Catch exTrans As Exception
                        Try
                            trans.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using

            ' refresh grid
            LoadVehicles()
        Catch ex As Exception
            MessageBox.Show("Error deleting vehicle: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            selectedVehicleID = 0
            btnDelete.Enabled = False
        End Try
    End Sub

End Class
