Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Public Class SignUp

    ' Change the path to your Access DB if needed
    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub SignUp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' No persistent connection here; we open as-needed inside Using blocks
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Basic UI validation
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter your name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtMobile.Text) Then
            MessageBox.Show("Please enter mobile number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMobile.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please enter username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtRePassword.Text) Then
            MessageBox.Show("Please re-enter password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtRePassword.Focus()
            Return
        End If

        If txtPassword.Text <> txtRePassword.Text Then
            MessageBox.Show("Passwords do not match. Please re-enter.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Clear()
            txtRePassword.Clear()
            txtPassword.Focus()
            Return
        End If

        ' Validate mobile: digits only, length 7-15 (adjust as desired)
        Dim mobileTrim As String = txtMobile.Text.Trim()
        If Not Regex.IsMatch(mobileTrim, "^\d{7,15}$") Then
            MessageBox.Show("Please enter a valid mobile number (7-15 digits).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMobile.Focus()
            Return
        End If

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' 1) Check duplicate username (note: your DB column is user_name)
                Dim checkQuery As String = "SELECT COUNT(*) FROM users WHERE user_name = @Username"
                Using checkCmd As New OleDbCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim())
                    Dim countObj As Object = checkCmd.ExecuteScalar()
                    Dim count As Integer = 0
                    If countObj IsNot Nothing AndAlso Not Convert.IsDBNull(countObj) Then
                        count = Convert.ToInt32(countObj)
                    End If

                    If count > 0 Then
                        MessageBox.Show("Username already exists. Please choose a different username.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        txtUsername.Clear()
                        txtUsername.Focus()
                        Return
                    End If
                End Using

                ' 2) Hash password
                Dim hashedPassword As String = HashPassword(txtPassword.Text.Trim())

                ' 3) Insert new user - use positional parameters in the same order
                ' note: user_password is not a reserved word, but we can still enclose in brackets for safety
                Dim insertQuery As String = "INSERT INTO users (uName, mobilenum, user_name, user_password) VALUES (@Name, @mobile, @Username, @UserPassword)"
                Using insertCmd As New OleDbCommand(insertQuery, conn)
                    insertCmd.Parameters.AddWithValue("@Name", txtName.Text.Trim())
                    insertCmd.Parameters.AddWithValue("@mobile", mobileTrim) ' store as text
                    insertCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim())
                    insertCmd.Parameters.AddWithValue("@UserPassword", hashedPassword)

                    Dim rowsAffected As Integer = insertCmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Registration successful! Please login with your credentials.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Clear fields after success
                        txtName.Clear()
                        txtMobile.Clear()
                        txtUsername.Clear()
                        txtPassword.Clear()
                        txtRePassword.Clear()

                        ' Show login form (ensure loginform class exists)
                        Dim loginForm As New loginform()
                        loginForm.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Registration failed. No rows were inserted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch dbEx As OleDbException
            MessageBox.Show("Database error: " & dbEx.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtName.Clear()
        txtMobile.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        txtRePassword.Clear()
        txtName.Focus()
    End Sub

    ' -------------------------
    ' Password hashing utilities
    ' -------------------------
    Private Function HashPassword(plainText As String) As String
        ' PBKDF2 with SHA-256
        Dim saltSize As Integer = 16
        Dim hashSize As Integer = 32
        Dim iterations As Integer = 10000

        Dim salt(saltSize - 1) As Byte
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(salt)
        End Using

        Dim subkey(hashSize - 1) As Byte
        ' Rfc2898DeriveBytes with HashAlgorithmName (requires .NET supporting this overload)
        Using derive As New Rfc2898DeriveBytes(plainText, salt, iterations, HashAlgorithmName.SHA256)
            subkey = derive.GetBytes(hashSize)
        End Using

        Dim saltB64 As String = Convert.ToBase64String(salt)
        Dim hashB64 As String = Convert.ToBase64String(subkey)
        Return $"{iterations}:{saltB64}:{hashB64}"
    End Function

    Private Function VerifyPassword(stored As String, providedPlainText As String) As Boolean
        ' stored format: iterations:salt:hash
        Dim parts() As String = stored.Split(":"c)
        If parts.Length <> 3 Then Return False
        Dim iterations As Integer = Integer.Parse(parts(0))
        Dim salt As Byte() = Convert.FromBase64String(parts(1))
        Dim storedHash As Byte() = Convert.FromBase64String(parts(2))

        Using derive As New Rfc2898DeriveBytes(providedPlainText, salt, iterations, HashAlgorithmName.SHA256)
            Dim computed As Byte() = derive.GetBytes(storedHash.Length)
            Return CryptographicOperations.FixedTimeEquals(computed, storedHash)
        End Using
    End Function

End Class
