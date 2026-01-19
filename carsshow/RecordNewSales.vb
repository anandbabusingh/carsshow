Imports System.Data.OleDb
Imports System.IO
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Diagnostics

Public Class RecordNewSales

    ' Update this to your DB path if different
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    ' -------------------------
    ' Form load
    ' -------------------------
    Private Sub RecordNewSales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Record New Sales - Sales Management"
        dtpSaleDate.Value = DateTime.Now

        If cmbPaymentStatus.Items.Count = 0 Then
            cmbPaymentStatus.Items.AddRange(New String() {"Paid", "Pending"})
        End If

        ' Sales ID is auto-generated and read-only
        txtSalesID.ReadOnly = True
        txtSalesID.Text = GenerateNextSalesID().ToString()

        ' Vehicle ID read-only (set when selecting vehicle)
        txtVehicleID.ReadOnly = True

        If picSelectedVehicle IsNot Nothing Then
            picSelectedVehicle.SizeMode = PictureBoxSizeMode.Zoom
        End If
    End Sub

    ' -------------------------
    ' Generate next salesID from DB (MAX + 1)
    ' -------------------------
    Private Function GenerateNextSalesID() As Integer
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using cmd As New OleDbCommand("SELECT MAX(salesID) FROM sales", conn)
                    Dim obj = cmd.ExecuteScalar()
                    If obj Is DBNull.Value OrElse obj Is Nothing Then
                        Return 1
                    Else
                        Dim maxId As Integer = 0
                        Integer.TryParse(obj.ToString(), maxId)
                        Return Math.Max(1, maxId + 1)
                    End If
                End Using
            End Using
        Catch
            Return CInt((New Random()).Next(1000, 99999))
        End Try
    End Function

    ' -------------------------
    ' Generate unique 5-6 digit vehicleID not already in vehicles table
    ' -------------------------
    Private Function GenerateUniqueVehicleID() As Integer
        Dim rand As New Random()
        Dim candidate As Integer

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Do
                    candidate = rand.Next(10000, 1000000) ' 5-6 digits
                    Using cmd As New OleDbCommand("SELECT COUNT(*) FROM vehicles WHERE vehicleID = ?", conn)
                        cmd.Parameters.AddWithValue("?", candidate)
                        Dim obj = cmd.ExecuteScalar()
                        Dim count As Integer = 0
                        If Not (obj Is Nothing OrElse IsDBNull(obj)) Then
                            Integer.TryParse(obj.ToString(), count)
                        End If
                        If count = 0 Then Exit Do
                    End Using
                Loop
            End Using
        Catch
            candidate = rand.Next(10000, 999999)
        End Try

        Return candidate
    End Function

    ' -------------------------
    ' Open vehicle catalog (user will select a vehicle and catalog should call PopulateFromCatalog)
    ' -------------------------
    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Dim frm As Form = FindOpenFormByTypeName("FormVehicleCatalog")
        If frm Is Nothing Then
            Dim cat As New FormVehicleCatalog()
            cat.Show()
            cat.BringToFront()
        Else
            frm.BringToFront()
        End If
    End Sub

    Private Function FindOpenFormByTypeName(typeName As String) As Form
        For Each f As Form In Application.OpenForms
            If String.Equals(f.GetType().Name, typeName, StringComparison.InvariantCultureIgnoreCase) Then
                Return f
            End If
        Next
        Return Nothing
    End Function

    ' -------------------------
    ' Called by catalog to push vehicle data into this form
    ' vehicleId --> sets txtVehicleID (vehicle id)
    ' salesID (txtSalesID) remains the auto-generated sales id and should NOT be overwritten.
    ' -------------------------
    Public Sub PopulateFromCatalog(vehicleId As Integer, vehicleName As String, price As Decimal, img As Image, Optional paymentStatus As String = "Paid")
        Try
            ' Vehicle ID must go to txtVehicleID (not txtSalesID)
            txtVehicleID.Text = vehicleId.ToString()

            ' vehicle name/brand
            txtSelectVehicle.Text = vehicleName

            ' price
            txtSalePrice.Text = If(price > 0D, price.ToString("0.##"), "")

            ' payment status selection
            If Not String.IsNullOrEmpty(paymentStatus) Then
                Dim idx = cmbPaymentStatus.FindStringExact(paymentStatus)
                If idx >= 0 Then
                    cmbPaymentStatus.SelectedIndex = idx
                Else
                    cmbPaymentStatus.Items.Add(paymentStatus)
                    cmbPaymentStatus.SelectedItem = paymentStatus
                End If
            End If

            ' set image safely (dispose previous)
            If picSelectedVehicle.Image IsNot Nothing Then
                Try
                    picSelectedVehicle.Image.Dispose()
                Catch
                End Try
                picSelectedVehicle.Image = Nothing
            End If
            If img IsNot Nothing Then
                picSelectedVehicle.Image = New Bitmap(img)
            End If

            Me.BringToFront()
            Me.Activate()
        Catch ex As Exception
            MessageBox.Show("Error populating from catalog: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Customer lookup by name OR contact when Enter pressed
    ' -------------------------
    Private Sub txtCustomerName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerName.KeyDown
        If e.KeyCode = Keys.Enter Then LookupCustomerByName(txtCustomerName.Text.Trim())
    End Sub

    Private Sub txtContact_KeyDown(sender As Object, e As KeyEventArgs) Handles txtContact.KeyDown
        If e.KeyCode = Keys.Enter Then LookupCustomerByContact(txtContact.Text.Trim())
    End Sub

    Private Sub LookupCustomerByName(name As String)
        If String.IsNullOrWhiteSpace(name) Then Exit Sub
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using cmd As New OleDbCommand("SELECT TOP 1 customerName, phoneNo FROM customers WHERE UCase(customerName) LIKE UCase(?)", conn)
                    cmd.Parameters.AddWithValue("?", "%" & name & "%")
                    Using rdr = cmd.ExecuteReader()
                        If rdr.Read() Then
                            txtCustomerName.Text = If(IsDBNull(rdr("customerName")), "", rdr("customerName").ToString())
                            txtContact.Text = If(IsDBNull(rdr("phoneNo")), "", rdr("phoneNo").ToString())
                        Else
                            MessageBox.Show("Customer not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error searching customer: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LookupCustomerByContact(contact As String)
        If String.IsNullOrWhiteSpace(contact) Then Exit Sub
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Using cmd As New OleDbCommand("SELECT TOP 1 customerName, phoneNo FROM customers WHERE phoneNo = ?", conn)
                    cmd.Parameters.AddWithValue("?", contact)
                    Using rdr = cmd.ExecuteReader()
                        If rdr.Read() Then
                            txtCustomerName.Text = If(IsDBNull(rdr("customerName")), "", rdr("customerName").ToString())
                            txtContact.Text = If(IsDBNull(rdr("phoneNo")), "", rdr("phoneNo").ToString())
                        Else
                            MessageBox.Show("Customer not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error searching customer: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Save sale with cloning logic for Pending
    ' -------------------------
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validation
        If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
            MessageBox.Show("Enter customer name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustomerName.Focus() : Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtContact.Text) Then
            MessageBox.Show("Enter contact.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContact.Focus() : Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtVehicleID.Text) Then
            MessageBox.Show("Select a vehicle first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            btnSelect.Focus() : Exit Sub
        End If

        Dim salePrice As Decimal = 0D
        If Not Decimal.TryParse(txtSalePrice.Text.Trim(), salePrice) Then
            MessageBox.Show("Enter valid sale price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSalePrice.Focus() : Exit Sub
        End If

        Dim paymentStatus As String = If(cmbPaymentStatus.SelectedItem IsNot Nothing, cmbPaymentStatus.SelectedItem.ToString(), "")
        If String.IsNullOrWhiteSpace(paymentStatus) Then
            MessageBox.Show("Select payment status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbPaymentStatus.Focus() : Exit Sub
        End If

        ' Sales ID (auto-generated)
        Dim salesID As Integer = 0
        Integer.TryParse(txtSalesID.Text.Trim(), salesID)
        If salesID = 0 Then
            salesID = GenerateNextSalesID()
            txtSalesID.Text = salesID.ToString()
        End If

        ' Vehicle ID (the one selected)
        Dim vehicleID As Integer = 0
        If Not Integer.TryParse(txtVehicleID.Text.Trim(), vehicleID) Then
            MessageBox.Show("Invalid Vehicle ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim saleDate As DateTime = dtpSaleDate.Value.Date

        ' Start DB transaction
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim trans As OleDbTransaction = conn.BeginTransaction()
                Try
                    ' 1) Insert into sales (always)
                    Dim insertSales As String = "INSERT INTO sales (salesID, customerName, contact, vehicleID, selectvehicle, saleprice, saledate, paymentstatus) VALUES (?,?,?,?,?,?,?,?)"
                    Using cmdS As New OleDbCommand(insertSales, conn, trans)
                        cmdS.Parameters.AddWithValue("?", salesID)
                        cmdS.Parameters.AddWithValue("?", txtCustomerName.Text.Trim())
                        cmdS.Parameters.AddWithValue("?", txtContact.Text.Trim())
                        cmdS.Parameters.AddWithValue("?", vehicleID)
                        cmdS.Parameters.AddWithValue("?", txtSelectVehicle.Text.Trim())
                        cmdS.Parameters.AddWithValue("?", salePrice)
                        cmdS.Parameters.AddWithValue("?", saleDate)
                        cmdS.Parameters.AddWithValue("?", paymentStatus)
                        cmdS.ExecuteNonQuery()
                    End Using

                    ' 2) Insert into report
                    Dim newVehStatusForReport As String = If(paymentStatus.Trim().ToLower() = "paid", "Sold", "Reserved")
                    Dim insertReport As String = "INSERT INTO report (customername, contact, vehiclename, vehiclestatus, paymentstatus, salesdate) VALUES (?,?,?,?,?,?)"
                    Using cmdR As New OleDbCommand(insertReport, conn, trans)
                        cmdR.Parameters.AddWithValue("?", txtCustomerName.Text.Trim())
                        cmdR.Parameters.AddWithValue("?", txtContact.Text.Trim())
                        cmdR.Parameters.AddWithValue("?", txtSelectVehicle.Text.Trim())
                        cmdR.Parameters.AddWithValue("?", newVehStatusForReport)
                        cmdR.Parameters.AddWithValue("?", paymentStatus)
                        cmdR.Parameters.AddWithValue("?", saleDate)
                        cmdR.ExecuteNonQuery()
                    End Using

                    If paymentStatus.Trim().ToLower() = "paid" Then
                        ' Paid: update original vehicle status -> Sold
                        Dim upd As String = "UPDATE vehicles SET vehiclestatus = ? WHERE vehicleID = ?"
                        Using cmdU As New OleDbCommand(upd, conn, trans)
                            cmdU.Parameters.AddWithValue("?", "Sold")
                            cmdU.Parameters.AddWithValue("?", vehicleID)
                            cmdU.ExecuteNonQuery()
                        End Using
                    Else
                        ' Pending: DO NOT change original vehicle.
                        ' Instead create a CLONE of the vehicle with a new vehicleID and vehiclestatus = "Available"
                        Dim selectSql As String = "SELECT brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehicleimage FROM vehicles WHERE vehicleID = ?"
                        Dim brandmodel As String = ""
                        Dim manufactureDate As DateTime = DateTime.Now
                        Dim colour As String = ""
                        Dim vehiclepriceObj As Object = DBNull.Value
                        Dim mileage As String = ""
                        Dim fueltype As String = ""
                        Dim vehicletype As String = ""
                        Dim imageBytes As Byte() = Nothing

                        Using cmdSel As New OleDbCommand(selectSql, conn, trans)
                            cmdSel.Parameters.AddWithValue("?", vehicleID)
                            Using rdr = cmdSel.ExecuteReader()
                                If rdr.Read() Then
                                    brandmodel = If(IsDBNull(rdr("brandmodel")), "", rdr("brandmodel").ToString())
                                    If Not IsDBNull(rdr("manufacture")) Then
                                        Try
                                            manufactureDate = CDate(rdr("manufacture"))
                                        Catch
                                        End Try
                                    End If
                                    colour = If(IsDBNull(rdr("colour")), "", rdr("colour").ToString())
                                    If Not IsDBNull(rdr("vehicleprice")) Then vehiclepriceObj = rdr("vehicleprice")
                                    mileage = If(IsDBNull(rdr("mileage")), "", rdr("mileage").ToString())
                                    fueltype = If(IsDBNull(rdr("fueltype")), "", rdr("fueltype").ToString())
                                    vehicletype = If(IsDBNull(rdr("vehicletype")), "", rdr("vehicletype").ToString())

                                    ' Read image bytes robustly
                                    Try
                                        Dim raw = rdr("vehicleimage")
                                        If raw IsNot Nothing AndAlso Not IsDBNull(raw) Then
                                            If TypeOf raw Is Byte() Then
                                                imageBytes = DirectCast(raw, Byte())
                                            Else
                                                Dim ord = rdr.GetOrdinal("vehicleimage")
                                                Dim len = rdr.GetBytes(ord, 0, Nothing, 0, 0)
                                                If len > 0 Then
                                                    imageBytes = New Byte(len - 1) {}
                                                    rdr.GetBytes(ord, 0, imageBytes, 0, CInt(len))
                                                End If
                                            End If
                                        End If
                                    Catch
                                        imageBytes = Nothing
                                    End Try
                                Else
                                    Throw New Exception("Original vehicle record not found when cloning for Pending reservation.")
                                End If
                            End Using
                        End Using

                        ' Insert new vehicle (clone) with a new vehicleID and status = Available
                        Dim newVehicleID As Integer = GenerateUniqueVehicleID()
                        Dim insertVehicle As String = "INSERT INTO vehicles (vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus, vehicleimage) VALUES (?,?,?,?,?,?,?,?,?,?)"
                        Using cmdIns As New OleDbCommand(insertVehicle, conn, trans)
                            cmdIns.Parameters.AddWithValue("?", newVehicleID)
                            cmdIns.Parameters.AddWithValue("?", brandmodel)
                            cmdIns.Parameters.AddWithValue("?", manufactureDate)
                            If String.IsNullOrWhiteSpace(colour) Then
                                cmdIns.Parameters.AddWithValue("?", DBNull.Value)
                            Else
                                cmdIns.Parameters.AddWithValue("?", colour)
                            End If
                            If IsDBNull(vehiclepriceObj) Then
                                cmdIns.Parameters.AddWithValue("?", DBNull.Value)
                            Else
                                cmdIns.Parameters.AddWithValue("?", Convert.ToDecimal(vehiclepriceObj))
                            End If
                            If String.IsNullOrWhiteSpace(mileage) Then
                                cmdIns.Parameters.AddWithValue("?", DBNull.Value)
                            Else
                                cmdIns.Parameters.AddWithValue("?", mileage)
                            End If
                            If String.IsNullOrWhiteSpace(fueltype) Then
                                cmdIns.Parameters.AddWithValue("?", DBNull.Value)
                            Else
                                cmdIns.Parameters.AddWithValue("?", fueltype)
                            End If
                            If String.IsNullOrWhiteSpace(vehicletype) Then
                                cmdIns.Parameters.AddWithValue("?", DBNull.Value)
                            Else
                                cmdIns.Parameters.AddWithValue("?", vehicletype)
                            End If

                            ' set status Available for clone
                            cmdIns.Parameters.AddWithValue("?", "Available")

                            ' image, if present
                            If imageBytes IsNot Nothing AndAlso imageBytes.Length > 0 Then
                                Dim p = cmdIns.Parameters.Add("@img", OleDbType.Binary)
                                p.Value = imageBytes
                            Else
                                cmdIns.Parameters.AddWithValue("?", DBNull.Value)
                            End If

                            cmdIns.ExecuteNonQuery()
                        End Using
                        ' NOTE: original vehicle remains unchanged
                    End If

                    trans.Commit()
                    MessageBox.Show("Sale recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' prepare for next sale: new salesID, clear vehicle selection but keep sales id
                    txtSalesID.Text = GenerateNextSalesID().ToString()
                    ClearForm(keepSalesID:=True)
                Catch exTrans As Exception
                    Try
                        trans.Rollback()
                    Catch
                    End Try
                    MessageBox.Show("Error saving sale: " & exTrans.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Clear form fields
    ' -------------------------
    Private Sub ClearForm(Optional keepSalesID As Boolean = False)
        txtCustomerName.Clear()
        txtContact.Clear()
        txtSelectVehicle.Clear()
        txtSalePrice.Clear()
        txtVehicleID.Clear()
        cmbPaymentStatus.SelectedIndex = -1
        dtpSaleDate.Value = DateTime.Now
        If picSelectedVehicle.Image IsNot Nothing Then
            Try
                picSelectedVehicle.Image.Dispose()
            Catch
            End Try
            picSelectedVehicle.Image = Nothing
        End If
        If Not keepSalesID Then
            txtSalesID.Text = GenerateNextSalesID().ToString()
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Clear and close the form per your request
        ClearForm()
        Me.Close()
    End Sub

    ' -------------------------
    ' Print button (unchanged logic but uses txtVehicleID)
    ' -------------------------
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            If String.IsNullOrWhiteSpace(txtCustomerName.Text) OrElse
           String.IsNullOrWhiteSpace(txtSelectVehicle.Text) OrElse
           String.IsNullOrWhiteSpace(txtVehicleID.Text) OrElse
           String.IsNullOrWhiteSpace(txtSalePrice.Text) Then

                MessageBox.Show("Please ensure Customer Name, Selected Vehicle, Vehicle ID and Sales Price are filled before printing.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim priceDecimal As Decimal
            If Not Decimal.TryParse(txtSalePrice.Text.Trim(), NumberStyles.Currency Or NumberStyles.Number, CultureInfo.CurrentCulture, priceDecimal) Then
                MessageBox.Show("Sales Price is not a valid number.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Lookup customer address/info
            Dim lookupName As String = txtCustomerName.Text.Trim()
            Dim lookupContact As String = If(String.IsNullOrWhiteSpace(txtContact.Text), "", txtContact.Text.Trim())

            Dim dbName As String = lookupName
            Dim dbContact As String = lookupContact
            Dim dbAddress As String = "" ' multiline address assembled from database fields
            Dim dbExtraInfo As String = "" ' any other info (we will use as licenseNo fallback)

            Try
                Dim cust = GetCustomerFromDatabase(lookupContact, lookupName)
                If cust IsNot Nothing Then
                    If Not String.IsNullOrWhiteSpace(cust.Name) Then dbName = cust.Name
                    If Not String.IsNullOrWhiteSpace(cust.Contact) Then dbContact = cust.Contact
                    dbAddress = cust.Address
                    dbExtraInfo = cust.Extra
                End If
            Catch ex As Exception
                Debug.WriteLine("Customer lookup failed: " & ex.Message)
            End Try

            ' Get vehicle-specific fields (mileage, fueltype) from DB using the selected vehicleID
            Dim mileageStr As String = ""
            Dim fuelTypeStr As String = ""
            Try
                Dim vehicleIdInt As Integer = 0
                If Integer.TryParse(txtVehicleID.Text.Trim(), vehicleIdInt) Then
                    Using conn As New OleDbConnection(connStr)
                        conn.Open()
                        Using cmd As New OleDbCommand("SELECT TOP 1 mileage, fueltype FROM vehicles WHERE vehicleID = ?", conn)
                            cmd.Parameters.AddWithValue("?", vehicleIdInt)
                            Using rdr As OleDbDataReader = cmd.ExecuteReader()
                                If rdr.Read() Then
                                    ' Use SafeGetField helper to avoid exception if columns missing
                                    mileageStr = SafeGetField(rdr, "mileage")
                                    fuelTypeStr = SafeGetField(rdr, "fueltype")
                                End If
                            End Using
                        End Using
                    End Using
                End If
            Catch ex As Exception
                Debug.WriteLine("Vehicle lookup failed: " & ex.Message)
            End Try

            ' licenseNo - try to extract from customer extra info (or you can fetch a dedicated license column if present)
            Dim licenseNo As String = dbExtraInfo ' change this if you have a dedicated license column in customers table

            Using sfd As New SaveFileDialog()
                sfd.Filter = "PDF files (*.pdf)|*.pdf"
                sfd.FileName = String.Format("Invoice_{0}_{1:yyyyMMddHHmmss}.pdf", txtVehicleID.Text.Trim(), DateTime.Now)
                If sfd.ShowDialog() <> DialogResult.OK Then Return

                Dim outPath = sfd.FileName

                Dim paymentStatus As String = If(cmbPaymentStatus IsNot Nothing, cmbPaymentStatus.Text, "")

                ' Call the updated PrintInvoiceToPdf with mileage and fuelType
                If Not PrintInvoiceToPdf(outPath,
                                     dbName,
                                     dbContact,
                                     dbAddress,
                                     licenseNo,
                                     txtSelectVehicle.Text.Trim(),
                                     txtVehicleID.Text.Trim(),
                                     priceDecimal,
                                     paymentStatus,
                                     DateTime.Now,
                                     mileageStr,
                                     fuelTypeStr) Then

                    MessageBox.Show("Failed to generate PDF. Ensure 'Microsoft Print to PDF' printer is available.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                Try
                    Process.Start(New ProcessStartInfo(outPath) With {.UseShellExecute = True})
                Catch ex As Exception
                    MessageBox.Show("PDF created but could not be opened automatically: " & ex.Message, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Try
            End Using

        Catch ex As Exception
            MessageBox.Show("Error while creating PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' -------------------------
    ' Customer info holder and lookup functions (unchanged)
    ' -------------------------
    Private Class CustomerInfo
        Public Property Name As String
        Public Property Contact As String
        Public Property Address As String
        Public Property Extra As String
    End Class

    Private Function GetCustomerFromDatabase(contact As String, name As String) As CustomerInfo
        Using conn As New OleDbConnection(connStr)
            conn.Open()

            Dim trySqls As New List(Of String) From {
                "SELECT TOP 1 * FROM customers WHERE mobilenum = ? OR contact = ? OR name = ?",
                "SELECT TOP 1 * FROM users WHERE mobilenum = ? OR username = ? OR uName = ?"
            }

            For Each sql In trySqls
                Try
                    Using cmd As New OleDbCommand(sql, conn)
                        cmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(contact), DBNull.Value, contact))
                        cmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(contact), DBNull.Value, contact))
                        cmd.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(name), DBNull.Value, name))

                        Using rdr As OleDbDataReader = cmd.ExecuteReader()
                            If rdr.Read() Then
                                Dim ci As New CustomerInfo()
                                ci.Name = SafeGetField(rdr, "name")
                                If String.IsNullOrWhiteSpace(ci.Name) Then ci.Name = SafeGetField(rdr, "uName")
                                If String.IsNullOrWhiteSpace(ci.Name) Then ci.Name = SafeGetField(rdr, "username")

                                ci.Contact = SafeGetField(rdr, "contact")
                                If String.IsNullOrWhiteSpace(ci.Contact) Then ci.Contact = SafeGetField(rdr, "mobilenum")
                                If String.IsNullOrWhiteSpace(ci.Contact) Then ci.Contact = SafeGetField(rdr, "mobile")

                                Dim parts As New List(Of String)()
                                Dim addrCandidates As String() = {"address", "addr", "addressline", "address1", "street", "city", "state", "pincode", "zip"}
                                For Each field In addrCandidates
                                    Dim v = SafeGetField(rdr, field)
                                    If Not String.IsNullOrWhiteSpace(v) Then parts.Add(v)
                                Next
                                ci.Address = String.Join(", ", parts).Trim()
                                ci.Extra = SafeGetField(rdr, "notes")
                                Return ci
                            End If
                        End Using
                    End Using
                Catch ex As OleDbException
                    Debug.WriteLine("Query failed or table missing: " & ex.Message)
                End Try
            Next
        End Using

        Return Nothing
    End Function

    Private Function SafeGetField(rdr As OleDbDataReader, fieldName As String) As String
        Try
            Dim ord As Integer = rdr.GetOrdinal(fieldName)
            If rdr.IsDBNull(ord) Then Return ""
            Return rdr.GetValue(ord).ToString()
        Catch ex As IndexOutOfRangeException
            Return ""
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ' -------------------------
    ' PrintDocument-based PDF creation (unchanged - keep as in your previous code)
    ' -------------------------
    ' -------------------------
    ' PrintInvoiceToPdf (improved, more robust)
    ' -------------------------
    ' -------------------------
    ' PrintInvoiceToPdf (updated: no image, includes address/license/mileage/fuel)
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
        Dim logPath As String = Path.Combine(Path.GetTempPath(), "print_invoice_debug.txt")
        Try
            File.AppendAllText(logPath, $"{DateTime.Now}: Start PrintInvoiceToPdf -> {outputFilePath}{Environment.NewLine}")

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
            ' explicit page settings and margins
            pd.DefaultPageSettings.Landscape = False
            pd.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50) ' half-inch margins

            pd.PrinterSettings = New PrinterSettings()
            pd.PrinterSettings.PrinterName = pdfPrinterName
            pd.PrinterSettings.PrintToFile = True
            pd.PrinterSettings.PrintFileName = outputFilePath

            pd.PrintController = New StandardPrintController()

            Dim finished As Boolean = False
            AddHandler pd.PrintPage, Sub(sender As Object, e As PrintPageEventArgs)
                                         Try
                                             File.AppendAllText(logPath, $"{DateTime.Now}: Entered PrintPage handler{Environment.NewLine}")
                                             Dim pageRect As Rectangle = e.PageBounds
                                             DrawInvoicePage(e.Graphics, pageRect, customerName, contact, address, licenseNo, vehicleDesc, vehicleId, salesPrice, paymentStatus, invoiceDate, mileage, fuelType)
                                             e.HasMorePages = False
                                             File.AppendAllText(logPath, $"{DateTime.Now}: PrintPage handler completed successfully{Environment.NewLine}")
                                         Catch ex As Exception
                                             File.AppendAllText(logPath, $"{DateTime.Now}: Exception in PrintPage: {ex.ToString()}{Environment.NewLine}")
                                             e.HasMorePages = False
                                         Finally
                                             finished = True
                                         End Try
                                     End Sub

            pd.Print()

            ' Wait briefly for job to finish
            Dim sw As New Stopwatch()
            sw.Start()
            While Not finished AndAlso sw.ElapsedMilliseconds < 7000
                Application.DoEvents()
                Threading.Thread.Sleep(50)
            End While
            sw.Stop()

            ' Wait for file to appear
            Dim attempts As Integer = 0
            While attempts < 25 AndAlso Not File.Exists(outputFilePath)
                Threading.Thread.Sleep(150)
                attempts += 1
            End While

            File.AppendAllText(logPath, $"{DateTime.Now}: Print finished. File exists? {File.Exists(outputFilePath)}{Environment.NewLine}")
            Return File.Exists(outputFilePath)
        Catch ex As Exception
            Try
                File.AppendAllText(logPath, $"{DateTime.Now}: Exception PrintInvoiceToPdf: {ex.ToString()}{Environment.NewLine}")
            Catch
            End Try
            Return False
        End Try
    End Function

    ' -------------------------
    ' DrawInvoicePage (updated: no vehicle image; include address/license/mileage/fuel)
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

        ' safe inset so nothing is drawn at edge
        Dim inset As Integer = 40
        Dim left As Integer = Math.Max(pageBounds.Left + inset, 0)
        Dim right As Integer = Math.Max(pageBounds.Right - inset, left + 100)
        Dim top As Integer = Math.Max(pageBounds.Top + inset, 0)
        Dim curY As Integer = top

        ' Header (Replace with your showroom info)
        g.DrawString("Your Car Showroom Name", headerFont, Brushes.Black, New RectangleF(left, curY, right - left, headerFont.Height))
        curY += CInt(headerFont.GetHeight(g)) + 4
        g.DrawString("Address line 1, City - PIN", smallFont, Brushes.Gray, New RectangleF(left, curY, right - left, smallFont.Height))
        curY += CInt(smallFont.GetHeight(g)) + 2
        g.DrawString("Phone: +91-XXXXXXXXXX | Email: showroom@example.com", smallFont, Brushes.Gray, New RectangleF(left, curY, right - left, smallFont.Height))
        curY += CInt(smallFont.GetHeight(g)) + 10

        ' Invoice metadata on right
        Dim metaWidth As Integer = 240
        Dim metaX As Integer = Math.Max(right - metaWidth, left + 100)
        g.DrawString("INVOICE", New Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, New RectangleF(metaX, top + 8, metaWidth, 30))
        g.DrawString("Date: " & invoiceDate.ToString("dd-MMM-yyyy"), normalFont, Brushes.Black, New RectangleF(metaX, top + 32, metaWidth, normalFont.Height))
        g.DrawString("Invoice #: " & GenerateInvoiceNumber(vehicleId, invoiceDate), normalFont, Brushes.Black, New RectangleF(metaX, top + 52, metaWidth, normalFont.Height))

        ' Separator
        g.DrawLine(Pens.LightGray, left, curY, right, curY)
        curY += 10

        ' Customer block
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

        ' Vehicle details header
        curY += 4
        g.DrawString("Vehicle Details", boldFont, Brushes.Black, left, curY)
        curY += CInt(boldFont.GetHeight(g)) + 6

        ' Table-like layout for description / id / price / mileage / fuel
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

        ' Additional vehicle specs (mileage, fuel type)
        If Not String.IsNullOrWhiteSpace(mileage) Or Not String.IsNullOrWhiteSpace(fuelType) Then
            g.DrawString("Specifications:", boldFont, Brushes.Black, left, curY)
            curY += CInt(boldFont.GetHeight(g)) + 4
            Dim specX As Integer = left + 6
            If Not String.IsNullOrWhiteSpace(mileage) Then
                g.DrawString("Mileage: " & mileage, normalFont, Brushes.Black, specX, curY)
                curY += CInt(normalFont.GetHeight(g)) + 4
            End If
            If Not String.IsNullOrWhiteSpace(fuelType) Then
                g.DrawString("Fuel Type: " & fuelType, normalFont, Brushes.Black, specX, curY)
                curY += CInt(normalFont.GetHeight(g)) + 6
            End If
            curY += 6
        End If

        ' Pricing summary (right aligned)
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

        ' Payment status and footer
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
            Return amount.ToString("N2")
        End Try
    End Function

End Class
