<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class loginform
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        btnLogin = New Button()
        btnSignUp = New Button()
        txtPassword = New TextBox()
        Label3 = New Label()
        txtUsername = New TextBox()
        Label2 = New Label()
        Panel2 = New Panel()
        Label1 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(btnLogin)
        Panel1.Controls.Add(btnSignUp)
        Panel1.Controls.Add(txtPassword)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txtUsername)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Panel2)
        Panel1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel1.ForeColor = Color.White
        Panel1.Location = New Point(638, 241)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(437, 473)
        Panel1.TabIndex = 27
        ' 
        ' btnLogin
        ' 
        btnLogin.AutoSize = True
        btnLogin.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnLogin.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        btnLogin.Location = New Point(265, 358)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(99, 42)
        btnLogin.TabIndex = 31
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnSignUp
        ' 
        btnSignUp.AutoSize = True
        btnSignUp.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnSignUp.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        btnSignUp.Location = New Point(56, 358)
        btnSignUp.Name = "btnSignUp"
        btnSignUp.Size = New Size(113, 42)
        btnSignUp.TabIndex = 30
        btnSignUp.Text = "Sign Up"
        btnSignUp.UseVisualStyleBackColor = False
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtPassword.Location = New Point(195, 199)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(214, 39)
        txtPassword.TabIndex = 29
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label3.ForeColor = Color.Black
        Label3.ImageAlign = ContentAlignment.TopCenter
        Label3.Location = New Point(30, 199)
        Label3.Name = "Label3"
        Label3.Size = New Size(153, 32)
        Label3.TabIndex = 28
        Label3.Text = "Password  :-"
        Label3.TextAlign = ContentAlignment.TopCenter
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtUsername.Location = New Point(195, 107)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(214, 39)
        txtUsername.TabIndex = 27
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label2.ForeColor = Color.Black
        Label2.ImageAlign = ContentAlignment.TopCenter
        Label2.Location = New Point(30, 107)
        Label2.Name = "Label2"
        Label2.Size = New Size(159, 32)
        Label2.TabIndex = 26
        Label2.Text = "Username  :-"
        Label2.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.DarkOrange
        Panel2.Controls.Add(Label1)
        Panel2.Dock = DockStyle.Top
        Panel2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel2.ForeColor = Color.White
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(435, 68)
        Panel2.TabIndex = 25
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        Label1.ImageAlign = ContentAlignment.TopCenter
        Label1.Location = New Point(167, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(99, 37)
        Label1.TabIndex = 0
        Label1.Text = "LOGIN"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' loginform
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImageLayout = ImageLayout.Center
        ClientSize = New Size(1277, 754)
        Controls.Add(Panel1)
        Name = "loginform"
        Text = "loginform"
        WindowState = FormWindowState.Maximized
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSignUp As Button
    Friend WithEvents btnLogin As Button
End Class
