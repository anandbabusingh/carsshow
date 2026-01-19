Imports System.Data.OleDb
Imports System.IO
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Diagnostics
Imports System.Text

Public Class FormUpdatePayments

    ' <-- Update path if needed -->
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    Private Sub FormUpdatePayments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Update Reserved Vehicles"
        dgReserved.AutoGenerateColumns = False
        LoadPendingReservations()
        AddHandler txtSearch.KeyDown, AddressOf TxtSearch_KeyDown
        AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click
        AddHandler btnConfirmPayment.Click, AddressOf BtnConfirmPayment_Click
        AddHandler btnCancelReservation.Click, AddressOf BtnCancelReservation_Click
        AddHandler btnPrint.Click, AddressOf BtnPrint_Click
        AddHandler btnClose.Click, AddressOf BtnClose_Click
        AddHandler dgReserved.CellDoubleClick, AddressOf DgReserved_CellDoubleClick
    End Sub

    ' ---------- Load pending reservations (from sales where paymentstatus = 'Pending') ----------
    Private Sub LoadPendingReservations()
        dgReserved.Rows.Clear()

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()

                ' Select pending sales rows
                ' Use IIf(... Is NULL, '', ...) instead of Nz(...) to avoid OleDb/SQL errors
                Dim sql As String =
                    "SELECT s.salesID, s.customerName, s.contact, s.vehicleID, s.selectvehicle, s.saleprice, s.saledate, s.paymentstatus " &
                    "FROM sales AS s WHERE UCase(Trim(IIf(s.paymentstatus IS NULL, '', s.paymentstatus))) = 'PENDING' ORDER BY s.saledate DESC"

                Using cmd As New OleDbCommand(sql, conn)
                    Using rdr = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim salesID = If(IsDBNull(rdr("salesID")), 0, Convert.ToInt32(rdr("salesID")))
                            Dim custName = If(IsDBNull(rdr("customerName")), "", rdr("customerName").ToString())
                            Dim contact = If(IsDBNull(rdr("contact")), "", rdr("contact").ToString())
                            Dim vehicleID = If(IsDBNull(rdr("vehicleID")), 0, Convert.ToInt32(rdr("vehicleID")))
                            Dim vehicleName = If(IsDBNull(rdr("selectvehicle")), "", rdr("selectvehicle").ToString())

                            Dim salePrice As Decimal = 0D
                            Try
                                If Not IsDBNull(rdr("saleprice")) Then
                                    Decimal.TryParse(rdr("saleprice").ToString(), salePrice)
                                End If
                            Catch
                                salePrice = 0D
                            End Try

                            Dim saleDate = If(IsDBNull(rdr("saledate")), DateTime.MinValue, CDate(rdr("saledate")))
                            Dim paymentStatus = If(IsDBNull(rdr("paymentstatus")), "", rdr("paymentstatus").ToString())

                            ' fetch vehicle extra info
                            Dim mileage As String = ""
                            Dim fuelType As String = ""
                            Dim vehStatus As String = ""
                            Dim brandModel As String = ""
                            Try
                                Using vcmd As New OleDbCommand("SELECT brandmodel, mileage, fueltype, vehiclestatus FROM vehicles WHERE vehicleID = ?", conn)
                                    vcmd.Parameters.AddWithValue("?", vehicleID)
                                    Using vr = vcmd.ExecuteReader()
                                        If vr.Read() Then
                                            brandModel = If(IsDBNull(vr("brandmodel")), "", vr("brandmodel").ToString())
                                            mileage = If(IsDBNull(vr("mileage")), "", vr("mileage").ToString())
                                            fuelType = If(IsDBNull(vr("fueltype")), "", vr("fueltype").ToString())
                                            vehStatus = If(IsDBNull(vr("vehiclestatus")), "", vr("vehiclestatus").ToString())
                                        End If
                                    End Using
                                End Using
                            Catch
                                ' ignore vehicle fetch errors - continue
                            End Try

                            ' fetch customer address/license from customers table (best-effort)
                            Dim address As String = ""
                            Dim licenseNo As String = ""
                            Try
                                Using ccmd As New OleDbCommand("SELECT TOP 1 * FROM customers WHERE phoneNo = ? OR customerName = ?", conn)
                                    ccmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(contact), DBNull.Value, CType(contact, Object)))
                                    ccmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(custName), DBNull.Value, CType(custName, Object)))
                                    Using cr = ccmd.ExecuteReader()
                                        If cr.Read() Then
                                            Dim parts As New List(Of String)()
                                            For Each fld In New String() {"address", "addr", "addressline", "address1", "street", "city", "state", "pincode", "zip"}
                                                Dim val As String = SafeGetField(cr, fld)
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

                            ' Add to grid
                            Dim idx = dgReserved.Rows.Add()
                            Dim row = dgReserved.Rows(idx)
                            row.Cells("colSalesID").Value = salesID
                            row.Cells("colCustomerName").Value = custName
                            row.Cells("colContact").Value = contact
                            row.Cells("colVehicleID").Value = vehicleID
                            row.Cells("colVehicleName").Value = If(String.IsNullOrWhiteSpace(vehicleName), brandModel, vehicleName)
                            row.Cells("colSalePrice").Value = FormatCurrencyINR(salePrice)
                            row.Cells("colSaleDate").Value = If(saleDate = DateTime.MinValue, "", saleDate.ToShortDateString())
                            row.Cells("colPaymentStatus").Value = paymentStatus

                            row.Cells("colAddress").Value = address
                            row.Cells("colLicenseNo").Value = licenseNo
                            row.Cells("colMileage").Value = mileage
                            row.Cells("colFuelType").Value = fuelType
                            row.Cells("colImageBytes").Value = DBNull.Value
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading reservations: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Safe field reader ----------
    Private Function SafeGetField(rdr As OleDbDataReader, fieldName As String) As String
        Try
            Dim ord = rdr.GetOrdinal(fieldName)
            If rdr.IsDBNull(ord) Then Return ""
            Return rdr.GetValue(ord).ToString()
        Catch
            Return ""
        End Try
    End Function

    ' ---------- Search/filter textbox (Enter) ----------
    Private Sub TxtSearch_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            ApplySearchFilter(txtSearch.Text.Trim())
        End If
    End Sub

    Private Sub ApplySearchFilter(term As String)
        If String.IsNullOrWhiteSpace(term) Then
            LoadPendingReservations()
            Return
        End If

        Dim lower = term.ToLowerInvariant()
        For Each r As DataGridViewRow In dgReserved.Rows
            Dim show As Boolean = False
            Try
                Dim sId = If(r.Cells("colSalesID").Value IsNot Nothing, r.Cells("colSalesID").Value.ToString(), "")
                Dim cust = If(r.Cells("colCustomerName").Value IsNot Nothing, r.Cells("colCustomerName").Value.ToString(), "")
                Dim veh = If(r.Cells("colVehicleName").Value IsNot Nothing, r.Cells("colVehicleName").Value.ToString(), "")
                If sId.ToLowerInvariant().Contains(lower) OrElse cust.ToLowerInvariant().Contains(lower) OrElse veh.ToLowerInvariant().Contains(lower) Then
                    show = True
                End If
            Catch
            End Try
            r.Visible = show
        Next
    End Sub

    ' ---------- Refresh ----------
    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
        LoadPendingReservations()
    End Sub

    ' ---------- Double click row -> open print preview or details (optional) ----------
    Private Sub DgReserved_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        BtnPrint_Click(sender, EventArgs.Empty)
    End Sub

    ' ---------- Confirm Payment ----------
    Private Sub BtnConfirmPayment_Click(sender As Object, e As EventArgs)
        If dgReserved.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a reservation row first.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgReserved.SelectedRows(0)
        Dim salesID As Integer = CInt(row.Cells("colSalesID").Value)
        Dim vehicleID As Integer = CInt(row.Cells("colVehicleID").Value)
        Dim customerName As String = If(row.Cells("colCustomerName").Value, "").ToString()
        Dim contact As String = If(row.Cells("colContact").Value, "").ToString()
        Dim vehicleName As String = If(row.Cells("colVehicleName").Value, "").ToString()
        Dim priceDecimal As Decimal = 0D
        Decimal.TryParse(If(row.Cells("colSalePrice").Value, "0").ToString().Replace("₹", ""), priceDecimal)
        Dim saleDate As Date = DateTime.Now
        Date.TryParse(If(row.Cells("colSaleDate").Value, "").ToString(), saleDate)

        If MessageBox.Show($"Confirm payment for Sales ID {salesID} - {vehicleName} ? This will mark as Paid and mark vehicle Sold.", "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        ' update sales row
                        Using cmd As New OleDbCommand("UPDATE sales SET paymentstatus = ? WHERE salesID = ?", conn, trans)
                            cmd.Parameters.AddWithValue("?", "Paid")
                            cmd.Parameters.AddWithValue("?", salesID)
                            cmd.ExecuteNonQuery()
                        End Using

                        ' update vehicle status -> Sold
                        Using cmd2 As New OleDbCommand("UPDATE vehicles SET vehiclestatus = ? WHERE vehicleID = ?", conn, trans)
                            cmd2.Parameters.AddWithValue("?", "Sold")
                            cmd2.Parameters.AddWithValue("?", vehicleID)
                            cmd2.ExecuteNonQuery()
                        End Using

                        ' insert into report
                        Using cmdR As New OleDbCommand("INSERT INTO report (customername, contact, vehiclename, vehiclestatus, paymentstatus, salesdate) VALUES (?,?,?,?,?,?)", conn, trans)
                            cmdR.Parameters.AddWithValue("?", customerName)
                            cmdR.Parameters.AddWithValue("?", contact)
                            cmdR.Parameters.AddWithValue("?", vehicleName)
                            cmdR.Parameters.AddWithValue("?", "Sold")
                            cmdR.Parameters.AddWithValue("?", "Paid")
                            cmdR.Parameters.AddWithValue("?", saleDate)
                            cmdR.ExecuteNonQuery()
                        End Using

                        trans.Commit()
                    Catch ex As Exception
                        Try
                            trans.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using

            MessageBox.Show("Payment confirmed and vehicle marked Sold.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Print invoice
            Try
                Dim addr = If(row.Cells("colAddress").Value, "").ToString()
                Dim lic = If(row.Cells("colLicenseNo").Value, "").ToString()
                Dim mileage = If(row.Cells("colMileage").Value, "").ToString()
                Dim fu = If(row.Cells("colFuelType").Value, "").ToString()
                Dim outFile As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"Invoice_{salesID}_{DateTime.Now:yyyyMMddHHmmss}.pdf")

                If PrintInvoiceToPdf(outFile, customerName, contact, addr, lic, vehicleName, vehicleID.ToString(), priceDecimal, "Paid", saleDate, mileage, fu) Then
                    Try
                        Process.Start(New ProcessStartInfo(outFile) With {.UseShellExecute = True})
                    Catch
                    End Try
                Else
                    MessageBox.Show("Invoice could not be created (check 'Microsoft Print to PDF' availability).", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                Debug.WriteLine("Print after confirm error: " & ex.ToString())
            End Try

            LoadPendingReservations()

        Catch ex As Exception
            MessageBox.Show("Error confirming payment: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Cancel Reservation ----------
    Private Sub BtnCancelReservation_Click(sender As Object, e As EventArgs)
        If dgReserved.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a reservation row first.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgReserved.SelectedRows(0)
        Dim salesID As Integer = CInt(row.Cells("colSalesID").Value)
        Dim vehicleID As Integer = CInt(row.Cells("colVehicleID").Value)
        Dim customerName As String = If(row.Cells("colCustomerName").Value, "").ToString()
        Dim contact As String = If(row.Cells("colContact").Value, "").ToString()
        Dim vehicleName As String = If(row.Cells("colVehicleName").Value, "").ToString()
        Dim saleDate As Date = DateTime.Now
        Date.TryParse(If(row.Cells("colSaleDate").Value, "").ToString(), saleDate)

        If MessageBox.Show($"Cancel reservation (Sales ID {salesID}) ? This will mark reservation cancelled and free vehicle.", "Cancel Reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        ' mark sales row as Cancelled
                        Using cmd As New OleDbCommand("UPDATE sales SET paymentstatus = ? WHERE salesID = ?", conn, trans)
                            cmd.Parameters.AddWithValue("?", "Cancelled")
                            cmd.Parameters.AddWithValue("?", salesID)
                            cmd.ExecuteNonQuery()
                        End Using

                        ' if vehicle currently Reserved -> set to Available
                        ' Replace Nz(...) with IIf(... IS NULL, '', ...) usage in SQL condition
                        Using cmd2 As New OleDbCommand("UPDATE vehicles SET vehiclestatus = ? WHERE vehicleID = ? AND UCase(Trim(IIf(vehiclestatus IS NULL, '', vehiclestatus))) = 'RESERVED'", conn, trans)
                            cmd2.Parameters.AddWithValue("?", "Available")
                            cmd2.Parameters.AddWithValue("?", vehicleID)
                            cmd2.ExecuteNonQuery()
                        End Using

                        ' Insert into report as cancelled
                        Using cmdR As New OleDbCommand("INSERT INTO report (customername, contact, vehiclename, vehiclestatus, paymentstatus, salesdate) VALUES (?,?,?,?,?,?)", conn, trans)
                            cmdR.Parameters.AddWithValue("?", customerName)
                            cmdR.Parameters.AddWithValue("?", contact)
                            cmdR.Parameters.AddWithValue("?", vehicleName)
                            cmdR.Parameters.AddWithValue("?", "Available")
                            cmdR.Parameters.AddWithValue("?", "Cancelled")
                            cmdR.Parameters.AddWithValue("?", saleDate)
                            cmdR.ExecuteNonQuery()
                        End Using

                        trans.Commit()
                    Catch ex As Exception
                        Try
                            trans.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using

            MessageBox.Show("Reservation cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPendingReservations()
        Catch ex As Exception
            MessageBox.Show("Error cancelling reservation: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Print invoice for selected row ----------
    Private Sub BtnPrint_Click(sender As Object, e As EventArgs)
        If dgReserved.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a reservation row first to print.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgReserved.SelectedRows(0)
        Dim salesID As Integer = CInt(row.Cells("colSalesID").Value)
        Dim customerName As String = If(row.Cells("colCustomerName").Value, "").ToString()
        Dim contact As String = If(row.Cells("colContact").Value, "").ToString()
        Dim vehicleName As String = If(row.Cells("colVehicleName").Value, "").ToString()
        Dim vehicleID As String = If(row.Cells("colVehicleID").Value, "").ToString()
        Dim priceDecimal As Decimal = 0D
        ' remove currency symbol if present
        Decimal.TryParse(If(row.Cells("colSalePrice").Value, "0").ToString().Replace("₹", "").Trim(), priceDecimal)
        Dim addr = If(row.Cells("colAddress").Value, "").ToString()
        Dim lic = If(row.Cells("colLicenseNo").Value, "").ToString()
        Dim mileage = If(row.Cells("colMileage").Value, "").ToString()
        Dim fu = If(row.Cells("colFuelType").Value, "").ToString()
        Dim saleDate As Date = DateTime.Now
        Date.TryParse(If(row.Cells("colSaleDate").Value, "").ToString(), saleDate)

        Using sfd As New SaveFileDialog()
            sfd.Filter = "PDF files (*.pdf)|*.pdf"
            sfd.FileName = $"Invoice_{salesID}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
            If sfd.ShowDialog() <> DialogResult.OK Then Return
            Dim outPath = sfd.FileName
            If PrintInvoiceToPdf(outPath, customerName, contact, addr, lic, vehicleName, vehicleID, priceDecimal, If(row.Cells("colPaymentStatus").Value IsNot Nothing, row.Cells("colPaymentStatus").Value.ToString(), "Pending"), saleDate, mileage, fu) Then
                Try
                    Process.Start(New ProcessStartInfo(outPath) With {.UseShellExecute = True})
                Catch
                End Try
            Else
                MessageBox.Show("Failed to generate PDF. Ensure 'Microsoft Print to PDF' printer is available.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Using
    End Sub

    ' ---------- Close ----------
    Private Sub BtnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    ' ---------- PrintDocument-based PDF creation (no external packages) ----------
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
                                             Dim pageRect As Rectangle = e.PageBounds
                                             DrawInvoicePage(e.Graphics, pageRect, customerName, contact, address, licenseNo, vehicleDesc, vehicleId, salesPrice, paymentStatus, invoiceDate, mileage, fuelType)
                                             e.HasMorePages = False
                                         Catch ex As Exception
                                             e.HasMorePages = False
                                         Finally
                                             finished = True
                                         End Try
                                     End Sub

            pd.Print()

            Dim sw As New Stopwatch()
            sw.Start()
            While Not finished AndAlso sw.ElapsedMilliseconds < 7000
                Application.DoEvents()
                Threading.Thread.Sleep(50)
            End While
            sw.Stop()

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

    ' ---------- Draw invoice layout ----------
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

        g.DrawString("Your Car Showroom Name", headerFont, Brushes.Black, New RectangleF(left, curY, right - left, headerFont.Height))
        curY += CInt(headerFont.GetHeight(g)) + 4
        g.DrawString("Address line 1, City - PIN", smallFont, Brushes.Gray, New RectangleF(left, curY, right - left, smallFont.Height))
        curY += CInt(smallFont.GetHeight(g)) + 2
        g.DrawString("Phone: +91-XXXXXXXXXX | Email: showroom@example.com", smallFont, Brushes.Gray, New RectangleF(left, curY, right - left, smallFont.Height))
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
        g.DrawString("Price (INR)", boldFont, Brushes.Black, priceX, curY)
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

    Private Function GenerateInvoiceNumber(vehicleId As String, invoiceDate As DateTime) As String
        Return String.Format("INV-{0}-{1:yyyyMMddHHmmss}", vehicleId, invoiceDate)
    End Function

    Private Function FormatCurrencyINR(amount As Decimal) As String
        Try
            Dim ci As New CultureInfo("en-IN")
            Return amount.ToString("C2", ci)
        Catch
            ' fallback ensure rupee symbol
            Return "₹" & Math.Round(amount, 2).ToString("0.00")
        End Try
    End Function

End Class
