<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormVehicleDetails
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PanelTop = New Panel()
        LblTitle = New Label()
        PictureBoxDetail = New PictureBox()
        PanelInfo = New Panel()
        LblVehicleName = New Label()
        LblPrice = New Label()
        PanelSpecifications = New Panel()
        LblSpecTitle = New Label()
        TxtDescription = New TextBox()
        PanelButtons = New Panel()
        BtnClose = New Button()
        BtnReserve = New Button()
        BtnPurchase = New Button()
        PanelTop.SuspendLayout()
        CType(PictureBoxDetail, ComponentModel.ISupportInitialize).BeginInit()
        PanelInfo.SuspendLayout()
        PanelSpecifications.SuspendLayout()
        PanelButtons.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelTop
        ' 
        PanelTop.BackColor = Color.SteelBlue
        PanelTop.Controls.Add(LblTitle)
        PanelTop.Dock = DockStyle.Top
        PanelTop.Location = New Point(0, 0)
        PanelTop.Margin = New Padding(3, 4, 3, 4)
        PanelTop.Name = "PanelTop"
        PanelTop.Size = New Size(686, 67)
        PanelTop.TabIndex = 0
        ' 
        ' LblTitle
        ' 
        LblTitle.AutoSize = True
        LblTitle.Font = New Font("Arial", 16F, FontStyle.Bold)
        LblTitle.ForeColor = Color.White
        LblTitle.Location = New Point(17, 16)
        LblTitle.Name = "LblTitle"
        LblTitle.Size = New Size(207, 32)
        LblTitle.TabIndex = 0
        LblTitle.Text = "Vehicle Details"
        ' 
        ' PictureBoxDetail
        ' 
        PictureBoxDetail.BackColor = Color.LightGray
        PictureBoxDetail.Dock = DockStyle.Top
        PictureBoxDetail.Location = New Point(0, 67)
        PictureBoxDetail.Margin = New Padding(3, 4, 3, 4)
        PictureBoxDetail.Name = "PictureBoxDetail"
        PictureBoxDetail.Size = New Size(686, 373)
        PictureBoxDetail.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBoxDetail.TabIndex = 1
        PictureBoxDetail.TabStop = False
        ' 
        ' PanelInfo
        ' 
        PanelInfo.BackColor = Color.White
        PanelInfo.Controls.Add(LblVehicleName)
        PanelInfo.Controls.Add(LblPrice)
        PanelInfo.Dock = DockStyle.Top
        PanelInfo.Location = New Point(0, 440)
        PanelInfo.Margin = New Padding(3, 4, 3, 4)
        PanelInfo.Name = "PanelInfo"
        PanelInfo.Size = New Size(686, 120)
        PanelInfo.TabIndex = 2
        ' 
        ' LblVehicleName
        ' 
        LblVehicleName.AutoSize = True
        LblVehicleName.Font = New Font("Arial", 14F, FontStyle.Bold)
        LblVehicleName.ForeColor = Color.Black
        LblVehicleName.Location = New Point(17, 13)
        LblVehicleName.Name = "LblVehicleName"
        LblVehicleName.Size = New Size(167, 29)
        LblVehicleName.TabIndex = 0
        LblVehicleName.Text = "Vehicle Name"
        ' 
        ' LblPrice
        ' 
        LblPrice.AutoSize = True
        LblPrice.Font = New Font("Arial", 16F, FontStyle.Bold)
        LblPrice.ForeColor = Color.Green
        LblPrice.Location = New Point(17, 60)
        LblPrice.Name = "LblPrice"
        LblPrice.Size = New Size(82, 32)
        LblPrice.TabIndex = 1
        LblPrice.Text = "$0.00"
        ' 
        ' PanelSpecifications
        ' 
        PanelSpecifications.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        PanelSpecifications.Controls.Add(LblSpecTitle)
        PanelSpecifications.Controls.Add(TxtDescription)
        PanelSpecifications.Dock = DockStyle.Fill
        PanelSpecifications.Location = New Point(0, 560)
        PanelSpecifications.Margin = New Padding(3, 4, 3, 4)
        PanelSpecifications.Name = "PanelSpecifications"
        PanelSpecifications.Padding = New Padding(17, 20, 17, 20)
        PanelSpecifications.Size = New Size(686, 353)
        PanelSpecifications.TabIndex = 3
        ' 
        ' LblSpecTitle
        ' 
        LblSpecTitle.AutoSize = True
        LblSpecTitle.Font = New Font("Arial", 11F, FontStyle.Bold)
        LblSpecTitle.ForeColor = Color.Black
        LblSpecTitle.Location = New Point(17, 13)
        LblSpecTitle.Name = "LblSpecTitle"
        LblSpecTitle.Size = New Size(141, 22)
        LblSpecTitle.TabIndex = 0
        LblSpecTitle.Text = "Specifications"
        ' 
        ' TxtDescription
        ' 
        TxtDescription.BackColor = Color.White
        TxtDescription.BorderStyle = BorderStyle.FixedSingle
        TxtDescription.Font = New Font("Courier New", 9F)
        TxtDescription.ForeColor = Color.Black
        TxtDescription.Location = New Point(17, 47)
        TxtDescription.Margin = New Padding(3, 4, 3, 4)
        TxtDescription.Multiline = True
        TxtDescription.Name = "TxtDescription"
        TxtDescription.ReadOnly = True
        TxtDescription.ScrollBars = ScrollBars.Vertical
        TxtDescription.Size = New Size(651, 206)
        TxtDescription.TabIndex = 1
        ' 
        ' PanelButtons
        ' 
        PanelButtons.BackColor = Color.LightGray
        PanelButtons.Controls.Add(BtnClose)
        PanelButtons.Controls.Add(BtnReserve)
        PanelButtons.Controls.Add(BtnPurchase)
        PanelButtons.Dock = DockStyle.Bottom
        PanelButtons.Location = New Point(0, 833)
        PanelButtons.Margin = New Padding(3, 4, 3, 4)
        PanelButtons.Name = "PanelButtons"
        PanelButtons.Size = New Size(686, 80)
        PanelButtons.TabIndex = 4
        ' 
        ' BtnClose
        ' 
        BtnClose.BackColor = Color.Gray
        BtnClose.Font = New Font("Arial", 10F, FontStyle.Bold)
        BtnClose.ForeColor = Color.White
        BtnClose.Location = New Point(440, 13)
        BtnClose.Margin = New Padding(3, 4, 3, 4)
        BtnClose.Name = "BtnClose"
        BtnClose.Size = New Size(229, 53)
        BtnClose.TabIndex = 2
        BtnClose.Text = "Back to Catalog"
        BtnClose.UseVisualStyleBackColor = False
        ' 
        ' BtnReserve
        ' 
        BtnReserve.BackColor = Color.SteelBlue
        BtnReserve.Font = New Font("Arial", 10F, FontStyle.Bold)
        BtnReserve.ForeColor = Color.White
        BtnReserve.Location = New Point(229, 13)
        BtnReserve.Margin = New Padding(3, 4, 3, 4)
        BtnReserve.Name = "BtnReserve"
        BtnReserve.Size = New Size(194, 53)
        BtnReserve.TabIndex = 1
        BtnReserve.Text = "Reserve Vehicle"
        BtnReserve.UseVisualStyleBackColor = False
        ' 
        ' BtnPurchase
        ' 
        BtnPurchase.BackColor = Color.DarkGreen
        BtnPurchase.Font = New Font("Arial", 10F, FontStyle.Bold)
        BtnPurchase.ForeColor = Color.White
        BtnPurchase.Location = New Point(17, 13)
        BtnPurchase.Margin = New Padding(3, 4, 3, 4)
        BtnPurchase.Name = "BtnPurchase"
        BtnPurchase.Size = New Size(194, 53)
        BtnPurchase.TabIndex = 0
        BtnPurchase.Text = "Purchase Vehicle"
        BtnPurchase.UseVisualStyleBackColor = False
        ' 
        ' FormVehicleDetails
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(686, 913)
        Controls.Add(PanelButtons)
        Controls.Add(PanelSpecifications)
        Controls.Add(PanelInfo)
        Controls.Add(PictureBoxDetail)
        Controls.Add(PanelTop)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormVehicleDetails"
        StartPosition = FormStartPosition.CenterParent
        Text = "Vehicle Details"
        PanelTop.ResumeLayout(False)
        PanelTop.PerformLayout()
        CType(PictureBoxDetail, ComponentModel.ISupportInitialize).EndInit()
        PanelInfo.ResumeLayout(False)
        PanelInfo.PerformLayout()
        PanelSpecifications.ResumeLayout(False)
        PanelSpecifications.PerformLayout()
        PanelButtons.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTop As Panel
    Friend WithEvents LblTitle As Label
    Friend WithEvents PictureBoxDetail As PictureBox
    Friend WithEvents PanelInfo As Panel
    Friend WithEvents LblVehicleName As Label
    Friend WithEvents LblPrice As Label
    Friend WithEvents PanelSpecifications As Panel
    Friend WithEvents LblSpecTitle As Label
    Friend WithEvents TxtDescription As TextBox
    Friend WithEvents PanelButtons As Panel
    Friend WithEvents BtnPurchase As Button
    Friend WithEvents BtnReserve As Button
    Friend WithEvents BtnClose As Button

End Class
