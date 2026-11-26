Imports System.ComponentModel

Public Class frm外部人員轉介比率設定

    Private _verList As List(Of comm_operation_adjust_ratio)
    Public Property VersionList() As List(Of comm_operation_adjust_ratio)
        Get
            Return _verList
        End Get
        Set(ByVal value As List(Of comm_operation_adjust_ratio))
            _verList = value
        End Set
    End Property

    Private _comm_configs As List(Of comm_config)
    Public Property comm_configs() As List(Of comm_config)
        Get
            Return _comm_configs
        End Get
        Set(ByVal value As List(Of comm_config))
            _comm_configs = value
        End Set
    End Property

    Sub UpdateRatio()
        'Dim dblSD_A As Double
        'Dim dblSD_B As Double
        'If Not Decimal.TryParse(txtSD_A.Text, dblSD_A) Then
        '    MessageBox.Show(LanguageTo("手術調整 A 比率必須為數字"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        'If Not Decimal.TryParse(txtSD_B.Text, dblSD_B) Then
        '    MessageBox.Show(LanguageTo("手術調整 B 比率必須為數字"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
        '    Exit Sub
        'End If



        Dim rs = CommFactory.UpdateOperationAdjustVersions(VersionList)
        If rs.IsSuccess Then
            Dim delList = VersionList.Where(Function(p) p.record_state = enuRecordState.Deleted)
            For Each item In delList
                VersionList.Remove(item)
            Next
            For Each item In VersionList
                item.record_state = enuRecordState.None
            Next
            Factory.ShowBalloonTip(LangTo("儲存成功"))
            UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = False
        Else
            MessageBox.Show(rs.message, My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
        End If
    End Sub

    Sub AddReferralRate()
        Dim referralUserName = txtReferralUserName.Text & ""
        Dim referralRate = txtReferralRate.Text & ""
        If String.IsNullOrEmpty(referralUserName) Then
            MessageBox.Show("外部人員不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        If String.IsNullOrEmpty(referralRate) Then
            MessageBox.Show("轉介利率不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim dblValue As Double
        If Not Double.TryParse(referralRate, dblValue) Then
            MessageBox.Show("轉介利率必須為數值", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If


        If ReferralDataSource.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted AndAlso p.ReferralUserName = referralUserName).Any Then
            MessageBox.Show("外部員工姓名己存在", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim svrDate = Factory.ServerDateTime

        Dim newReferral As New ord010_ReferralRate
        newReferral.Pkey = Guid.NewGuid
        newReferral.ReferralUserName = referralUserName
        newReferral.ReferralRate = dblValue / 100
        newReferral.RecordState = BaseBeauty.enuRecordState.Inserted
        newReferral.CreateDate = svrDate
        newReferral.CreateUser = CurrentUser.instance.LoginInfo.emp_name

        ReferralDataSource.Add(newReferral)

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Public Property ReferralDataSource As List(Of ord010_ReferralRate)
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "新增"
                AddReferralRate()
            Case "取消"
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
            Case "儲存"
                UpdateRatio()
        End Select
    End Sub

    Private Sub frm手術調整比率設定_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        If e.KeyCode = Keys.Escape Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End If
    End Sub

    Private Sub frm手術調整比率設定_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData()
    Sub InitLoad()
        If Not bwVerLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwVerLoad.RunWorkerAsync()
        End If

    End Sub

    Private Sub frm手術調整比率設定_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                AddReferralRate()
        End Select
    End Sub

    Private Sub bwVerLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwVerLoad.DoWork
        VersionList = CommFactory.GetOperationAdjustVersions()
    End Sub

    Function ConvertToChiFormat(yr As Integer?, mon As Integer?) As String
        Dim retVal As String = ""
        If yr.HasValue AndAlso mon.HasValue Then
            retVal = String.Format("{0} 年 {1} 月", yr.Value, mon.Value.ToString().PadLeft(2, "0"))
        Else
            retVal = ""
        End If
        Return LangTo(retVal)
    End Function
    Private Sub bwVerLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwVerLoad.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           'If VersionList.Count = 0 Then
                           '    Dim Ver As New comm_operation_adjust_ratio
                           '    Ver.pkey = Guid.NewGuid
                           '    Ver.yr = 2015
                           '    Ver.mon = 10
                           '    Ver.ratioA = 100
                           '    Ver.ratioB = 100
                           '    VersionList.Add(Ver)
                           'End If

                           For Each item In VersionList
                               item.display_name = ConvertToChiFormat(item.yr, item.mon)
                           Next


                           UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = False
                       End Sub)
    End Sub

    Private Sub cboVer_LostFocus(sender As Object, e As EventArgs)

    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        Dim dc As comm_operation_adjust_ratio = sender

        If dc.record_state <> enuRecordState.Inserted AndAlso dc.record_state <> enuRecordState.Deleted Then
            dc.record_state = enuRecordState.Modified
        End If
        UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = True
    End Sub


End Class