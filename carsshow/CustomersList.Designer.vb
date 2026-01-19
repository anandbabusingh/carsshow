<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CustomersList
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
        components = New ComponentModel.Container()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PanelTop = New Panel()
        lblHeader = New Label()
        PanelSearch = New Panel()
        btnSearch = New Button()
        txtSearch = New TextBox()
        cmbSearchBy = New ComboBox()
        LabelSearchBy = New Label()
        LabelSearch = New Label()
        dgvCustomers = New DataGridView()
        PanelBottom = New Panel()
        btnRefresh = New Button()
        btnDelete = New Button()
        ToolTip1 = New ToolTip(components)
        PanelTop.SuspendLayout()
        PanelSearch.SuspendLayout()
        CType(dgvCustomers, ComponentModel.ISupportInitialize).BeginInit()
        PanelBottom.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelTop
        ' 
        PanelTop.BackColor = Color.FromArgb(CByte(45), CByte(62), CByte(99))
        PanelTop.Controls.Add(lblHeader)
        PanelTop.Dock = DockStyle.Top
        PanelTop.Location = New Point(0, 0)
        PanelTop.Name = "PanelTop"
        PanelTop.Size = New Size(900, 64)
        PanelTop.TabIndex = 0
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblHeader.ForeColor = Color.White
        lblHeader.Location = New Point(18, 16)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(270, 37)
        lblHeader.TabIndex = 0
        lblHeader.Text = "Customer Directory"
        ' 
        ' PanelSearch
        ' 
        PanelSearch.BackColor = Color.Transparent
        PanelSearch.Controls.Add(btnSearch)
        PanelSearch.Controls.Add(txtSearch)
        PanelSearch.Controls.Add(cmbSearchBy)
        PanelSearch.Controls.Add(LabelSearchBy)
        PanelSearch.Controls.Add(LabelSearch)
        PanelSearch.Dock = DockStyle.Top
        PanelSearch.Location = New Point(0, 64)
        PanelSearch.Name = "PanelSearch"
        PanelSearch.Padding = New Padding(12)
        PanelSearch.Size = New Size(900, 64)
        PanelSearch.TabIndex = 1
        ' 
        ' btnSearch
        ' 
        btnSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSearch.Cursor = Cursors.Hand
        btnSearch.FlatStyle = FlatStyle.System
        btnSearch.Location = New Point(792, 18)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(82, 30)
        btnSearch.TabIndex = 4
        btnSearch.Text = "Search"
        ToolTip1.SetToolTip(btnSearch, "Search customers")
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSearch.Font = New Font("Segoe UI", 10.0F)
        txtSearch.Location = New Point(423, 18)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Search by name or phone..."
        txtSearch.Size = New Size(363, 30)
        txtSearch.TabIndex = 3
        ' 
        ' cmbSearchBy
        ' 
        cmbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSearchBy.Font = New Font("Segoe UI", 10.0F)
        cmbSearchBy.FormattingEnabled = True
        cmbSearchBy.Items.AddRange(New Object() {"All", "Name", "Phone"})
        cmbSearchBy.Location = New Point(156, 18)
        cmbSearchBy.Name = "cmbSearchBy"
        cmbSearchBy.Size = New Size(182, 31)
        cmbSearchBy.TabIndex = 2
        ' 
        ' LabelSearchBy
        ' 
        LabelSearchBy.AutoSize = True
        LabelSearchBy.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        LabelSearchBy.Location = New Point(14, 22)
        LabelSearchBy.Name = "LabelSearchBy"
        LabelSearchBy.Size = New Size(111, 20)
        LabelSearchBy.TabIndex = 1
        LabelSearchBy.Text = "Search Option:"
        ' 
        ' LabelSearch
        ' 
        LabelSearch.AutoSize = True
        LabelSearch.Font = New Font("Segoe UI", 9.0F)
        LabelSearch.Location = New Point(371, 23)
        LabelSearch.Name = "LabelSearch"
        LabelSearch.Size = New Size(37, 20)
        LabelSearch.TabIndex = 0
        LabelSearch.Text = "Find"
        ' 
        ' dgvCustomers
        ' 
        dgvCustomers.AllowUserToAddRows = False
        dgvCustomers.AllowUserToDeleteRows = False
        dgvCustomers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvCustomers.BackgroundColor = Color.White
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvCustomers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvCustomers.DefaultCellStyle = DataGridViewCellStyle2
        dgvCustomers.Location = New Point(12, 138)
        dgvCustomers.MultiSelect = False
        dgvCustomers.Name = "dgvCustomers"
        dgvCustomers.ReadOnly = True
        dgvCustomers.RowHeadersWidth = 51
        dgvCustomers.RowTemplate.Height = 28
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCustomers.Size = New Size(876, 420)
        dgvCustomers.TabIndex = 2
        ' 
        ' PanelBottom
        ' 
        PanelBottom.BackColor = Color.Transparent
        PanelBottom.Controls.Add(btnRefresh)
        PanelBottom.Controls.Add(btnDelete)
        PanelBottom.Dock = DockStyle.Bottom
        PanelBottom.Location = New Point(0, 566)
        PanelBottom.Name = "PanelBottom"
        PanelBottom.Padding = New Padding(12)
        PanelBottom.Size = New Size(900, 84)
        PanelBottom.TabIndex = 4
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatStyle = FlatStyle.System
        btnRefresh.Location = New Point(688, 15)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(98, 36)
        btnRefresh.TabIndex = 3
        btnRefresh.Text = "Refresh"
        ToolTip1.SetToolTip(btnRefresh, "Reload customer list")
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnDelete.Cursor = Cursors.Hand
        btnDelete.FlatStyle = FlatStyle.System
        btnDelete.Location = New Point(794, 15)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(98, 36)
        btnDelete.TabIndex = 2
        btnDelete.Text = "Delete"
        ToolTip1.SetToolTip(btnDelete, "Delete selected customer")
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' CustomersList
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 650)
        Controls.Add(PanelBottom)
        Controls.Add(dgvCustomers)
        Controls.Add(PanelSearch)
        Controls.Add(PanelTop)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(820, 520)
        Name = "CustomersList"
        StartPosition = FormStartPosition.CenterParent
        Text = "Customers - Search & Delete"
        PanelTop.ResumeLayout(False)
        PanelTop.PerformLayout()
        PanelSearch.ResumeLayout(False)
        PanelSearch.PerformLayout()
        CType(dgvCustomers, ComponentModel.ISupportInitialize).EndInit()
        PanelBottom.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTop As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents PanelSearch As Panel
    Friend WithEvents LabelSearch As Label
    Friend WithEvents cmbSearchBy As ComboBox
    Friend WithEvents LabelSearchBy As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvCustomers As DataGridView
    Friend WithEvents PanelBottom As Panel
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents ToolTip1 As ToolTip
End Class
