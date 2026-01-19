Public Class Vehicle_Management
    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New AddNewVehicles()

        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New AddNewVehicles()

        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        Dim viewForm As New FormVehicleCatalog()
        viewForm.Show()
        Me.Hide()
    End Sub

    Private Sub Panel4_Click(sender As Object, e As EventArgs) Handles Panel4.Click
        Dim viewForm As New FormVehicleCatalog()
        viewForm.Show()
        Me.Hide()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New Delete_Vehicle_Form()

        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Panel1_Click(sender As Object, e As EventArgs) Handles Panel1.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New Delete_Vehicle_Form()

        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub
End Class