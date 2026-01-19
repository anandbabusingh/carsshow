Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text

Public Class loginform

    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub loginform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Nothing to initialize here; connections are created per-use
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Basic validation
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please enter your username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter your password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Retrieve stored hashed password for the provided username (user_name)
                Dim selectQuery As String = "SELECT user_password FROM users WHERE user_name = ?"
                Using cmd As New OleDbCommand(selectQuery, conn)
                    cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim())

                    Dim result As Object = cmd.ExecuteScalar()
                    If result Is Nothing OrElse Convert.IsDBNull(result) Then
                        MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtPassword.Clear()
                        txtPassword.Focus()
                        Return
                    End If

                    Dim storedHash As String = Convert.ToString(result)

                    ' Verify password
                    If VerifyPassword(storedHash, txtPassword.Text.Trim()) Then
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Clear login fields
                        txtUsername.Clear()
                        txtPassword.Clear()

                        ' Open MainForm and hide this login form
                        Dim main As New MainForm()
                        main.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtPassword.Clear()
                        txtPassword.Focus()
                    End If
                End Using
            End Using

        Catch dbEx As OleDbException
            MessageBox.Show("Database error: " & dbEx.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        Dim signupForm As New SignUp()
        signupForm.Show()
        Me.Hide()
    End Sub

    ' -------------------------
    ' Password verification
    ' -------------------------
    ' stored format expected: iterations:saltBase64:hashBase64
    Private Function VerifyPassword(stored As String, providedPlainText As String) As Boolean
        If String.IsNullOrEmpty(stored) Then Return False

        Dim parts() As String = stored.Split(":"c)
        If parts.Length <> 3 Then Return False

        Dim iterations As Integer
        If Not Integer.TryParse(parts(0), iterations) Then Return False

        Dim salt() As Byte
        Dim storedHash() As Byte
        Try
            salt = Convert.FromBase64String(parts(1))
            storedHash = Convert.FromBase64String(parts(2))
        Catch ex As FormatException
            Return False
        End Try

        Try
            Using derive As New Rfc2898DeriveBytes(providedPlainText, salt, iterations, HashAlgorithmName.SHA256)
                Dim computed As Byte() = derive.GetBytes(storedHash.Length)
                Return CryptographicOperations.FixedTimeEquals(computed, storedHash)
            End Using
        Catch
            Return False
        End Try
    End Function

End Class
