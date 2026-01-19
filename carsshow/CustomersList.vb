Imports System.Data.OleDb
Imports System.Text

Public Class CustomersList

    ' Update DB path if different
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub CustomersList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.Text = "Customers - Search & Delete"
            ' Ensure combo has expected items (designer already added, but safe)
            If cmbSearchBy.Items.Count = 0 Then
                cmbSearchBy.Items.AddRange(New Object() {"All", "Name", "Phone"})
            End If
            cmbSearchBy.SelectedIndex = 0

            ' Setup grid defaults (if columns created in designer, this won't break)
            ConfigureGrid()
            LoadCustomers()

            ' Wire events (defensive if designer hasn't wired them)
            AddHandler btnSearch.Click, AddressOf BtnSearch_Click
            AddHandler txtSearch.KeyDown, AddressOf TxtSearch_KeyDown
            AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click
            AddHandler btnDelete.Click, AddressOf BtnDelete_Click
            AddHandler dgvCustomers.CellDoubleClick, AddressOf DgvCustomers_CellDoubleClick
        Catch ex As Exception
            MessageBox.Show("Error initializing CustomersList: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' If designer didn't create columns, create sensible defaults
    Private Sub ConfigureGrid()
        Try
            If dgvCustomers.Columns.Count = 0 Then
                dgvCustomers.AutoGenerateColumns = False
                dgvCustomers.AllowUserToAddRows = False
                dgvCustomers.AllowUserToDeleteRows = False
                dgvCustomers.ReadOnly = True
                dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect

                dgvCustomers.Columns.Add(New DataGridViewTextBoxColumn() With {
                    .Name = "colCustomerID",
                    .HeaderText = "ID",
                    .DataPropertyName = "customerID",
                    .Width = 80
                })
                dgvCustomers.Columns.Add(New DataGridViewTextBoxColumn() With {
                    .Name = "colCustomerName",
                    .HeaderText = "Name",
                    .DataPropertyName = "customerName",
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                })
                dgvCustomers.Columns.Add(New DataGridViewTextBoxColumn() With {
                    .Name = "colPhoneNo",
                    .HeaderText = "Phone",
                    .DataPropertyName = "phoneNo",
                    .Width = 140
                })
                dgvCustomers.Columns.Add(New DataGridViewTextBoxColumn() With {
                    .Name = "colAddress",
                    .HeaderText = "Address",
                    .DataPropertyName = "address",
                    .Width = 220
                })
            End If
        Catch
            ' ignore configuration errors
        End Try
    End Sub

    ' Load customers — optional searchTerm and searchBy
    Private Sub LoadCustomers(Optional searchTerm As String = "", Optional searchBy As String = "All")
        Try
            Dim dt As New DataTable()
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim sql As String
                If String.IsNullOrWhiteSpace(searchTerm) Then
                    sql = "SELECT customerID, customerName, phoneNo, address FROM customers ORDER BY customerName"
                    Using cmd As New OleDbCommand(sql, conn)
                        Using da As New OleDbDataAdapter(cmd)
                            da.Fill(dt)
                        End Using
                    End Using
                Else
                    Dim pattern As String = "%" & searchTerm & "%"
                    Select Case searchBy.ToLowerInvariant()
                        Case "name"
                            sql = "SELECT customerID, customerName, phoneNo, address FROM customers WHERE UCase(customerName) LIKE UCase(?) ORDER BY customerName"
                            Using cmd As New OleDbCommand(sql, conn)
                                cmd.Parameters.AddWithValue("?", pattern)
                                Using da As New OleDbDataAdapter(cmd)
                                    da.Fill(dt)
                                End Using
                            End Using
                        Case "phone"
                            sql = "SELECT customerID, customerName, phoneNo, address FROM customers WHERE phoneNo LIKE ? ORDER BY customerName"
                            Using cmd As New OleDbCommand(sql, conn)
                                cmd.Parameters.AddWithValue("?", pattern)
                                Using da As New OleDbDataAdapter(cmd)
                                    da.Fill(dt)
                                End Using
                            End Using
                        Case Else ' All
                            sql = "SELECT customerID, customerName, phoneNo, address FROM customers WHERE CStr(customerID) LIKE ? OR UCase(customerName) LIKE UCase(?) OR phoneNo LIKE ? ORDER BY customerName"
                            Using cmd As New OleDbCommand(sql, conn)
                                cmd.Parameters.AddWithValue("?", pattern)
                                cmd.Parameters.AddWithValue("?", pattern)
                                cmd.Parameters.AddWithValue("?", pattern)
                                Using da As New OleDbDataAdapter(cmd)
                                    da.Fill(dt)
                                End Using
                            End Using
                    End Select
                End If
            End Using

            dgvCustomers.DataSource = dt
            dgvCustomers.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Error loading customers: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Search button
    Private Sub BtnSearch_Click(sender As Object, e As EventArgs)
        Dim term = txtSearch.Text.Trim()
        Dim by = If(cmbSearchBy.SelectedItem Is Nothing, "All", cmbSearchBy.SelectedItem.ToString())
        LoadCustomers(term, by)
    End Sub

    ' Enter key in search textbox triggers search
    Private Sub TxtSearch_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            BtnSearch_Click(sender, EventArgs.Empty)
            e.Handled = True
            e.SuppressKeyPress = True
        End If
    End Sub

    ' Refresh button
    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        cmbSearchBy.SelectedIndex = 0
        LoadCustomers()
    End Sub

    ' Delete selected customer
    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvCustomers.SelectedRows.Count = 0 Then
                MessageBox.Show("Select a customer to delete.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim row = dgvCustomers.SelectedRows(0)
            Dim idObj = If(row.Cells("colCustomerID").Value IsNot Nothing, row.Cells("colCustomerID").Value, DBNull.Value)
            Dim name As String = If(row.Cells("colCustomerName").Value IsNot Nothing, row.Cells("colCustomerName").Value.ToString(), "")
            Dim phone As String = If(row.Cells("colPhoneNo").Value IsNot Nothing, row.Cells("colPhoneNo").Value.ToString(), "")

            Dim confirmMsg As String = ""
            If idObj IsNot DBNull.Value AndAlso Not String.IsNullOrWhiteSpace(idObj.ToString()) Then
                confirmMsg = $"Delete customer ID {idObj} — {name} ({phone}) ? This cannot be undone."
            Else
                confirmMsg = $"Delete customer {name} ({phone}) ? This cannot be undone."
            End If

            If MessageBox.Show(confirmMsg, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If

            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        If idObj IsNot DBNull.Value AndAlso Not String.IsNullOrWhiteSpace(idObj.ToString()) Then
                            Using cmd As New OleDbCommand("DELETE FROM customers WHERE customerID = ?", conn, trans)
                                cmd.Parameters.AddWithValue("?", idObj)
                                cmd.ExecuteNonQuery()
                            End Using
                        ElseIf Not String.IsNullOrWhiteSpace(phone) Then
                            Using cmd As New OleDbCommand("DELETE FROM customers WHERE phoneNo = ?", conn, trans)
                                cmd.Parameters.AddWithValue("?", phone)
                                cmd.ExecuteNonQuery()
                            End Using
                        Else
                            Using cmd As New OleDbCommand("DELETE FROM customers WHERE UCase(customerName) = UCase(?)", conn, trans)
                                cmd.Parameters.AddWithValue("?", name)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If

                        trans.Commit()
                    Catch ex As Exception
                        Try
                            trans.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using

            MessageBox.Show("Customer deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' reload keeping current search if present
            Dim term = txtSearch.Text.Trim()
            Dim by = If(cmbSearchBy.SelectedItem Is Nothing, "All", cmbSearchBy.SelectedItem.ToString())
            LoadCustomers(term, by)
        Catch ex As Exception
            MessageBox.Show("Error deleting customer: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Double click -> delete confirmation shortcut (could be changed to view/edit)
    Private Sub DgvCustomers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        BtnDelete_Click(sender, EventArgs.Empty)
    End Sub

End Class
