<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportForm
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

    Private components As System.ComponentModel.IContainer

    ' NOTE: The following procedure is required by the Windows Form Designer
    ' It can be modified using the Windows Form Designer.  
    ' Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PanelTop = New System.Windows.Forms.Panel()
        Me.LabelHeader = New System.Windows.Forms.Label()
        Me.FlowLayoutPanelBlocks = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelBlockCustomers = New System.Windows.Forms.Panel()
        Me.LabelCustomersTitle = New System.Windows.Forms.Label()
        Me.lblCustomersCount = New System.Windows.Forms.Label()
        Me.PanelBlockReserved = New System.Windows.Forms.Panel()
        Me.LabelReservedTitle = New System.Windows.Forms.Label()
        Me.lblReservedCount = New System.Windows.Forms.Label()
        Me.PanelBlockSoldMonth = New System.Windows.Forms.Panel()
        Me.LabelSoldMonthTitle = New System.Windows.Forms.Label()
        Me.lblSoldThisMonth = New System.Windows.Forms.Label()
        Me.PanelBlockAvailable = New System.Windows.Forms.Panel()
        Me.LabelAvailableTitle = New System.Windows.Forms.Label()
        Me.lblAvailableCount = New System.Windows.Forms.Label()
        Me.PanelBlockTotalVehicles = New System.Windows.Forms.Panel()
        Me.LabelTotalVehiclesTitle = New System.Windows.Forms.Label()
        Me.lblTotalVehicles = New System.Windows.Forms.Label()
        Me.PanelBlockPendingPayments = New System.Windows.Forms.Panel()
        Me.LabelPendingTitle = New System.Windows.Forms.Label()
        Me.lblPendingPayments = New System.Windows.Forms.Label()
        Me.PanelBlockTotalSales = New System.Windows.Forms.Panel()
        Me.LabelTotalSalesTitle = New System.Windows.Forms.Label()
        Me.lblTotalSales = New System.Windows.Forms.Label()
        Me.PanelBlockRevenueMonth = New System.Windows.Forms.Panel()
        Me.LabelRevenueTitle = New System.Windows.Forms.Label()
        Me.lblRevenueThisMonth = New System.Windows.Forms.Label()
        Me.PanelTop.SuspendLayout()
        Me.FlowLayoutPanelBlocks.SuspendLayout()
        Me.PanelBlockCustomers.SuspendLayout()
        Me.PanelBlockReserved.SuspendLayout()
        Me.PanelBlockSoldMonth.SuspendLayout()
        Me.PanelBlockAvailable.SuspendLayout()
        Me.PanelBlockTotalVehicles.SuspendLayout()
        Me.PanelBlockPendingPayments.SuspendLayout()
        Me.PanelBlockTotalSales.SuspendLayout()
        Me.PanelBlockRevenueMonth.SuspendLayout()
        Me.SuspendLayout()
        '
        ' PanelTop
        '
        Me.PanelTop.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(99, Byte), Integer))
        Me.PanelTop.Controls.Add(Me.LabelHeader)
        Me.PanelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTop.Location = New System.Drawing.Point(0, 0)
        Me.PanelTop.Name = "PanelTop"
        Me.PanelTop.Size = New System.Drawing.Size(1100, 70)
        Me.PanelTop.TabIndex = 0
        '
        ' LabelHeader
        '
        Me.LabelHeader.AutoSize = True
        Me.LabelHeader.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelHeader.ForeColor = System.Drawing.Color.White
        Me.LabelHeader.Location = New System.Drawing.Point(24, 18)
        Me.LabelHeader.Name = "LabelHeader"
        Me.LabelHeader.Size = New System.Drawing.Size(220, 32)
        Me.LabelHeader.TabIndex = 0
        Me.LabelHeader.Text = "Dashboard / Reports"
        '
        ' FlowLayoutPanelBlocks
        '
        Me.FlowLayoutPanelBlocks.AutoScroll = True
        Me.FlowLayoutPanelBlocks.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockCustomers)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockReserved)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockSoldMonth)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockAvailable)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockTotalVehicles)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockPendingPayments)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockTotalSales)
        Me.FlowLayoutPanelBlocks.Controls.Add(Me.PanelBlockRevenueMonth)
        Me.FlowLayoutPanelBlocks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanelBlocks.Location = New System.Drawing.Point(0, 70)
        Me.FlowLayoutPanelBlocks.Name = "FlowLayoutPanelBlocks"
        Me.FlowLayoutPanelBlocks.Padding = New System.Windows.Forms.Padding(20)
        Me.FlowLayoutPanelBlocks.Size = New System.Drawing.Size(1100, 580)
        Me.FlowLayoutPanelBlocks.TabIndex = 1
        '
        ' PanelBlockCustomers
        '
        Me.PanelBlockCustomers.BackColor = System.Drawing.Color.White
        Me.PanelBlockCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockCustomers.Controls.Add(Me.LabelCustomersTitle)
        Me.PanelBlockCustomers.Controls.Add(Me.lblCustomersCount)
        Me.PanelBlockCustomers.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockCustomers.Name = "PanelBlockCustomers"
        Me.PanelBlockCustomers.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockCustomers.TabIndex = 0
        '
        ' LabelCustomersTitle
        '
        Me.LabelCustomersTitle.AutoSize = True
        Me.LabelCustomersTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelCustomersTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelCustomersTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelCustomersTitle.Name = "LabelCustomersTitle"
        Me.LabelCustomersTitle.Size = New System.Drawing.Size(160, 19)
        Me.LabelCustomersTitle.TabIndex = 0
        Me.LabelCustomersTitle.Text = "Customers (Total) :"
        '
        ' lblCustomersCount
        '
        Me.lblCustomersCount.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblCustomersCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(99, Byte), Integer))
        Me.lblCustomersCount.Location = New System.Drawing.Point(12, 38)
        Me.lblCustomersCount.Name = "lblCustomersCount"
        Me.lblCustomersCount.Size = New System.Drawing.Size(220, 64)
        Me.lblCustomersCount.TabIndex = 1
        Me.lblCustomersCount.Text = "0"
        Me.lblCustomersCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockReserved
        '
        Me.PanelBlockReserved.BackColor = System.Drawing.Color.White
        Me.PanelBlockReserved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockReserved.Controls.Add(Me.LabelReservedTitle)
        Me.PanelBlockReserved.Controls.Add(Me.lblReservedCount)
        Me.PanelBlockReserved.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockReserved.Name = "PanelBlockReserved"
        Me.PanelBlockReserved.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockReserved.TabIndex = 1
        '
        ' LabelReservedTitle
        '
        Me.LabelReservedTitle.AutoSize = True
        Me.LabelReservedTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelReservedTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelReservedTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelReservedTitle.Name = "LabelReservedTitle"
        Me.LabelReservedTitle.Size = New System.Drawing.Size(165, 19)
        Me.LabelReservedTitle.TabIndex = 0
        Me.LabelReservedTitle.Text = "Reserved Vehicles (Now):"
        '
        ' lblReservedCount
        '
        Me.lblReservedCount.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblReservedCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.lblReservedCount.Location = New System.Drawing.Point(12, 38)
        Me.lblReservedCount.Name = "lblReservedCount"
        Me.lblReservedCount.Size = New System.Drawing.Size(220, 64)
        Me.lblReservedCount.TabIndex = 1
        Me.lblReservedCount.Text = "0"
        Me.lblReservedCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockSoldMonth
        '
        Me.PanelBlockSoldMonth.BackColor = System.Drawing.Color.White
        Me.PanelBlockSoldMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockSoldMonth.Controls.Add(Me.LabelSoldMonthTitle)
        Me.PanelBlockSoldMonth.Controls.Add(Me.lblSoldThisMonth)
        Me.PanelBlockSoldMonth.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockSoldMonth.Name = "PanelBlockSoldMonth"
        Me.PanelBlockSoldMonth.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockSoldMonth.TabIndex = 2
        '
        ' LabelSoldMonthTitle
        '
        Me.LabelSoldMonthTitle.AutoSize = True
        Me.LabelSoldMonthTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelSoldMonthTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelSoldMonthTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelSoldMonthTitle.Name = "LabelSoldMonthTitle"
        Me.LabelSoldMonthTitle.Size = New System.Drawing.Size(170, 19)
        Me.LabelSoldMonthTitle.TabIndex = 0
        Me.LabelSoldMonthTitle.Text = "Vehicles Sold (This Mo.):"
        '
        ' lblSoldThisMonth
        '
        Me.lblSoldThisMonth.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblSoldThisMonth.ForeColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.lblSoldThisMonth.Location = New System.Drawing.Point(12, 38)
        Me.lblSoldThisMonth.Name = "lblSoldThisMonth"
        Me.lblSoldThisMonth.Size = New System.Drawing.Size(220, 64)
        Me.lblSoldThisMonth.TabIndex = 1
        Me.lblSoldThisMonth.Text = "0"
        Me.lblSoldThisMonth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockAvailable
        '
        Me.PanelBlockAvailable.BackColor = System.Drawing.Color.White
        Me.PanelBlockAvailable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockAvailable.Controls.Add(Me.LabelAvailableTitle)
        Me.PanelBlockAvailable.Controls.Add(Me.lblAvailableCount)
        Me.PanelBlockAvailable.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockAvailable.Name = "PanelBlockAvailable"
        Me.PanelBlockAvailable.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockAvailable.TabIndex = 3
        '
        ' LabelAvailableTitle
        '
        Me.LabelAvailableTitle.AutoSize = True
        Me.LabelAvailableTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelAvailableTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelAvailableTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelAvailableTitle.Name = "LabelAvailableTitle"
        Me.LabelAvailableTitle.Size = New System.Drawing.Size(121, 19)
        Me.LabelAvailableTitle.TabIndex = 0
        Me.LabelAvailableTitle.Text = "Available Now :"
        '
        ' lblAvailableCount
        '
        Me.lblAvailableCount.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblAvailableCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(99, Byte), Integer))
        Me.lblAvailableCount.Location = New System.Drawing.Point(12, 38)
        Me.lblAvailableCount.Name = "lblAvailableCount"
        Me.lblAvailableCount.Size = New System.Drawing.Size(220, 64)
        Me.lblAvailableCount.TabIndex = 1
        Me.lblAvailableCount.Text = "0"
        Me.lblAvailableCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockTotalVehicles
        '
        Me.PanelBlockTotalVehicles.BackColor = System.Drawing.Color.White
        Me.PanelBlockTotalVehicles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockTotalVehicles.Controls.Add(Me.LabelTotalVehiclesTitle)
        Me.PanelBlockTotalVehicles.Controls.Add(Me.lblTotalVehicles)
        Me.PanelBlockTotalVehicles.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockTotalVehicles.Name = "PanelBlockTotalVehicles"
        Me.PanelBlockTotalVehicles.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockTotalVehicles.TabIndex = 4
        '
        ' LabelTotalVehiclesTitle
        '
        Me.LabelTotalVehiclesTitle.AutoSize = True
        Me.LabelTotalVehiclesTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelTotalVehiclesTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelTotalVehiclesTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelTotalVehiclesTitle.Name = "LabelTotalVehiclesTitle"
        Me.LabelTotalVehiclesTitle.Size = New System.Drawing.Size(118, 19)
        Me.LabelTotalVehiclesTitle.TabIndex = 0
        Me.LabelTotalVehiclesTitle.Text = "Total Vehicles :"
        '
        ' lblTotalVehicles
        '
        Me.lblTotalVehicles.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalVehicles.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(99, Byte), Integer))
        Me.lblTotalVehicles.Location = New System.Drawing.Point(12, 38)
        Me.lblTotalVehicles.Name = "lblTotalVehicles"
        Me.lblTotalVehicles.Size = New System.Drawing.Size(220, 64)
        Me.lblTotalVehicles.TabIndex = 1
        Me.lblTotalVehicles.Text = "0"
        Me.lblTotalVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockPendingPayments
        '
        Me.PanelBlockPendingPayments.BackColor = System.Drawing.Color.White
        Me.PanelBlockPendingPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockPendingPayments.Controls.Add(Me.LabelPendingTitle)
        Me.PanelBlockPendingPayments.Controls.Add(Me.lblPendingPayments)
        Me.PanelBlockPendingPayments.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockPendingPayments.Name = "PanelBlockPendingPayments"
        Me.PanelBlockPendingPayments.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockPendingPayments.TabIndex = 5
        '
        ' LabelPendingTitle
        '
        Me.LabelPendingTitle.AutoSize = True
        Me.LabelPendingTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelPendingTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelPendingTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelPendingTitle.Name = "LabelPendingTitle"
        Me.LabelPendingTitle.Size = New System.Drawing.Size(144, 19)
        Me.LabelPendingTitle.TabIndex = 0
        Me.LabelPendingTitle.Text = "Pending Payments :"
        '
        ' lblPendingPayments
        '
        Me.lblPendingPayments.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblPendingPayments.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.lblPendingPayments.Location = New System.Drawing.Point(12, 38)
        Me.lblPendingPayments.Name = "lblPendingPayments"
        Me.lblPendingPayments.Size = New System.Drawing.Size(220, 64)
        Me.lblPendingPayments.TabIndex = 1
        Me.lblPendingPayments.Text = "0"
        Me.lblPendingPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockTotalSales
        '
        Me.PanelBlockTotalSales.BackColor = System.Drawing.Color.White
        Me.PanelBlockTotalSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockTotalSales.Controls.Add(Me.LabelTotalSalesTitle)
        Me.PanelBlockTotalSales.Controls.Add(Me.lblTotalSales)
        Me.PanelBlockTotalSales.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockTotalSales.Name = "PanelBlockTotalSales"
        Me.PanelBlockTotalSales.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockTotalSales.TabIndex = 6
        '
        ' LabelTotalSalesTitle
        '
        Me.LabelTotalSalesTitle.AutoSize = True
        Me.LabelTotalSalesTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelTotalSalesTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelTotalSalesTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelTotalSalesTitle.Name = "LabelTotalSalesTitle"
        Me.LabelTotalSalesTitle.Size = New System.Drawing.Size(95, 19)
        Me.LabelTotalSalesTitle.TabIndex = 0
        Me.LabelTotalSalesTitle.Text = "Total Sales :"
        '
        ' lblTotalSales
        '
        Me.lblTotalSales.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalSales.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(99, Byte), Integer))
        Me.lblTotalSales.Location = New System.Drawing.Point(12, 38)
        Me.lblTotalSales.Name = "lblTotalSales"
        Me.lblTotalSales.Size = New System.Drawing.Size(220, 64)
        Me.lblTotalSales.TabIndex = 1
        Me.lblTotalSales.Text = "0"
        Me.lblTotalSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' PanelBlockRevenueMonth
        '
        Me.PanelBlockRevenueMonth.BackColor = System.Drawing.Color.White
        Me.PanelBlockRevenueMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelBlockRevenueMonth.Controls.Add(Me.LabelRevenueTitle)
        Me.PanelBlockRevenueMonth.Controls.Add(Me.lblRevenueThisMonth)
        Me.PanelBlockRevenueMonth.Margin = New System.Windows.Forms.Padding(10)
        Me.PanelBlockRevenueMonth.Name = "PanelBlockRevenueMonth"
        Me.PanelBlockRevenueMonth.Size = New System.Drawing.Size(250, 120)
        Me.PanelBlockRevenueMonth.TabIndex = 7
        '
        ' LabelRevenueTitle
        '
        Me.LabelRevenueTitle.AutoSize = True
        Me.LabelRevenueTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.LabelRevenueTitle.ForeColor = System.Drawing.Color.DimGray
        Me.LabelRevenueTitle.Location = New System.Drawing.Point(16, 16)
        Me.LabelRevenueTitle.Name = "LabelRevenueTitle"
        Me.LabelRevenueTitle.Size = New System.Drawing.Size(151, 19)
        Me.LabelRevenueTitle.TabIndex = 0
        Me.LabelRevenueTitle.Text = "Revenue (This Month):"
        '
        ' lblRevenueThisMonth
        '
        Me.lblRevenueThisMonth.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblRevenueThisMonth.ForeColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.lblRevenueThisMonth.Location = New System.Drawing.Point(12, 40)
        Me.lblRevenueThisMonth.Name = "lblRevenueThisMonth"
        Me.lblRevenueThisMonth.Size = New System.Drawing.Size(520, 56)
        Me.lblRevenueThisMonth.TabIndex = 1
        Me.lblRevenueThisMonth.Text = "₹0.00"
        Me.lblRevenueThisMonth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' ReportForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 650)
        Me.Controls.Add(Me.FlowLayoutPanelBlocks)
        Me.Controls.Add(Me.PanelTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.MinimumSize = New System.Drawing.Size(900, 500)
        Me.Name = "ReportForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Reports Dashboard"
        Me.PanelTop.ResumeLayout(False)
        Me.PanelTop.PerformLayout()
        Me.FlowLayoutPanelBlocks.ResumeLayout(False)
        Me.PanelBlockCustomers.ResumeLayout(False)
        Me.PanelBlockCustomers.PerformLayout()
        Me.PanelBlockReserved.ResumeLayout(False)
        Me.PanelBlockReserved.PerformLayout()
        Me.PanelBlockSoldMonth.ResumeLayout(False)
        Me.PanelBlockSoldMonth.PerformLayout()
        Me.PanelBlockAvailable.ResumeLayout(False)
        Me.PanelBlockAvailable.PerformLayout()
        Me.PanelBlockTotalVehicles.ResumeLayout(False)
        Me.PanelBlockTotalVehicles.PerformLayout()
        Me.PanelBlockPendingPayments.ResumeLayout(False)
        Me.PanelBlockPendingPayments.PerformLayout()
        Me.PanelBlockTotalSales.ResumeLayout(False)
        Me.PanelBlockTotalSales.PerformLayout()
        Me.PanelBlockRevenueMonth.ResumeLayout(False)
        Me.PanelBlockRevenueMonth.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTop As System.Windows.Forms.Panel
    Friend WithEvents LabelHeader As System.Windows.Forms.Label
    Friend WithEvents FlowLayoutPanelBlocks As System.Windows.Forms.FlowLayoutPanel

    ' Blocks and their labels (populate these from code)
    Friend WithEvents PanelBlockCustomers As System.Windows.Forms.Panel
    Friend WithEvents LabelCustomersTitle As System.Windows.Forms.Label
    Friend WithEvents lblCustomersCount As System.Windows.Forms.Label

    Friend WithEvents PanelBlockReserved As System.Windows.Forms.Panel
    Friend WithEvents LabelReservedTitle As System.Windows.Forms.Label
    Friend WithEvents lblReservedCount As System.Windows.Forms.Label

    Friend WithEvents PanelBlockSoldMonth As System.Windows.Forms.Panel
    Friend WithEvents LabelSoldMonthTitle As System.Windows.Forms.Label
    Friend WithEvents lblSoldThisMonth As System.Windows.Forms.Label

    Friend WithEvents PanelBlockAvailable As System.Windows.Forms.Panel
    Friend WithEvents LabelAvailableTitle As System.Windows.Forms.Label
    Friend WithEvents lblAvailableCount As System.Windows.Forms.Label

    Friend WithEvents PanelBlockTotalVehicles As System.Windows.Forms.Panel
    Friend WithEvents LabelTotalVehiclesTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalVehicles As System.Windows.Forms.Label

    Friend WithEvents PanelBlockPendingPayments As System.Windows.Forms.Panel
    Friend WithEvents LabelPendingTitle As System.Windows.Forms.Label
    Friend WithEvents lblPendingPayments As System.Windows.Forms.Label

    Friend WithEvents PanelBlockTotalSales As System.Windows.Forms.Panel
    Friend WithEvents LabelTotalSalesTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalSales As System.Windows.Forms.Label

    Friend WithEvents PanelBlockRevenueMonth As System.Windows.Forms.Panel
    Friend WithEvents LabelRevenueTitle As System.Windows.Forms.Label
    Friend WithEvents lblRevenueThisMonth As System.Windows.Forms.Label

End Class
