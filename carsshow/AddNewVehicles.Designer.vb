<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddNewVehicles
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
        Label2 = New Label()
        txtVehicleID = New TextBox()
        txtBrandModel = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        txtColour = New TextBox()
        Label6 = New Label()
        txtMileage = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        cmbFuelType = New ComboBox()
        cmbVehicleType = New ComboBox()
        Label9 = New Label()
        cmbStatus = New ComboBox()
        Label10 = New Label()
        picVehicle = New PictureBox()
        btnAdd = New Button()
        btnClear = New Button()
        txtPrice = New TextBox()
        Label11 = New Label()
        dtpManufacture = New DateTimePicker()
        ColorDialog1 = New ColorDialog()
        btnBrowse = New Button()
        btnPickColor = New Button()
        OpenFileDialog1 = New OpenFileDialog()
        btnSearch = New Button()
        txtSearch = New TextBox()
        Label3 = New Label()
        btnUpdate = New Button()
        Panel1.SuspendLayout()
        CType(picVehicle, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Size = New Size(1277, 43)
        Panel1.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.ImageAlign = ContentAlignment.TopLeft
        Label1.Location = New Point(22, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(192, 25)
        Label1.TabIndex = 0
        Label1.Text = "Add New Vehicles :-"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(177, 165)
        Label2.Name = "Label2"
        Label2.Size = New Size(148, 31)
        Label2.TabIndex = 2
        Label2.Text = "Vehicle ID  :-"
        ' 
        ' txtVehicleID
        ' 
        txtVehicleID.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtVehicleID.Location = New Point(442, 162)
        txtVehicleID.Name = "txtVehicleID"
        txtVehicleID.Size = New Size(237, 38)
        txtVehicleID.TabIndex = 3
        ' 
        ' txtBrandModel
        ' 
        txtBrandModel.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtBrandModel.Location = New Point(442, 229)
        txtBrandModel.Name = "txtBrandModel"
        txtBrandModel.Size = New Size(237, 38)
        txtBrandModel.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(177, 232)
        Label4.Name = "Label4"
        Label4.Size = New Size(226, 31)
        Label4.TabIndex = 5
        Label4.Text = "Brand and Model  :-"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(177, 298)
        Label5.Name = "Label5"
        Label5.Size = New Size(259, 31)
        Label5.TabIndex = 7
        Label5.Text = "Year fo Manufacture  :-"
        ' 
        ' txtColour
        ' 
        txtColour.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtColour.Location = New Point(442, 354)
        txtColour.Name = "txtColour"
        txtColour.Size = New Size(237, 38)
        txtColour.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(177, 357)
        Label6.Name = "Label6"
        Label6.Size = New Size(113, 31)
        Label6.TabIndex = 9
        Label6.Text = "Colour  :-"
        ' 
        ' txtMileage
        ' 
        txtMileage.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtMileage.Location = New Point(442, 474)
        txtMileage.Name = "txtMileage"
        txtMileage.Size = New Size(237, 38)
        txtMileage.TabIndex = 12
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(177, 477)
        Label7.Name = "Label7"
        Label7.Size = New Size(253, 31)
        Label7.TabIndex = 11
        Label7.Text = "Mileage/Kilometers  :-"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(177, 532)
        Label8.Name = "Label8"
        Label8.Size = New Size(142, 31)
        Label8.TabIndex = 13
        Label8.Text = "Fuel Type  :-"
        ' 
        ' cmbFuelType
        ' 
        cmbFuelType.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbFuelType.FormattingEnabled = True
        cmbFuelType.Items.AddRange(New Object() {"Petrol", "Diesel", "CNG", "Electric"})
        cmbFuelType.Location = New Point(442, 529)
        cmbFuelType.Name = "cmbFuelType"
        cmbFuelType.Size = New Size(237, 39)
        cmbFuelType.TabIndex = 14
        ' 
        ' cmbVehicleType
        ' 
        cmbVehicleType.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbVehicleType.FormattingEnabled = True
        cmbVehicleType.Items.AddRange(New Object() {"2 Wheeler", "4 Wheeler"})
        cmbVehicleType.Location = New Point(442, 589)
        cmbVehicleType.Name = "cmbVehicleType"
        cmbVehicleType.Size = New Size(237, 39)
        cmbVehicleType.TabIndex = 16
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(177, 592)
        Label9.Name = "Label9"
        Label9.Size = New Size(174, 31)
        Label9.TabIndex = 15
        Label9.Text = "Vehicle Type  :-"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Available", "Reserved", "Sold"})
        cmbStatus.Location = New Point(442, 645)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(237, 39)
        cmbStatus.TabIndex = 18
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(177, 648)
        Label10.Name = "Label10"
        Label10.Size = New Size(107, 31)
        Label10.TabIndex = 17
        Label10.Text = "Status  :-"
        ' 
        ' picVehicle
        ' 
        picVehicle.BorderStyle = BorderStyle.FixedSingle
        picVehicle.Location = New Point(754, 232)
        picVehicle.Name = "picVehicle"
        picVehicle.Size = New Size(449, 342)
        picVehicle.TabIndex = 19
        picVehicle.TabStop = False
        ' 
        ' btnAdd
        ' 
        btnAdd.AutoSize = True
        btnAdd.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnAdd.Cursor = Cursors.Hand
        btnAdd.FlatStyle = FlatStyle.Popup
        btnAdd.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(946, 641)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(99, 38)
        btnAdd.TabIndex = 20
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.AutoSize = True
        btnClear.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1095, 641)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(99, 38)
        btnClear.TabIndex = 21
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' txtPrice
        ' 
        txtPrice.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtPrice.Location = New Point(442, 414)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(237, 38)
        txtPrice.TabIndex = 23
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(177, 417)
        Label11.Name = "Label11"
        Label11.Size = New Size(94, 31)
        Label11.TabIndex = 22
        Label11.Text = "Price  :-"
        ' 
        ' dtpManufacture
        ' 
        dtpManufacture.CalendarFont = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpManufacture.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpManufacture.Location = New Point(442, 298)
        dtpManufacture.Name = "dtpManufacture"
        dtpManufacture.Size = New Size(237, 38)
        dtpManufacture.TabIndex = 48
        ' 
        ' btnBrowse
        ' 
        btnBrowse.AutoSize = True
        btnBrowse.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBrowse.Location = New Point(1127, 580)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(76, 27)
        btnBrowse.TabIndex = 49
        btnBrowse.Text = "Browse"
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' btnPickColor
        ' 
        btnPickColor.AutoSize = True
        btnPickColor.BackgroundImage = My.Resources.Resources.color_wheel
        btnPickColor.BackgroundImageLayout = ImageLayout.Zoom
        btnPickColor.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPickColor.Location = New Point(685, 354)
        btnPickColor.Name = "btnPickColor"
        btnPickColor.Size = New Size(40, 42)
        btnPickColor.TabIndex = 50
        btnPickColor.UseVisualStyleBackColor = True
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' btnSearch
        ' 
        btnSearch.BackgroundImage = My.Resources.Resources.search
        btnSearch.BackgroundImageLayout = ImageLayout.Zoom
        btnSearch.Location = New Point(696, 93)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(38, 44)
        btnSearch.TabIndex = 53
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSearch.ForeColor = Color.Black
        txtSearch.Location = New Point(371, 93)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Vehicle ID/ Brand and Model"
        txtSearch.Size = New Size(319, 38)
        txtSearch.TabIndex = 52
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label3.Location = New Point(177, 96)
        Label3.Name = "Label3"
        Label3.Size = New Size(103, 32)
        Label3.TabIndex = 51
        Label3.Text = "Search :"
        ' 
        ' btnUpdate
        ' 
        btnUpdate.AutoSize = True
        btnUpdate.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnUpdate.Cursor = Cursors.Hand
        btnUpdate.FlatStyle = FlatStyle.Popup
        btnUpdate.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(799, 641)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(99, 38)
        btnUpdate.TabIndex = 54
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' AddNewVehicles
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1277, 754)
        Controls.Add(btnUpdate)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(Label3)
        Controls.Add(btnPickColor)
        Controls.Add(btnBrowse)
        Controls.Add(dtpManufacture)
        Controls.Add(txtPrice)
        Controls.Add(Label11)
        Controls.Add(btnClear)
        Controls.Add(btnAdd)
        Controls.Add(picVehicle)
        Controls.Add(cmbStatus)
        Controls.Add(Label10)
        Controls.Add(cmbVehicleType)
        Controls.Add(Label9)
        Controls.Add(cmbFuelType)
        Controls.Add(Label8)
        Controls.Add(txtMileage)
        Controls.Add(Label7)
        Controls.Add(txtColour)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(txtBrandModel)
        Controls.Add(Label4)
        Controls.Add(txtVehicleID)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        ForeColor = Color.Black
        Name = "AddNewVehicles"
        Text = "AddNewVehicles"
        Panel1.ResumeLayout(False)
        CType(picVehicle, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtVehicleID As TextBox
    Friend WithEvents txtBrandModel As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtColour As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtMileage As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents cmbFuelType As ComboBox
    Friend WithEvents cmbVehicleType As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents Label10 As Label

 

    Friend WithEvents picVehicle As PictureBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents dtpManufacture As DateTimePicker
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnPickColor As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnUpdate As Button
End Class
