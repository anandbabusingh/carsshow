Imports System.Data.OleDb
Imports System.IO
Imports System.Drawing.Drawing2D
Imports System.Text
Imports System.Linq

Public Class FormVehicleCatalog

    ' ========== Configuration ==========
    Private ReadOnly columnsPerRow As Integer = 4
    Private cardMargin As Integer = 12
    Private cardPadding As Integer = 16
    Private cardAspectHeight As Double = 1.0625
    Private thumbnailHeightRatio As Double = 0.44
    Private ReadOnly connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\prince project - Copy\carsshow\carsshow\sales management.accdb"

    ' ========== Internal caches & models ==========
    Private imageCache As New Dictionary(Of Integer, Image)()
    Private Class VehicleItem
        Public Property ID As Integer
        Public Property Brand As String
        Public Property Price As Decimal
        Public Property Colour As String
        Public Property Mileage As String
        Public Property Fuel As String
        Public Property VType As String
        Public Property Status As String
    End Class
    Private items As New List(Of VehicleItem)()

    ' ========== Filter enum & state ==========
    Private Enum VehicleFilter
        All
        Available
        Reserved
        Sold
    End Enum
    Private currentFilter As VehicleFilter = VehicleFilter.All

    ' ========== Selection event (optional hookup) ==========
    Public Class VehicleSelectedEventArgs
        Inherits EventArgs
        Public Property VehicleID As Integer
        Public Property BrandModel As String
        Public Property Price As Decimal
        Public Property Image As Image
        Public Property PaymentStatus As String
    End Class
    Public Event VehicleSelected As EventHandler(Of VehicleSelectedEventArgs)

    ' Optional toggles (you can set to True to use event-based selection instead of opening RecordNewSales directly)
    Private ReadOnly UseEventSelection As Boolean = False
    Private ReadOnly AutoCloseOnSelect As Boolean = False

    ' ========== Form lifecycle ==========
    Private Sub FormVehicleCatalog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Vehicle Catalog — Sales Management"
        Me.WindowState = FormWindowState.Maximized

        FlowLayoutVehicles.FlowDirection = FlowDirection.LeftToRight
        FlowLayoutVehicles.WrapContents = True
        FlowLayoutVehicles.AutoScroll = True
        FlowLayoutVehicles.Padding = New Padding(cardPadding)
        FlowLayoutVehicles.BackColor = Color.FromArgb(250, 250, 250)

        ' Wire search textbox & button if present on designer
        If Me.Controls.ContainsKey("txtSearch") Then
            Dim tb = DirectCast(Me.Controls("txtSearch"), TextBox)
            RemoveHandler tb.KeyDown, AddressOf txtSearch_KeyDown
            AddHandler tb.KeyDown, AddressOf txtSearch_KeyDown
        End If
        If Me.Controls.ContainsKey("btnSearch") Then
            Dim btn = Me.Controls("btnSearch")
            RemoveHandler CType(btn, Control).Click, AddressOf btnSearch_Click
            AddHandler CType(btn, Control).Click, AddressOf btnSearch_Click
        End If

        ' Initialize filter combobox (requires a designer ComboBox named cmbFilter)
        InitializeFilterCombo()

        ' Wire Activated so we rewire handlers when returning focus
        RemoveHandler Me.Activated, AddressOf FormVehicleCatalog_Activated
        AddHandler Me.Activated, AddressOf FormVehicleCatalog_Activated

        ' Listen to size changes
        RemoveHandler FlowLayoutVehicles.SizeChanged, AddressOf FlowLayoutVehicles_SizeChanged
        AddHandler FlowLayoutVehicles.SizeChanged, AddressOf FlowLayoutVehicles_SizeChanged
        RemoveHandler Me.Resize, AddressOf FormVehicleCatalog_Resize
        AddHandler Me.Resize, AddressOf FormVehicleCatalog_Resize

        LoadVehiclesToDisplay()
    End Sub

    Private Sub FormVehicleCatalog_Resize(sender As Object, e As EventArgs)
        ResizeAllCards()
    End Sub

    Private Sub FlowLayoutVehicles_SizeChanged(sender As Object, e As EventArgs)
        ResizeAllCards()
    End Sub

    Private Sub FormVehicleCatalog_Activated(sender As Object, e As EventArgs)
        ' Re-attach handlers in case they were lost when other forms were active
        RewireCardHandlers()
    End Sub

    ' ========== Load & populate ==========
    Private Sub LoadVehiclesToDisplay()
        FlowLayoutVehicles.Controls.Clear()
        imageCache.Clear()
        items.Clear()

        Try
            Using conn As New OleDbConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT vehicleID, brandmodel, vehicleprice, colour, mileage, fueltype, vehicletype, vehiclestatus, vehicleimage FROM vehicles ORDER BY vehicleID"
                Using cmd As New OleDbCommand(sql, conn)
                    Using rdr As OleDbDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim id As Integer = If(IsDBNull(rdr("vehicleID")), 0, Convert.ToInt32(rdr("vehicleID")))
                            Dim brand As String = If(IsDBNull(rdr("brandmodel")), "Unknown", rdr("brandmodel").ToString())
                            Dim price As Decimal = If(IsDBNull(rdr("vehicleprice")), 0D, Convert.ToDecimal(rdr("vehicleprice")))
                            Dim colour As String = If(IsDBNull(rdr("colour")), "N/A", rdr("colour").ToString())
                            Dim mileage As String = If(IsDBNull(rdr("mileage")), "N/A", rdr("mileage").ToString())
                            Dim fuel As String = If(IsDBNull(rdr("fueltype")), "N/A", rdr("fueltype").ToString())
                            Dim vtype As String = If(IsDBNull(rdr("vehicletype")), "N/A", rdr("vehicletype").ToString())
                            Dim status As String = If(IsDBNull(rdr("vehiclestatus")), "Available", rdr("vehiclestatus").ToString())

                            Dim vi As New VehicleItem With {
                                .ID = id,
                                .Brand = brand,
                                .Price = price,
                                .Colour = colour,
                                .Mileage = mileage,
                                .Fuel = fuel,
                                .VType = vtype,
                                .Status = status
                            }
                            items.Add(vi)

                            ' load image bytes robustly and cache Image
                            Dim fullImage As Image = Nothing
                            If Not IsDBNull(rdr("vehicleimage")) Then
                                Try
                                    Dim rawObj As Object = rdr("vehicleimage")
                                    Dim bytes As Byte() = Nothing
                                    If TypeOf rawObj Is Byte() Then
                                        bytes = DirectCast(rawObj, Byte())
                                    ElseIf TypeOf rawObj Is String Then
                                        Dim path As String = rawObj.ToString()
                                        If File.Exists(path) Then bytes = File.ReadAllBytes(path)
                                    Else
                                        Dim ord As Integer = rdr.GetOrdinal("vehicleimage")
                                        Dim length As Long = rdr.GetBytes(ord, 0, Nothing, 0, 0)
                                        If length > 0 Then
                                            bytes = New Byte(length - 1) {}
                                            rdr.GetBytes(ord, 0, bytes, 0, CInt(length))
                                        End If
                                    End If
                                    If bytes IsNot Nothing AndAlso bytes.Length > 0 Then
                                        fullImage = RobustImageFromBytes(bytes)
                                    End If
                                Catch
                                    fullImage = Nothing
                                End Try
                            End If
                            If fullImage IsNot Nothing Then imageCache(id) = fullImage
                        End While
                    End Using
                End Using
            End Using

            ' populate with all items initially (filter will be applied by UI)
            PopulateCardsFromItems(items)
        Catch ex As Exception
            MessageBox.Show("Error loading vehicles: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PopulateCardsFromItems(list As IEnumerable(Of VehicleItem))
        FlowLayoutVehicles.Controls.Clear()
        For Each vi In list
            Dim thumb As Image = Nothing
            If imageCache.ContainsKey(vi.ID) Then
                thumb = CreateThumbnail(imageCache(vi.ID), 300, CInt(300 * thumbnailHeightRatio))
            End If
            Dim card = CreateVehicleCard(vi.ID, vi.Brand, vi.Price, vi.Colour, vi.Mileage, vi.Fuel, vi.VType, vi.Status, thumb)
            FlowLayoutVehicles.Controls.Add(card)
        Next

        ResizeAllCards()
        RewireCardHandlers()
    End Sub

    ' ========== Filter initialization (safe) ==========
    Private Sub InitializeFilterCombo()
        Try
            ' Use designer field cmbFilter if present; if not, do nothing
            If Me.Controls.ContainsKey("cmbFilter") Then
                Dim cb = DirectCast(Me.Controls("cmbFilter"), ComboBox)
                cb.Items.Clear()
                cb.Items.Add("All")
                cb.Items.Add("Available")
                cb.Items.Add("Reserved")
                cb.Items.Add("Sold")
                cb.SelectedIndex = 0
                RemoveHandler cb.SelectedIndexChanged, AddressOf cmbFilter_SelectedIndexChanged
                AddHandler cb.SelectedIndexChanged, AddressOf cmbFilter_SelectedIndexChanged
            Else
                ' If there's a designer field named cmbFilter (strongly-typed), prefer that
                If Not cmbFilter Is Nothing Then
                    cmbFilter.Items.Clear()
                    cmbFilter.Items.Add("All")
                    cmbFilter.Items.Add("Available")
                    cmbFilter.Items.Add("Reserved")
                    cmbFilter.Items.Add("Sold")
                    cmbFilter.SelectedIndex = 0
                    RemoveHandler cmbFilter.SelectedIndexChanged, AddressOf cmbFilter_SelectedIndexChanged
                    AddHandler cmbFilter.SelectedIndexChanged, AddressOf cmbFilter_SelectedIndexChanged
                End If
            End If
        Catch ex As Exception
            Debug.WriteLine("InitializeFilterCombo error: " & ex.Message)
        End Try
    End Sub

    ' ========== Search & Filter handlers ==========
    ' btnSearch click (designer button named btnSearch)
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If Me.Controls.ContainsKey("txtSearch") Then
            Dim tb = DirectCast(Me.Controls("txtSearch"), TextBox)
            SearchAndDisplay(tb.Text)
        End If
    End Sub

    ' txtSearch enter key (designer textbox named txtSearch)
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Dim tb = DirectCast(sender, TextBox)
            SearchAndDisplay(tb.Text)
        End If
    End Sub

    ' cmbFilter selection change (handles designer field if present)
    Private Sub cmbFilter_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim sel As String = ""
            Dim cb As ComboBox = Nothing
            If Me.Controls.ContainsKey("cmbFilter") Then
                cb = DirectCast(Me.Controls("cmbFilter"), ComboBox)
            ElseIf Not cmbFilter Is Nothing Then
                cb = cmbFilter
            End If
            If cb Is Nothing Then Return

            If cb.SelectedIndex >= 0 Then
                sel = cb.Items(cb.SelectedIndex).ToString()
            ElseIf cb.SelectedItem IsNot Nothing Then
                sel = cb.SelectedItem.ToString()
            End If

            Select Case sel.Trim().ToLowerInvariant()
                Case "available"
                    currentFilter = VehicleFilter.Available
                Case "reserved"
                    currentFilter = VehicleFilter.Reserved
                Case "sold"
                    currentFilter = VehicleFilter.Sold
                Case Else
                    currentFilter = VehicleFilter.All
            End Select

            Dim searchTerm As String = ""
            If Me.Controls.ContainsKey("txtSearch") Then
                searchTerm = DirectCast(Me.Controls("txtSearch"), TextBox).Text
            End If
            SearchAndDisplay(searchTerm)
        Catch ex As Exception
            Debug.WriteLine("cmbFilter_SelectedIndexChanged error: " & ex.Message)
        End Try
    End Sub

    Private Sub SearchAndDisplay(term As String)
        Try
            Dim q As String = If(term, "").Trim()

            ' Always start from the full master list
            Dim baseList As IEnumerable(Of VehicleItem) = items

            ' Apply the selected status filter
            Select Case currentFilter
                Case VehicleFilter.Available
                    baseList = items.Where(Function(v) String.Equals(v.Status, "Available", StringComparison.OrdinalIgnoreCase))
                Case VehicleFilter.Reserved
                    baseList = items.Where(Function(v) String.Equals(v.Status, "Reserved", StringComparison.OrdinalIgnoreCase))
                Case VehicleFilter.Sold
                    baseList = items.Where(Function(v) String.Equals(v.Status, "Sold", StringComparison.OrdinalIgnoreCase))
                Case Else
                    baseList = items
            End Select

            If String.IsNullOrWhiteSpace(q) Then
                PopulateCardsFromItems(baseList)
                Return
            End If

            Dim qLower As String = q.ToLowerInvariant()
            Dim finalFiltered As IEnumerable(Of VehicleItem)

            Dim id As Integer
            If Integer.TryParse(qLower, id) Then
                finalFiltered = baseList.Where(Function(v) v.ID = id)
            Else
                finalFiltered = baseList.Where(Function(v) v.Brand IsNot Nothing AndAlso v.Brand.ToLowerInvariant().Contains(qLower))
            End If

            PopulateCardsFromItems(finalFiltered.ToList())
        Catch ex As Exception
            Debug.WriteLine("SearchAndDisplay error: " & ex.Message)
            ' fallback show everything
            PopulateCardsFromItems(items)
        End Try
    End Sub

    ' ========== Create card UI ==========
    Private Function CreateVehicleCard(id As Integer, brand As String, price As Decimal, colour As String, mileage As String, fuel As String, vtype As String, status As String, thumb As Image) As Control
        Dim tempWidth As Integer = 300
        Dim tempHeight As Integer = CInt(tempWidth * cardAspectHeight)

        Dim card As New Panel With {
            .Width = tempWidth,
            .Height = tempHeight,
            .Margin = New Padding(cardMargin),
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .Tag = id
        }

        AddHandler card.MouseEnter, Sub(s, ev) card.BackColor = Color.FromArgb(240, 248, 255)
        AddHandler card.MouseLeave, Sub(s, ev) card.BackColor = Color.White

        Dim pic As New PictureBox With {
            .Width = tempWidth - 16,
            .Height = CInt(tempHeight * thumbnailHeightRatio),
            .Location = New Point(8, 8),
            .BackColor = Color.LightGray,
            .SizeMode = PictureBoxSizeMode.Zoom
        }

        If thumb IsNot Nothing Then
            pic.Image = New Bitmap(thumb)
        Else
            AddHandler pic.Paint, Sub(s, pe)
                                      Dim f As New Font("Segoe UI", 9)
                                      pe.Graphics.DrawString("No Image", f, Brushes.DarkGray, New RectangleF(0, 0, pic.Width, pic.Height), New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
                                  End Sub
        End If

        card.Controls.Add(pic)

        Dim lblBrand = New Label With {
            .Text = brand,
            .Location = New Point(10, pic.Bottom + 8),
            .Width = tempWidth - 20,
            .Height = 36,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .ForeColor = Color.Black,
            .AutoEllipsis = True
        }
        card.Controls.Add(lblBrand)

        Dim lblPrice = New Label With {
            .Text = "₹" & price.ToString("N2"),
            .Location = New Point(10, lblBrand.Bottom + 2),
            .Width = 160,
            .Height = 26,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .ForeColor = Color.Green
        }
        card.Controls.Add(lblPrice)

        Dim lblInfo = New Label With {
            .Text = $"{colour} • {mileage} • {fuel}",
            .Location = New Point(10, lblPrice.Bottom + 2),
            .Width = tempWidth - 20,
            .Height = 20,
            .Font = New Font("Segoe UI", 8),
            .ForeColor = Color.DimGray
        }
        card.Controls.Add(lblInfo)

        Dim lblStatus = New Label With {
            .Text = status.ToUpper(),
            .Location = New Point(10, lblInfo.Bottom + 6),
            .Width = 90,
            .Height = 22,
            .Font = New Font("Segoe UI", 8, FontStyle.Bold),
            .BackColor = If(status.ToLower() = "available", Color.SeaGreen, Color.OrangeRed),
            .ForeColor = Color.White,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        card.Controls.Add(lblStatus)

        Dim btnBuy As New Button With {
            .Text = "Buy",
            .Width = CInt((tempWidth - 36) / 2),
            .Height = 32,
            .Location = New Point(8, tempHeight - 55),
            .BackColor = Color.SteelBlue,
            .ForeColor = Color.White,
            .Tag = id,
            .FlatStyle = FlatStyle.Standard
        }
        AddHandler btnBuy.Click, AddressOf BtnBuy_Click
        card.Controls.Add(btnBuy)

        Dim btnReserve As New Button With {
            .Text = "Reserve",
            .Width = CInt((tempWidth - 36) / 2),
            .Height = 32,
            .Location = New Point(12 + btnBuy.Width, tempHeight - 55),
            .BackColor = Color.DarkGreen,
            .ForeColor = Color.White,
            .Tag = id,
            .FlatStyle = FlatStyle.Standard
        }
        AddHandler btnReserve.Click, AddressOf BtnReserve_Click
        card.Controls.Add(btnReserve)

        ' Double-click picture => show details
        AddHandler pic.DoubleClick, Sub(s, ev) ShowVehicleDetails(id)

        Return card
    End Function

    ' ========== Show Details (safe subscribe/unsubscribe) ==========
    Private Sub ShowVehicleDetails(id As Integer)
        Dim cached As Image = Nothing
        If imageCache.ContainsKey(id) Then cached = imageCache(id)
        Dim details As New FormVehicleDetails(id, cached)

        Dim handler As EventHandler(Of FormVehicleDetails.VehicleSelectedEventArgs) = Nothing
        handler = Sub(sender As Object, e As FormVehicleDetails.VehicleSelectedEventArgs)
                      Try
                          Dim args As New VehicleSelectedEventArgs With {
                              .VehicleID = e.VehicleID,
                              .BrandModel = e.BrandModel,
                              .Price = e.Price,
                              .Image = If(e.Image IsNot Nothing, New Bitmap(e.Image), Nothing),
                              .PaymentStatus = e.PaymentStatus
                          }
                          RaiseEvent VehicleSelected(Me, args)
                          If AutoCloseOnSelect Then Me.Hide()
                      Catch ex As Exception
                          MessageBox.Show("Error relaying selection: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                      End Try
                  End Sub

        AddHandler details.VehicleSelected, handler
        Try
            details.ShowDialog(Me)
        Finally
            Try
                RemoveHandler details.VehicleSelected, handler
            Catch
            End Try
            details.Dispose()
        End Try
    End Sub

    ' ========== Buy / Reserve handlers ==========
    Private Sub BtnBuy_Click(sender As Object, e As EventArgs)
        HandleSelectionAction(sender, "Paid")
    End Sub
    Private Sub BtnReserve_Click(sender As Object, e As EventArgs)
        HandleSelectionAction(sender, "Pending")
    End Sub

    Private Sub HandleSelectionAction(sender As Object, paymentStatus As String)
        Try
            Dim btn As Button = DirectCast(sender, Button)
            Dim id As Integer = CInt(btn.Tag)
            Dim vi = items.FirstOrDefault(Function(x) x.ID = id)
            If vi Is Nothing Then
                MessageBox.Show("Vehicle not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim img As Image = Nothing
            If imageCache.ContainsKey(id) Then img = imageCache(id)

            If UseEventSelection Then
                Dim args As New VehicleSelectedEventArgs With {
                    .VehicleID = id,
                    .BrandModel = vi.Brand,
                    .Price = vi.Price,
                    .Image = If(img IsNot Nothing, New Bitmap(img), Nothing),
                    .PaymentStatus = paymentStatus
                }
                RaiseEvent VehicleSelected(Me, args)
                If AutoCloseOnSelect Then Me.Hide()
                Return
            End If

            ' Open RecordNewSales modal and pass selection
            Using salesForm As New RecordNewSales()
                salesForm.PopulateFromCatalog(id, vi.Brand, vi.Price, If(img IsNot Nothing, New Bitmap(img), Nothing), paymentStatus)
                salesForm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error handling selection: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========== Resize algorithm (keeps 4 per row, reduces height slightly) ==========
    Private Sub ResizeAllCards()
        If FlowLayoutVehicles Is Nothing Then Return
        If FlowLayoutVehicles.ClientSize.Width <= 0 Then Return
        If FlowLayoutVehicles.Controls.Count = 0 Then Return

        Dim spacingBetween As Integer = 10
        Dim verticalMargin As Integer = 12
        Dim shrinkPerCard As Integer = 6

        Dim availableWidth As Integer = FlowLayoutVehicles.ClientSize.Width - FlowLayoutVehicles.Padding.Left - FlowLayoutVehicles.Padding.Right
        Dim totalGaps As Integer = (columnsPerRow - 1) * spacingBetween
        Dim usableWidthForCards As Integer = Math.Max(0, availableWidth - totalGaps)
        Dim baseWidth As Integer = CInt(Math.Floor(usableWidthForCards / columnsPerRow))
        Dim remainder As Integer = usableWidthForCards - (baseWidth * columnsPerRow)

        Dim minCardWidth As Integer = 180
        If baseWidth - shrinkPerCard >= minCardWidth Then
            baseWidth -= shrinkPerCard
        Else
            Dim possibleShrink = Math.Max(0, baseWidth - minCardWidth)
            baseWidth -= possibleShrink
        End If

        usableWidthForCards = Math.Max(0, availableWidth - totalGaps)
        remainder = usableWidthForCards - (baseWidth * columnsPerRow)
        If remainder < 0 Then remainder = 0

        Dim cardHeight As Integer = CInt(baseWidth * cardAspectHeight)
        cardHeight = CInt(cardHeight * 0.85) ' reduce height

        For i As Integer = 0 To FlowLayoutVehicles.Controls.Count - 1
            Dim ctrl As Control = FlowLayoutVehicles.Controls(i)
            If TypeOf ctrl Is Panel Then
                Dim panel As Panel = DirectCast(ctrl, Panel)
                Dim colIndex As Integer = i Mod columnsPerRow
                Dim extra As Integer = If(colIndex < remainder, 1, 0)
                Dim cardW As Integer = baseWidth + extra
                panel.Width = cardW
                panel.Height = cardHeight
                Dim rightMargin = If(colIndex = columnsPerRow - 1, 0, spacingBetween)
                panel.Margin = New Padding(0, verticalMargin, rightMargin, verticalMargin)

                Dim pic As PictureBox = panel.Controls.OfType(Of PictureBox)().FirstOrDefault()
                If pic IsNot Nothing Then
                    Dim imgHeight As Integer = CInt(panel.Height * thumbnailHeightRatio)
                    pic.Width = Math.Max(10, panel.Width - 16)
                    pic.Height = Math.Max(10, imgHeight)
                    pic.Location = New Point(8, 8)
                    pic.SizeMode = PictureBoxSizeMode.Zoom

                    Dim vid As Integer = If(panel.Tag IsNot Nothing, CInt(panel.Tag), 0)
                    If imageCache IsNot Nothing AndAlso imageCache.ContainsKey(vid) Then
                        If pic.Image IsNot Nothing Then
                            Try
                                pic.Image.Dispose()
                            Catch
                            End Try
                            pic.Image = Nothing
                        End If
                        pic.Image = CreateThumbnail(imageCache(vid), pic.Width, pic.Height)
                    End If
                End If

                For Each lbl In panel.Controls.OfType(Of Label)()
                    lbl.Width = Math.Max(10, panel.Width - 20)
                Next

                Dim buttons = panel.Controls.OfType(Of Button)().ToList()
                If buttons.Count >= 2 Then
                    Dim btn1 = buttons(0)
                    Dim btn2 = buttons(1)
                    Dim btnWidth = CInt((panel.Width - 36) / 2)
                    btn1.Width = Math.Max(60, btnWidth)
                    btn2.Width = Math.Max(60, btnWidth)
                    btn1.Location = New Point(8, panel.Height - 55)
                    btn2.Location = New Point(12 + btnWidth, panel.Height - 55)
                End If
            End If
        Next

        FlowLayoutVehicles.PerformLayout()
        FlowLayoutVehicles.Refresh()
    End Sub

    ' ========== Rewire handlers (fixes lost handlers after opening other forms) ==========
    Private Sub RewireCardHandlers()
        Try
            For Each ctrl As Control In FlowLayoutVehicles.Controls
                If TypeOf ctrl Is Panel Then
                    Dim panel As Panel = DirectCast(ctrl, Panel)
                    If panel.Tag Is Nothing Then Continue For
                    Dim vid As Integer = 0
                    Integer.TryParse(panel.Tag.ToString(), vid)

                    Dim pic As PictureBox = panel.Controls.OfType(Of PictureBox)().FirstOrDefault()
                    If pic IsNot Nothing Then
                        ' Remove existing proxy handler then add
                        Try
                            RemoveHandler pic.DoubleClick, AddressOf PictureBox_DoubleClickProxy
                        Catch
                        End Try
                        AddHandler pic.DoubleClick, AddressOf PictureBox_DoubleClickProxy
                    End If

                    Dim buttons = panel.Controls.OfType(Of Button)().ToList()
                    If buttons.Count >= 1 Then
                        Dim btn1 = buttons(0)
                        Try
                            RemoveHandler btn1.Click, AddressOf BtnBuy_Click
                        Catch
                        End Try
                        btn1.Tag = vid
                        AddHandler btn1.Click, AddressOf BtnBuy_Click
                    End If
                    If buttons.Count >= 2 Then
                        Dim btn2 = buttons(1)
                        Try
                            RemoveHandler btn2.Click, AddressOf BtnReserve_Click
                        Catch
                        End Try
                        btn2.Tag = vid
                        AddHandler btn2.Click, AddressOf BtnReserve_Click
                    End If
                End If
            Next
        Catch ex As Exception
            Debug.WriteLine("RewireCardHandlers error: " & ex.Message)
        End Try
    End Sub

    Private Sub PictureBox_DoubleClickProxy(sender As Object, e As EventArgs)
        Try
            Dim pic As PictureBox = DirectCast(sender, PictureBox)
            Dim panel As Control = pic.Parent
            If panel IsNot Nothing AndAlso panel.Tag IsNot Nothing Then
                Dim vid As Integer = 0
                Integer.TryParse(panel.Tag.ToString(), vid)
                If vid > 0 Then ShowVehicleDetails(vid)
            End If
        Catch
        End Try
    End Sub

    ' ========== Image helpers ==========
    Private Function CreateThumbnail(source As Image, maxWidth As Integer, maxHeight As Integer) As Image
        Try
            Dim ratio As Double = Math.Min(maxWidth / source.Width, maxHeight / source.Height)
            If ratio > 1 Then ratio = 1
            Dim newW As Integer = Math.Max(1, CInt(source.Width * ratio))
            Dim newH As Integer = Math.Max(1, CInt(source.Height * ratio))
            Dim bmp As New Bitmap(newW, newH)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.CompositingQuality = CompositingQuality.HighQuality
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.SmoothingMode = SmoothingMode.HighQuality
                g.DrawImage(source, 0, 0, newW, newH)
            End Using
            Return bmp
        Catch
            Return source
        End Try
    End Function

    Private Function RobustImageFromBytes(data As Byte()) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing
        Try
            Using ms As New MemoryStream(data)
                Return New Bitmap(Image.FromStream(ms))
            End Using
        Catch
        End Try

        Dim signatures = New List(Of Byte()) From {
            New Byte() {&HFF, &HD8, &HFF},
            New Byte() {&H89, &H50, &H4E, &H47},
            New Byte() {&H42, &H4D},
            New Byte() {&H47, &H49, &H46, &H38}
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
