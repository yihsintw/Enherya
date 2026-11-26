Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinToolTip

Public Class frmBBS_Editor
    Enum enuBBSMode
        CalendarEvent
        AppointmentEvnet
    End Enum
    Enum enuFormMode
        Insert
        Update
        Delete
        None
    End Enum

    Private _pkey_app As Guid
    Public Property pkey_app() As Guid
        Get
            Return _pkey_app
        End Get
        Set(ByVal value As Guid)
            _pkey_app = value
        End Set
    End Property

    Private _BBSMode As enuBBSMode = enuBBSMode.CalendarEvent
    Public Property BBSMode() As enuBBSMode
        Get
            Return _BBSMode
        End Get
        Set(ByVal value As enuBBSMode)
            _BBSMode = value
        End Set
    End Property

    Private _bbsObj As appointment_bb
    Public Property bbsObj() As appointment_bb
        Get
            Return _bbsObj
        End Get
        Set(ByVal value As appointment_bb)
            _bbsObj = value
        End Set
    End Property

    Private _form_mode As enuFormMode = enuFormMode.Insert
    Public Property form_mode() As enuFormMode
        Get
            Return _form_mode
        End Get
        Set(ByVal value As enuFormMode)
            _form_mode = value
        End Set
    End Property

    Private Sub frmBBS_Editor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Select Case BBSMode
            Case enuBBSMode.CalendarEvent
                pnlAppointmentMode.Visible = False
            Case enuBBSMode.AppointmentEvnet
                pnlAppointmentMode.Visible = True
        End Select

        Dim companyId = SysInfo.CompanyInfo.store_id
        Select Case companyId
            Case 1
                chkTaipei.Enabled = False
            Case 2
                chkKaohsiung.Enabled = False
            Case 3, 4
                chkTainan.Enabled = False
        End Select

        If form_mode = enuFormMode.Insert Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
            Me.Text = "新增備忘'錄"
            bbsObj = New appointment_bb
            bbsObj.pkey_app = pkey_app
            bbsObj.pkey = Guid.NewGuid
            bbsObj.create_date = Date.Now()
            bbsObj.create_id = CurrentUser.instance.LoginInfo.emp_id
            bbsObj.create_name = CurrentUser.instance.LoginInfo.emp_name
            bbsObj.record_state = enuRecordState.Inserted
            If BBSMode = enuBBSMode.AppointmentEvnet Then
                bbsObj.start_date = Date.Today
                bbsObj.end_date = Date.Today
            End If
            Dim sentFrom As String = ""
            Select Case companyId
                Case 1
                    bbsObj.SentToTaipei = True
                    sentFrom = "台北"
                Case 2
                    bbsObj.SentToKaohsiung = True
                    sentFrom = "高雄"
                Case 3, 4
                    bbsObj.SentToTainan = True
                    sentFrom = "台南"
            End Select
            bbsObj.SentFrom = sentFrom
        ElseIf form_mode = enuFormMode.Update Then
            Me.Text = "修改備忘錄"
            bbsObj.record_state = enuRecordState.Modified

            Dim createId As String = bbsObj.create_id & ""
            If Trim(createId).ToLower() = Trim(CurrentUser.instance.LoginInfo.emp_id & "").ToLower() _
            OrElse CurrentUser.instance.LoginInfo.Positions.Where(Function(p) p.position.Contains("系統管理")).Any _
            Then
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = True
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = True
                txtComment.ReadOnly = False
            Else
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                txtComment.ReadOnly = True
            End If
            chkTaipei.Enabled = False
            chkKaohsiung.Enabled = False
            chkTainan.Enabled = False
        End If

        InitLoad()
    End Sub

    Sub InitLoad()
        lblCreateName.Text = bbsObj.create_name
        lblCreateDate.Text = Convert.ToDateTime(bbsObj.create_date).ToString("yyyy/MM/dd hh:mm")

        txtComment.Text = bbsObj.comment
        dtpFrom.Value = bbsObj.start_date
        dtpEnd.Value = bbsObj.end_date

        chkTaipei.Checked = bbsObj.SentToTaipei
        chkKaohsiung.Checked = bbsObj.SentToKaohsiung
        chkTainan.Checked = bbsObj.SentToTainan
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                bbsObj.start_date = dtpFrom.Value
                bbsObj.end_date = dtpEnd.Value

                bbsObj.SentToTaipei = chkTaipei.Checked
                bbsObj.SentToKaohsiung = chkKaohsiung.Checked
                bbsObj.SentToTainan = chkTainan.Checked

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存變更中...")
                    bwUpdate.RunWorkerAsync()
                End If

            Case "mnuDelete"
                If MessageBox.Show("確定刪除此備註?", "備註刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If

                If form_mode <> enuFormMode.Insert Then
                    bbsObj.record_state = enuRecordState.Deleted
                    If Not bwDelete.IsBusy 
                        pb.ShowLoadingBar("刪除訊息中...")
                        bwDelete.RunWorkerAsync
                    End If

                End If
        End Select
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        bbsObj.comment = txtComment.Text
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Sub New(ByVal pkey As Guid)
        Me.New()
        pkey_app = pkey
    End Sub


    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = ScheduleFactory.UpdateBBS(bbsObj)
        If rs.IsSuccess 
            Dim companyId As Integer = SysInfo.CompanyInfo.store_id
            Dim rs1 As ReturnStatus=Nothing 
            Try
                Dim sentToTaipei = bbsobj.SentToTaipei 
                Dim sentToKaohsiung = bbsobj.SentToKaohsiung
                Dim sentToTainan = bbsobj.SentToTainan
                If sentToTaipei AndAlso companyId <> 1 Then
                    RaiseEvent EventUpdateLoaderMessage("訊息傳至台北伺服器...")
                    Dim cnStr As String = factory.ConnStr(1)
                    rs1 = Factory.TestConnection(cnstr)
                    If not rs1.IsSuccess 
                        Throw New Exception("台北伺服器無法連線")
                    End If

                    rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                    If Not rs1.IsSuccess
                        Throw New Exception("訊息無法送達台北")
                    End If
                End If

                If sentToKaohsiung AndAlso companyId <> 2 Then
                    RaiseEvent EventUpdateLoaderMessage("訊息傳至高雄伺服器...")
                    Dim cnStr As String = factory.ConnStr(2)
                    rs1 = Factory.TestConnection(cnstr)
                    If not rs1.IsSuccess 
                        Throw New Exception("高雄伺服器無法連線")
                    End If
                    rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                    If Not rs1.IsSuccess
                        Throw New Exception("訊息無法送達高雄")
                    End If
                End If
            
                If sentToTainan _
                    AndAlso companyId <> 3 _
                    AndAlso companyId <> 4 Then

                    RaiseEvent EventUpdateLoaderMessage("訊息傳至台南伺服器...")
                    Dim cnStr As String = factory.ConnStr(3)
                    rs1 = Factory.TestConnection(cnstr)
                    If not rs1.IsSuccess 
                        Throw New Exception("台南伺服器無法連線")
                    End If

                    rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                    If Not rs1.IsSuccess
                        Throw New Exception("訊息無法送達台南")
                    Else
                        cnStr = factory.ConnStr(4)
                        rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                        If Not rs1.IsSuccess 
                            Throw New Exception("訊息無法送達海外部")
                        End If
                    End If
                End If
            Catch ex As Exception
                Factory.ShowBalloonTip(ex.Message)
            End Try
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            bbsObj.record_state = enuRecordState.None
                            Factory.ShowBalloonTip("編輯成功")
                            DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            Factory.ShowBalloonTip(rs.message, "編輯失敗")
                        End If
                        End Sub)
    End Sub

    Public event EventUpdateLoaderMessage(msg As string)
    Sub UpdateLoaderMessage_Back(msg As String) Handles Me.EventUpdateLoaderMessage 
        BeginInvoke(Sub()
                        pb.ShowLoadingBar(msg)
                    End Sub)
    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDelete.DoWork
        Dim rs = ScheduleFactory.UpdateBBS(bbsObj)
        If rs.IsSuccess Then
            Dim companyId As Integer = SysInfo.CompanyInfo.store_id
            Dim rs1 As ReturnStatus=Nothing 
            Try
                Dim sentToTaipei = bbsobj.SentToTaipei 
                Dim sentToKaohsiung = bbsobj.SentToKaohsiung
                Dim sentToTainan = bbsobj.SentToTainan
                If sentToTaipei AndAlso companyId <> 1 Then
                    Dim cnStr As String = factory.ConnStr(1)
                    rs1 = Factory.TestConnection(cnstr)
                    If not rs1.IsSuccess 
                        Throw New Exception("台北伺服器無法連線")
                    End If
                    RaiseEvent EventUpdateLoaderMessage("連至台北伺服器-刪除訊息...")
                    rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                    If Not rs1.IsSuccess
                        Throw New Exception("台北訊息無法刪除")
                    End If
                End If

                If sentToKaohsiung AndAlso companyId <> 2 Then
                    Dim cnStr As String = factory.ConnStr(2)
                    rs1 = Factory.TestConnection(cnstr)
                    If not rs1.IsSuccess 
                        Throw New Exception("高雄伺服器無法連線")
                    End If
                    RaiseEvent EventUpdateLoaderMessage("連至高雄伺服器-刪除訊息...")
                    rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                    If Not rs1.IsSuccess
                        Throw New Exception("高雄訊息無法刪除")
                    End If
                End If
            
                If sentToTainan _
                   AndAlso companyId <> 3 _
                   AndAlso companyId <> 4 Then
                    Dim cnStr As String = factory.ConnStr(3)
                    rs1 = Factory.TestConnection(cnstr)
                    If not rs1.IsSuccess 
                        Throw New Exception("台南伺服器無法連線")
                    End If

                    RaiseEvent EventUpdateLoaderMessage("連至台南伺服器-刪除訊息...")
                    rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                    If Not rs1.IsSuccess
                        Throw New Exception("台南訊息無法刪除")
                    Else
                        RaiseEvent EventUpdateLoaderMessage("連至海外伺服器-刪除訊息...")
                        cnStr = factory.ConnStr(4)
                        rs1 = ScheduleFactory.UpdateBBS(bbsObj, cnStr)
                        If Not rs1.IsSuccess 
                            Throw New Exception("海外部訊息無法刪除")
                        End If
                    End If
                End If
            Catch ex As Exception
                Factory.ShowBalloonTip(ex.Message)
            End Try
        End If
        e.Result = rs 
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            form_mode = enuFormMode.Delete
                            DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            Factory.ShowBalloonTip(rs.message, "備註刪除失敗")
                        End If
                    End Sub)
    End Sub
End Class