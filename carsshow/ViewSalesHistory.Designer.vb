<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ViewSalesHistory
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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

    ' NOTE: The following procedure is required by the Windows Form Designer
    ' It can be modified using the Windows Form Designer.  
    ' Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim dgvCellStyleHeader As New System.Windows.Forms.DataGridViewCellStyle()
        Dim dgvCellStyleRow As New System.Windows.Forms.DataGridViewCellStyle()
        Me.PanelTop = New System.Windows.Forms.Panel()
        Me.LabelTitle = New System.Windows.Forms.Label()
        Me.PanelFilters = New System.Windows.Forms.Panel()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.cmbPaymentFilter = New System.Windows.Forms.ComboBox()
        Me.LabelPayment = New System.Windows.Forms.Label()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.LabelTo = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.LabelFrom = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.LabelSearch = New System.Windows.Forms.Label()
        Me.dgvSales = New System.Windows.Forms.DataGridView()
        Me.PanelBottom = New System.Windows.Forms.Panel()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnView = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)

        ' DataGridView columns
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

        Me.PanelTop.SuspendLayout()
        Me.PanelFilters.SuspendLayout()
        CType(Me.dgvSales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        ' PanelTop
        '
        Me.PanelTop.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(99, Byte), Integer))
        Me.PanelTop.Controls.Add(Me.LabelTitle)
        Me.PanelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTop.Location = New System.Drawing.Point(0, 0)
        Me.PanelTop.Name = "PanelTop"
        Me.PanelTop.Size = New System.Drawing.Size(1100, 64)
        Me.PanelTop.TabIndex = 0
        '
        ' LabelTitle
        '
        Me.LabelTitle.AutoSize = True
        Me.LabelTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelTitle.ForeColor = System.Drawing.Color.White
        Me.LabelTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelTitle.Name = "LabelTitle"
        Me.LabelTitle.Size = New System.Drawing.Size(178, 30)
        Me.LabelTitle.TabIndex = 0
        Me.LabelTitle.Text = "Sales History View"
        '
        ' PanelFilters
        '
        Me.PanelFilters.BackColor = System.Drawing.Color.Transparent
        Me.PanelFilters.Controls.Add(Me.btnRefresh)
        Me.PanelFilters.Controls.Add(Me.btnSearch)
        Me.PanelFilters.Controls.Add(Me.cmbPaymentFilter)
        Me.PanelFilters.Controls.Add(Me.LabelPayment)
        Me.PanelFilters.Controls.Add(Me.dtpTo)
        Me.PanelFilters.Controls.Add(Me.LabelTo)
        Me.PanelFilters.Controls.Add(Me.dtpFrom)
        Me.PanelFilters.Controls.Add(Me.LabelFrom)
        Me.PanelFilters.Controls.Add(Me.txtSearch)
        Me.PanelFilters.Controls.Add(Me.LabelSearch)
        Me.PanelFilters.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelFilters.Location = New System.Drawing.Point(0, 64)
        Me.PanelFilters.Name = "PanelFilters"
        Me.PanelFilters.Padding = New System.Windows.Forms.Padding(12)
        Me.PanelFilters.Size = New System.Drawing.Size(1100, 86)
        Me.PanelFilters.TabIndex = 1
        '
        ' btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Location = New System.Drawing.Point(983, 36)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(94, 32)
        Me.btnRefresh.TabIndex = 9
        Me.btnRefresh.Text = "Refresh"
        Me.ToolTip1.SetToolTip(Me.btnRefresh, "Reload all sales")
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        ' btnSearch
        '
        Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSearch.Location = New System.Drawing.Point(883, 36)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(94, 32)
        Me.btnSearch.TabIndex = 8
        Me.btnSearch.Text = "Search"
        Me.ToolTip1.SetToolTip(Me.btnSearch, "Apply search and filters")
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        ' cmbPaymentFilter
        '
        Me.cmbPaymentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPaymentFilter.FormattingEnabled = True
        Me.cmbPaymentFilter.Items.AddRange(New Object() {"All", "Paid", "Pending", "Cancelled"})
        Me.cmbPaymentFilter.Location = New System.Drawing.Point(707, 40)
        Me.cmbPaymentFilter.Name = "cmbPaymentFilter"
        Me.cmbPaymentFilter.Size = New System.Drawing.Size(140, 28)
        Me.cmbPaymentFilter.TabIndex = 7
        Me.ToolTip1.SetToolTip(Me.cmbPaymentFilter, "Filter by payment status")
        '
        ' LabelPayment
        '
        Me.LabelPayment.AutoSize = True
        Me.LabelPayment.Location = New System.Drawing.Point(704, 16)
        Me.LabelPayment.Name = "LabelPayment"
        Me.LabelPayment.Size = New System.Drawing.Size(118, 20)
        Me.LabelPayment.TabIndex = 6
        Me.LabelPayment.Text = "Payment Status :"
        '
        ' dtpTo
        '
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTo.Location = New System.Drawing.Point(548, 40)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(128, 27)
        Me.dtpTo.TabIndex = 5
        Me.ToolTip1.SetToolTip(Me.dtpTo, "Filter end date")
        '
        ' LabelTo
        '
        Me.LabelTo.AutoSize = True
        Me.LabelTo.Location = New System.Drawing.Point(548, 16)
        Me.LabelTo.Name = "LabelTo"
        Me.LabelTo.Size = New System.Drawing.Size(30, 20)
        Me.LabelTo.TabIndex = 4
        Me.LabelTo.Text = "To :"
        '
        ' dtpFrom
        '
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFrom.Location = New System.Drawing.Point(404, 40)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(128, 27)
        Me.dtpFrom.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.dtpFrom, "Filter start date")
        '
        ' LabelFrom
        '
        Me.LabelFrom.AutoSize = True
        Me.LabelFrom.Location = New System.Drawing.Point(404, 16)
        Me.LabelFrom.Name = "LabelFrom"
        Me.LabelFrom.Size = New System.Drawing.Size(52, 20)
        Me.LabelFrom.TabIndex = 2
        Me.LabelFrom.Text = "From :"
        '
        ' txtSearch
        '
        Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Location = New System.Drawing.Point(16, 40)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search by Sales ID / Customer / Vehicle"
        Me.txtSearch.Size = New System.Drawing.Size(372, 27)
        Me.txtSearch.TabIndex = 1
        Me.ToolTip1.SetToolTip(Me.txtSearch, "Type and press Search (or Enter)")
        '
        ' LabelSearch
        '
        Me.LabelSearch.AutoSize = True
        Me.LabelSearch.Location = New System.Drawing.Point(16, 16)
        Me.LabelSearch.Name = "LabelSearch"
        Me.LabelSearch.Size = New System.Drawing.Size(55, 20)
        Me.LabelSearch.TabIndex = 0
        Me.LabelSearch.Text = "Search:"
        '
        ' dgvSales
        '
        Me.dgvSales.AllowUserToAddRows = False
        Me.dgvSales.AllowUserToDeleteRows = False
        Me.dgvSales.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvSales.BackgroundColor = System.Drawing.Color.White
        dgvCellStyleHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dgvCellStyleHeader.BackColor = System.Drawing.SystemColors.Control
        dgvCellStyleHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        dgvCellStyleHeader.ForeColor = System.Drawing.SystemColors.WindowText
        dgvCellStyleHeader.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dgvCellStyleHeader.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dgvCellStyleHeader.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvSales.ColumnHeadersDefaultCellStyle = dgvCellStyleHeader
        Me.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colSalesID, Me.colCustomerName, Me.colContact, Me.colVehicleID, Me.colVehicleName, Me.colSalePrice, Me.colSaleDate, Me.colPaymentStatus, Me.colAddress, Me.colLicenseNo, Me.colMileage, Me.colFuelType})
        dgvCellStyleRow.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dgvCellStyleRow.BackColor = System.Drawing.SystemColors.Window
        dgvCellStyleRow.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        dgvCellStyleRow.ForeColor = System.Drawing.SystemColors.ControlText
        dgvCellStyleRow.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dgvCellStyleRow.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dgvCellStyleRow.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvSales.DefaultCellStyle = dgvCellStyleRow
        Me.dgvSales.Location = New System.Drawing.Point(16, 162)
        Me.dgvSales.MultiSelect = False
        Me.dgvSales.Name = "dgvSales"
        Me.dgvSales.ReadOnly = True
        Me.dgvSales.RowHeadersWidth = 51
        Me.dgvSales.RowTemplate.Height = 28
        Me.dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSales.Size = New System.Drawing.Size(1068, 380)
        Me.dgvSales.TabIndex = 2
        '
        ' PanelBottom
        '
        Me.PanelBottom.BackColor = System.Drawing.Color.Transparent
        Me.PanelBottom.Controls.Add(Me.btnExport)
        Me.PanelBottom.Controls.Add(Me.btnPrint)
        Me.PanelBottom.Controls.Add(Me.btnView)
        Me.PanelBottom.Controls.Add(Me.btnClose)
        Me.PanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelBottom.Location = New System.Drawing.Point(0, 556)
        Me.PanelBottom.Name = "PanelBottom"
        Me.PanelBottom.Padding = New System.Windows.Forms.Padding(12)
        Me.PanelBottom.Size = New System.Drawing.Size(1100, 80)
        Me.PanelBottom.TabIndex = 3
        '
        ' btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExport.Location = New System.Drawing.Point(16, 24)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(110, 36)
        Me.btnExport.TabIndex = 0
        Me.btnExport.Text = "Export CSV"
        Me.ToolTip1.SetToolTip(Me.btnExport, "Export selected/all rows to CSV")
        Me.btnExport.UseVisualStyleBackColor = True
        '
        ' btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Location = New System.Drawing.Point(838, 24)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(110, 36)
        Me.btnPrint.TabIndex = 2
        Me.btnPrint.Text = "Print Invoice"
        Me.ToolTip1.SetToolTip(Me.btnPrint, "Print invoice for selected sale")
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        ' btnView
        '
        Me.btnView.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnView.Location = New System.Drawing.Point(954, 24)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(110, 36)
        Me.btnView.TabIndex = 3
        Me.btnView.Text = "View Details"
        Me.ToolTip1.SetToolTip(Me.btnView, "Open sale details")
        Me.btnView.UseVisualStyleBackColor = True
        '
        ' btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Location = New System.Drawing.Point(722, 24)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(110, 36)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "Close"
        Me.ToolTip1.SetToolTip(Me.btnClose, "Close this window")
        Me.btnClose.UseVisualStyleBackColor = True
        '
        ' Columns definitions
        '
        ' colSalesID
        '
        Me.colSalesID.HeaderText = "Sales ID"
        Me.colSalesID.Name = "colSalesID"
        Me.colSalesID.ReadOnly = True
        Me.colSalesID.Width = 90
        '
        ' colCustomerName
        '
        Me.colCustomerName.HeaderText = "Customer"
        Me.colCustomerName.Name = "colCustomerName"
        Me.colCustomerName.ReadOnly = True
        Me.colCustomerName.Width = 200
        '
        ' colContact
        '
        Me.colContact.HeaderText = "Contact"
        Me.colContact.Name = "colContact"
        Me.colContact.ReadOnly = True
        Me.colContact.Width = 120
        '
        ' colVehicleID
        '
        Me.colVehicleID.HeaderText = "Vehicle ID"
        Me.colVehicleID.Name = "colVehicleID"
        Me.colVehicleID.ReadOnly = True
        Me.colVehicleID.Width = 90
        '
        ' colVehicleName
        '
        Me.colVehicleName.HeaderText = "Vehicle"
        Me.colVehicleName.Name = "colVehicleName"
        Me.colVehicleName.ReadOnly = True
        Me.colVehicleName.Width = 220
        '
        ' colSalePrice
        '
        Me.colSalePrice.HeaderText = "Sale Price (₹)"
        Me.colSalePrice.Name = "colSalePrice"
        Me.colSalePrice.ReadOnly = True
        Me.colSalePrice.Width = 120
        '
        ' colSaleDate
        '
        Me.colSaleDate.HeaderText = "Sale Date"
        Me.colSaleDate.Name = "colSaleDate"
        Me.colSaleDate.ReadOnly = True
        Me.colSaleDate.Width = 110
        '
        ' colPaymentStatus
        '
        Me.colPaymentStatus.HeaderText = "Payment Status"
        Me.colPaymentStatus.Name = "colPaymentStatus"
        Me.colPaymentStatus.ReadOnly = True
        Me.colPaymentStatus.Width = 120
        '
        ' colAddress (hidden by default, for internal use / printing)
        '
        Me.colAddress.HeaderText = "Address"
        Me.colAddress.Name = "colAddress"
        Me.colAddress.ReadOnly = True
        Me.colAddress.Visible = False
        '
        ' colLicenseNo (hidden)
        '
        Me.colLicenseNo.HeaderText = "License No"
        Me.colLicenseNo.Name = "colLicenseNo"
        Me.colLicenseNo.ReadOnly = True
        Me.colLicenseNo.Visible = False
        '
        ' colMileage (hidden)
        '
        Me.colMileage.HeaderText = "Mileage"
        Me.colMileage.Name = "colMileage"
        Me.colMileage.ReadOnly = True
        Me.colMileage.Visible = False
        '
        ' colFuelType (hidden)
        '
        Me.colFuelType.HeaderText = "Fuel Type"
        Me.colFuelType.Name = "colFuelType"
        Me.colFuelType.ReadOnly = True
        Me.colFuelType.Visible = False
        '
        ' ViewSalesHistory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 636)
        Me.Controls.Add(Me.dgvSales)
        Me.Controls.Add(Me.PanelBottom)
        Me.Controls.Add(Me.PanelFilters)
        Me.Controls.Add(Me.PanelTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.MinimumSize = New System.Drawing.Size(900, 500)
        Me.Name = "ViewSalesHistory"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "View Sales History"
        Me.PanelTop.ResumeLayout(False)
        Me.PanelTop.PerformLayout()
        Me.PanelFilters.ResumeLayout(False)
        Me.PanelFilters.PerformLayout()
        CType(Me.dgvSales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBottom.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    ' Controls
    Friend WithEvents PanelTop As Panel
    Friend WithEvents LabelTitle As Label
    Friend WithEvents PanelFilters As Panel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents LabelSearch As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents LabelFrom As Label
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents LabelTo As Label
    Friend WithEvents cmbPaymentFilter As ComboBox
    Friend WithEvents LabelPayment As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvSales As DataGridView
    Friend WithEvents PanelBottom As Panel
    Friend WithEvents btnExport As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnView As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents ToolTip1 As ToolTip

    ' DataGridView columns (exposed so user code can reference them)
    Friend WithEvents colSalesID As DataGridViewTextBoxColumn
    Friend WithEvents colCustomerName As DataGridViewTextBoxColumn
    Friend WithEvents colContact As DataGridViewTextBoxColumn
    Friend WithEvents colVehicleID As DataGridViewTextBoxColumn
    Friend WithEvents colVehicleName As DataGridViewTextBoxColumn
    Friend WithEvents colSalePrice As DataGridViewTextBoxColumn
    Friend WithEvents colSaleDate As DataGridViewTextBoxColumn
    Friend WithEvents colPaymentStatus As DataGridViewTextBoxColumn
    Friend WithEvents colAddress As DataGridViewTextBoxColumn
    Friend WithEvents colLicenseNo As DataGridViewTextBoxColumn
    Friend WithEvents colMileage As DataGridViewTextBoxColumn
    Friend WithEvents colFuelType As DataGridViewTextBoxColumn

End Class
