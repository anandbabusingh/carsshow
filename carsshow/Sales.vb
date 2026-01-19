Public Class Sales
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New RecordNewSales()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New RecordNewSales()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New FormUpdatePayments()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Panel5_Click(sender As Object, e As EventArgs) Handles Panel5.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New FormUpdatePayments()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New ViewSalesHistory()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Panel4_Click(sender As Object, e As EventArgs) Handles Panel4.Click
        LoadFormIntoPanel.Controls.Clear()
        Dim newForm As New ViewSalesHistory()
        newForm.TopLevel = False
        newForm.FormBorderStyle = FormBorderStyle.None
        newForm.Dock = DockStyle.Fill
        LoadFormIntoPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub
End Class