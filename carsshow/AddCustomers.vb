Imports System.Data.OleDb
Imports System.Text.RegularExpressions

Public Class AddCustomers

    ' Update the path to your database
    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub AddCustomers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Optionally populate gender combobox
        cmbGender.Items.Clear()
        cmbGender.Items.AddRange(New String() {"Male", "Female", "Other"})
        cmbGender.SelectedIndex = -1

        ' Optionally make CustomerID read-only (it will be auto-generated)
        txtCustomerID.ReadOnly = True
    End Sub

    ' -----------------------
    ' Generate unique ID 4-5 digits
    ' -----------------------
    Private Function GenerateUniqueCustomerID() As Integer
        Dim rand As New Random()
        Dim candidate As Integer
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Do
                ' generate 4-5 digit number: 1000..99999
                candidate = rand.Next(1000, 100000)
                Dim checkSql As String = "SELECT COUNT(*) FROM customers WHERE customerID = @customerid"
                Using cmd As New OleDbCommand(checkSql, conn)
                    cmd.Parameters.AddWithValue("@customerid", candidate)
                    Dim obj = cmd.ExecuteScalar()
                    Dim count As Integer = If(obj Is Nothing OrElse Convert.IsDBNull(obj), 0, Convert.ToInt32(obj))
                    If count = 0 Then
                        Exit Do
                    End If
                End Using
            Loop
        End Using
        Return candidate
    End Function

    ' -----------------------
    ' Add new customer
    ' -----------------------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            ' Basic validation
            If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
                MessageBox.Show("Enter customer name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCustomerName.Focus()
                Return
            End If

            Dim phoneTrim As String = txtPhone.Text.Trim()
            If Not String.IsNullOrEmpty(phoneTrim) AndAlso Not Regex.IsMatch(phoneTrim, "^\d{7,15}$") Then
                MessageBox.Show("Enter a valid phone number (7-15 digits) or leave blank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPhone.Focus()
                Return
            End If

            ' Generate unique customerID
            Dim newID As Integer = GenerateUniqueCustomerID()

            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim insertSql As String = "INSERT INTO customers (customerID, customerName, phoneNo, email, licenseNo, gender, address) VALUES (@customerid, @customername, @phoneno, @email, @licenseno, @gender, @address)"
                Using cmd As New OleDbCommand(insertSql, conn)
                    cmd.Parameters.AddWithValue("@customerid", newID)
                    cmd.Parameters.AddWithValue("@customername", txtCustomerName.Text.Trim())
                    ' phoneNo column is Large Number in your schema, but we insert text that parses to long
                    If String.IsNullOrWhiteSpace(phoneTrim) Then
                        cmd.Parameters.AddWithValue("@phoneno", DBNull.Value)
                    Else
                        ' use CLng if you want numeric; otherwise provide string
                        cmd.Parameters.AddWithValue("@phoneno", phoneTrim)
                    End If
                    cmd.Parameters.AddWithValue("@email", If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text.Trim()))
                    cmd.Parameters.AddWithValue("@licenseno", If(String.IsNullOrWhiteSpace(txtLicense.Text), DBNull.Value, txtLicense.Text.Trim()))
                    cmd.Parameters.AddWithValue("@gender", If(cmbGender.SelectedIndex = -1, DBNull.Value, cmbGender.SelectedItem.ToString()))
                    cmd.Parameters.AddWithValue("@address", If(String.IsNullOrWhiteSpace(txtAddress.Text), DBNull.Value, txtAddress.Text.Trim()))

                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Customer added successfully. ID: " & newID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtCustomerID.Text = newID.ToString()
                        ' Optionally clear fields or leave them for further editing
                    Else
                        MessageBox.Show("Insert failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As OleDbException
            MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Search by ID or Name (case-insensitive)
    ' -----------------------
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchText As String = txtSearch.Text.Trim()
        If String.IsNullOrEmpty(searchText) Then
            MessageBox.Show("Please enter Customer ID or Name to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSearch.Focus()
            Return
        End If

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim isNumeric As Boolean = Integer.TryParse(searchText, Nothing)
                If isNumeric Then
                    ' search by ID
                    Dim id As Integer = Integer.Parse(searchText)
                    Dim sql As String = "SELECT * FROM customers WHERE customerID = @customerid"
                    Using cmd As New OleDbCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@customerid", id)
                        Using rdr As OleDbDataReader = cmd.ExecuteReader()
                            If rdr.Read() Then
                                PopulateFieldsFromReader(rdr)
                            Else
                                MessageBox.Show("Customer not found.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            End If
                        End Using
                    End Using
                Else
                    ' search by name (case-insensitive, partial match)
                    ' Use UCase for case-insensitive comparison
                    Dim sql As String = "SELECT * FROM customers WHERE UCase(customerName) LIKE UCase(@customername)"
                    Using cmd As New OleDbCommand(sql, conn)
                        ' partial match: use %wildcard% (if your Access uses ANSI-92, use %; if not, replace with * )
                        Dim searchPattern As String = "%" & searchText & "%"
                        cmd.Parameters.AddWithValue("@customername", searchPattern)
                        Using rdr As OleDbDataReader = cmd.ExecuteReader()
                            If rdr.Read() Then
                                PopulateFieldsFromReader(rdr)
                            Else
                                MessageBox.Show("Customer not found.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            End If
                        End Using
                    End Using
                End If
            End Using

        Catch ex As OleDbException
            MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' helper to fill fields from datareader
    Private Sub PopulateFieldsFromReader(rdr As OleDbDataReader)
        txtCustomerID.Text = If(rdr("customerID") IsNot DBNull.Value, rdr("customerID").ToString(), "")
        txtCustomerName.Text = If(rdr("customerName") IsNot DBNull.Value, rdr("customerName").ToString(), "")
        txtPhone.Text = If(rdr("phoneNo") IsNot DBNull.Value, rdr("phoneNo").ToString(), "")
        txtEmail.Text = If(rdr("email") IsNot DBNull.Value, rdr("email").ToString(), "")
        txtLicense.Text = If(rdr("licenseNo") IsNot DBNull.Value, rdr("licenseNo").ToString(), "")
        cmbGender.SelectedIndex = -1
        If rdr("gender") IsNot DBNull.Value Then
            Dim g As String = rdr("gender").ToString()
            Dim idx As Integer = cmbGender.FindStringExact(g)
            If idx >= 0 Then cmbGender.SelectedIndex = idx Else cmbGender.Text = g
        End If
        txtAddress.Text = If(rdr("address") IsNot DBNull.Value, rdr("address").ToString(), "")
    End Sub

    ' -----------------------
    ' Update existing customer by customerID
    ' -----------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrWhiteSpace(txtCustomerID.Text) Then
            MessageBox.Show("Search and load a customer first (or provide a valid Customer ID).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim id As Integer = Integer.Parse(txtCustomerID.Text.Trim())

            If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
                MessageBox.Show("Customer name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCustomerName.Focus()
                Return
            End If

            Dim phoneTrim As String = txtPhone.Text.Trim()
            If Not String.IsNullOrEmpty(phoneTrim) AndAlso Not Regex.IsMatch(phoneTrim, "^\d{7,15}$") Then
                MessageBox.Show("Enter a valid phone number (7-15 digits) or leave blank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPhone.Focus()
                Return
            End If

            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim updateSql As String = "UPDATE customers SET customerName = @customername, phoneNo = @phoneno, email = @email, licenseNo = @licenseno, gender = @gender, address = @address WHERE customerID = @customerid"
                Using cmd As New OleDbCommand(updateSql, conn)
                    cmd.Parameters.AddWithValue("@customername", txtCustomerName.Text.Trim())
                    If String.IsNullOrWhiteSpace(phoneTrim) Then
                        cmd.Parameters.AddWithValue("@phoneno", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@phoneno", phoneTrim)
                    End If
                    cmd.Parameters.AddWithValue("@email", If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text.Trim()))
                    cmd.Parameters.AddWithValue("@licenseno", If(String.IsNullOrWhiteSpace(txtLicense.Text), DBNull.Value, txtLicense.Text.Trim()))
                    cmd.Parameters.AddWithValue("@gender", If(cmbGender.SelectedIndex = -1, DBNull.Value, cmbGender.SelectedItem.ToString()))
                    cmd.Parameters.AddWithValue("@address", If(String.IsNullOrWhiteSpace(txtAddress.Text), DBNull.Value, txtAddress.Text.Trim()))
                    cmd.Parameters.AddWithValue("@customerid", id)

                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Customer updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Update failed - customer not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As FormatException
            MessageBox.Show("Invalid Customer ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As OleDbException
            MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Delete customer by customerID
    ' -----------------------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(txtCustomerID.Text) Then
            MessageBox.Show("Search and load a customer first (or provide a valid Customer ID).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Return

        Try
            Dim id As Integer = Integer.Parse(txtCustomerID.Text.Trim())

            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim deleteSql As String = "DELETE FROM customers WHERE customerID = @customerid"
                Using cmd As New OleDbCommand(deleteSql, conn)
                    cmd.Parameters.AddWithValue("@customerid", id)
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Customer deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearFields()
                    Else
                        MessageBox.Show("Delete failed - customer not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As FormatException
            MessageBox.Show("Invalid Customer ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As OleDbException
            MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Clear form
    ' -----------------------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtSearch.Clear()
        txtCustomerID.Clear()
        txtCustomerName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtLicense.Clear()
        txtAddress.Clear()
        cmbGender.SelectedIndex = -1
        txtCustomerName.Focus()
    End Sub

End Class
