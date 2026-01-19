<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddCustomers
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
        Label1 = New Label()
        Panel2 = New Panel()
        txtCustomerID = New TextBox()
        Label9 = New Label()
        btnSearch = New Button()
        txtSearch = New TextBox()
        Label8 = New Label()
        btnClear = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnAdd = New Button()
        txtAddress = New TextBox()
        Label7 = New Label()
        cmbGender = New ComboBox()
        Label6 = New Label()
        txtLicense = New TextBox()
        Label5 = New Label()
        txtEmail = New TextBox()
        Label4 = New Label()
        txtPhone = New TextBox()
        Label3 = New Label()
        txtCustomerName = New TextBox()
        Label2 = New Label()
        DataGridView1 = New DataGridView()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkOrange
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel1.ForeColor = Color.White
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1256, 43)
        Panel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.ImageAlign = ContentAlignment.TopLeft
        Label1.Location = New Point(22, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(192, 25)
        Label1.TabIndex = 0
        Label1.Text = "Add Customers :-"
        ' 
        ' Panel2
        ' 
        Panel2.AutoScroll = True
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(txtCustomerID)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(btnSearch)
        Panel2.Controls.Add(txtSearch)
        Panel2.Controls.Add(Label8)
        Panel2.Controls.Add(btnClear)
        Panel2.Controls.Add(btnDelete)
        Panel2.Controls.Add(btnUpdate)
        Panel2.Controls.Add(btnAdd)
        Panel2.Controls.Add(txtAddress)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(cmbGender)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(txtLicense)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(txtEmail)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(txtPhone)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(txtCustomerName)
        Panel2.Controls.Add(Label2)
        Panel2.Dock = DockStyle.Top
        Panel2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel2.Location = New Point(0, 43)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1256, 430)
        Panel2.TabIndex = 1
        ' 
        ' txtCustomerID
        ' 
        txtCustomerID.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCustomerID.Location = New Point(901, 28)
        txtCustomerID.Name = "txtCustomerID"
        txtCustomerID.ReadOnly = True
        txtCustomerID.Size = New Size(274, 38)
        txtCustomerID.TabIndex = 20
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(662, 31)
        Label9.Name = "Label9"
        Label9.Size = New Size(159, 31)
        Label9.TabIndex = 19
        Label9.Text = "Customer ID :"
        ' 
        ' btnSearch
        ' 
        btnSearch.BackgroundImage = My.Resources.Resources.search
        btnSearch.BackgroundImageLayout = ImageLayout.Zoom
        btnSearch.Location = New Point(588, 31)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(38, 44)
        btnSearch.TabIndex = 18
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSearch.ForeColor = Color.Black
        txtSearch.Location = New Point(308, 31)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Customer ID or Name"
        txtSearch.Size = New Size(274, 38)
        txtSearch.TabIndex = 17
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(69, 34)
        Label8.Name = "Label8"
        Label8.Size = New Size(97, 31)
        Label8.TabIndex = 16
        Label8.Text = "Search :"
        ' 
        ' btnClear
        ' 
        btnClear.AutoSize = True
        btnClear.BackColor = Color.DarkOrange
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1099, 376)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(112, 41)
        btnClear.TabIndex = 15
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.AutoSize = True
        btnDelete.BackColor = Color.DarkOrange
        btnDelete.Cursor = Cursors.Hand
        btnDelete.FlatStyle = FlatStyle.Popup
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(774, 376)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(112, 41)
        btnDelete.TabIndex = 14
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.AutoSize = True
        btnUpdate.BackColor = Color.DarkOrange
        btnUpdate.Cursor = Cursors.Hand
        btnUpdate.FlatStyle = FlatStyle.Popup
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(481, 376)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(112, 41)
        btnUpdate.TabIndex = 13
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.AutoSize = True
        btnAdd.BackColor = Color.DarkOrange
        btnAdd.Cursor = Cursors.Hand
        btnAdd.FlatStyle = FlatStyle.Popup
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(149, 376)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(112, 41)
        btnAdd.TabIndex = 12
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' txtAddress
        ' 
        txtAddress.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAddress.Location = New Point(901, 236)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(274, 93)
        txtAddress.TabIndex = 11
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(662, 236)
        Label7.Name = "Label7"
        Label7.Size = New Size(111, 31)
        Label7.TabIndex = 10
        Label7.Text = "Address :"
        ' 
        ' cmbGender
        ' 
        cmbGender.FormattingEnabled = True
        cmbGender.Items.AddRange(New Object() {"Male", "Female"})
        cmbGender.Location = New Point(308, 233)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(274, 39)
        cmbGender.TabIndex = 2
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(69, 236)
        Label6.Name = "Label6"
        Label6.Size = New Size(103, 31)
        Label6.TabIndex = 9
        Label6.Text = "Gender :"
        ' 
        ' txtLicense
        ' 
        txtLicense.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLicense.Location = New Point(901, 166)
        txtLicense.Name = "txtLicense"
        txtLicense.Size = New Size(274, 38)
        txtLicense.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(662, 169)
        Label5.Name = "Label5"
        Label5.Size = New Size(148, 31)
        Label5.TabIndex = 7
        Label5.Text = "License No. :"
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtEmail.Location = New Point(308, 162)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(274, 38)
        txtEmail.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(69, 165)
        Label4.Name = "Label4"
        Label4.Size = New Size(176, 31)
        Label4.TabIndex = 5
        Label4.Text = "Email Address :"
        ' 
        ' txtPhone
        ' 
        txtPhone.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPhone.Location = New Point(901, 94)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(274, 38)
        txtPhone.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(662, 97)
        Label3.Name = "Label3"
        Label3.Size = New Size(138, 31)
        Label3.TabIndex = 3
        Label3.Text = "Phone No. :"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCustomerName.Location = New Point(308, 94)
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(274, 38)
        txtCustomerName.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(69, 97)
        Label2.Name = "Label2"
        Label2.Size = New Size(198, 31)
        Label2.TabIndex = 1
        Label2.Text = "Customer Name :"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(0, 473)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1256, 206)
        DataGridView1.TabIndex = 2
        ' 
        ' AddCustomers
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1256, 679)
        Controls.Add(DataGridView1)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "AddCustomers"
        StartPosition = FormStartPosition.Manual
        Text = "AddCustomers"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtLicense As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCustomerID As TextBox
    Friend WithEvents Label9 As Label
End Class
