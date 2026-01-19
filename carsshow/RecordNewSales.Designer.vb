<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RecordNewSales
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
        txtSalesID = New TextBox()
        Label2 = New Label()
        txtCustomerName = New TextBox()
        Label3 = New Label()
        txtContact = New TextBox()
        Label4 = New Label()
        txtVehicleID = New TextBox()
        Label5 = New Label()
        txtSelectVehicle = New TextBox()
        Label6 = New Label()
        txtSalePrice = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        dtpSaleDate = New DateTimePicker()
        Label9 = New Label()
        cmbPaymentStatus = New ComboBox()
        btnSelect = New Button()
        picSelectedVehicle = New PictureBox()
        btnSave = New Button()
        btnPrint = New Button()
        btnClear = New Button()
        Panel1.SuspendLayout()
        CType(picSelectedVehicle, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ImageAlign = ContentAlignment.TopLeft
        Label1.Location = New Point(22, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(200, 28)
        Label1.TabIndex = 0
        Label1.Text = "Record New Sales :-"
        ' 
        ' txtSalesID
        ' 
        txtSalesID.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtSalesID.Location = New Point(428, 90)
        txtSalesID.Name = "txtSalesID"
        txtSalesID.Size = New Size(237, 38)
        txtSalesID.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(163, 93)
        Label2.Name = "Label2"
        Label2.Size = New Size(125, 31)
        Label2.TabIndex = 4
        Label2.Text = "Sales ID  :-"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtCustomerName.Location = New Point(428, 157)
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(237, 38)
        txtCustomerName.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(163, 160)
        Label3.Name = "Label3"
        Label3.Size = New Size(213, 31)
        Label3.TabIndex = 6
        Label3.Text = "Customer Name  :-"
        ' 
        ' txtContact
        ' 
        txtContact.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtContact.Location = New Point(428, 232)
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(237, 38)
        txtContact.TabIndex = 9
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(163, 235)
        Label4.Name = "Label4"
        Label4.Size = New Size(124, 31)
        Label4.TabIndex = 8
        Label4.Text = "Contact  :-"
        ' 
        ' txtVehicleID
        ' 
        txtVehicleID.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtVehicleID.Location = New Point(428, 309)
        txtVehicleID.Name = "txtVehicleID"
        txtVehicleID.Size = New Size(237, 38)
        txtVehicleID.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(163, 312)
        Label5.Name = "Label5"
        Label5.Size = New Size(148, 31)
        Label5.TabIndex = 10
        Label5.Text = "Vehicle ID  :-"
        ' 
        ' txtSelectVehicle
        ' 
        txtSelectVehicle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtSelectVehicle.Location = New Point(428, 386)
        txtSelectVehicle.Name = "txtSelectVehicle"
        txtSelectVehicle.Size = New Size(237, 38)
        txtSelectVehicle.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(163, 389)
        Label6.Name = "Label6"
        Label6.Size = New Size(188, 31)
        Label6.TabIndex = 12
        Label6.Text = "Select Vehicle  :-"
        ' 
        ' txtSalePrice
        ' 
        txtSalePrice.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtSalePrice.Location = New Point(428, 465)
        txtSalePrice.Name = "txtSalePrice"
        txtSalePrice.Size = New Size(237, 38)
        txtSalePrice.TabIndex = 15
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(163, 468)
        Label7.Name = "Label7"
        Label7.Size = New Size(144, 31)
        Label7.TabIndex = 14
        Label7.Text = "Sale Price  :-"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(163, 544)
        Label8.Name = "Label8"
        Label8.Size = New Size(141, 31)
        Label8.TabIndex = 16
        Label8.Text = "Sale Date  :-"
        ' 
        ' dtpSaleDate
        ' 
        dtpSaleDate.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpSaleDate.Location = New Point(428, 538)
        dtpSaleDate.Name = "dtpSaleDate"
        dtpSaleDate.Size = New Size(237, 38)
        dtpSaleDate.TabIndex = 17
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(163, 624)
        Label9.Name = "Label9"
        Label9.Size = New Size(206, 31)
        Label9.TabIndex = 18
        Label9.Text = "Payment Status  :-"
        ' 
        ' cmbPaymentStatus
        ' 
        cmbPaymentStatus.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cmbPaymentStatus.FormattingEnabled = True
        cmbPaymentStatus.Items.AddRange(New Object() {"Paid", "Pending"})
        cmbPaymentStatus.Location = New Point(428, 621)
        cmbPaymentStatus.Name = "cmbPaymentStatus"
        cmbPaymentStatus.Size = New Size(237, 39)
        cmbPaymentStatus.TabIndex = 19
        ' 
        ' btnSelect
        ' 
        btnSelect.AutoSize = True
        btnSelect.Cursor = Cursors.Hand
        btnSelect.Location = New Point(671, 395)
        btnSelect.Name = "btnSelect"
        btnSelect.Size = New Size(94, 30)
        btnSelect.TabIndex = 20
        btnSelect.Text = "Select"
        btnSelect.UseVisualStyleBackColor = True
        ' 
        ' picSelectedVehicle
        ' 
        picSelectedVehicle.Location = New Point(799, 108)
        picSelectedVehicle.Name = "picSelectedVehicle"
        picSelectedVehicle.Size = New Size(449, 361)
        picSelectedVehicle.TabIndex = 21
        picSelectedVehicle.TabStop = False
        ' 
        ' btnSave
        ' 
        btnSave.AutoSize = True
        btnSave.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnSave.Cursor = Cursors.Hand
        btnSave.FlatStyle = FlatStyle.Popup
        btnSave.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(829, 621)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(112, 41)
        btnSave.TabIndex = 22
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.AutoSize = True
        btnPrint.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnPrint.Cursor = Cursors.Hand
        btnPrint.FlatStyle = FlatStyle.Popup
        btnPrint.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(978, 619)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(112, 41)
        btnPrint.TabIndex = 23
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.AutoSize = True
        btnClear.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1128, 619)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(112, 41)
        btnClear.TabIndex = 24
        btnClear.Text = "Cancel"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' RecordNewSales
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1277, 754)
        Controls.Add(btnClear)
        Controls.Add(btnPrint)
        Controls.Add(btnSave)
        Controls.Add(picSelectedVehicle)
        Controls.Add(btnSelect)
        Controls.Add(cmbPaymentStatus)
        Controls.Add(Label9)
        Controls.Add(dtpSaleDate)
        Controls.Add(Label8)
        Controls.Add(txtSalePrice)
        Controls.Add(Label7)
        Controls.Add(txtSelectVehicle)
        Controls.Add(Label6)
        Controls.Add(txtVehicleID)
        Controls.Add(Label5)
        Controls.Add(txtContact)
        Controls.Add(Label4)
        Controls.Add(txtCustomerName)
        Controls.Add(Label3)
        Controls.Add(txtSalesID)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Name = "RecordNewSales"
        Text = "RecordNewSales :-"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(picSelectedVehicle, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSalesID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtVehicleID As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtSelectVehicle As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSalePrice As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents dtpSaleDate As DateTimePicker
    Friend WithEvents Label9 As Label
    Friend WithEvents cmbPaymentStatus As ComboBox
    Friend WithEvents btnSelect As Button
    Friend WithEvents picSelectedVehicle As PictureBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnClear As Button
End Class
