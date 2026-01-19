<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SignUp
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
        txtRePassword = New TextBox()
        Label6 = New Label()
        txtPassword = New TextBox()
        Label5 = New Label()
        txtUsername = New TextBox()
        Label4 = New Label()
        btnSave = New Button()
        btnClear = New Button()
        txtMobile = New TextBox()
        Label3 = New Label()
        txtName = New TextBox()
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
        Panel1.Controls.Add(txtRePassword)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(txtPassword)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(txtUsername)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(btnSave)
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(txtMobile)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txtName)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Panel2)
        Panel1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel1.ForeColor = Color.White
        Panel1.Location = New Point(548, 180)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(605, 604)
        Panel1.TabIndex = 28
        ' 
        ' txtRePassword
        ' 
        txtRePassword.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtRePassword.Location = New Point(325, 411)
        txtRePassword.Name = "txtRePassword"
        txtRePassword.Size = New Size(214, 39)
        txtRePassword.TabIndex = 37
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label6.ForeColor = Color.Black
        Label6.ImageAlign = ContentAlignment.TopCenter
        Label6.Location = New Point(31, 411)
        Label6.Name = "Label6"
        Label6.Size = New Size(258, 32)
        Label6.TabIndex = 36
        Label6.Text = "Re-enter Password  :-"
        Label6.TextAlign = ContentAlignment.TopCenter
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtPassword.Location = New Point(325, 344)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(214, 39)
        txtPassword.TabIndex = 35
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label5.ForeColor = Color.Black
        Label5.ImageAlign = ContentAlignment.TopCenter
        Label5.Location = New Point(31, 213)
        Label5.Name = "Label5"
        Label5.Size = New Size(159, 32)
        Label5.TabIndex = 34
        Label5.Text = "Mobile No.:-"
        Label5.TextAlign = ContentAlignment.TopCenter
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtUsername.Location = New Point(325, 280)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(214, 39)
        txtUsername.TabIndex = 33
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label4.ForeColor = Color.Black
        Label4.ImageAlign = ContentAlignment.TopCenter
        Label4.Location = New Point(31, 140)
        Label4.Name = "Label4"
        Label4.Size = New Size(112, 32)
        Label4.TabIndex = 32
        Label4.Text = "Name  :-"
        Label4.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnSave
        ' 
        btnSave.AutoSize = True
        btnSave.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnSave.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        btnSave.Location = New Point(383, 517)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(99, 42)
        btnSave.TabIndex = 31
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.AutoSize = True
        btnClear.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnClear.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        btnClear.Location = New Point(148, 517)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(99, 42)
        btnClear.TabIndex = 30
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' txtMobile
        ' 
        txtMobile.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtMobile.Location = New Point(325, 213)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(214, 39)
        txtMobile.TabIndex = 29
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label3.ForeColor = Color.Black
        Label3.ImageAlign = ContentAlignment.TopCenter
        Label3.Location = New Point(31, 344)
        Label3.Name = "Label3"
        Label3.Size = New Size(153, 32)
        Label3.TabIndex = 28
        Label3.Text = "Password  :-"
        Label3.TextAlign = ContentAlignment.TopCenter
        ' 
        ' txtName
        ' 
        txtName.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        txtName.Location = New Point(325, 137)
        txtName.Name = "txtName"
        txtName.Size = New Size(214, 39)
        txtName.TabIndex = 27
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label2.ForeColor = Color.Black
        Label2.ImageAlign = ContentAlignment.TopCenter
        Label2.Location = New Point(31, 280)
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
        Panel2.Size = New Size(603, 68)
        Panel2.TabIndex = 25
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        Label1.ImageAlign = ContentAlignment.TopCenter
        Label1.Location = New Point(241, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(125, 37)
        Label1.TabIndex = 0
        Label1.Text = "SIGN UP"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' SignUp
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1277, 954)
        Controls.Add(Panel1)
        Name = "SignUp"
        Text = "SignUp"
        WindowState = FormWindowState.Maximized
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtRePassword As TextBox
    Friend WithEvents Label6 As Label
End Class
