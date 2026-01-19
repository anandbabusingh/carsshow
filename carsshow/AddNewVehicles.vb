Imports System.Data.OleDb
Imports System.IO
Imports System.Drawing

Public Class AddNewVehicles

    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    ' Mode: Add (default) or Update (after searching)
    Private isUpdateMode As Boolean = False

    ' When a record loaded for update, keep originals
    Private originalVehicleID As Integer = 0
    Private originalStatus As String = String.Empty
    Private originalImageBytes As Byte() = Nothing

    Private Sub AddNewVehicles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtVehicleID.ReadOnly = True
        picVehicle.SizeMode = PictureBoxSizeMode.Zoom

        ' Start in Add mode
        SetModeToAdd()

        ' Wire search handlers if not wired in designer
        AddHandler btnSearch.Click, AddressOf BtnSearch_Click
        AddHandler txtSearch.KeyDown, AddressOf TxtSearch_KeyDown
    End Sub

    ' -------------------------
    ' Search / Load
    ' -------------------------
    Private Sub BtnSearch_Click(sender As Object, e As EventArgs)
        Dim q = If(txtSearch.Text, "").Trim()
        SearchAndLoad(q)
    End Sub

    Private Sub TxtSearch_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Dim q = If(txtSearch.Text, "").Trim()
            SearchAndLoad(q)
        End If
    End Sub

    Private Sub SearchAndLoad(term As String)
        If String.IsNullOrWhiteSpace(term) Then
            MessageBox.Show("Enter Vehicle ID or Brand/Model to search.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtSearch.Focus()
            Return
        End If

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim cmd As New OleDbCommand()
                cmd.Connection = conn

                Dim id As Integer
                If Integer.TryParse(term, id) Then
                    cmd.CommandText = "SELECT TOP 1 * FROM vehicles WHERE vehicleID = @id OR brandmodel LIKE @brand ORDER BY vehicleID"
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.Parameters.AddWithValue("@brand", "%" & term & "%")
                Else
                    cmd.CommandText = "SELECT TOP 1 * FROM vehicles WHERE brandmodel LIKE @brand ORDER BY vehicleID"
                    cmd.Parameters.AddWithValue("@brand", "%" & term & "%")
                End If

                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        LoadRecordIntoForm(reader)
                        SetModeToUpdate()
                    Else
                        MessageBox.Show("No matching vehicle found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Search error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetModeToUpdate()
        isUpdateMode = True
        txtVehicleID.ReadOnly = True
        btnBrowse.Enabled = False       ' image cannot be changed in update mode
        btnAdd.Enabled = False
        btnUpdate.Enabled = True
    End Sub

    Private Sub SetModeToAdd()
        isUpdateMode = False
        txtVehicleID.ReadOnly = True
        btnBrowse.Enabled = True
        btnAdd.Enabled = True
        btnUpdate.Enabled = False
        txtVehicleID.Text = GenerateUniqueVehicleID().ToString()
        txtSearch.Clear()
    End Sub

    ' -------------------------
    ' Load one record into form fields (reader is at a valid row)
    ' -------------------------
    Private Sub LoadRecordIntoForm(rdr As OleDbDataReader)
        Try
            originalImageBytes = Nothing
            originalStatus = String.Empty
            originalVehicleID = 0

            If Not IsDBNull(rdr("vehicleID")) Then
                originalVehicleID = Convert.ToInt32(rdr("vehicleID"))
                txtVehicleID.Text = originalVehicleID.ToString()
            Else
                txtVehicleID.Clear()
            End If

            txtBrandModel.Text = If(IsDBNull(rdr("brandmodel")), "", rdr("brandmodel").ToString())
            If Not IsDBNull(rdr("manufacture")) Then
                dtpManufacture.Value = Convert.ToDateTime(rdr("manufacture"))
            Else
                dtpManufacture.Value = Date.Now
            End If
            txtColour.Text = If(IsDBNull(rdr("colour")), "", rdr("colour").ToString())

            If Not IsDBNull(rdr("vehicleprice")) Then
                txtPrice.Text = Convert.ToDecimal(rdr("vehicleprice")).ToString("0.##")
            Else
                txtPrice.Text = ""
            End If

            txtMileage.Text = If(IsDBNull(rdr("mileage")), "", rdr("mileage").ToString())

            cmbFuelType.SelectedIndex = -1
            cmbVehicleType.SelectedIndex = -1
            cmbStatus.SelectedIndex = -1

            If Not IsDBNull(rdr("fueltype")) Then
                Try : cmbFuelType.SelectedItem = rdr("fueltype").ToString() : Catch : End Try
            End If
            If Not IsDBNull(rdr("vehicletype")) Then
                Try : cmbVehicleType.SelectedItem = rdr("vehicletype").ToString() : Catch : End Try
            End If
            If Not IsDBNull(rdr("vehiclestatus")) Then
                originalStatus = rdr("vehiclestatus").ToString()
                Try : cmbStatus.SelectedItem = originalStatus : Catch : End Try
            End If

            ' Read image safely: raw can be Byte(), String (path), or an OLE blob needing GetBytes
            If Not IsDBNull(rdr("vehicleimage")) Then
                Try
                    Dim raw As Object = rdr("vehicleimage")
                    Dim bytes As Byte() = Nothing

                    If TypeOf raw Is Byte() Then
                        bytes = DirectCast(raw, Byte())
                    ElseIf TypeOf raw Is String Then
                        Dim path As String = raw.ToString()
                        If File.Exists(path) Then
                            ' correct usage: File.ReadAllBytes(path)
                            bytes = File.ReadAllBytes(path)
                        End If
                    Else
                        ' fallback: use GetBytes to extract blob
                        Dim ord As Integer = rdr.GetOrdinal("vehicleimage")
                        Dim len As Long = rdr.GetBytes(ord, 0, Nothing, 0, 0)
                        If len > 0 Then
                            bytes = New Byte(len - 1) {}
                            rdr.GetBytes(ord, 0, bytes, 0, CInt(len))
                        End If
                    End If

                    If bytes IsNot Nothing AndAlso bytes.Length > 0 Then
                        originalImageBytes = bytes
                        Dim img As Image = RobustImageFromBytes(bytes)
                        If img IsNot Nothing Then
                            If picVehicle.Image IsNot Nothing Then
                                Try : picVehicle.Image.Dispose() : Catch : End Try
                                picVehicle.Image = Nothing
                            End If
                            picVehicle.Image = New Bitmap(img)
                        End If
                    Else
                        If picVehicle.Image IsNot Nothing Then
                            Try : picVehicle.Image.Dispose() : Catch : End Try
                        End If
                        picVehicle.Image = Nothing
                    End If
                Catch
                    originalImageBytes = Nothing
                    If picVehicle.Image IsNot Nothing Then
                        Try : picVehicle.Image.Dispose() : Catch : End Try
                    End If
                    picVehicle.Image = Nothing
                End Try
            Else
                If picVehicle.Image IsNot Nothing Then
                    Try : picVehicle.Image.Dispose() : Catch : End Try
                End If
                picVehicle.Image = Nothing
            End If

        Catch ex As Exception
            MessageBox.Show("Load error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Browse image (Add mode only)
    ' -------------------------
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        If isUpdateMode Then Return ' disabled in update mode

        Try
            OpenFileDialog1.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif"
            OpenFileDialog1.Title = "Select Vehicle Image"
            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
                Dim selectedFile = OpenFileDialog1.FileName

                ' Dispose previous image if present to avoid memory leak
                If picVehicle.Image IsNot Nothing Then
                    Try
                        picVehicle.Image.Dispose()
                    Catch
                        ' ignore disposal errors
                    End Try
                    picVehicle.Image = Nothing
                End If

                ' Read file into memory to avoid locking the file on disk
                Dim bytes() As Byte = File.ReadAllBytes(selectedFile)
                Using ms As New MemoryStream(bytes)
                    Dim img As Image = Image.FromStream(ms)
                    ' Clone the image to decouple from the stream
                    Dim clone As Image = New Bitmap(img)
                    picVehicle.Image = clone
                End Using

                ' Ensure proper scaling
                picVehicle.SizeMode = PictureBoxSizeMode.Zoom

                ' Save the selected file path in Tag (useful when saving to DB)
                picVehicle.Tag = selectedFile
            End If
        Catch ex As Exception
            MessageBox.Show("Could not load image: " & ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Pick color (color dialog)
    ' -------------------------
    Private Sub btnPickColor_Click(sender As Object, e As EventArgs) Handles btnPickColor.Click
        If ColorDialog1.ShowDialog() = DialogResult.OK Then
            Dim col = ColorDialog1.Color
            If col.IsNamedColor Then
                txtColour.Text = col.Name
            Else
                txtColour.Text = $"#{col.R:X2}{col.G:X2}{col.B:X2}"
            End If
        End If
    End Sub

    ' -------------------------
    ' Add new record
    ' -------------------------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' Validation
        If String.IsNullOrWhiteSpace(txtBrandModel.Text) Then
            MessageBox.Show("Enter Brand/Model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBrandModel.Focus()
            Return
        End If

        Dim vehicleID As Integer
        If Not Integer.TryParse(txtVehicleID.Text.Trim(), vehicleID) Then
            vehicleID = GenerateUniqueVehicleID()
            txtVehicleID.Text = vehicleID.ToString()
        End If

        Dim priceDecimal As Decimal = 0D
        If Not String.IsNullOrWhiteSpace(txtPrice.Text) Then
            If Not Decimal.TryParse(txtPrice.Text.Trim(), priceDecimal) Then
                MessageBox.Show("Enter valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPrice.Focus()
                Return
            End If
        End If

        Dim mileageStr = txtMileage.Text.Trim()
        Dim fuelObj As Object = If(cmbFuelType.SelectedIndex = -1, DBNull.Value, cmbFuelType.SelectedItem.ToString())
        Dim vtypeObj As Object = If(cmbVehicleType.SelectedIndex = -1, DBNull.Value, cmbVehicleType.SelectedItem.ToString())
        Dim statusObj As Object = If(cmbStatus.SelectedIndex = -1, DBNull.Value, cmbStatus.SelectedItem.ToString())

        ' prepare image bytes
        Dim imageBytesObj As Object = DBNull.Value
        Try
            If Not String.IsNullOrEmpty(picVehicle.AccessibleDescription) Then
                Dim b = Convert.FromBase64String(picVehicle.AccessibleDescription)
                If b.Length > 0 Then imageBytesObj = b
            ElseIf picVehicle.Image IsNot Nothing Then
                Using ms As New MemoryStream()
                    picVehicle.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                    imageBytesObj = ms.ToArray()
                End Using
            End If
        Catch
            imageBytesObj = DBNull.Value
        End Try

        ' Insert into DB
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql = "INSERT INTO vehicles (vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus, vehicleimage) VALUES (@id, @brand, @manufacture, @colour, @price, @mileage, @fuel, @vtype, @status, @image)"
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", vehicleID)
                    cmd.Parameters.AddWithValue("@brand", txtBrandModel.Text.Trim())
                    cmd.Parameters.AddWithValue("@manufacture", dtpManufacture.Value.Date)

                    If String.IsNullOrWhiteSpace(txtColour.Text) Then
                        cmd.Parameters.AddWithValue("@colour", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@colour", txtColour.Text.Trim())
                    End If

                    If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                        cmd.Parameters.AddWithValue("@price", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@price", priceDecimal)
                    End If

                    If String.IsNullOrWhiteSpace(mileageStr) Then
                        cmd.Parameters.AddWithValue("@mileage", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@mileage", mileageStr)
                    End If

                    cmd.Parameters.AddWithValue("@fuel", If(fuelObj Is DBNull.Value, DBNull.Value, fuelObj))
                    cmd.Parameters.AddWithValue("@vtype", If(vtypeObj Is DBNull.Value, DBNull.Value, vtypeObj))
                    cmd.Parameters.AddWithValue("@status", If(statusObj Is DBNull.Value, DBNull.Value, statusObj))

                    If imageBytesObj Is DBNull.Value Then
                        cmd.Parameters.AddWithValue("@image", DBNull.Value)
                    Else
                        Dim p = cmd.Parameters.Add("@image", OleDbType.Binary)
                        p.Value = imageBytesObj
                    End If

                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Vehicle added. ID: " & vehicleID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearFields(keepID:=True)
                        txtVehicleID.Text = GenerateUniqueVehicleID().ToString()
                    Else
                        MessageBox.Show("Insert failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("DB insert error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Update existing record. If original was "Sold" and user changed to "Available",
    ' keep original row's status unchanged and INSERT a new row with new ID + selected status.
    ' -------------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not isUpdateMode Then
            MessageBox.Show("No loaded record to update. Search and load a vehicle first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If originalVehicleID = 0 Then
            MessageBox.Show("Invalid original vehicle id.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtBrandModel.Text) Then
            MessageBox.Show("Enter Brand/Model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBrandModel.Focus()
            Return
        End If

        Dim priceDecimal As Decimal = 0D
        If Not String.IsNullOrWhiteSpace(txtPrice.Text) Then
            If Not Decimal.TryParse(txtPrice.Text.Trim(), priceDecimal) Then
                MessageBox.Show("Enter valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPrice.Focus()
                Return
            End If
        End If

        Dim mileageStr = txtMileage.Text.Trim()
        Dim fuelObj As Object = If(cmbFuelType.SelectedIndex = -1, DBNull.Value, cmbFuelType.SelectedItem.ToString())
        Dim vtypeObj As Object = If(cmbVehicleType.SelectedIndex = -1, DBNull.Value, cmbVehicleType.SelectedItem.ToString())
        Dim statusObj As Object = If(cmbStatus.SelectedIndex = -1, DBNull.Value, cmbStatus.SelectedItem.ToString())

        Dim origStatusLower = If(originalStatus, "").ToLowerInvariant()
        Dim newStatusLower = If(statusObj Is DBNull.Value, "", statusObj.ToString().ToLowerInvariant())
        Dim isSoldToAvailable As Boolean = (origStatusLower = "sold" AndAlso newStatusLower = "available")

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Update original (do not change vehicleimage or vehicleID)
                Dim updateSql As String
                If isSoldToAvailable Then
                    ' do not change vehiclestatus of original row
                    updateSql = "UPDATE vehicles SET brandmodel=@brand, manufacture=@manufacture, colour=@colour, vehicleprice=@price, mileage=@mileage, fueltype=@fuel, vehicletype=@vtype WHERE vehicleID=@vehicleid"
                Else
                    updateSql = "UPDATE vehicles SET brandmodel=@brand, manufacture=@manufacture, colour=@colour, vehicleprice=@price, mileage=@mileage, fueltype=@fuel, vehicletype=@vtype, vehiclestatus=@status WHERE vehicleID=@vehicleid"
                End If

                Using cmd As New OleDbCommand(updateSql, conn)
                    cmd.Parameters.AddWithValue("@brand", txtBrandModel.Text.Trim())
                    cmd.Parameters.AddWithValue("@manufacture", dtpManufacture.Value.Date)

                    If String.IsNullOrWhiteSpace(txtColour.Text) Then
                        cmd.Parameters.AddWithValue("@colour", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@colour", txtColour.Text.Trim())
                    End If

                    If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                        cmd.Parameters.AddWithValue("@price", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@price", priceDecimal)
                    End If

                    If String.IsNullOrWhiteSpace(mileageStr) Then
                        cmd.Parameters.AddWithValue("@mileage", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@mileage", mileageStr)
                    End If

                    cmd.Parameters.AddWithValue("@fuel", If(fuelObj Is DBNull.Value, DBNull.Value, fuelObj))
                    cmd.Parameters.AddWithValue("@vtype", If(vtypeObj Is DBNull.Value, DBNull.Value, vtypeObj))

                    If Not isSoldToAvailable Then
                        cmd.Parameters.AddWithValue("@status", If(statusObj Is DBNull.Value, DBNull.Value, statusObj))
                    End If

                    cmd.Parameters.AddWithValue("@vehicleid", originalVehicleID)

                    Dim rows = cmd.ExecuteNonQuery()
                    If rows = 0 Then
                        MessageBox.Show("Update affected 0 rows.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using

                ' If Sold->Available then INSERT new row with new ID + selected status and original image bytes
                If isSoldToAvailable Then
                    Dim newID = GenerateUniqueVehicleID()
                    Dim insertSql = "INSERT INTO vehicles (vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus, vehicleimage) VALUES (@id, @brand, @manufacture, @colour, @price, @mileage, @fuel, @vtype, @status, @image)"
                    Using insertCmd As New OleDbCommand(insertSql, conn)
                        insertCmd.Parameters.AddWithValue("@id", newID)
                        insertCmd.Parameters.AddWithValue("@brand", txtBrandModel.Text.Trim())
                        insertCmd.Parameters.AddWithValue("@manufacture", dtpManufacture.Value.Date)

                        If String.IsNullOrWhiteSpace(txtColour.Text) Then
                            insertCmd.Parameters.AddWithValue("@colour", DBNull.Value)
                        Else
                            insertCmd.Parameters.AddWithValue("@colour", txtColour.Text.Trim())
                        End If

                        If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                            insertCmd.Parameters.AddWithValue("@price", DBNull.Value)
                        Else
                            insertCmd.Parameters.AddWithValue("@price", priceDecimal)
                        End If

                        If String.IsNullOrWhiteSpace(mileageStr) Then
                            insertCmd.Parameters.AddWithValue("@mileage", DBNull.Value)
                        Else
                            insertCmd.Parameters.AddWithValue("@mileage", mileageStr)
                        End If

                        insertCmd.Parameters.AddWithValue("@fuel", If(fuelObj Is DBNull.Value, DBNull.Value, fuelObj))
                        insertCmd.Parameters.AddWithValue("@vtype", If(vtypeObj Is DBNull.Value, DBNull.Value, vtypeObj))
                        insertCmd.Parameters.AddWithValue("@status", If(statusObj Is DBNull.Value, DBNull.Value, statusObj))

                        If originalImageBytes IsNot Nothing AndAlso originalImageBytes.Length > 0 Then
                            Dim p = insertCmd.Parameters.Add("@image", OleDbType.Binary)
                            p.Value = originalImageBytes
                        Else
                            insertCmd.Parameters.AddWithValue("@image", DBNull.Value)
                        End If

                        Dim ins = insertCmd.ExecuteNonQuery()
                        If ins > 0 Then
                            MessageBox.Show("New vehicle created with ID: " & newID.ToString(), "Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("Failed to insert new vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                Else
                    MessageBox.Show("Vehicle updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ' After update, go back to Add mode and clear fields
                SetModeToAdd()
                ClearFields(keepID:=False)
            End Using
        Catch ex As Exception
            MessageBox.Show("Update error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------
    ' Clear form
    ' -------------------------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields(keepID:=False)
        SetModeToAdd()
    End Sub

    Private Sub ClearFields(Optional keepID As Boolean = False)
        If Not keepID Then txtVehicleID.Clear()
        txtBrandModel.Clear()
        txtColour.Clear()
        txtPrice.Clear()
        txtMileage.Clear()
        cmbFuelType.SelectedIndex = -1
        cmbVehicleType.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        dtpManufacture.Value = Date.Now

        originalVehicleID = 0
        originalStatus = String.Empty
        originalImageBytes = Nothing

        If picVehicle.Image IsNot Nothing Then
            Try : picVehicle.Image.Dispose() : Catch : End Try
            picVehicle.Image = Nothing
        End If

        picVehicle.AccessibleDescription = Nothing
        picVehicle.Tag = Nothing
    End Sub

    ' -------------------------
    ' Utility: Generate a unique 5-6 digit vehicleID
    ' -------------------------
    Private Function GenerateUniqueVehicleID() As Integer
        Dim rand As New Random()
        Dim candidate As Integer

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Do
                    candidate = rand.Next(10000, 1000000)
                    Using cmd As New OleDbCommand("SELECT COUNT(*) FROM vehicles WHERE vehicleID=@id", conn)
                        cmd.Parameters.AddWithValue("@id", candidate)
                        Dim obj = cmd.ExecuteScalar()
                        Dim cnt = If(obj Is Nothing OrElse Convert.IsDBNull(obj), 0, Convert.ToInt32(obj))
                        If cnt = 0 Then Exit Do
                    End Using
                Loop
            End Using
        Catch
            candidate = rand.Next(10000, 1000000)
        End Try

        Return candidate
    End Function

    ' -------------------------
    ' Robust image loader: try direct, then signature search, then OLE offsets
    ' -------------------------
    Private Function RobustImageFromBytes(data As Byte()) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing
        Try
            Using ms As New MemoryStream(data)
                Return New Bitmap(Image.FromStream(ms))
            End Using
        Catch
        End Try

        ' try common signatures
        Dim signatures = New List(Of Byte()) From {
            New Byte() {&HFF, &HD8, &HFF},        ' JPEG
            New Byte() {&H89, &H50, &H4E, &H47},  ' PNG
            New Byte() {&H42, &H4D},              ' BMP
            New Byte() {&H47, &H49, &H46, &H38}   ' GIF
        }
        For Each sig In signatures
            Dim idx = IndexOfSequence(data, sig)
            If idx >= 0 Then
                Try
                    Dim imageBytes(data.Length - idx - 1) As Byte
                    Array.Copy(data, idx, imageBytes, 0, imageBytes.Length)
                    Using ms2 As New MemoryStream(imageBytes)
                        Return New Bitmap(Image.FromStream(ms2))
                    End Using
                Catch
                End Try
            End If
        Next

        ' try typical OLE header offsets
        For Each offset In New Integer() {78, 100, 128}
            If data.Length > offset Then
                Try
                    Dim imageBytes2(data.Length - offset - 1) As Byte
                    Array.Copy(data, offset, imageBytes2, 0, imageBytes2.Length)
                    Using ms3 As New MemoryStream(imageBytes2)
                        Return New Bitmap(Image.FromStream(ms3))
                    End Using
                Catch
                End Try
            End If
        Next

        Return Nothing
    End Function

    Private Function IndexOfSequence(source As Byte(), pattern As Byte()) As Integer
        If source Is Nothing OrElse pattern Is Nothing OrElse source.Length = 0 OrElse pattern.Length = 0 Then Return -1
        For i As Integer = 0 To source.Length - pattern.Length
            Dim matched As Boolean = True
            For j As Integer = 0 To pattern.Length - 1
                If source(i + j) <> pattern(j) Then
                    matched = False
                    Exit For
                End If
            Next
            If matched Then Return i
        Next
        Return -1
    End Function

End Class
