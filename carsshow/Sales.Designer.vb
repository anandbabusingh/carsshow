<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Sales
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
        Label1 = New Label()
        Panel2 = New Panel()
        Panel5 = New Panel()
        Label5 = New Label()
        PictureBox4 = New PictureBox()
        Panel4 = New Panel()
        Label3 = New Label()
        PictureBox2 = New PictureBox()
        Panel3 = New Panel()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        LoadFormIntoPanel = New Panel()
        Panel2.SuspendLayout()
        Panel5.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel4.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.FromArgb(CByte(53), CByte(63), CByte(125))
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(1177, 73)
        Label1.TabIndex = 3
        Label1.Text = "💰 Sales"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Panel5)
        Panel2.Controls.Add(Panel4)
        Panel2.Controls.Add(Panel3)
        Panel2.Dock = DockStyle.Top
        Panel2.ForeColor = Color.White
        Panel2.Location = New Point(0, 73)
        Panel2.Margin = New Padding(15, 3, 15, 3)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1177, 201)
        Panel2.TabIndex = 4
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.DarkOrange
        Panel5.BorderStyle = BorderStyle.Fixed3D
        Panel5.Controls.Add(Label5)
        Panel5.Controls.Add(PictureBox4)
        Panel5.Cursor = Cursors.Hand
        Panel5.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Panel5.ForeColor = Color.White
        Panel5.Location = New Point(326, 119)
        Panel5.Margin = New Padding(15, 3, 15, 3)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(274, 64)
        Panel5.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label5.Location = New Point(63, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(175, 56)
        Label5.TabIndex = 1
        Label5.Text = "Update Payment " & vbCrLf & "Status"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackgroundImageLayout = ImageLayout.Center
        PictureBox4.Image = My.Resources.Resources.payout
        PictureBox4.Location = New Point(-2, -2)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(59, 64)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 0
        PictureBox4.TabStop = False
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.DarkOrange
        Panel4.BorderStyle = BorderStyle.Fixed3D
        Panel4.Controls.Add(Label3)
        Panel4.Controls.Add(PictureBox2)
        Panel4.Cursor = Cursors.Hand
        Panel4.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Panel4.ForeColor = Color.White
        Panel4.Location = New Point(731, 20)
        Panel4.Margin = New Padding(15, 3, 15, 3)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(320, 64)
        Panel4.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label3.Location = New Point(63, 13)
        Label3.Name = "Label3"
        Label3.Size = New Size(188, 28)
        Label3.TabIndex = 2
        Label3.Text = "View Sales History"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.order_history
        PictureBox2.Location = New Point(-2, -2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(62, 64)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.DarkOrange
        Panel3.BorderStyle = BorderStyle.Fixed3D
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(PictureBox1)
        Panel3.Cursor = Cursors.Hand
        Panel3.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Panel3.ForeColor = Color.White
        Panel3.Location = New Point(326, 20)
        Panel3.Margin = New Padding(15, 3, 15, 3)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(274, 64)
        Panel3.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label2.Location = New Point(63, 13)
        Label2.Name = "Label2"
        Label2.Size = New Size(172, 28)
        Label2.TabIndex = 1
        Label2.Text = "Record New Sale"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.Center
        PictureBox1.Image = My.Resources.Resources.add_document
        PictureBox1.Location = New Point(-2, -2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(59, 64)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' LoadFormIntoPanel
        ' 
        LoadFormIntoPanel.Dock = DockStyle.Fill
        LoadFormIntoPanel.Location = New Point(0, 274)
        LoadFormIntoPanel.Name = "LoadFormIntoPanel"
        LoadFormIntoPanel.Size = New Size(1177, 480)
        LoadFormIntoPanel.TabIndex = 5
        ' 
        ' Sales
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1177, 754)
        Controls.Add(LoadFormIntoPanel)
        Controls.Add(Panel2)
        Controls.Add(Label1)
        Name = "Sales"
        Text = "Sales"
        Panel2.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents LoadFormIntoPanel As Panel
End Class
