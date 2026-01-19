' DeleteVehicleForm.Designer.vb
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Delete_Vehicle_Form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PanelTop = New Panel()
        LabelTitle = New Label()
        PanelSearch = New Panel()
        btnSearch = New Button()
        txtSearch = New TextBox()
        LabelSearch = New Label()
        dgvVehicles = New DataGridView()
        PanelBottom = New Panel()
        btnClose = New Button()
        btnRefresh = New Button()
        btnDelete = New Button()
        ToolTip1 = New ToolTip(components)
        PanelTop.SuspendLayout()
        PanelSearch.SuspendLayout()
        CType(dgvVehicles, ComponentModel.ISupportInitialize).BeginInit()
        PanelBottom.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelTop
        ' 
        PanelTop.BackColor = Color.FromArgb(CByte(255), CByte(140), CByte(0))
        PanelTop.Controls.Add(LabelTitle)
        PanelTop.Dock = DockStyle.Top
        PanelTop.Location = New Point(0, 0)
        PanelTop.Margin = New Padding(3, 4, 3, 4)
        PanelTop.Name = "PanelTop"
        PanelTop.Size = New Size(1029, 75)
        PanelTop.TabIndex = 0
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        LabelTitle.ForeColor = Color.White
        LabelTitle.Location = New Point(18, 19)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(272, 32)
        LabelTitle.TabIndex = 0
        LabelTitle.Text = "Delete Vehicle Records"
        ' 
        ' PanelSearch
        ' 
        PanelSearch.BackColor = Color.Transparent
        PanelSearch.Controls.Add(btnSearch)
        PanelSearch.Controls.Add(txtSearch)
        PanelSearch.Controls.Add(LabelSearch)
        PanelSearch.Dock = DockStyle.Top
        PanelSearch.Location = New Point(0, 75)
        PanelSearch.Margin = New Padding(3, 4, 3, 4)
        PanelSearch.Name = "PanelSearch"
        PanelSearch.Padding = New Padding(14, 16, 14, 16)
        PanelSearch.Size = New Size(1029, 85)
        PanelSearch.TabIndex = 1
        ' 
        ' btnSearch
        ' 
        btnSearch.Anchor = AnchorStyles.Right
        btnSearch.Cursor = Cursors.Hand
        btnSearch.FlatStyle = FlatStyle.System
        btnSearch.Location = New Point(905, 24)
        btnSearch.Margin = New Padding(3, 4, 3, 4)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(91, 37)
        btnSearch.TabIndex = 2
        btnSearch.Text = "Search"
        ToolTip1.SetToolTip(btnSearch, "Search by Vehicle ID or Brand/Model")
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSearch.Font = New Font("Segoe UI", 10F)
        txtSearch.Location = New Point(155, 21)
        txtSearch.Margin = New Padding(3, 4, 3, 4)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Vehicle ID / Brand and Model"
        txtSearch.Size = New Size(726, 30)
        txtSearch.TabIndex = 1
        ' 
        ' LabelSearch
        ' 
        LabelSearch.AutoSize = True
        LabelSearch.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        LabelSearch.Location = New Point(18, 24)
        LabelSearch.Name = "LabelSearch"
        LabelSearch.Size = New Size(81, 25)
        LabelSearch.TabIndex = 0
        LabelSearch.Text = "Search :"
        ' 
        ' dgvVehicles
        ' 
        dgvVehicles.AllowUserToAddRows = False
        dgvVehicles.AllowUserToDeleteRows = False
        dgvVehicles.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvVehicles.BackgroundColor = Color.White
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvVehicles.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvVehicles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvVehicles.DefaultCellStyle = DataGridViewCellStyle2
        dgvVehicles.Location = New Point(18, 176)
        dgvVehicles.Margin = New Padding(3, 4, 3, 4)
        dgvVehicles.MultiSelect = False
        dgvVehicles.Name = "dgvVehicles"
        dgvVehicles.ReadOnly = True
        dgvVehicles.RowHeadersWidth = 51
        dgvVehicles.RowTemplate.Height = 28
        dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvVehicles.Size = New Size(992, 507)
        dgvVehicles.TabIndex = 2
        ' 
        ' PanelBottom
        ' 
        PanelBottom.BackColor = Color.Transparent
        PanelBottom.Controls.Add(btnClose)
        PanelBottom.Controls.Add(btnRefresh)
        PanelBottom.Controls.Add(btnDelete)
        PanelBottom.Dock = DockStyle.Bottom
        PanelBottom.Location = New Point(0, 704)
        PanelBottom.Margin = New Padding(3, 4, 3, 4)
        PanelBottom.Name = "PanelBottom"
        PanelBottom.Padding = New Padding(14, 16, 14, 16)
        PanelBottom.Size = New Size(1029, 85)
        PanelBottom.TabIndex = 3
        ' 
        ' btnClose
        ' 
        btnClose.Anchor = AnchorStyles.Right
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatStyle = FlatStyle.System
        btnClose.Location = New Point(910, 24)
        btnClose.Margin = New Padding(3, 4, 3, 4)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(101, 40)
        btnClose.TabIndex = 2
        btnClose.Text = "Close"
        ToolTip1.SetToolTip(btnClose, "Close this window")
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Right
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatStyle = FlatStyle.System
        btnRefresh.Location = New Point(773, 24)
        btnRefresh.Margin = New Padding(3, 4, 3, 4)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(101, 40)
        btnRefresh.TabIndex = 1
        btnRefresh.Text = "Refresh"
        ToolTip1.SetToolTip(btnRefresh, "Reload vehicle list")
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Anchor = AnchorStyles.Right
        btnDelete.Cursor = Cursors.Hand
        btnDelete.FlatStyle = FlatStyle.System
        btnDelete.Location = New Point(647, 24)
        btnDelete.Margin = New Padding(3, 4, 3, 4)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(101, 40)
        btnDelete.TabIndex = 0
        btnDelete.Text = "Delete"
        ToolTip1.SetToolTip(btnDelete, "Delete selected vehicle")
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' Delete_Vehicle_Form
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1029, 789)
        Controls.Add(PanelBottom)
        Controls.Add(dgvVehicles)
        Controls.Add(PanelSearch)
        Controls.Add(PanelTop)
        Font = New Font("Segoe UI", 9F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(935, 678)
        Name = "Delete_Vehicle_Form"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Delete Vehicles"
        PanelTop.ResumeLayout(False)
        PanelTop.PerformLayout()
        PanelSearch.ResumeLayout(False)
        PanelSearch.PerformLayout()
        CType(dgvVehicles, ComponentModel.ISupportInitialize).EndInit()
        PanelBottom.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTop As Panel
    Friend WithEvents LabelTitle As Label
    Friend WithEvents PanelSearch As Panel
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents LabelSearch As Label
    Friend WithEvents dgvVehicles As DataGridView
    Friend WithEvents PanelBottom As Panel
    Friend WithEvents btnClose As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents ToolTip1 As ToolTip
End Class
