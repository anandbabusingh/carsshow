Imports System.Data.OleDb
Imports System.IO
Imports System.Drawing

Public Class UpdateVehicle

    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    ' Keep original values to detect "sold -> available" transition and hold original image bytes
    Private originalStatus As String = String.Empty
    Private originalImageBytes As Byte() = Nothing
    Private originalVehicleID As Integer = 0

    Private Sub UpdateVehicle_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtVehicleID.ReadOnly = True                 ' ID cannot be edited
        picVehicle.SizeMode = PictureBoxSizeMode.Zoom

        ' disable Browse because image cannot be changed in Update form (if exists)
        If Me.Controls.ContainsKey("btnBrowse") Then
            Try
                CType(Me.Controls("btnBrowse"), Control).Enabled = False
            Catch
            End Try
        End If

        ' Wire search handlers if not already wired in designer
        AddHandler txtSearch.KeyDown, AddressOf TxtSearch_KeyDown
        AddHandler btnSearch.Click, AddressOf BtnSearch_Click

        ClearFields(keepID:=False)
    End Sub

    ' -------- Search logic ----------
    Private Sub BtnSearch_Click(sender As Object, e As EventArgs)
        SearchAndFill(txtSearch.Text)
    End Sub

    Private Sub TxtSearch_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SearchAndFill(txtSearch.Text)
        End If
    End Sub

    Private Sub SearchAndFill(term As String)
        Dim q As String = If(term, "").Trim()
        If String.IsNullOrWhiteSpace(q) Then
            MessageBox.Show("Please enter Vehicle ID or Brand/Model to search.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtSearch.Focus()
            Return
        End If

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String
                Dim cmd As New OleDbCommand()
                cmd.Connection = conn

                Dim id As Integer
                If Integer.TryParse(q, id) Then
                    ' numeric search: prefer exact ID but also allow brand match
                    sql = "SELECT TOP 1 * FROM vehicles WHERE vehicleID = @id OR brandmodel LIKE @brand ORDER BY vehicleID"
                    cmd.CommandText = sql
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.Parameters.AddWithValue("@brand", "%" & q & "%")
                Else
                    sql = "SELECT TOP 1 * FROM vehicles WHERE brandmodel LIKE @brand ORDER BY vehicleID"
                    cmd.CommandText = sql
                    cmd.Parameters.AddWithValue("@brand", "%" & q & "%")
                End If

                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        FillFormFromReader(reader)
                    Else
                        MessageBox.Show("No vehicle found matching: " & q, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearFields(keepID:=False)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error searching vehicles: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Fill form controls from a data reader (one record already read)
    Private Sub FillFormFromReader(reader As OleDbDataReader)
        Try
            ' vehicleID (readonly)
            If Not IsDBNull(reader("vehicleID")) Then
                originalVehicleID = Convert.ToInt32(reader("vehicleID"))
                txtVehicleID.Text = originalVehicleID.ToString()
            Else
                originalVehicleID = 0
                txtVehicleID.Text = ""
            End If

            txtBrandModel.Text = If(IsDBNull(reader("brandmodel")), "", reader("brandmodel").ToString())
            If Not IsDBNull(reader("manufacture")) Then
                dtpManufacture.Value = Convert.ToDateTime(reader("manufacture"))
            Else
                dtpManufacture.Value = Date.Now
            End If
            txtColour.Text = If(IsDBNull(reader("colour")), "", reader("colour").ToString())

            If Not IsDBNull(reader("vehicleprice")) Then
                txtPrice.Text = Convert.ToDecimal(reader("vehicleprice")).ToString("0.##")
            Else
                txtPrice.Text = ""
            End If

            txtMileage.Text = If(IsDBNull(reader("mileage")), "", reader("mileage").ToString())

            ' set combo boxes safely (attempt to set SelectedItem)
            cmbFuelType.SelectedIndex = -1
            cmbVehicleType.SelectedIndex = -1
            cmbStatus.SelectedIndex = -1
            If Not IsDBNull(reader("fueltype")) Then
                Dim f = reader("fueltype").ToString()
                Try : cmbFuelType.SelectedItem = f : Catch : End Try
            End If
            If Not IsDBNull(reader("vehicletype")) Then
                Dim vt = reader("vehicletype").ToString()
                Try : cmbVehicleType.SelectedItem = vt : Catch : End Try
            End If
            If Not IsDBNull(reader("vehiclestatus")) Then
                Dim st = reader("vehiclestatus").ToString()
                Try : cmbStatus.SelectedItem = st : Catch : End Try
                originalStatus = st
            Else
                originalStatus = String.Empty
            End If

            ' Load and store image bytes
            originalImageBytes = Nothing
            picVehicle.Image = Nothing
            If Not IsDBNull(reader("vehicleimage")) Then
                Try
                    Dim raw As Object = reader("vehicleimage")
                    Dim bytes As Byte() = Nothing

                    If TypeOf raw Is Byte() Then
                        bytes = DirectCast(raw, Byte())
                    ElseIf TypeOf raw Is String Then
                        Dim path As String = raw.ToString()
                        If File.Exists(path) Then bytes = File.ReadAllBytes(path)
                    Else
                        ' fallback: GetBytes
                        Dim ord As Integer = reader.GetOrdinal("vehicleimage")
                        Dim len As Long = reader.GetBytes(ord, 0, Nothing, 0, 0)
                        If len > 0 Then
                            bytes = New Byte(len - 1) {}
                            reader.GetBytes(ord, 0, bytes, 0, CInt(len))
                        End If
                    End If

                    If bytes IsNot Nothing AndAlso bytes.Length > 0 Then
                        originalImageBytes = bytes
                        Dim img As Image = RobustImageFromBytes(bytes)
                        If img IsNot Nothing Then
                            If picVehicle.Image IsNot Nothing Then
                                Try : picVehicle.Image.Dispose() : Catch : End Try
                            End If
                            picVehicle.Image = New Bitmap(img)
                        End If
                    End If
                Catch
                    originalImageBytes = Nothing
                    picVehicle.Image = Nothing
                End Try
            End If

            ' make sure ID and image cannot be changed
            txtVehicleID.ReadOnly = True
            If Me.Controls.ContainsKey("btnBrowse") Then
                CType(Me.Controls("btnBrowse"), Control).Enabled = False
            End If

        Catch ex As Exception
            MessageBox.Show("Error filling form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ----------- Generate Unique Vehicle ID (5-6 digits) ------------
    Private Function GenerateUniqueVehicleID() As Integer
        Dim rand As New Random()
        Dim candidate As Integer

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Do
                    candidate = rand.Next(10000, 1000000) ' 5-6 digit range
                    Dim checkSql As String = "SELECT COUNT(*) FROM vehicles WHERE vehicleID = @vehicleid"
                    Using cmd As New OleDbCommand(checkSql, conn)
                        cmd.Parameters.AddWithValue("@vehicleid", candidate)
                        Dim obj = cmd.ExecuteScalar()
                        Dim count As Integer = If(obj Is Nothing OrElse Convert.IsDBNull(obj), 0, Convert.ToInt32(obj))
                        If count = 0 Then Exit Do
                    End Using
                Loop
            End Using
        Catch
            ' on error, fallback to random without DB check (unlikely)
            candidate = rand.Next(10000, 1000000)
        End Try

        Return candidate
    End Function

    ' ----------- Update button ------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Require an ID loaded
        If String.IsNullOrWhiteSpace(txtVehicleID.Text) Then
            MessageBox.Show("No vehicle selected to update. Search and select a vehicle first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim vehicleID As Integer
        If Not Integer.TryParse(txtVehicleID.Text.Trim(), vehicleID) Then
            MessageBox.Show("Invalid Vehicle ID.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate brand/model
        If String.IsNullOrWhiteSpace(txtBrandModel.Text) Then
            MessageBox.Show("Please enter brand/model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBrandModel.Focus()
            Return
        End If

        ' Validate price if present
        Dim priceDecimal As Decimal = 0D
        If Not String.IsNullOrWhiteSpace(txtPrice.Text) Then
            If Not Decimal.TryParse(txtPrice.Text.Trim(), priceDecimal) Then
                MessageBox.Show("Enter a valid price (numbers only).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPrice.Focus()
                Return
            End If
        End If

        Dim mileageStr As String = txtMileage.Text.Trim()
        Dim fuelType As Object = If(cmbFuelType.SelectedIndex = -1, DBNull.Value, cmbFuelType.SelectedItem.ToString())
        Dim vehicleType As Object = If(cmbVehicleType.SelectedIndex = -1, DBNull.Value, cmbVehicleType.SelectedItem.ToString())
        Dim status As Object = If(cmbStatus.SelectedIndex = -1, DBNull.Value, cmbStatus.SelectedItem.ToString())

        Dim newStatusLower As String = If(status Is DBNull.Value, "", status.ToString().ToLowerInvariant())
        Dim originalStatusLower As String = If(originalStatus, "").ToLowerInvariant()

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Update existing record (DO NOT change vehicleID or vehicleimage)
                Dim updateSql As String = "UPDATE vehicles SET brandmodel=@brand, manufacture=@manufacture, colour=@colour, vehicleprice=@price, mileage=@mileage, fueltype=@fuel, vehicletype=@vtype, vehiclestatus=@status WHERE vehicleID=@vehicleid"

                Using cmd As New OleDbCommand(updateSql, conn)
                    ' Parameter order for OleDb matters — match order used in command text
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
                    cmd.Parameters.AddWithValue("@fuel", If(fuelType Is DBNull.Value, DBNull.Value, fuelType))
                    cmd.Parameters.AddWithValue("@vtype", If(vehicleType Is DBNull.Value, DBNull.Value, vehicleType))
                    cmd.Parameters.AddWithValue("@status", If(status Is DBNull.Value, DBNull.Value, status))
                    cmd.Parameters.AddWithValue("@vehicleid", vehicleID)

                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        ' Success updating existing record
                        MessageBox.Show("Vehicle updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Update failed — vehicle not found or no changes made.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using

                ' ----------------------------
                ' If original was "sold" and now changed to "available" -> insert a new vehicle record with a new ID
                ' ----------------------------
                If originalStatusLower = "sold" AndAlso newStatusLower = "available" Then
                    Try
                        Dim newID As Integer = GenerateUniqueVehicleID()

                        Dim insertSql As String = "INSERT INTO vehicles (vehicleID, brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus, vehicleimage) VALUES (@newid, @brand, @manufacture, @colour, @price, @mileage, @fuel, @vtype, @status, @image)"

                        Using insertCmd As New OleDbCommand(insertSql, conn)
                            ' Order matters for OleDb parameters - match the SQL above
                            insertCmd.Parameters.AddWithValue("@newid", newID)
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
                            insertCmd.Parameters.AddWithValue("@fuel", If(fuelType Is DBNull.Value, DBNull.Value, fuelType))
                            insertCmd.Parameters.AddWithValue("@vtype", If(vehicleType Is DBNull.Value, DBNull.Value, vehicleType))
                            insertCmd.Parameters.AddWithValue("@status", If(status Is DBNull.Value, DBNull.Value, status))

                            ' image: use originalImageBytes if available
                            If originalImageBytes IsNot Nothing AndAlso originalImageBytes.Length > 0 Then
                                Dim p = insertCmd.Parameters.Add("@image", OleDbType.Binary)
                                p.Value = originalImageBytes
                            Else
                                insertCmd.Parameters.AddWithValue("@image", DBNull.Value)
                            End If

                            Dim insRows As Integer = insertCmd.ExecuteNonQuery()
                            If insRows > 0 Then
                                MessageBox.Show("Vehicle was previously sold and is now marked available." & vbCrLf & "A new vehicle entry has been created with ID: " & newID.ToString(), "New Vehicle Added", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                ' Optionally refresh originalStatus to new status or reset original variables
                                originalStatus = status.ToString()
                                originalVehicleID = vehicleID
                            Else
                                MessageBox.Show("Failed to insert new vehicle record for the sold->available transition.", "Insert Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End If
                        End Using
                    Catch ex As Exception
                        MessageBox.Show("Error inserting new vehicle entry: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating vehicle: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------- Clear button ----------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields(keepID:=False)
    End Sub

    Private Sub ClearFields(Optional keepID As Boolean = False)
        If Not keepID Then txtVehicleID.Clear()
        txtBrandModel.Clear()
        dtpManufacture.Value = Date.Now
        txtColour.Clear()
        txtPrice.Clear()
        txtMileage.Clear()
        cmbFuelType.SelectedIndex = -1
        cmbVehicleType.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1

        originalStatus = String.Empty
        originalImageBytes = Nothing
        originalVehicleID = 0

        If picVehicle.Image IsNot Nothing Then
            Try : picVehicle.Image.Dispose() : Catch : End Try
            picVehicle.Image = Nothing
        End If
    End Sub

    ' ---------------- Helper: robust OLE/byte[] -> Image conversion ----------------
    Private Function RobustImageFromBytes(data As Byte()) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing

        ' try direct load
        Try
            Using ms As New MemoryStream(data)
                Return New Bitmap(Image.FromStream(ms))
            End Using
        Catch
        End Try

        ' check common image signatures and try to extract image bytes
        Dim signatures = New List(Of Byte()) From {
            New Byte() {&HFF, &HD8, &HFF},           ' JPEG
            New Byte() {&H89, &H50, &H4E, &H47},     ' PNG
            New Byte() {&H42, &H4D},                 ' BMP
            New Byte() {&H47, &H49, &H46, &H38}      ' GIF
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

        ' try removing typical OLE header offsets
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
