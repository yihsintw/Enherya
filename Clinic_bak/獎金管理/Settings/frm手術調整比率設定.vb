Imports System.ComponentModel

Public Class frm手術調整比率設定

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

        For Each item In VersionList
            If Not item.ratioA.HasValue Then
                item.ratioA = 100
            End If
            If Not item.ratioB.HasValue Then
                item.ratioB = 100
            End If
        Next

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


    'Sub UpdateRatio()
    '    Dim dblSD_A As Double
    '    Dim dblSD_B As Double
    '    If Not Decimal.TryParse(txtSD_A.Text, dblSD_A) Then
    '        MessageBox.Show(LanguageTo("手術調整 A 比率必須為數字"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
    '        Exit Sub
    '    End If

    '    If Not Decimal.TryParse(txtSD_B.Text, dblSD_B) Then
    '        MessageBox.Show(LanguageTo("手術調整 B 比率必須為數字"), My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
    '        Exit Sub
    '    End If

    '    If comm_configs Is Nothing Then
    '        comm_configs = New List(Of comm_config)
    '    End If

    '    Dim qry = comm_configs.Where(Function(p) p.comm_type = "SDA").FirstOrDefault
    '    If qry IsNot Nothing Then
    '        qry.perc1 = dblSD_A
    '    Else
    '        Dim newPerc As New comm_config
    '        comm_configs.Add(newPerc)
    '        newPerc.pkey = Guid.NewGuid()
    '        newPerc.comm_type = "SDA"
    '        newPerc.perc1 = dblSD_A
    '    End If

    '    qry = comm_configs.Where(Function(p) p.comm_type = "SDB").FirstOrDefault
    '    If qry IsNot Nothing Then
    '        qry.perc1 = dblSD_B
    '    Else
    '        Dim newPerc As New comm_config
    '        comm_configs.Add(newPerc)
    '        newPerc.pkey = Guid.NewGuid()
    '        newPerc.comm_type = "SDB"
    '        newPerc.perc1 = dblSD_B
    '    End If

    '    Dim rs = CommFactory.UpdateSpecialDoctorRatio(comm_configs)
    '    If rs.IsSuccess Then
    '        Dim delList = VersionList.Where(Function(p) p.record_state = enuRecordState.Deleted)
    '        For Each item In delList
    '            VersionList.Remove(item)
    '        Next
    '        For Each item In VersionList
    '            item.record_state = enuRecordState.None
    '        Next
    '        Factory.ShowBalloonTip(LanguageTo("儲存成功"))
    '    Else
    '        MessageBox.Show(rs.message, My.Resources.Language.SystemWarning, MessageBoxButtons.OK)
    '    End If
    'End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "新增"
                Dim frm As New Selectors.frmSelectYrMonth()
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    Dim yr = frm.Yr
                    Dim mon = frm.Mon
                    If VersionList.Where(Function(p) p.yr = yr AndAlso p.mon = mon).Any Then
                        MessageBox.Show(String.Format("{0} 年 {1} 月 已經存在", yr, mon), "系統警告", MessageBoxButtons.OK)
                        For Each item In cboVer.Items
                            Dim dc As comm_operation_adjust_ratio = item.ListObject
                            If dc.yr = yr AndAlso dc.mon = mon Then
                                cboVer.SelectedItem = item
                                Exit For
                            End If
                        Next
                        Exit Sub
                    End If

                    Dim newVer As New comm_operation_adjust_ratio
                    With newVer
                        .pkey = Guid.NewGuid
                        .yr = yr
                        .mon = mon
                        .ratioA = 100
                        .ratioB = 100
                        .create_date = DateTime.Now
                        .create_name = CurrentUser.instance.LoginInfo.emp_name
                        .record_state = enuRecordState.Inserted
                        .display_name = ConvertToChiFormat(.yr, .mon)
                    End With

                    VersionList.Add(newVer)
                    cboVer.ResetDataSource()
                    cboVer.DataSource = VersionList.OrderByDescending(Function(p) p.last_day).ToList()
                    For Each item In cboVer.Items
                        Dim dc As comm_operation_adjust_ratio = item.ListObject
                        If dc.yr = yr AndAlso dc.mon = mon Then
                            cboVer.SelectedItem = item
                            Exit For
                        End If
                    Next

                    UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = True
                End If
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
        InitLoad()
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
                UpdateRatio()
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

                           cboVer.DataSource = VersionList
                           cboVer.DisplayMember = "display_name"
                           cboVer.ValueMember = "pkey"

                           If VersionList.Count > 0 Then
                               cboVer.SelectedIndex = 0
                           Else
                               txtYear.Text = String.Empty
                               txtMonth.Text = String.Empty
                               txtSD_A.Text = String.Empty
                               txtSD_B.Text = String.Empty
                               txtSD_A.Enabled = False
                               txtSD_B.Enabled = False
                           End If
                           UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = False
                       End Sub)
    End Sub

    Private Sub cboVer_LostFocus(sender As Object, e As EventArgs) Handles cboVer.LostFocus

    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        Dim dc As comm_operation_adjust_ratio = sender

        If dc.record_state <> enuRecordState.Inserted AndAlso dc.record_state <> enuRecordState.Deleted Then
            dc.record_state = enuRecordState.Modified
        End If
        UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = True
    End Sub

    Private Sub cboVer_SelectionChanged(sender As Object, e As EventArgs) Handles cboVer.SelectionChanged
        txtYear.DataBindings.Clear()
        txtMonth.DataBindings.Clear()
        txtSD_A.DataBindings.Clear()
        txtSD_B.DataBindings.Clear()
        If cboVer.SelectedItem IsNot Nothing Then
            Dim dc As comm_operation_adjust_ratio = cboVer.SelectedItem.ListObject

            txtYear.DataBindings.Add(New Binding("Text", dc, "yr", True, DataSourceUpdateMode.OnPropertyChanged))
            txtMonth.DataBindings.Add(New Binding("Text", dc, "mon", True, DataSourceUpdateMode.OnPropertyChanged))

            txtSD_A.DataBindings.Add(New Binding("Text", dc, "ratioA", True, DataSourceUpdateMode.OnPropertyChanged, 100))
            txtSD_B.DataBindings.Add(New Binding("Text", dc, "ratioB", True, DataSourceUpdateMode.OnPropertyChanged, 100))

            txtSD_A.Enabled = True
            txtSD_B.Enabled = True
            AddHandler dc.PropertyChanged, AddressOf OnPropertyChanged
        Else
            txtYear.Text = String.Empty
            txtMonth.Text = String.Empty

            txtSD_A.Text = String.Empty
            txtSD_B.Text = String.Empty
            txtSD_A.Enabled = False
            txtSD_B.Enabled = False
        End If
        'comm_configs = CommFactory.GetSpecialDoctorRatio()
        'Dim qryA = comm_configs.Where(Function(p) p.comm_type = "SDA").FirstOrDefault
        'If qryA Is Nothing Then
        '    qryA = New comm_config
        '    qryA.pkey = Guid.NewGuid
        '    qryA.comm_type = "SDA"
        '    qryA.perc1 = 100
        '    comm_configs.Add(qryA)
        'End If

        'Dim qryB = comm_configs.Where(Function(p) p.comm_type = "SDB").FirstOrDefault
        'If qryB Is Nothing Then
        '    qryB = New comm_config
        '    qryB.pkey = Guid.NewGuid
        '    qryB.comm_type = "SDB"
        '    qryB.perc1 = 100
        '    comm_configs.Add(qryB)
        'End If

        'txtSD_A.DataBindings.Add(New Binding("Text", qryA, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 100))
        'txtSD_B.DataBindings.Add(New Binding("Text", qryB, "perc1", True, DataSourceUpdateMode.OnPropertyChanged, 100))

        'UltraToolbarsManager1.Tools("儲存").SharedProps.Enabled = False
    End Sub
End Class