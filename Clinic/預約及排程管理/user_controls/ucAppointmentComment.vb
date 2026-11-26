Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource

Public Class ucAppointmentComment

    Private _pkey As Guid = Nothing
    Public Property pkey() As Guid
        Get
            Return _pkey
        End Get
        Set(ByVal value As Guid)
            _pkey = value
        End Set
    End Property
    Sub New(ByVal pk As Guid)
        Me.New()
        pkey = pk
    End Sub

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub ucAppointmentComment_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        If bbsList Is Nothing Then
            bbsList = New List(Of appointment_bb)
        End If
        'If pkey <> Nothing Then
        bbsList = ScheduleFactory.ShowBBS(Date.Today)
        dsComments.DataSource = bbsList
        'End If
        lblComment.DataBindings.Add("text", dsComments, "comment", True, DataSourceUpdateMode.OnPropertyChanged)

        lblStartDate.DataBindings.Add("text", dsComments, "start_date", True, DataSourceUpdateMode.OnPropertyChanged)
        lblEndDate.DataBindings.Add("text", dsComments, "end_date", True, DataSourceUpdateMode.OnPropertyChanged)
        lblCreateDate.DataBindings.Add("text", dsComments, "create_date", True, DataSourceUpdateMode.OnPropertyChanged)
        lblCreateName.DataBindings.Add("text", dsComments, "create_name", True, DataSourceUpdateMode.OnPropertyChanged)

        If dsComments.Current Is Nothing Then
            BindingNavigatorDeleteItem.Enabled = False
            btnBBSEdit.Enabled = False
        End If
    End Sub

    Private _bbsList As List(Of appointment_bb)
    Public Property bbsList() As List(Of appointment_bb)
        Get
            Return _bbsList
        End Get
        Set(ByVal value As List(Of appointment_bb))
            _bbsList = value
        End Set
    End Property


    Private Sub BindingNavigatorAddNewItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click
        Dim frm As New frmBBS_Editor(pkey)
        frm.form_mode = frmBBS_Editor.enuFormMode.Insert
        frm.BBSMode = frmBBS_Editor.enuBBSMode.AppointmentEvnet
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If IsShow(frm.bbsObj) Then
                Dim idx As Integer = dsComments.Add(frm.bbsObj)
                dsComments.EndEdit()
                dsComments.Position = idx
                RaiseEvent OnCommentUpdated(frm.bbsObj)
            End If
        End If
    End Sub

    Function IsShow(ByVal sender As appointment_bb) As Boolean
        Dim retVal As Boolean = False
        If sender.start_date.HasValue AndAlso sender.end_date.HasValue Then
            If Date.Today >= sender.start_date AndAlso Date.Today <= sender.end_date Then
                retVal = True
            End If
        ElseIf Not sender.start_date.HasValue AndAlso Not sender.end_date.HasValue Then
            retVal = True
        ElseIf sender.start_date.HasValue Then
            If Date.Today >= sender.start_date Then
                retVal = True
            End If
        ElseIf sender.end_date.HasValue Then
            If DateTime.Today <= sender.end_date Then
                retVal = True
            End If
        End If
        Return retVal
    End Function

    Private Sub dsComments_PositionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dsComments.PositionChanged
        If dsComments.Position > -1 AndAlso dsComments.Current IsNot Nothing Then
            Dim obj As appointment_bb = dsComments.Current
            If obj.create_id = CurrentUser.instance.LoginInfo.emp_id _
            OrElse CurrentUser.instance.LoginInfo.Positions.Where(Function(p) p.position.Contains("系統管理")).Any Then
                BindingNavigatorDeleteItem.Enabled = True
            Else
                BindingNavigatorDeleteItem.Enabled = False
            End If
            btnBBSEdit.Enabled = True
        Else
            BindingNavigatorDeleteItem.Enabled = False
            btnBBSEdit.Enabled = False
        End If
    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click
        If MessageBox.Show("確定刪除此備註?", "備註刪除警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
            Exit Sub
        End If

        Dim obj As appointment_bb = dsComments.Current
        Dim orgStatus = obj.record_state
        obj.record_state = enuRecordState.Deleted
        Dim rs = ScheduleFactory.UpdateBBS(obj)
        If rs.IsSuccess Then
            RaiseEvent OnCommentUpdated(obj)
            dsComments.Remove(dsComments.Current)
            Factory.ShowBalloonTip("移除成功")
        Else
            obj.record_state = orgStatus
            Factory.ShowBalloonTip(rs.message, "移除失敗")
        End If
    End Sub

    Private Sub btnBBSEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBBSEdit.Click
        Dim frm As New frmBBS_Editor(pkey)
        frm.form_mode = frmBBS_Editor.enuFormMode.Update
        frm.BBSMode = frmBBS_Editor.enuBBSMode.AppointmentEvnet
        frm.bbsObj = dsComments.Current
        If frm.ShowDialog() = Windows.Forms.DialogResult.OK Then
            If frm.form_mode = frmBBS_Editor.enuFormMode.Delete Then
                RaiseEvent OnCommentUpdated(frm.bbsObj)
                dsComments.Remove(dsComments.Current)
            Else
                If Not IsShow(frm.bbsObj) Then
                    dsComments.Remove(dsComments.Current)
                Else
                    CType(dsComments.Current, appointment_bb).comment = frm.bbsObj.comment
                    CType(dsComments.Current, appointment_bb).start_date = frm.bbsObj.start_date
                    CType(dsComments.Current, appointment_bb).end_date = frm.bbsObj.end_date
                End If
            End If
            RaiseEvent OnCommentUpdated(frm.bbsObj)
            dsComments.EndEdit()
        End If
    End Sub

    Delegate Sub deleCommentUpdated(ByVal sender As appointment_bb)

    Event OnCommentUpdated As deleCommentUpdated

End Class
