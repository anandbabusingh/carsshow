Option Strict On
Option Explicit On

Imports System.Data.OleDb
Imports System.Globalization
Imports System.IO
Imports System.Text

Public Class ReportForm

    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub ReportForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            lblCustomersCount.Text = "..."
            lblTotalVehicles.Text = "..."
            lblAvailableCount.Text = "..."
            lblReservedCount.Text = "..."
            lblSoldThisMonth.Text = "..."
            lblPendingPayments.Text = "..."
            lblTotalSales.Text = "..."
            lblRevenueThisMonth.Text = "..."
            RefreshDashboard()
        Catch ex As Exception
            LogError("ReportForm_Load: " & ex.ToString())
        End Try
    End Sub
    Private Sub ReportForm_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then
            Try
                RefreshDashboard()
            Catch ex As Exception
                LogError("VisibleChanged: " & ex.ToString())
            End Try
        End If
    End Sub

    Private Function ExecuteScalar(conn As OleDbConnection, sql As String, ParamArray args() As Object) As Object
        Using cmd As New OleDbCommand(sql, conn)
            If args IsNot Nothing AndAlso args.Length > 0 Then
                For i As Integer = 0 To args.Length - 1
                    Dim val As Object = If(args(i) Is Nothing, DBNull.Value, args(i))
                    Dim p As OleDbParameter

                    If TypeOf args(i) Is DateTime Then
                        p = New OleDbParameter("p" & i.ToString(), OleDbType.Date)
                        p.Value = CType(args(i), DateTime)
                    Else
                        p = New OleDbParameter("p" & i.ToString(), val)
                        p.Value = val
                    End If
                    cmd.Parameters.Add(p)
                Next
            End If
            Return cmd.ExecuteScalar()
        End Using
    End Function
    Public Sub RefreshDashboard()
        Try
            ' placeholders while loading
            lblCustomersCount.Text = "Loading..."
            lblTotalVehicles.Text = "Loading..."
            lblAvailableCount.Text = "Loading..."
            lblReservedCount.Text = "Loading..."
            lblSoldThisMonth.Text = "Loading..."
            lblPendingPayments.Text = "Loading..."
            lblTotalSales.Text = "Loading..."
            lblRevenueThisMonth.Text = "Loading..."

            Using conn As New OleDbConnection(connStr)
                conn.Open()

                lblCustomersCount.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM customers"))

                lblTotalVehicles.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM vehicles"))

                lblAvailableCount.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM vehicles WHERE UCase(Trim(vehiclestatus & '')) = 'AVAILABLE'"))

                lblReservedCount.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM vehicles WHERE UCase(Trim(vehiclestatus & '')) = 'RESERVED'"))

                lblPendingPayments.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM sales WHERE UCase(Trim(paymentstatus & '')) = 'PENDING'"))

                lblTotalSales.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM sales"))

                Dim today As DateTime = DateTime.Now.Date
                Dim startOfMonth As DateTime = New DateTime(today.Year, today.Month, 1)
                Dim endOfMonth As DateTime = startOfMonth.AddMonths(1).AddDays(-1)

                Dim soldSql As String = "SELECT COUNT(*) FROM sales WHERE UCase(Trim(paymentstatus & '')) = 'PAID' AND saledate BETWEEN p0 AND p1"
                lblSoldThisMonth.Text = SafeIntAsString(ExecuteScalar(conn, "SELECT COUNT(*) FROM sales WHERE UCase(Trim(paymentstatus & '')) = 'PAID' AND saledate BETWEEN ? AND ?", startOfMonth, endOfMonth))

                Dim revenueSql As String = "SELECT SUM(Val(saleprice)) FROM sales WHERE UCase(Trim(paymentstatus & '')) = 'PAID' AND saledate BETWEEN ? AND ?"
                Dim revObj = ExecuteScalar(conn, revenueSql, startOfMonth, endOfMonth)

                Dim revenueDecimal As Decimal = SafeDecimal(revObj)
                lblRevenueThisMonth.Text = FormatCurrencyINR(revenueDecimal)
                conn.Close()
            End Using
        Catch ex As Exception
            LogError("RefreshDashboard error: " & ex.ToString())
            MessageBox.Show("Failed to load dashboard data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            If String.IsNullOrWhiteSpace(lblCustomersCount.Text) Then lblCustomersCount.Text = "0"
            If String.IsNullOrWhiteSpace(lblTotalVehicles.Text) Then lblTotalVehicles.Text = "0"
            If String.IsNullOrWhiteSpace(lblAvailableCount.Text) Then lblAvailableCount.Text = "0"
            If String.IsNullOrWhiteSpace(lblReservedCount.Text) Then lblReservedCount.Text = "0"
            If String.IsNullOrWhiteSpace(lblSoldThisMonth.Text) Then lblSoldThisMonth.Text = "0"
            If String.IsNullOrWhiteSpace(lblPendingPayments.Text) Then lblPendingPayments.Text = "0"
            If String.IsNullOrWhiteSpace(lblTotalSales.Text) Then lblTotalSales.Text = "0"
            If String.IsNullOrWhiteSpace(lblRevenueThisMonth.Text) Then lblRevenueThisMonth.Text = "₹0.00"
        End Try
    End Sub
    Private Function SafeIntAsString(obj As Object) As String
        Try
            If obj Is Nothing OrElse IsDBNull(obj) Then Return "0"
            Dim temp As Integer = 0
            If Integer.TryParse(obj.ToString(), temp) Then Return temp.ToString()
            Return Convert.ToInt32(obj).ToString()
        Catch
            Return "0"
        End Try
    End Function
    Private Function SafeDecimal(obj As Object) As Decimal
        Try
            If obj Is Nothing OrElse IsDBNull(obj) Then Return 0D
            Dim s As String = obj.ToString()
            Dim d As Decimal = 0D
            If Decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, d) Then Return d
            If Decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, d) Then Return d
            Return Convert.ToDecimal(obj)
        Catch
            Return 0D
        End Try
    End Function

    Private Function FormatCurrencyINR(amount As Decimal) As String
        Try
            Dim ci As New CultureInfo("en-IN")
            Return amount.ToString("C2", ci)
        Catch
            Return amount.ToString("N2")
        End Try
    End Function

    Private Sub LogError(msg As String)
        Try
            Dim p As String = Path.Combine(Path.GetTempPath(), "reportform_log.txt")
            File.AppendAllText(p, DateTime.Now.ToString("s") & " - " & msg & Environment.NewLine)
        Catch
        End Try
    End Sub

End Class
