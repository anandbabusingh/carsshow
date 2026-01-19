Imports System
Imports System.Windows.Forms
Imports System.Drawing

Public Class MainForm

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize small UI things
            lblUserName.Text = If(String.IsNullOrWhiteSpace(lblUserName.Text), "Admin", lblUserName.Text)
            Try
                ' You can set an avatar at runtime if you want
                If picUserAvatar.Image Is Nothing Then
                    ' a simple placeholder circle using a bitmap (optional)
                    Dim bmp As New Bitmap(picUserAvatar.Width, picUserAvatar.Height)
                    Using g = Graphics.FromImage(bmp)
                        g.Clear(Color.White)
                        Using b As New SolidBrush(Color.FromArgb(53, 63, 125))
                            g.FillEllipse(b, 2, 2, bmp.Width - 4, bmp.Height - 4)
                        End Using
                    End Using
                    picUserAvatar.Image = bmp
                End If
            Catch
            End Try

            ' wire search controls (defensive in case designer changed)
            AddHandler txtSearchMain.KeyDown, AddressOf TxtSearchMain_KeyDown
            AddHandler btnSearch.Click, AddressOf BtnSearch_Click

            ' Show ReportForm by default inside the panel (dashboard)
            ShowFormInPanel(GetOrCreateForm(Of ReportForm)())

        Catch ex As Exception
            MessageBox.Show("Error loading default dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Nav buttons - reuse helper to show forms
    Private Sub btnCustomerManagement_Click(sender As Object, e As EventArgs) Handles btnCustomerManagement.Click
        Try
            ShowFormInPanel(GetOrCreateForm(Of Customer_Management)())

        Catch ex As Exception
            MessageBox.Show("Could not open Customer Management: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnVehicleManagement_Click(sender As Object, e As EventArgs) Handles btnVehicleManagement.Click
        Try
            ShowFormInPanel(GetOrCreateForm(Of Vehicle_Management)())

        Catch ex As Exception
            MessageBox.Show("Could not open Vehicle Management: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSales_Click(sender As Object, e As EventArgs) Handles btnSales.Click
        Try
            ShowFormInPanel(GetOrCreateForm(Of Sales)())

        Catch ex As Exception
            MessageBox.Show("Could not open Sales: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        Try
            ShowFormInPanel(GetOrCreateForm(Of ReportForm)())

        Catch ex As Exception
            MessageBox.Show("Could not open Report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Search box: Enter key
    ' -------------------------
    Private Sub TxtSearchMain_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            PerformSearch(txtSearchMain.Text.Trim())
        End If
    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs)
        PerformSearch(txtSearchMain.Text.Trim())
    End Sub

    ' Heuristic search routing - attempt to open the best matching module
    Private Sub PerformSearch(term As String)
        If String.IsNullOrWhiteSpace(term) Then
            MessageBox.Show("Enter search text (customer, vehicle, sales, invoice)...", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim t = term.ToLowerInvariant()

        Try
            If t.Contains("customer") OrElse t.Contains("cust") OrElse t.Contains("phone") OrElse t.Contains("name") Then
                ShowFormInPanel(GetOrCreateForm(Of Customer_Management)())
                Return
            End If

            If t.Contains("vehicle") OrElse t.Contains("veh") OrElse t.Contains("model") OrElse t.Contains("brand") Then
                ShowFormInPanel(GetOrCreateForm(Of Vehicle_Management)())
                Return
            End If

            If t.Contains("sale") OrElse t.Contains("invoice") OrElse t.Contains("payment") Then
                ShowFormInPanel(GetOrCreateForm(Of Sales)())
                Return
            End If

            If t.Contains("report") OrElse t.Contains("dashboard") OrElse t.Contains("revenue") Then
                ShowFormInPanel(GetOrCreateForm(Of ReportForm)())
                Return
            End If

            ' If nothing matched, open ReportForm and show message (you can customize)
            ShowFormInPanel(GetOrCreateForm(Of ReportForm)())
            MessageBox.Show($"No direct module match for '{term}'. Dashboard opened. You can search inside modules once opened.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Search failed: " & ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Helper: create or reuse an instance of a child form type (generic)
    ' Returns a Form instance (TopLevel=False, borderless), not yet added to panel.
    ' -------------------------
    Private Function GetOrCreateForm(Of T As {Form, New})() As Form
        ' If already present in panel controls, return that instance
        For Each ctrl As Control In LoadFormIntoPanel.Controls
            If TypeOf ctrl Is T Then
                Return DirectCast(ctrl, Form)
            End If
        Next

        ' Otherwise create a new instance (not parented yet)
        Dim newForm As New T() With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None,
            .Dock = DockStyle.Fill
        }
        Return newForm
    End Function

    ' -------------------------
    ' Helper: show a child form inside LoadFormIntoPanel
    ' Clears previous controls and adds the child if needed.
    ' -------------------------
    Private Sub ShowFormInPanel(child As Form)
        If child Is Nothing Then Return

        ' If the form is already in the panel, bring to front
        If child.Parent Is LoadFormIntoPanel Then
            child.BringToFront()
            child.Show()
            Return
        End If

        ' Remove and dispose existing controls (but do it safely)
        Try
            For i As Integer = LoadFormIntoPanel.Controls.Count - 1 To 0 Step -1
                Dim c As Control = LoadFormIntoPanel.Controls(i)
                If TypeOf c Is Form Then
                    Try
                        DirectCast(c, Form).Close()
                        DirectCast(c, Form).Dispose()
                    Catch
                    End Try
                Else
                    Try
                        c.Dispose()
                    Catch
                    End Try
                End If
            Next
            LoadFormIntoPanel.Controls.Clear()

            ' Add new child
            child.TopLevel = False
            child.FormBorderStyle = FormBorderStyle.None
            child.Dock = DockStyle.Fill
            LoadFormIntoPanel.Controls.Add(child)
            child.Show()
            child.BringToFront()
        Catch ex As Exception
            Throw ' bubble up so caller can show an error
        End Try
    End Sub

    ' -------------------------
    ' Status helper
    ' -------------------------


    ' -------------------------
    ' Optional: find an open child form by type name (not used but helpful)
    ' -------------------------
    Private Function FindOpenChildFormByTypeName(typeName As String) As Form
        For Each ctrl As Control In LoadFormIntoPanel.Controls
            If ctrl IsNot Nothing AndAlso String.Equals(ctrl.GetType().Name, typeName, StringComparison.InvariantCultureIgnoreCase) Then
                Return DirectCast(ctrl, Form)
            End If
        Next
        Return Nothing
    End Function

    ' -------------------------
    ' Ensure MainForm disposes child forms correctly when closing
    ' -------------------------
    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            For Each c As Control In LoadFormIntoPanel.Controls
                If TypeOf c Is Form Then
                    Dim f As Form = DirectCast(c, Form)
                    Try
                        f.Close()
                        f.Dispose()
                    Catch
                    End Try
                Else
                    Try
                        c.Dispose()
                    Catch
                    End Try
                End If
            Next
        Catch
        End Try
    End Sub


End Class
