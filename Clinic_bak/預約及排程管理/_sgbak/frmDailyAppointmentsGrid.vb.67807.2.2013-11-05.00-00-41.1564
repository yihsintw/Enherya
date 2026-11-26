Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinSchedule
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinToolTip
Imports Infragistics.Win

Public Class frmDailyAppointmentsGrid

    Private _appointmentLst As List(Of appointmentB)
    Public Property appointmentLst() As List(Of appointmentB)
        Get
            Return _appointmentLst
        End Get
        Set(ByVal value As List(Of appointmentB))
            _appointmentLst = value
        End Set
    End Property

    Private _scheduleDay As Day
    Public Property scheduleDay() As Day
        Get
            Return _scheduleDay
        End Get
        Set(ByVal value As Day)
            _scheduleDay = value
        End Set
    End Property

    Private Sub frmDailyAppointmentsGrid_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "到店確認"
                If UltraGrid1.ActiveRow IsNot Nothing Then
                    Dim gr = UltraGrid1.ActiveRow
                    Dim appB As appointmentB = UltraGrid1.ActiveRow.Tag
                    Dim app As Appointment = Nothing
                    For Each item In scheduleDay.Appointments
                        If CType(item.Tag, appointmentB).pkey = appB.pkey Then
                            app = item
                            Exit For
                        End If
                    Next

                    If app IsNot Nothing Then
                        Dim frm As New frmCheckOut
                        frm.app = app
                        frm.appB = appB
                        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                            If Not appB.CheckOut.HasValue Then
                                appB.CheckOut = False
                            End If
                            gr.Cells("CheckOut").Value = appB.CheckOut.Value
                            If appB.CheckOutDateTime.HasValue Then
                                gr.Cells("CheckOutTime").Value = appB.CheckOutDateTime
                            Else
                                gr.Cells("CheckOutTime").Value = Nothing
                            End If
                        End If
                    End If

                End If
        End Select
    End Sub

    Sub InitLoad()
        UltraGrid1.Text = String.Format("日排程: {0}", scheduleDay.Date.ToString("yyyy/MM/dd"))
        UltraDataSource1.Rows.SetCount(scheduleDay.Appointments.Count)
        Dim dataKey As Guid
        For i As Integer = 0 To scheduleDay.Appointments.Count - 1
            Dim dr = UltraGrid1.Rows(i)
            Dim app = scheduleDay.Appointments(i)
            dataKey = app.DataKey
            Dim appb = appointmentLst.Where(Function(p) p.pkey = dataKey).FirstOrDefault
            dr.Tag = appb
            dr.Cells("pkey").Value = appb.pkey
            dr.Cells("StartTime").Value = appb.StartDateTime.Value.ToString("tt hh:mm")
            dr.Cells("EndTime").Value = appb.EndDateTime.Value.ToString("tt hh:mm")
            dr.Cells("Cust_ID").Value = appb.cust_id
            dr.Cells("Cust_Name").Value = appb.cust_name
            dr.Cells("emp_id").Value = appb.emp_id
            dr.Cells("emp_name").Value = appb.emp_name
            dr.Cells("event_name").Value = appb.event_name
            dr.Cells("fac_occupied").Value = appb.facility_id.HasValue
            If Not appb.CheckOut.HasValue Then
                appb.CheckOut = False
            End If
            dr.Cells("CheckOut").Value = appb.CheckOut
            If appb.CheckOutDateTime.HasValue Then
                dr.Cells("CheckOutTime").Value = appb.CheckOutDateTime
            End If

            dr.Update()
        Next
    End Sub

    Private Sub UltraGrid1_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles UltraGrid1.InitializeRow
        
    End Sub

    Private Sub UltraGrid1_MouseEnterElement(ByVal sender As System.Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles UltraGrid1.MouseEnterElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinGrid.RowUIElement) Then
            Dim dr As UltraGridRow = e.Element.SelectableItem

            'Dim app = UltraG ultraMonthViewSingle1.GetAppointmentFromPoint(e.Element.Rect.X, e.Element.Rect.Y)
            If dr IsNot Nothing Then
                Dim appBindObj As appointmentB = dr.Tag

                Dim ToolTipInfo As UltraToolTipInfo = New UltraToolTipInfo(String.Empty, ToolTipImage.Info, "預約排程詳細資訊", DefaultableBoolean.True)
                ToolTipInfo.ToolTipTextStyle = ToolTipTextStyle.Raw
                'ToolTipInfo.Appearance.FontData.Name = "Lucida Console"
                ToolTipInfo.Appearance.FontData.SizeInPoints = 10

                ToolTipInfo.ToolTipText = GetAppointmentToolTip(appBindObj)


                UltraToolTipManager1.SetUltraToolTip(sender, ToolTipInfo)

                UltraToolTipManager1.ShowToolTip(e.Element.Control)

            End If
        End If
    End Sub

    Private Sub UltraGrid1_MouseLeaveElement(ByVal sender As Object, ByVal e As Infragistics.Win.UIElementEventArgs) Handles UltraGrid1.MouseLeaveElement
        If e.Element.GetType() Is GetType(Infragistics.Win.UltraWinGrid.RowUIElement) Then
            If UltraToolTipManager1.IsToolTipVisible(sender) Then
                UltraToolTipManager1.HideToolTip()
                UltraToolTipManager1.SetUltraToolTip(sender, Nothing)
            End If
        End If
    End Sub

    Private Sub AppContextMenu_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles AppContextMenu.ItemClicked
        Select Case e.ClickedItem.Name
            Case "cust"
                Dim cust_id As String = e.ClickedItem.Tag
                Dim frm As New frmCustProfile(cust_id)
                frm.Show()
            Case "order"
                Dim order_num As String = e.ClickedItem.Tag
                Dim frm As New frmOrderViewer
                frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                frm.ShowOrderInfo(order_num)
                frm.ShowDialog(Me)
        End Select
    End Sub

    Private Sub UltraGrid1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles UltraGrid1.MouseClick
        If e.Button = Windows.Forms.MouseButtons.Right Then
            If UltraGrid1.Selected.Rows.Count > 0 Then
                Dim dr = UltraGrid1.Selected.Rows(0)
                Dim app As appointmentB = dr.Tag

                Dim app_pkey As Guid = app.pkey
                Dim appB As appointmentB = appointmentLst.Where(Function(p) p.pkey = app_pkey).FirstOrDefault
                Dim order_num As String = ""
                Dim cust_name As String = ""
                Dim cust_id As String = ""
                Dim event_name As String = ""
                If appB IsNot Nothing Then
                    order_num = appB.order_num
                    cust_name = appB.cust_name & ""
                    If Not String.IsNullOrEmpty(appB.cust_id & "") Then
                        cust_id = appB.cust_id
                    End If
                    event_name = appB.event_name
                End If
                If Not String.IsNullOrEmpty(cust_id) Then
                    AppContextMenu.Items("cust").Text = String.Format("客戶[{0}]", cust_name)
                    AppContextMenu.Items("cust").Tag = cust_id
                    AppContextMenu.Items("cust").Enabled = True
                Else
                    AppContextMenu.Items("cust").Text = "客戶"
                    AppContextMenu.Items("cust").Enabled = False
                End If

                If Not String.IsNullOrEmpty(order_num) Then
                    AppContextMenu.Items("order").Enabled = True
                    AppContextMenu.Items("order").Text = String.Format("訂單[{0}]", order_num)
                    AppContextMenu.Items("order").Tag = order_num
                Else
                    AppContextMenu.Items("order").Text = "訂單"
                    AppContextMenu.Items("order").Enabled = False
                End If
                AppContextMenu.Show(sender, e.X, e.Y)
            Else
                AppContextMenu.Hide()
            End If
        End If

    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles UltraGrid1.Paint
        For Each gr In UltraGrid1.Rows
            Dim app = CType(gr.Tag, appointmentB)
            If app IsNot Nothing Then
                Dim EventName As String = app.event_name
                gr.Appearance.BackColor = GetEventColor(EventName)
            End If
        Next
    End Sub
End Class