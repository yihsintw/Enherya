Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL

Public Class frmAssignSteps
#Region "Properties"

    Private _event_name As String
    Public Property event_name() As String
        Get
            Return _event_name
        End Get
        Set(ByVal value As String)
            _event_name = value
        End Set
    End Property
#End Region
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    Private Sub frmAssignSteps_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadEvents()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub LoadEvents()
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If

        'cboEventType
    End Sub

    Private Sub cbxEvent_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxEvent.SelectionChangeCommitted
        event_name = cbxEvent.Value
        Dim uc As UserControl = Nothing
        pnlContent.Controls.Clear()
        pnlNewCustEventType.Visible = False
        Select Case event_name
            Case "術前護理"
                uc = New ucPreTreatment
                CType(uc, ucPreTreatment).event_name = event_name
                uc.Name = "ucPreTreatment"
            Case "術後護理"
                uc = New ucPostTreatment
                CType(uc, ucPostTreatment).event_name = event_name
                uc.Name = "ucPostTreatment"
            Case "回診"
                uc = New ucDoorTreatment
                CType(uc, ucDoorTreatment).event_name = event_name
                uc.Name = "ucDoorTreatment"
            Case "舊客諮詢"
                uc = New ucConsult
                CType(uc, ucConsult).event_name = event_name
                uc.Name = "ucConsult"
            Case "新客諮詢"
                pnlNewCustEventType.Visible = True
            Case "療程"
                uc = New ucOrdTreatment
                CType(uc, ucOrdTreatment).event_name = event_name
                uc.Name = "ucTreatment"
        End Select
        Me.Text = String.Format("{0}預約", event_name)

        If uc IsNot Nothing Then
            uc.Dock = DockStyle.Fill
            pnlContent.Controls.Add(uc)
        End If
    End Sub

    Dim _eventList As List(Of appointment_event)
    Dim _newCustEventTypes As List(Of AppointmentNewCustEventType)
    Dim _onlineEditors As List(Of AppointmentOnlineEditor)
    Public Shared ConsultItemList As List(Of CustomerDailyInqueryItem) = Nothing
    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        _eventList = ScheduleFactory.GetAppointmentEvents()
        _newCustEventTypes = ScheduleFactory.GetAppointmentNewCustEventTypes()
        _onlineEditors = ScheduleFactory.GetAppointmentOnlineEditors().Where(Function(p) p.IsDeleted = False).ToList()
        ConsultItemList = CustInqFactory.Instance.GetInqueryItemList()
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        cbxEvent.DataSource = _eventList
                        cbxEvent.DisplayMember = "event_name"
                        cbxEvent.ValueMember = "event_name"

                        cboEventType.DataSource = _newCustEventTypes
                        cboEventType.DisplayMember = "EventType"
                        cboEventType.ValueMember = "EventType"

                        cboOnlineEditor.DataSource = _onlineEditors
                        cboOnlineEditor.DisplayMember = "EditorName"
                        cboOnlineEditor.ValueMember = "EditorName"
                    End Sub)
    End Sub

    Private Sub cboEventType_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboEventType.SelectionChangeCommitted
        Dim eventType = cboEventType.Value
        Dim uc As UserControl = Nothing
        pnlOnlineEditor.Visible = False
        cboOnlineEditor.SelectedIndex = -1
        Select Case eventType
            Case "線上新客"
                pnlOnlineEditor.Visible = True
            Case Else
                uc = New ucNewCustConsult
                CType(uc, ucNewCustConsult).event_name = event_name
                uc.Name = "ucNewCustConsult"
        End Select
        If uc IsNot Nothing Then
            CType(uc, ucNewCustConsult).NewCustType = eventType
            CType(uc, ucNewCustConsult).ParentControl = Me
            uc.Dock = DockStyle.Fill
            pnlContent.Controls.Add(uc)
        Else
            pnlContent.Controls.Clear()
        End If
        UpdateExistNewCustType()
    End Sub

    Sub UpdateExistNewCustType()

    End Sub

    Private Sub cboOnlineEditor_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboOnlineEditor.SelectionChangeCommitted
        Dim onlineEditorName = cboOnlineEditor.Value

        Dim uc As UserControl = Nothing
        uc = New ucNewCustConsult
        CType(uc, ucNewCustConsult).event_name = event_name
        CType(uc, ucNewCustConsult).NewCustType = cboEventType.Value
        CType(uc, ucNewCustConsult).OnlineEditorName = onlineEditorName
        CType(uc, ucNewCustConsult).ParentControl = Me

        uc.Name = "ucNewCustConsult"
        uc.Dock = DockStyle.Fill
        pnlContent.Controls.Add(uc)
        UpdateExistNewCustType()
    End Sub
End Class