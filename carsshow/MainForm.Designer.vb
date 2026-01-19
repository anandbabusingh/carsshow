<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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

    ' Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    ' NOTE: The following procedure is required by the Windows Form Designer
    ' It can be modified using the Windows Form Designer.  
    ' Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Panel1 = New Panel()
        lblAppTitle = New Label()
        PanelTopRight = New Panel()
        txtSearchMain = New TextBox()
        btnSearch = New Button()
        pnlUser = New Panel()
        lblUserName = New Label()
        picUserAvatar = New PictureBox()
        Panel2 = New Panel()
        pnlLogo = New Panel()
        lblLogo = New Label()
        SeparatorLeft = New Panel()
        TableLayoutPanel1 = New TableLayoutPanel()
        btnCustomerManagement = New Button()
        btnVehicleManagement = New Button()
        btnSales = New Button()
        btnReport = New Button()
        LoadFormIntoPanel = New Panel()
        Button2 = New Button()
        ToolTip1 = New ToolTip(components)
        Panel1.SuspendLayout()
        PanelTopRight.SuspendLayout()
        pnlUser.SuspendLayout()
        CType(picUserAvatar, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        pnlLogo.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(45), CByte(62), CByte(99))
        Panel1.Controls.Add(lblAppTitle)
        Panel1.Controls.Add(PanelTopRight)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1182, 72)
        Panel1.TabIndex = 0
        ' 
        ' lblAppTitle
        ' 
        lblAppTitle.AutoSize = True
        lblAppTitle.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblAppTitle.ForeColor = Color.White
        lblAppTitle.Location = New Point(18, 18)
        lblAppTitle.Name = "lblAppTitle"
        lblAppTitle.Size = New Size(502, 37)
        lblAppTitle.TabIndex = 0
        lblAppTitle.Text = "🚗 Vehicle Sales Management System"
        ' 
        ' PanelTopRight
        ' 
        PanelTopRight.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PanelTopRight.BackColor = Color.Transparent
        PanelTopRight.Controls.Add(txtSearchMain)
        PanelTopRight.Controls.Add(btnSearch)
        PanelTopRight.Controls.Add(pnlUser)
        PanelTopRight.Location = New Point(520, 8)
        PanelTopRight.Name = "PanelTopRight"
        PanelTopRight.Size = New Size(642, 56)
        PanelTopRight.TabIndex = 2
        ' 
        ' txtSearchMain
        ' 
        txtSearchMain.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSearchMain.Font = New Font("Segoe UI", 10F)
        txtSearchMain.Location = New Point(6, 14)
        txtSearchMain.Name = "txtSearchMain"
        txtSearchMain.PlaceholderText = "Search customers, vehicles or sales..."
        txtSearchMain.Size = New Size(420, 30)
        txtSearchMain.TabIndex = 0
        ' 
        ' btnSearch
        ' 
        btnSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSearch.Location = New Point(434, 11)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(70, 31)
        btnSearch.TabIndex = 1
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' pnlUser
        ' 
        pnlUser.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        pnlUser.Controls.Add(lblUserName)
        pnlUser.Controls.Add(picUserAvatar)
        pnlUser.Location = New Point(512, 4)
        pnlUser.Name = "pnlUser"
        pnlUser.Size = New Size(120, 48)
        pnlUser.TabIndex = 2
        ' 
        ' lblUserName
        ' 
        lblUserName.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        lblUserName.AutoEllipsis = True
        lblUserName.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblUserName.ForeColor = Color.White
        lblUserName.Location = New Point(56, 10)
        lblUserName.Name = "lblUserName"
        lblUserName.Size = New Size(58, 28)
        lblUserName.TabIndex = 1
        lblUserName.Text = "Admin"
        lblUserName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' picUserAvatar
        ' 
        picUserAvatar.BackColor = Color.White
        picUserAvatar.BorderStyle = BorderStyle.FixedSingle
        picUserAvatar.Location = New Point(6, 6)
        picUserAvatar.Name = "picUserAvatar"
        picUserAvatar.Size = New Size(40, 36)
        picUserAvatar.SizeMode = PictureBoxSizeMode.CenterImage
        picUserAvatar.TabIndex = 0
        picUserAvatar.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        Panel2.Controls.Add(pnlLogo)
        Panel2.Controls.Add(SeparatorLeft)
        Panel2.Controls.Add(TableLayoutPanel1)
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 72)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(250, 701)
        Panel2.TabIndex = 1
        ' 
        ' pnlLogo
        ' 
        pnlLogo.BackColor = Color.Transparent
        pnlLogo.Controls.Add(lblLogo)
        pnlLogo.Dock = DockStyle.Top
        pnlLogo.Location = New Point(0, 366)
        pnlLogo.Name = "pnlLogo"
        pnlLogo.Padding = New Padding(12)
        pnlLogo.Size = New Size(250, 120)
        pnlLogo.TabIndex = 0
        ' 
        ' lblLogo
        ' 
        lblLogo.Dock = DockStyle.Fill
        lblLogo.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblLogo.ForeColor = Color.White
        lblLogo.Location = New Point(12, 12)
        lblLogo.Name = "lblLogo"
        lblLogo.Size = New Size(226, 96)
        lblLogo.TabIndex = 0
        lblLogo.Text = "King's Showroom"
        lblLogo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SeparatorLeft
        ' 
        SeparatorLeft.BackColor = Color.FromArgb(CByte(40), CByte(48), CByte(80))
        SeparatorLeft.Dock = DockStyle.Top
        SeparatorLeft.Location = New Point(0, 360)
        SeparatorLeft.Name = "SeparatorLeft"
        SeparatorLeft.Size = New Size(250, 6)
        SeparatorLeft.TabIndex = 1
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = Color.Transparent
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(btnCustomerManagement, 0, 0)
        TableLayoutPanel1.Controls.Add(btnVehicleManagement, 0, 1)
        TableLayoutPanel1.Controls.Add(btnSales, 0, 2)
        TableLayoutPanel1.Controls.Add(btnReport, 0, 3)
        TableLayoutPanel1.Dock = DockStyle.Top
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 6
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 72F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 72F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 72F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 72F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.Size = New Size(250, 360)
        TableLayoutPanel1.TabIndex = 2
        ' 
        ' btnCustomerManagement
        ' 
        btnCustomerManagement.Dock = DockStyle.Fill
        btnCustomerManagement.FlatAppearance.BorderSize = 0
        btnCustomerManagement.FlatStyle = FlatStyle.Flat
        btnCustomerManagement.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnCustomerManagement.ForeColor = Color.White
        btnCustomerManagement.Location = New Point(3, 3)
        btnCustomerManagement.Name = "btnCustomerManagement"
        btnCustomerManagement.Size = New Size(244, 66)
        btnCustomerManagement.TabIndex = 0
        btnCustomerManagement.Text = "Customer Management"
        btnCustomerManagement.UseVisualStyleBackColor = True
        ' 
        ' btnVehicleManagement
        ' 
        btnVehicleManagement.Dock = DockStyle.Fill
        btnVehicleManagement.FlatAppearance.BorderSize = 0
        btnVehicleManagement.FlatStyle = FlatStyle.Flat
        btnVehicleManagement.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnVehicleManagement.ForeColor = Color.White
        btnVehicleManagement.Location = New Point(3, 75)
        btnVehicleManagement.Name = "btnVehicleManagement"
        btnVehicleManagement.Size = New Size(244, 66)
        btnVehicleManagement.TabIndex = 1
        btnVehicleManagement.Text = "Vehicle Management"
        btnVehicleManagement.UseVisualStyleBackColor = True
        ' 
        ' btnSales
        ' 
        btnSales.Dock = DockStyle.Fill
        btnSales.FlatAppearance.BorderSize = 0
        btnSales.FlatStyle = FlatStyle.Flat
        btnSales.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnSales.ForeColor = Color.White
        btnSales.Location = New Point(3, 147)
        btnSales.Name = "btnSales"
        btnSales.Size = New Size(244, 66)
        btnSales.TabIndex = 2
        btnSales.Text = "Sales"
        btnSales.UseVisualStyleBackColor = True
        ' 
        ' btnReport
        ' 
        btnReport.Dock = DockStyle.Fill
        btnReport.FlatAppearance.BorderSize = 0
        btnReport.FlatStyle = FlatStyle.Flat
        btnReport.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnReport.ForeColor = Color.White
        btnReport.Location = New Point(3, 219)
        btnReport.Name = "btnReport"
        btnReport.Size = New Size(244, 66)
        btnReport.TabIndex = 3
        btnReport.Text = "Report"
        btnReport.UseVisualStyleBackColor = True
        ' 
        ' LoadFormIntoPanel
        ' 
        LoadFormIntoPanel.BackColor = Color.FromArgb(CByte(246), CByte(247), CByte(250))
        LoadFormIntoPanel.Dock = DockStyle.Fill
        LoadFormIntoPanel.Location = New Point(250, 72)
        LoadFormIntoPanel.Name = "LoadFormIntoPanel"
        LoadFormIntoPanel.Padding = New Padding(16)
        LoadFormIntoPanel.Size = New Size(932, 701)
        LoadFormIntoPanel.TabIndex = 3
        ' 
        ' Button2
        ' 
        Button2.Dock = DockStyle.Fill
        Button2.FlatStyle = FlatStyle.Popup
        Button2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold)
        Button2.ForeColor = Color.White
        Button2.Location = New Point(0, 0)
        Button2.Name = "Button2"
        Button2.Size = New Size(1182, 773)
        Button2.TabIndex = 2
        Button2.Tag = ""
        Button2.UseVisualStyleBackColor = True
        Button2.Visible = False
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1182, 773)
        Controls.Add(LoadFormIntoPanel)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(Button2)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(1000, 650)
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "MainForm"
        WindowState = FormWindowState.Maximized
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PanelTopRight.ResumeLayout(False)
        PanelTopRight.PerformLayout()
        pnlUser.ResumeLayout(False)
        CType(picUserAvatar, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        pnlLogo.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    ' Existing control names you asked to preserve
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCustomerManagement As Button
    Friend WithEvents btnReport As Button
    Friend WithEvents btnSales As Button
    Friend WithEvents btnVehicleManagement As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents LoadFormIntoPanel As Panel

    ' New/updated visual controls (safe names)
    Friend WithEvents lblAppTitle As Label
    Friend WithEvents PanelTopRight As Panel
    Friend WithEvents txtSearchMain As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents pnlUser As Panel
    Friend WithEvents picUserAvatar As PictureBox
    Friend WithEvents lblUserName As Label
    Friend WithEvents pnlLogo As Panel
    Friend WithEvents lblLogo As Label
    Friend WithEvents SeparatorLeft As Panel
    Friend WithEvents ToolTip1 As ToolTip

End Class
