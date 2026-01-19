<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UpdateVehicle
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
        txtPrice = New TextBox()
        Label11 = New Label()
        btnClear = New Button()
        btnUpdate = New Button()
        picVehicle = New PictureBox()
        cmbStatus = New ComboBox()
        Label10 = New Label()
        cmbVehicleType = New ComboBox()
        Label9 = New Label()
        cmbFuelType = New ComboBox()
        Label8 = New Label()
        txtMileage = New TextBox()
        Label7 = New Label()
        txtColour = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        txtBrandModel = New TextBox()
        Label4 = New Label()
        txtVehicleID = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        ColorDialog1 = New ColorDialog()
        Panel1 = New Panel()
        dtpManufacture = New DateTimePicker()
        btnSearch = New Button()
        txtSearch = New TextBox()
        Label3 = New Label()
        CType(picVehicle, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtPrice
        ' 
        txtPrice.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtPrice.Location = New Point(436, 380)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(237, 38)
        txtPrice.TabIndex = 46
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(171, 383)
        Label11.Name = "Label11"
        Label11.Size = New Size(94, 31)
        Label11.TabIndex = 45
        Label11.Text = "Price  :-"
        ' 
        ' btnClear
        ' 
        btnClear.AutoSize = True
        btnClear.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1089, 607)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(99, 38)
        btnClear.TabIndex = 44
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.AutoSize = True
        btnUpdate.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnUpdate.Cursor = Cursors.Hand
        btnUpdate.FlatStyle = FlatStyle.Popup
        btnUpdate.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(940, 607)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(99, 38)
        btnUpdate.TabIndex = 43
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' picVehicle
        ' 
        picVehicle.BorderStyle = BorderStyle.FixedSingle
        picVehicle.Location = New Point(748, 198)
        picVehicle.Name = "picVehicle"
        picVehicle.Size = New Size(449, 342)
        picVehicle.TabIndex = 42
        picVehicle.TabStop = False
        ' 
        ' cmbStatus
        ' 
        cmbStatus.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Available", "Reserved", "Sold"})
        cmbStatus.Location = New Point(436, 611)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(237, 39)
        cmbStatus.TabIndex = 41
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(171, 614)
        Label10.Name = "Label10"
        Label10.Size = New Size(107, 31)
        Label10.TabIndex = 40
        Label10.Text = "Status  :-"
        ' 
        ' cmbVehicleType
        ' 
        cmbVehicleType.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbVehicleType.FormattingEnabled = True
        cmbVehicleType.Items.AddRange(New Object() {"2 Wheeler", "4 Wheeler"})
        cmbVehicleType.Location = New Point(436, 555)
        cmbVehicleType.Name = "cmbVehicleType"
        cmbVehicleType.Size = New Size(237, 39)
        cmbVehicleType.TabIndex = 39
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(171, 558)
        Label9.Name = "Label9"
        Label9.Size = New Size(174, 31)
        Label9.TabIndex = 38
        Label9.Text = "Vehicle Type  :-"
        ' 
        ' cmbFuelType
        ' 
        cmbFuelType.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbFuelType.FormattingEnabled = True
        cmbFuelType.Items.AddRange(New Object() {"Petrol", "Diesel", "CNG", "Electric"})
        cmbFuelType.Location = New Point(436, 495)
        cmbFuelType.Name = "cmbFuelType"
        cmbFuelType.Size = New Size(237, 39)
        cmbFuelType.TabIndex = 37
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(171, 498)
        Label8.Name = "Label8"
        Label8.Size = New Size(142, 31)
        Label8.TabIndex = 36
        Label8.Text = "Fuel Type  :-"
        ' 
        ' txtMileage
        ' 
        txtMileage.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtMileage.Location = New Point(436, 440)
        txtMileage.Name = "txtMileage"
        txtMileage.Size = New Size(237, 38)
        txtMileage.TabIndex = 35
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(171, 443)
        Label7.Name = "Label7"
        Label7.Size = New Size(253, 31)
        Label7.TabIndex = 34
        Label7.Text = "Mileage/Kilometers  :-"
        ' 
        ' txtColour
        ' 
        txtColour.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtColour.Location = New Point(436, 320)
        txtColour.Name = "txtColour"
        txtColour.Size = New Size(237, 38)
        txtColour.TabIndex = 33
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(171, 323)
        Label6.Name = "Label6"
        Label6.Size = New Size(113, 31)
        Label6.TabIndex = 32
        Label6.Text = "Colour  :-"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(171, 264)
        Label5.Name = "Label5"
        Label5.Size = New Size(259, 31)
        Label5.TabIndex = 30
        Label5.Text = "Year fo Manufacture  :-"
        ' 
        ' txtBrandModel
        ' 
        txtBrandModel.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtBrandModel.Location = New Point(436, 195)
        txtBrandModel.Name = "txtBrandModel"
        txtBrandModel.Size = New Size(237, 38)
        txtBrandModel.TabIndex = 29
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(171, 198)
        Label4.Name = "Label4"
        Label4.Size = New Size(226, 31)
        Label4.TabIndex = 28
        Label4.Text = "Brand and Model  :-"
        ' 
        ' txtVehicleID
        ' 
        txtVehicleID.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtVehicleID.Location = New Point(436, 128)
        txtVehicleID.Name = "txtVehicleID"
        txtVehicleID.Size = New Size(237, 38)
        txtVehicleID.TabIndex = 26
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(171, 131)
        Label2.Name = "Label2"
        Label2.Size = New Size(148, 31)
        Label2.TabIndex = 25
        Label2.Text = "Vehicle ID  :-"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ImageAlign = ContentAlignment.TopLeft
        Label1.Location = New Point(22, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(301, 28)
        Label1.TabIndex = 0
        Label1.Text = "Update Vehicles Information :-"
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
        Panel1.TabIndex = 24
        ' 
        ' dtpManufacture
        ' 
        dtpManufacture.CalendarFont = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpManufacture.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpManufacture.Location = New Point(436, 264)
        dtpManufacture.Name = "dtpManufacture"
        dtpManufacture.Size = New Size(237, 38)
        dtpManufacture.TabIndex = 47
        ' 
        ' btnSearch
        ' 
        btnSearch.BackgroundImage = My.Resources.Resources.search
        btnSearch.BackgroundImageLayout = ImageLayout.Zoom
        btnSearch.Location = New Point(694, 71)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(38, 44)
        btnSearch.TabIndex = 50
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSearch.ForeColor = Color.Black
        txtSearch.Location = New Point(369, 71)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Vehicle ID/ Brand and Model"
        txtSearch.Size = New Size(319, 38)
        txtSearch.TabIndex = 49
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label3.Location = New Point(175, 74)
        Label3.Name = "Label3"
        Label3.Size = New Size(103, 32)
        Label3.TabIndex = 48
        Label3.Text = "Search :"
        ' 
        ' UpdateVehicle
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1277, 754)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(Label3)
        Controls.Add(dtpManufacture)
        Controls.Add(txtPrice)
        Controls.Add(Label11)
        Controls.Add(btnClear)
        Controls.Add(btnUpdate)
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
        Name = "UpdateVehicle"
        Text = "UpdateVehicle"
        CType(picVehicle, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents picVehicle As PictureBox
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents cmbVehicleType As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cmbFuelType As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtMileage As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtColour As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtBrandModel As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtVehicleID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents Panel1 As Panel
    Friend WithEvents dtpManufacture As DateTimePicker
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label3 As Label
End Class
