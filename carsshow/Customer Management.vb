Public Class Customer_Management
    Private Sub Customer_Management_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New AddCustomers()

        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Panel4_Click(sender As Object, e As EventArgs) Handles Panel4.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New CustomersList()

        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New AddCustomers()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New CustomersList()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub
End Class