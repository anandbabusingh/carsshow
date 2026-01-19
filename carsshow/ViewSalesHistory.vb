Imports System.Data.OleDb
Imports System.Text
Imports System.IO
Imports System.Globalization
Imports System.Drawing.Printing
Imports System.Diagnostics

Public Class ViewSalesHistory

    ' <-- Update this path if your DB is in a different location -->
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub ViewSalesHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize controls
        Try
            cmbPaymentFilter.SelectedIndex = 0 ' "All"
        Catch
        End Try

        ' Default date range to current month
        Dim now As DateTime = DateTime.Now
        dtpFrom.Value = New DateTime(now.Year, now.Month, 1)
        dtpTo.Value = now.Date

        AddHandler btnSearch.Click, AddressOf BtnSearch_Click
        AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click
        AddHandler btnExport.Click, AddressOf BtnExport_Click
        AddHandler btnPrint.Click, AddressOf BtnPrint_Click
        AddHandler btnView.Click, AddressOf BtnView_Click
        AddHandler btnClose.Click, AddressOf BtnClose_Click
        AddHandler txtSearch.KeyDown, AddressOf TxtSearch_KeyDown
        AddHandler dgvSales.CellDoubleClick, AddressOf DgvSales_CellDoubleClick

        LoadSalesData()
    End Sub

    ' -------------------------
    ' Load sales rows into grid with filters
    ' -------------------------
    Private Sub LoadSalesData(Optional searchTerm As String = "", Optional statusFilter As String = "All", Optional fromDate As DateTime? = Nothing, Optional toDate As DateTime? = Nothing)
        dgvSales.Rows.Clear()

        If fromDate Is Nothing Then fromDate = dtpFrom.Value.Date
        If toDate Is Nothing Then toDate = dtpTo.Value.Date

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                ' Base SQL
                Dim sb As New StringBuilder()
                sb.Append("SELECT salesID, customerName, contact, vehicleID, selectvehicle, saleprice, saledate, paymentstatus FROM sales WHERE 1=1 ")

                ' Date range filter
                sb.Append(" AND saledate >= ? AND saledate <= ? ")

                ' Payment status filter
                If Not String.IsNullOrWhiteSpace(statusFilter) AndAlso Not statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase) Then
                    sb.Append(" AND UCase(paymentstatus) = ? ")
                End If

                ' Search term (salesID exact numeric or text search)
                Dim isNumericSearch As Boolean = False
                Dim searchId As Integer = 0
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    Dim st = searchTerm.Trim()
                    If Integer.TryParse(st, searchId) Then
                        isNumericSearch = True
                        sb.Append(" AND salesID = ? ")
                    Else
                        sb.Append(" AND (UCase(customerName) LIKE ? OR UCase(selectvehicle) LIKE ? OR UCase(contact) LIKE ?) ")
                    End If
                End If

                sb.Append(" ORDER BY saledate DESC")

                Using cmd As New OleDbCommand(sb.ToString(), conn)
                    ' date params
                    cmd.Parameters.AddWithValue("?", fromDate.Value)
                    ' toDate should include end of day
                    cmd.Parameters.AddWithValue("?", toDate.Value.AddDays(1).AddSeconds(-1))

                    If Not String.IsNullOrWhiteSpace(statusFilter) AndAlso Not statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase) Then
                        cmd.Parameters.AddWithValue("?", statusFilter.ToUpperInvariant())
                    End If

                    If Not String.IsNullOrWhiteSpace(searchTerm) Then
                        If isNumericSearch Then
                            cmd.Parameters.AddWithValue("?", searchId)
                        Else
                            Dim pattern = "%" & searchTerm.Trim().ToUpperInvariant() & "%"
                            cmd.Parameters.AddWithValue("?", pattern)
                            cmd.Parameters.AddWithValue("?", pattern)
                            cmd.Parameters.AddWithValue("?", pattern)
                        End If
                    End If

                    Using rdr = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim salesID = If(IsDBNull(rdr("salesID")), 0, Convert.ToInt32(rdr("salesID")))
                            Dim custName = If(IsDBNull(rdr("customerName")), "", rdr("customerName").ToString())
                            Dim contact = If(IsDBNull(rdr("contact")), "", rdr("contact").ToString())
                            Dim vehicleID = If(IsDBNull(rdr("vehicleID")), 0, Convert.ToInt32(rdr("vehicleID")))
                            Dim vehicleName = If(IsDBNull(rdr("selectvehicle")), "", rdr("selectvehicle").ToString())
                            Dim salePrice = If(IsDBNull(rdr("saleprice")), 0D, Convert.ToDecimal(rdr("saleprice")))
                            Dim saleDate As String = ""
                            If Not IsDBNull(rdr("saledate")) Then
                                Try
                                    saleDate = CDate(rdr("saledate")).ToString("dd-MMM-yyyy")
                                Catch
                                    saleDate = rdr("saledate").ToString()
                                End Try
                            End If
                            Dim paymentStatus = If(IsDBNull(rdr("paymentstatus")), "", rdr("paymentstatus").ToString())

                            ' fetch vehicle extra info (mileage, fuel) - best effort
                            Dim mileage As String = ""
                            Dim fuelType As String = ""
                            Dim brandModel As String = ""
                            Try
                                Using vcmd As New OleDbCommand("SELECT brandmodel, mileage, fueltype FROM vehicles WHERE vehicleID = ?", conn)
                                    vcmd.Parameters.AddWithValue("?", vehicleID)
                                    Using vr = vcmd.ExecuteReader()
                                        If vr.Read() Then
                                            brandModel = If(IsDBNull(vr("brandmodel")), "", vr("brandmodel").ToString())
                                            mileage = If(IsDBNull(vr("mileage")), "", vr("mileage").ToString())
                                            fuelType = If(IsDBNull(vr("fueltype")), "", vr("fueltype").ToString())
                                        End If
                                    End Using
                                End Using
                            Catch
                            End Try

                            ' fetch customer address/license (best effort)
                            Dim address As String = ""
                            Dim licenseNo As String = ""
                            Try
                                Using ccmd As New OleDbCommand("SELECT TOP 1 * FROM customers WHERE phoneNo = ? OR customerName = ?", conn)
                                    ccmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(contact), DBNull.Value, contact))
                                    ccmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(custName), DBNull.Value, custName))
                                    Using cr = ccmd.ExecuteReader()
                                        If cr.Read() Then
                                            Dim parts As New List(Of String)()
                                            For Each fld In New String() {"address", "addr", "addressline", "address1", "street", "city", "state", "pincode", "zip"}
                                                Dim val = SafeGetField(cr, fld)
                                                If Not String.IsNullOrWhiteSpace(val) Then parts.Add(val)
                                            Next
                                            address = String.Join(", ", parts).Trim()
                                            licenseNo = SafeGetField(cr, "licenseNo")
                                            If String.IsNullOrWhiteSpace(licenseNo) Then licenseNo = SafeGetField(cr, "license")
                                        End If
                                    End Using
                                End Using
                            Catch
                            End Try

                            ' add row
                            Dim idx = dgvSales.Rows.Add()
                            Dim row = dgvSales.Rows(idx)
                            row.Cells("colSalesID").Value = salesID
                            row.Cells("colCustomerName").Value = custName
                            row.Cells("colContact").Value = contact
                            row.Cells("colVehicleID").Value = vehicleID
                            row.Cells("colVehicleName").Value = If(String.IsNullOrWhiteSpace(vehicleName), brandModel, vehicleName)
                            row.Cells("colSalePrice").Value = salePrice.ToString("0.##")
                            row.Cells("colSaleDate").Value = saleDate
                            row.Cells("colPaymentStatus").Value = paymentStatus
                            row.Cells("colAddress").Value = address
                            row.Cells("colLicenseNo").Value = licenseNo
                            row.Cells("colMileage").Value = mileage
                            row.Cells("colFuelType").Value = fuelType
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading sales: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Safe reader helper (returns "" if missing or null)
    Private Function SafeGetField(rdr As OleDbDataReader, fieldName As String) As String
        Try
            Dim ord As Integer = rdr.GetOrdinal(fieldName)
            If rdr.IsDBNull(ord) Then Return ""
            Return rdr.GetValue(ord).ToString()
        Catch
            Return ""
        End Try
    End Function

    ' -------------------------
    ' Search / Filter handlers
    ' -------------------------
    Private Sub BtnSearch_Click(sender As Object, e As EventArgs)
        ApplyFilters()
    End Sub

    Private Sub TxtSearch_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then ApplyFilters()
    End Sub

    Private Sub ApplyFilters()
        Dim term = txtSearch.Text.Trim()
        Dim status = If(cmbPaymentFilter.SelectedItem IsNot Nothing, cmbPaymentFilter.SelectedItem.ToString(), "All")
        Dim fromD = dtpFrom.Value.Date
        Dim toD = dtpTo.Value.Date
        LoadSalesData(term, status, fromD, toD)
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
        txtSearch.Clear()
        cmbPaymentFilter.SelectedIndex = 0
        dtpFrom.Value = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
        dtpTo.Value = DateTime.Now.Date
        LoadSalesData()
    End Sub

    ' -------------------------
    ' Export CSV
    ' -------------------------
    Private Sub BtnExport_Click(sender As Object, e As EventArgs)
        If dgvSales.Rows.Count = 0 Then
            MessageBox.Show("No records to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV files (*.csv)|*.csv"
            sfd.FileName = $"Sales_{DateTime.Now:yyyyMMddHHmmss}.csv"
            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Try
                Using sw As New StreamWriter(sfd.FileName, False, Encoding.UTF8)
                    ' header
                    sw.WriteLine("SalesID,CustomerName,Contact,VehicleID,VehicleName,SalePrice,SaleDate,PaymentStatus")
                    For Each r As DataGridViewRow In dgvSales.Rows
                        If r.IsNewRow Then Continue For
                        Dim parts As New List(Of String) From {
                            QuoteForCsv(GetCellString(r, "colSalesID")),
                            QuoteForCsv(GetCellString(r, "colCustomerName")),
                            QuoteForCsv(GetCellString(r, "colContact")),
                            QuoteForCsv(GetCellString(r, "colVehicleID")),
                            QuoteForCsv(GetCellString(r, "colVehicleName")),
                            QuoteForCsv(GetCellString(r, "colSalePrice")),
                            QuoteForCsv(GetCellString(r, "colSaleDate")),
                            QuoteForCsv(GetCellString(r, "colPaymentStatus"))
                        }
                        sw.WriteLine(String.Join(",", parts))
                    Next
                End Using
                MessageBox.Show("CSV exported.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Export failed: " & ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Function GetCellString(r As DataGridViewRow, colName As String) As String
        If r.Cells(colName).Value Is Nothing Then Return ""
        Return r.Cells(colName).Value.ToString()
    End Function

    Private Function QuoteForCsv(s As String) As String
        If s Is Nothing Then s = ""
        Return """" & s.Replace("""", """""") & """"
    End Function

    ' -------------------------
    ' View details
    ' -------------------------
    Private Sub BtnView_Click(sender As Object, e As EventArgs)
        If dgvSales.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a sale first.", "View", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ShowSelectedSaleDetails(dgvSales.SelectedRows(0))
    End Sub

    Private Sub DgvSales_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        ShowSelectedSaleDetails(dgvSales.Rows(e.RowIndex))
    End Sub

    Private Sub ShowSelectedSaleDetails(row As DataGridViewRow)
        Dim sb As New StringBuilder()
        sb.AppendLine("Sales ID: " & GetCellString(row, "colSalesID"))
        sb.AppendLine("Customer: " & GetCellString(row, "colCustomerName"))
        sb.AppendLine("Contact: " & GetCellString(row, "colContact"))
        sb.AppendLine("Vehicle ID: " & GetCellString(row, "colVehicleID"))
        sb.AppendLine("Vehicle: " & GetCellString(row, "colVehicleName"))
        sb.AppendLine("Price: " & FormatCurrencyINR(ParseDecimalSafe(GetCellString(row, "colSalePrice"))))
        sb.AppendLine("Sale Date: " & GetCellString(row, "colSaleDate"))
        sb.AppendLine("Payment Status: " & GetCellString(row, "colPaymentStatus"))
        sb.AppendLine()
        sb.AppendLine("Address: " & GetCellString(row, "colAddress"))
        sb.AppendLine("License No: " & GetCellString(row, "colLicenseNo"))
        sb.AppendLine("Mileage: " & GetCellString(row, "colMileage"))
        sb.AppendLine("Fuel Type: " & GetCellString(row, "colFuelType"))

        MessageBox.Show(sb.ToString(), "Sale Details", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Function ParseDecimalSafe(s As String) As Decimal
        Dim d As Decimal = 0D
        Decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, d)
        Return d
    End Function

    ' -------------------------
    ' Print Invoice for selected sale
    ' -------------------------
    Private Sub BtnPrint_Click(sender As Object, e As EventArgs)
        If dgvSales.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a sale first to print invoice.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgvSales.SelectedRows(0)
        Dim salesID = GetCellString(row, "colSalesID")
        Dim custName = GetCellString(row, "colCustomerName")
        Dim contact = GetCellString(row, "colContact")
        Dim addr = GetCellString(row, "colAddress")
        Dim lic = GetCellString(row, "colLicenseNo")
        Dim vehicleDesc = GetCellString(row, "colVehicleName")
        Dim vehicleId = GetCellString(row, "colVehicleID")
        Dim price = ParseDecimalSafe(GetCellString(row, "colSalePrice"))
        Dim paymentStatus = GetCellString(row, "colPaymentStatus")
        Dim mileage = GetCellString(row, "colMileage")
        Dim fuel = GetCellString(row, "colFuelType")

        Using sfd As New SaveFileDialog()
            sfd.Filter = "PDF files (*.pdf)|*.pdf"
            sfd.FileName = $"Invoice_{salesID}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Dim outPath = sfd.FileName
            If PrintInvoiceToPdf(outPath, custName, contact, addr, lic, vehicleDesc, vehicleId, price, paymentStatus, DateTime.Now, mileage, fuel) Then
                Try
                    Process.Start(New ProcessStartInfo(outPath) With {.UseShellExecute = True})
                Catch
                End Try
            Else
                MessageBox.Show("Failed to generate PDF. Ensure 'Microsoft Print to PDF' printer is available.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Using
    End Sub

    ' -------------------------
    ' Close
    ' -------------------------
    Private Sub BtnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    ' -------------------------
    ' PrintDocument-based PDF creation (no external packages)
    ' Returns True if file created successfully
    ' -------------------------
    Private Function PrintInvoiceToPdf(outputFilePath As String,
                                   customerName As String,
                                   contact As String,
                                   address As String,
                                   licenseNo As String,
                                   vehicleDesc As String,
                                   vehicleId As String,
                                   salesPrice As Decimal,
                                   paymentStatus As String,
                                   invoiceDate As DateTime,
                                   mileage As String,
                                   fuelType As String) As Boolean
        Try
            Dim pdfPrinterName As String = "Microsoft Print to PDF"
            Dim found As Boolean = False
            For Each pn As String In PrinterSettings.InstalledPrinters
                If String.Equals(pn, pdfPrinterName, StringComparison.OrdinalIgnoreCase) Then
                    found = True
                    Exit For
                End If
            Next
            If Not found Then
                MessageBox.Show("'Microsoft Print to PDF' printer not found on this PC. Enable Windows feature or install a PDF printer.", "Printer Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            Dim pd As New PrintDocument()
            pd.DefaultPageSettings.Landscape = False
            pd.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)

            pd.PrinterSettings = New PrinterSettings()
            pd.PrinterSettings.PrinterName = pdfPrinterName
            pd.PrinterSettings.PrintToFile = True
            pd.PrinterSettings.PrintFileName = outputFilePath

            pd.PrintController = New StandardPrintController()

            Dim finished As Boolean = False
            AddHandler pd.PrintPage, Sub(sender As Object, e As PrintPageEventArgs)
                                         Try
                                             Dim pageRect = e.MarginBounds
                                             DrawInvoicePage(e.Graphics, pageRect, customerName, contact, address, licenseNo, vehicleDesc, vehicleId, salesPrice, paymentStatus, invoiceDate, mileage, fuelType)
                                             e.HasMorePages = False
                                         Catch ex As Exception
                                             e.HasMorePages = False
                                         Finally
                                             finished = True
                                         End Try
                                     End Sub

            pd.Print()

            ' wait short time for the file to be produced
            Dim sw As New Stopwatch()
            sw.Start()
            While Not finished AndAlso sw.ElapsedMilliseconds < 7000
                Application.DoEvents()
                Threading.Thread.Sleep(50)
            End While
            sw.Stop()

            ' wait for file to exist
            Dim attempts As Integer = 0
            While attempts < 25 AndAlso Not File.Exists(outputFilePath)
                Threading.Thread.Sleep(150)
                attempts += 1
            End While

            Return File.Exists(outputFilePath)
        Catch ex As Exception
            Debug.WriteLine("PrintInvoiceToPdf error: " & ex.ToString())
            Return False
        End Try
    End Function

    ' -------------------------
    ' Draw invoice (text-only, rupee sign used)
    ' -------------------------
    Private Sub DrawInvoicePage(g As Graphics, pageBounds As Rectangle,
                            customerName As String,
                            contact As String,
                            address As String,
                            licenseNo As String,
                            vehicleDesc As String,
                            vehicleId As String,
                            salesPrice As Decimal,
                            paymentStatus As String,
                            invoiceDate As DateTime,
                            mileage As String,
                            fuelType As String)

        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim headerFont As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim boldFont As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim normalFont As New Font("Segoe UI", 10, FontStyle.Regular)
        Dim smallFont As New Font("Segoe UI", 8, FontStyle.Regular)

        Dim inset As Integer = 40
        Dim left As Integer = Math.Max(pageBounds.Left + inset, 0)
        Dim right As Integer = Math.Max(pageBounds.Right - inset, left + 100)
        Dim top As Integer = Math.Max(pageBounds.Top + inset, 0)
        Dim curY As Integer = top

        g.DrawString("King's Showroom", headerFont, Brushes.Black, New RectangleF(left, curY, right - left, headerFont.Height))
        curY += CInt(headerFont.GetHeight(g)) + 4
        g.DrawString("Bharat Mata Chowk,Guhiyari, City - Raipur, 492001", smallFont, Brushes.Gray, New RectangleF(left, curY, right - left, smallFont.Height))
        curY += CInt(smallFont.GetHeight(g)) + 2
        g.DrawString("Phone: +91-8795466352 | Email: kingsshowroom@gmail.com", smallFont, Brushes.Gray, New RectangleF(left, curY, right - left, smallFont.Height))
        curY += CInt(smallFont.GetHeight(g)) + 12

        Dim metaWidth As Integer = 240
        Dim metaX As Integer = Math.Max(right - metaWidth, left + 100)
        g.DrawString("INVOICE", New Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, New RectangleF(metaX, top + 8, metaWidth, 30))
        g.DrawString("Date: " & invoiceDate.ToString("dd-MMM-yyyy"), normalFont, Brushes.Black, New RectangleF(metaX, top + 32, metaWidth, normalFont.Height))
        g.DrawString("Invoice #: " & GenerateInvoiceNumber(vehicleId, invoiceDate), normalFont, Brushes.Black, New RectangleF(metaX, top + 52, metaWidth, normalFont.Height))

        g.DrawLine(Pens.LightGray, left, curY, right, curY)
        curY += 10

        g.DrawString("Bill To:", boldFont, Brushes.Black, left, curY)
        curY += CInt(boldFont.GetHeight(g)) + 2
        g.DrawString(If(String.IsNullOrWhiteSpace(customerName), "Customer", customerName), normalFont, Brushes.Black, left + 6, curY)
        curY += CInt(normalFont.GetHeight(g)) + 2

        If Not String.IsNullOrWhiteSpace(address) Then
            Dim rectAddr = New Rectangle(left + 6, curY, Math.Max(200, CInt((right - left) * 0.5)), 60)
            g.DrawString(address, normalFont, Brushes.Black, rectAddr)
            curY += 44
        End If

        If Not String.IsNullOrWhiteSpace(licenseNo) Then
            g.DrawString("Licence No: " & licenseNo, normalFont, Brushes.Black, left + 6, curY)
            curY += CInt(normalFont.GetHeight(g)) + 4
        End If

        If Not String.IsNullOrWhiteSpace(contact) Then
            g.DrawString("Contact: " & contact, normalFont, Brushes.Black, left + 6, curY)
            curY += CInt(normalFont.GetHeight(g)) + 6
        Else
            curY += 6
        End If

        curY += 4
        g.DrawString("Vehicle Details", boldFont, Brushes.Black, left, curY)
        curY += CInt(boldFont.GetHeight(g)) + 6

        Dim descX = left
        Dim idX = left + CInt((right - left) * 0.45)
        Dim priceX = right - 140

        g.DrawString("Description", boldFont, Brushes.Black, descX, curY)
        g.DrawString("Vehicle ID", boldFont, Brushes.Black, idX, curY)
        g.DrawString("Price (₹)", boldFont, Brushes.Black, priceX, curY)
        curY += CInt(boldFont.GetHeight(g)) + 6

        Dim rowHeight As Integer = Math.Max(36, CInt(normalFont.GetHeight(g)) + 14)
        Dim rowRect As New Rectangle(left - 2, curY - 4, right - left + 4, rowHeight)
        g.FillRectangle(Brushes.White, rowRect)
        g.DrawRectangle(Pens.LightGray, rowRect)

        Dim descRect As New Rectangle(descX, curY, Math.Max(80, idX - descX - 6), rowHeight)
        g.DrawString(vehicleDesc, normalFont, Brushes.Black, descRect)
        g.DrawString(vehicleId, normalFont, Brushes.Black, idX, curY)
        g.DrawString(FormatCurrencyINR(salesPrice), normalFont, Brushes.Black, priceX, curY)

        curY += rowHeight + 12

        If Not String.IsNullOrWhiteSpace(mileage) Or Not String.IsNullOrWhiteSpace(fuelType) Then
            g.DrawString("Specifications:", boldFont, Brushes.Black, left, curY)
            curY += CInt(boldFont.GetHeight(g)) + 4
            If Not String.IsNullOrWhiteSpace(mileage) Then
                g.DrawString("Mileage: " & mileage, normalFont, Brushes.Black, left + 6, curY)
                curY += CInt(normalFont.GetHeight(g)) + 4
            End If
            If Not String.IsNullOrWhiteSpace(fuelType) Then
                g.DrawString("Fuel Type: " & fuelType, normalFont, Brushes.Black, left + 6, curY)
                curY += CInt(normalFont.GetHeight(g)) + 6
            End If
            curY += 6
        End If

        Dim labelX As Integer = priceX - 120
        Dim valueX As Integer = right - 10
        Dim subtotal = salesPrice
        Dim taxRate As Decimal = 0.18D
        Dim taxAmount As Decimal = Math.Round(subtotal * taxRate, 2)
        Dim totalAmount As Decimal = subtotal + taxAmount

        g.DrawString("Subtotal:", normalFont, Brushes.Black, labelX, curY)
        g.DrawString(FormatCurrencyINR(subtotal), normalFont, Brushes.Black, New RectangleF(valueX - 120, curY, 120, normalFont.GetHeight(g)), New StringFormat() With {.Alignment = StringAlignment.Far})
        curY += CInt(normalFont.GetHeight(g)) + 6
        g.DrawString("Tax (" & (taxRate * 100).ToString("0") & "%):", normalFont, Brushes.Black, labelX, curY)
        g.DrawString(FormatCurrencyINR(taxAmount), normalFont, Brushes.Black, New RectangleF(valueX - 120, curY, 120, normalFont.GetHeight(g)), New StringFormat() With {.Alignment = StringAlignment.Far})
        curY += CInt(normalFont.GetHeight(g)) + 6
        g.DrawLine(Pens.LightGray, labelX, curY, right, curY)
        curY += 8
        g.DrawString("Total:", boldFont, Brushes.Black, labelX, curY)
        g.DrawString(FormatCurrencyINR(totalAmount), boldFont, Brushes.Black, New RectangleF(valueX - 120, curY, 120, boldFont.GetHeight(g)), New StringFormat() With {.Alignment = StringAlignment.Far})
        curY += CInt(boldFont.GetHeight(g)) + 14

        g.DrawString("Payment Status: " & If(String.IsNullOrWhiteSpace(paymentStatus), "N/A", paymentStatus), normalFont, Brushes.Black, left, curY)
        curY += CInt(normalFont.GetHeight(g)) + 20

        Dim sigY = pageBounds.Bottom - 100
        g.DrawLine(Pens.Black, left, sigY, left + 220, sigY)
        g.DrawString("Authorized Signature", smallFont, Brushes.Gray, left, sigY + 4)

        g.DrawString("Thank you for your purchase. Delivery and registration charges extra.", smallFont, Brushes.Gray, New RectangleF(left, sigY + 30, right - left, 40))
    End Sub

    ' -------------------------
    ' Helpers
    ' -------------------------
    Private Function GenerateInvoiceNumber(vehicleId As String, invoiceDate As DateTime) As String
        Return String.Format("INV-{0}-{1:yyyyMMddHHmmss}", vehicleId, invoiceDate)
    End Function

    Private Function FormatCurrencyINR(amount As Decimal) As String
        Try
            Dim ci As New CultureInfo("en-IN")
            Return amount.ToString("C2", ci)
        Catch
            Return "₹" & amount.ToString("N2")
        End Try
    End Function

End Class
