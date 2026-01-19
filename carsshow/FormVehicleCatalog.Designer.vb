<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormVehicleCatalog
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
        cmbFilter = New ComboBox()
        btnSearch = New Button()
        txtSearch = New TextBox()
        Label2 = New Label()
        FlowLayoutVehicles = New FlowLayoutPanel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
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
        Label1.AutoSize = True
        Label1.ImageAlign = ContentAlignment.TopLeft
        Label1.Location = New Point(22, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(232, 28)
        Label1.TabIndex = 0
        Label1.Text = "View/Search Vehicles :-"
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(cmbFilter)
        Panel2.Controls.Add(btnSearch)
        Panel2.Controls.Add(txtSearch)
        Panel2.Controls.Add(Label2)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(0, 43)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1277, 89)
        Panel2.TabIndex = 2
        ' 
        ' cmbFilter
        ' 
        cmbFilter.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbFilter.FormattingEnabled = True
        cmbFilter.Items.AddRange(New Object() {"All", "Available", "Reserved", "Sold"})
        cmbFilter.Location = New Point(946, 29)
        cmbFilter.Name = "cmbFilter"
        cmbFilter.Size = New Size(260, 39)
        cmbFilter.TabIndex = 7
        ' 
        ' btnSearch
        ' 
        btnSearch.BackgroundImage = My.Resources.Resources.search
        btnSearch.BackgroundImageLayout = ImageLayout.Zoom
        btnSearch.Location = New Point(562, 26)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(38, 44)
        btnSearch.TabIndex = 6
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSearch.ForeColor = Color.Black
        txtSearch.Location = New Point(237, 26)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Vehicle ID/ Brand and Model"
        txtSearch.Size = New Size(319, 38)
        txtSearch.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label2.Location = New Point(43, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 32)
        Label2.TabIndex = 4
        Label2.Text = "Search :"
        ' 
        ' FlowLayoutVehicles
        ' 
        FlowLayoutVehicles.BackColor = Color.LightGray
        FlowLayoutVehicles.Dock = DockStyle.Fill
        FlowLayoutVehicles.Location = New Point(0, 132)
        FlowLayoutVehicles.Name = "FlowLayoutVehicles"
        FlowLayoutVehicles.Size = New Size(1277, 622)
        FlowLayoutVehicles.TabIndex = 3
        ' 
        ' FormVehicleCatalog
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1277, 754)
        Controls.Add(FlowLayoutVehicles)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "FormVehicleCatalog"
        Text = "FormVehicleCatalog"
        WindowState = FormWindowState.Maximized
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents FlowLayoutVehicles As FlowLayoutPanel
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbFilter As ComboBox
End Class
