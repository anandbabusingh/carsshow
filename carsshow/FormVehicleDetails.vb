Imports System.Data.OleDb
Imports System.IO
Imports System.Text

Public Class FormVehicleDetails

    Private ReadOnly vehicleID As Integer
    Private ReadOnly cachedImage As Image

    ' Event args & event for selection
    Public Class VehicleSelectedEventArgs
        Inherits EventArgs
        Public Property VehicleID As Integer
        Public Property BrandModel As String
        Public Property Price As Decimal
        Public Property Image As Image
        Public Property PaymentStatus As String
    End Class
    Public Event VehicleSelected As EventHandler(Of VehicleSelectedEventArgs)

    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    ' Constructor
    Public Sub New(id As Integer, cachedImg As Image)
        InitializeComponent()
        vehicleID = id
        If cachedImg IsNot Nothing Then cachedImage = New Bitmap(cachedImg) Else cachedImage = Nothing
    End Sub

    Private Sub FormVehicleDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Vehicle Details"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Width = 700
        Me.Height = 760
        PictureBoxDetail.SizeMode = PictureBoxSizeMode.Zoom

        EnsureActionButtonsExist()
        LoadVehicleDetails()
    End Sub

    ' Ensure Buy and Reserve buttons exist and attach exactly one handler each
    Private Sub EnsureActionButtonsExist()
        Try
            Dim btnBuy As Button = Nothing
            If Me.Controls.ContainsKey("btnBuyDetail") Then
                btnBuy = DirectCast(Me.Controls("btnBuyDetail"), Button)
            Else
                btnBuy = New Button With {
                    .Name = "btnBuyDetail",
                    .Text = "Buy",
                    .Width = 120,
                    .Height = 36,
                    .BackColor = Color.SteelBlue,
                    .ForeColor = Color.White,
                    .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
                }
                btnBuy.Location = New Point(20, Math.Max(20, Me.ClientSize.Height - 70))
                Me.Controls.Add(btnBuy)
            End If
            Try
                RemoveHandler btnBuy.Click, AddressOf BtnBuy_Click
            Catch
            End Try
            AddHandler btnBuy.Click, AddressOf BtnBuy_Click

            Dim btnReserve As Button = Nothing
            If Me.Controls.ContainsKey("btnReserveDetail") Then
                btnReserve = DirectCast(Me.Controls("btnReserveDetail"), Button)
            Else
                btnReserve = New Button With {
                    .Name = "btnReserveDetail",
                    .Text = "Reserve",
                    .Width = 120,
                    .Height = 36,
                    .BackColor = Color.DarkGreen,
                    .ForeColor = Color.White,
                    .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
                }
                btnReserve.Location = New Point(150, Math.Max(20, Me.ClientSize.Height - 70))
                Me.Controls.Add(btnReserve)
            End If
            Try
                RemoveHandler btnReserve.Click, AddressOf BtnReserve_Click
            Catch
            End Try
            AddHandler btnReserve.Click, AddressOf BtnReserve_Click
        Catch ex As Exception
            MessageBox.Show("Error creating/attaching action buttons: " & ex.Message, "UI Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' Load vehicle info and image
    Private Sub LoadVehicleDetails()
        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT brandmodel, manufacture, colour, vehicleprice, mileage, fueltype, vehicletype, vehiclestatus, vehicleimage FROM vehicles WHERE vehicleID = ?"
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("?", vehicleID)
                    Using rdr As OleDbDataReader = cmd.ExecuteReader()
                        If rdr.Read() Then
                            Dim brand = If(IsDBNull(rdr("brandmodel")), "Unknown", rdr("brandmodel").ToString())
                            Dim price = If(IsDBNull(rdr("vehicleprice")), 0D, Convert.ToDecimal(rdr("vehicleprice")))
                            Dim colour = If(IsDBNull(rdr("colour")), "N/A", rdr("colour").ToString())
                            Dim mileage = If(IsDBNull(rdr("mileage")), "N/A", rdr("mileage").ToString())
                            Dim fuel = If(IsDBNull(rdr("fueltype")), "N/A", rdr("fueltype").ToString())
                            Dim vtype = If(IsDBNull(rdr("vehicletype")), "N/A", rdr("vehicletype").ToString())
                            Dim status = If(IsDBNull(rdr("vehiclestatus")), "Available", rdr("vehiclestatus").ToString())
                            Dim manufacture = If(IsDBNull(rdr("manufacture")), DateTime.Now, CDate(rdr("manufacture")))

                            LblVehicleName.Text = brand
                            LblPrice.Text = "₹" & price.ToString("N2")

                            Dim desc As New StringBuilder()
                            desc.AppendLine("Vehicle ID: " & vehicleID)
                            desc.AppendLine("Brand/Model: " & brand)
                            desc.AppendLine("Type: " & vtype)
                            desc.AppendLine("Status: " & status)
                            desc.AppendLine("Manufacture: " & manufacture.ToShortDateString())
                            desc.AppendLine("Colour: " & colour)
                            desc.AppendLine("Mileage: " & mileage)
                            desc.AppendLine("Fuel: " & fuel)
                            TxtDescription.Text = desc.ToString()

                            ' load image: prefer cachedImage if provided
                            If cachedImage IsNot Nothing Then
                                SetPictureSafely(cachedImage)
                            Else
                                Dim img As Image = Nothing
                                If Not IsDBNull(rdr("vehicleimage")) Then
                                    Try
                                        Dim rawObj = rdr("vehicleimage")
                                        Dim bytes As Byte() = Nothing
                                        If TypeOf rawObj Is Byte() Then
                                            bytes = DirectCast(rawObj, Byte())
                                        ElseIf TypeOf rawObj Is String Then
                                            Dim path = rawObj.ToString()
                                            If File.Exists(path) Then bytes = File.ReadAllBytes(path)
                                        Else
                                            Dim ord = rdr.GetOrdinal("vehicleimage")
                                            Dim len = rdr.GetBytes(ord, 0, Nothing, 0, 0)
                                            If len > 0 Then
                                                bytes = New Byte(len - 1) {}
                                                rdr.GetBytes(ord, 0, bytes, 0, CInt(len))
                                            End If
                                        End If
                                        If bytes IsNot Nothing AndAlso bytes.Length > 0 Then img = RobustImageFromBytes(bytes)
                                    Catch
                                        img = Nothing
                                    End Try
                                End If
                                If img IsNot Nothing Then
                                    SetPictureSafely(img)
                                Else
                                    PictureBoxDetail.Image = CreatePlaceholder(PictureBoxDetail.Width, PictureBoxDetail.Height)
                                End If
                            End If
                        Else
                            MessageBox.Show("Vehicle not found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Me.Close()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading vehicle details: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Safely set picturebox image (dispose previous)
    Private Sub SetPictureSafely(img As Image)
        Try
            If PictureBoxDetail.Image IsNot Nothing Then
                PictureBoxDetail.Image.Dispose()
                PictureBoxDetail.Image = Nothing
            End If
            PictureBoxDetail.Image = New Bitmap(img)
        Catch
            PictureBoxDetail.Image = CreatePlaceholder(PictureBoxDetail.Width, PictureBoxDetail.Height)
        End Try
    End Sub

    ' Robust loader (tries direct, signatures, offsets)
    Private Function RobustImageFromBytes(data As Byte()) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing
        Try
            Using ms As New MemoryStream(data)
                Return New Bitmap(Image.FromStream(ms))
            End Using
        Catch
        End Try

        Dim sigs As New List(Of Byte()) From {
            New Byte() {&HFF, &HD8, &HFF},
            New Byte() {&H89, &H50, &H4E, &H47},
            New Byte() {&H42, &H4D},
            New Byte() {&H47, &H49, &H46, &H38}
        }

        For Each s In sigs
            Dim idx = IndexOfSequence(data, s)
            If idx >= 0 Then
                Try
                    Dim bytes2(data.Length - idx - 1) As Byte
                    Array.Copy(data, idx, bytes2, 0, bytes2.Length)
                    Using ms2 As New MemoryStream(bytes2)
                        Return New Bitmap(Image.FromStream(ms2))
                    End Using
                Catch
                End Try
            End If
        Next

        For Each offset In New Integer() {78, 100, 128}
            If data.Length > offset Then
                Try
                    Dim bytes3(data.Length - offset - 1) As Byte
                    Array.Copy(data, offset, bytes3, 0, bytes3.Length)
                    Using ms3 As New MemoryStream(bytes3)
                        Return New Bitmap(Image.FromStream(ms3))
                    End Using
                Catch
                End Try
            End If
        Next

        Return Nothing
    End Function

    Private Function IndexOfSequence(source As Byte(), pattern As Byte()) As Integer
        If source Is Nothing OrElse pattern Is Nothing Then Return -1
        For i = 0 To source.Length - pattern.Length
            Dim ok = True
            For j = 0 To pattern.Length - 1
                If source(i + j) <> pattern(j) Then ok = False : Exit For
            Next
            If ok Then Return i
        Next
        Return -1
    End Function

    Private Function CreatePlaceholder(w As Integer, h As Integer) As Bitmap
        If w <= 0 Then w = 400
        If h <= 0 Then h = 300
        Dim bmp As New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.LightGray)
            Using f As New Font("Segoe UI", Math.Max(10, w \ 30), FontStyle.Bold)
                Dim sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString("No Image Available", f, Brushes.DarkGray, New RectangleF(0, 0, w, h), sf)
            End Using
        End Using
        Return bmp
    End Function

    ' -------------------------
    ' Buy / Reserve handlers
    ' -------------------------
    Private Sub BtnBuy_Click(sender As Object, e As EventArgs)
        TriggerSelectionFromDetails("Paid")
    End Sub

    Private Sub BtnReserve_Click(sender As Object, e As EventArgs)
        TriggerSelectionFromDetails("Pending")
    End Sub

    ' Central routine invoked by both buttons
    Private Sub TriggerSelectionFromDetails(paymentStatus As String)
        Try
            Dim brand As String = LblVehicleName.Text
            Dim priceDecimal As Decimal = 0D
            Dim priceText As String = LblPrice.Text.Replace("₹", "").Trim()
            Decimal.TryParse(priceText, priceDecimal)

            Dim imgCopy As Image = Nothing
            If PictureBoxDetail.Image IsNot Nothing Then imgCopy = New Bitmap(PictureBoxDetail.Image)

            ' Raise event so catalog (or any other subscriber) may handle selection
            Dim args As New VehicleSelectedEventArgs With {
                .VehicleID = vehicleID,
                .BrandModel = brand,
                .Price = priceDecimal,
                .Image = If(imgCopy IsNot Nothing, New Bitmap(imgCopy), Nothing),
                .PaymentStatus = paymentStatus
            }
            RaiseEvent VehicleSelected(Me, args)

            ' Default behavior: open/find RecordNewSales and pass selection
            Dim salesForm As RecordNewSales = Nothing
            For Each f As Form In Application.OpenForms
                If TypeOf f Is RecordNewSales Then
                    salesForm = DirectCast(f, RecordNewSales)
                    Exit For
                End If
            Next
            If salesForm Is Nothing Then salesForm = New RecordNewSales()
            salesForm.PopulateFromCatalog(vehicleID, brand, priceDecimal, If(imgCopy IsNot Nothing, New Bitmap(imgCopy), Nothing), paymentStatus)
            salesForm.Show()
            salesForm.BringToFront()
            salesForm.Activate()

            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error while selecting vehicle: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
