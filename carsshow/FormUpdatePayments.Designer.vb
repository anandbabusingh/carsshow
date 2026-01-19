' FormUpdatePayments.Designer.vb
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormUpdatePayments
    Inherits System.Windows.Forms.Form

    ' Designer variables
    Private components As System.ComponentModel.IContainer
    Friend WithEvents dgReserved As System.Windows.Forms.DataGridView
    Friend WithEvents PanelTop As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents PanelBottom As System.Windows.Forms.Panel
    Friend WithEvents btnConfirmPayment As System.Windows.Forms.Button
    Friend WithEvents btnCancelReservation As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button

    ' DataGridView columns (declare as Friend so code-behind can access)
    Friend WithEvents colSalesID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCustomerName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colContact As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colVehicleID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colVehicleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSalePrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSaleDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPaymentStatus As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Hidden / supporting columns for printing & logic
    Friend WithEvents colAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colLicenseNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMileage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFuelType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colImageBytes As System.Windows.Forms.DataGridViewTextBoxColumn

    <System.Diagnostics.DebuggerNonUserCode()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.PanelTop = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.dgReserved = New System.Windows.Forms.DataGridView()
        Me.PanelBottom = New System.Windows.Forms.Panel()
        Me.btnConfirmPayment = New System.Windows.Forms.Button()
        Me.btnCancelReservation = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()

        ' Columns
        Me.colSalesID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCustomerName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colContact = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colVehicleID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colVehicleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSalePrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSaleDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPaymentStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()

        Me.colAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colLicenseNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMileage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFuelType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colImageBytes = New System.Windows.Forms.DataGridViewTextBoxColumn()

        CType(Me.dgReserved, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTop.SuspendLayout()
        Me.PanelBottom.SuspendLayout()
        Me.SuspendLayout()

        ' 
        ' PanelTop
        ' 
        Me.PanelTop.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PanelTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelTop.Controls.Add(Me.lblTitle)
        Me.PanelTop.Controls.Add(Me.txtSearch)
        Me.PanelTop.Controls.Add(Me.btnRefresh)
        Me.PanelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTop.Location = New System.Drawing.Point(0, 0)
        Me.PanelTop.Name = "PanelTop"
        Me.PanelTop.Size = New System.Drawing.Size(980, 64)
        Me.PanelTop.TabIndex = 0

        ' 
        ' lblTitle
        ' 
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(45, 45, 48)
        Me.lblTitle.Location = New System.Drawing.Point(12, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(210, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Update Payment Status"

        ' 
        ' txtSearch
        ' 
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.Location = New System.Drawing.Point(600, 18)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(260, 25)
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.PlaceholderText = "Search by Sales ID / Customer / Vehicle..."

        ' 
        ' btnRefresh
        ' 
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRefresh.Location = New System.Drawing.Point(870, 16)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 28)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True

        ' 
        ' dgReserved
        ' 
        Me.dgReserved.AllowUserToAddRows = False
        Me.dgReserved.AllowUserToDeleteRows = False
        Me.dgReserved.AllowUserToResizeRows = False
        Me.dgReserved.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgReserved.BackgroundColor = System.Drawing.Color.White
        Me.dgReserved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dgReserved.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgReserved.Location = New System.Drawing.Point(12, 76)
        Me.dgReserved.MultiSelect = False
        Me.dgReserved.Name = "dgReserved"
        Me.dgReserved.ReadOnly = True
        Me.dgReserved.RowHeadersVisible = False
        Me.dgReserved.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgReserved.Size = New System.Drawing.Size(956, 420)
        Me.dgReserved.TabIndex = 3

        ' Add columns to grid
        Me.dgReserved.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {
            Me.colSalesID,
            Me.colCustomerName,
            Me.colContact,
            Me.colVehicleID,
            Me.colVehicleName,
            Me.colSalePrice,
            Me.colSaleDate,
            Me.colPaymentStatus,
            Me.colAddress,
            Me.colLicenseNo,
            Me.colMileage,
            Me.colFuelType,
            Me.colImageBytes
        })

        ' 
        ' Column: colSalesID
        ' 
        Me.colSalesID.HeaderText = "Sales ID"
        Me.colSalesID.Name = "colSalesID"
        Me.colSalesID.ReadOnly = True
        Me.colSalesID.Width = 80

        ' 
        ' Column: colCustomerName
        ' 
        Me.colCustomerName.HeaderText = "Customer"
        Me.colCustomerName.Name = "colCustomerName"
        Me.colCustomerName.ReadOnly = True
        Me.colCustomerName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill

        ' 
        ' Column: colContact
        ' 
        Me.colContact.HeaderText = "Contact"
        Me.colContact.Name = "colContact"
        Me.colContact.ReadOnly = True
        Me.colContact.Width = 110

        ' 
        ' Column: colVehicleID
        ' 
        Me.colVehicleID.HeaderText = "Vehicle ID"
        Me.colVehicleID.Name = "colVehicleID"
        Me.colVehicleID.ReadOnly = True
        Me.colVehicleID.Width = 90

        ' 
        ' Column: colVehicleName
        ' 
        Me.colVehicleName.HeaderText = "Vehicle"
        Me.colVehicleName.Name = "colVehicleName"
        Me.colVehicleName.ReadOnly = True
        Me.colVehicleName.Width = 200

        ' 
        ' Column: colSalePrice
        ' 
        Me.colSalePrice.HeaderText = "Price"
        Me.colSalePrice.Name = "colSalePrice"
        Me.colSalePrice.ReadOnly = True
        Me.colSalePrice.Width = 110

        ' 
        ' Column: colSaleDate
        ' 
        Me.colSaleDate.HeaderText = "Date"
        Me.colSaleDate.Name = "colSaleDate"
        Me.colSaleDate.ReadOnly = True
        Me.colSaleDate.Width = 110

        ' 
        ' Column: colPaymentStatus
        ' 
        Me.colPaymentStatus.HeaderText = "Status"
        Me.colPaymentStatus.Name = "colPaymentStatus"
        Me.colPaymentStatus.ReadOnly = True
        Me.colPaymentStatus.Width = 100

        ' Hidden support columns (address, license, mileage, fuel, image bytes)
        Me.colAddress.HeaderText = "Address"
        Me.colAddress.Name = "colAddress"
        Me.colAddress.ReadOnly = True
        Me.colAddress.Visible = False

        Me.colLicenseNo.HeaderText = "LicenseNo"
        Me.colLicenseNo.Name = "colLicenseNo"
        Me.colLicenseNo.ReadOnly = True
        Me.colLicenseNo.Visible = False

        Me.colMileage.HeaderText = "Mileage"
        Me.colMileage.Name = "colMileage"
        Me.colMileage.ReadOnly = True
        Me.colMileage.Visible = False

        Me.colFuelType.HeaderText = "FuelType"
        Me.colFuelType.Name = "colFuelType"
        Me.colFuelType.ReadOnly = True
        Me.colFuelType.Visible = False

        Me.colImageBytes.HeaderText = "ImageBytes"
        Me.colImageBytes.Name = "colImageBytes"
        Me.colImageBytes.ReadOnly = True
        Me.colImageBytes.Visible = False

        ' 
        ' PanelBottom
        ' 
        Me.PanelBottom.BackColor = System.Drawing.Color.Transparent
        Me.PanelBottom.Controls.Add(Me.btnConfirmPayment)
        Me.PanelBottom.Controls.Add(Me.btnCancelReservation)
        Me.PanelBottom.Controls.Add(Me.btnPrint)
        Me.PanelBottom.Controls.Add(Me.btnClose)
        Me.PanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelBottom.Location = New System.Drawing.Point(0, 506)
        Me.PanelBottom.Name = "PanelBottom"
        Me.PanelBottom.Size = New System.Drawing.Size(980, 64)
        Me.PanelBottom.TabIndex = 4

        ' 
        ' btnConfirmPayment
        ' 
        Me.btnConfirmPayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnConfirmPayment.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnConfirmPayment.Location = New System.Drawing.Point(14, 14)
        Me.btnConfirmPayment.Name = "btnConfirmPayment"
        Me.btnConfirmPayment.Size = New System.Drawing.Size(160, 36)
        Me.btnConfirmPayment.TabIndex = 0
        Me.btnConfirmPayment.Text = "Confirm Payment (Mark Paid)"
        Me.btnConfirmPayment.UseVisualStyleBackColor = True

        ' 
        ' btnCancelReservation
        ' 
        Me.btnCancelReservation.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancelReservation.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancelReservation.Location = New System.Drawing.Point(190, 14)
        Me.btnCancelReservation.Name = "btnCancelReservation"
        Me.btnCancelReservation.Size = New System.Drawing.Size(160, 36)
        Me.btnCancelReservation.TabIndex = 1
        Me.btnCancelReservation.Text = "Cancel Reservation"
        Me.btnCancelReservation.UseVisualStyleBackColor = True

        ' 
        ' btnPrint
        ' 
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPrint.Location = New System.Drawing.Point(680, 14)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(120, 36)
        Me.btnPrint.TabIndex = 2
        Me.btnPrint.Text = "Print Bill"
        Me.btnPrint.UseVisualStyleBackColor = True

        ' 
        ' btnClose
        ' 
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnClose.Location = New System.Drawing.Point(820, 14)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(120, 36)
        Me.btnClose.TabIndex = 3
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True

        ' 
        ' FormUpdatePayments
        ' 
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(980, 570)
        Me.Controls.Add(Me.dgReserved)
        Me.Controls.Add(Me.PanelBottom)
        Me.Controls.Add(Me.PanelTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimumSize = New System.Drawing.Size(820, 480)
        Me.Name = "FormUpdatePayments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Update Reserved Vehicles"

        CType(Me.dgReserved, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTop.ResumeLayout(False)
        Me.PanelTop.PerformLayout()
        Me.PanelBottom.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
End Class
