Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinTree

Public Class frm程式權限控管
    Enum enuPermType
        個人權限
        職稱權限
    End Enum

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Dim InitPermType As enuPermType = enuPermType.職稱權限
    Dim InitAppCode As String = ""
    Sub New(permType As enuPermType, app_code As String)
        Me.New()
        InitPermType = permType
        InitAppCode = app_code

        Select Case InitPermType
            Case enuPermType.職稱權限
                tabPermType.Tabs(0).Selected = True
            Case enuPermType.個人權限
                tabPermType.Tabs(1).Selected = True
        End Select
    End Sub

    Private _is_data_dirty As Boolean = False
    Public Property is_data_dirty() As Boolean
        Get
            Return _is_data_dirty
        End Get
        Set(ByVal value As Boolean)
            _is_data_dirty = value
        End Set
    End Property

    Private _permissionList As List(Of sec_positions_app)
    Public Property permissionList() As List(Of sec_positions_app)
        Get
            Return _permissionList
        End Get
        Set(ByVal value As List(Of sec_positions_app))
            _permissionList = value
        End Set
    End Property
    Private _permEmpList As List(Of sec_users_app)
    Public Property PermEmpList() As List(Of sec_users_app)
        Get
            Return _permEmpList
        End Get
        Set(ByVal value As List(Of sec_users_app))
            _permEmpList = value
        End Set
    End Property

    Private _EmpList As List(Of LookupString)
    Public Property EmpList() As List(Of LookupString)
        Get
            Return _EmpList
        End Get
        Set(ByVal value As List(Of LookupString))
            _EmpList = value
        End Set
    End Property

    Private _positionList As List(Of sec_Position)
    Public Property positionList() As List(Of sec_Position)
        Get
            Return _positionList
        End Get
        Set(ByVal value As List(Of sec_Position))
            _positionList = value
        End Set
    End Property

    Private Sub frmPosPermissionInApp_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If is_data_dirty = True Then
            If MessageBox.Show("尚有未儲存的變更資料" & vbCrLf & vbCrLf & "確定要關閉?", "", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
            End If
        End If

        pb.Hide()
        bwLoadApp = Nothing
        bwLoadPosition = Nothing
        bwLoadPermission = Nothing
    End Sub

    Private Sub frmPosPermissionInApp_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        pb.ShowLoadingBar()
        treApps.Enabled = False
        bwLoadPosition.RunWorkerAsync()
        bwLoadApp.RunWorkerAsync()
        bwLoadPermission.RunWorkerAsync()
    End Sub

    ''' <summary>
    ''' 載入權限列表
    ''' </summary>
    ''' <remarks></remarks>
    Sub LoadPermissions()
        permissionList = Emp.GetPositionsInApp
        For Each item In permissionList
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
        Next
    End Sub

    Sub OnINotifyPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
        is_data_dirty = True
    End Sub


    Dim pb As New frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "mnuSave"
                grdPermission.PerformAction(UltraGridAction.ExitEditMode)
                grdPermP.PerformAction(UltraGridAction.ExitEditMode)
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("更新資料中...")
                    bwUpdate.RunWorkerAsync()
                End If

                'Dim rs = Emp.UpdatePositionsInApp(permissionList)
                'If rs.IsSuccess Then
                '    Try
                '        For Each item In permissionList.Where(Function(p) p.is_deleted = True).ToList()
                '            permissionList.Remove(item)
                '        Next
                '        Factory.ShowBalloonTip("職位權限列表更新完成")
                '        is_data_dirty = False
                '        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False
                '    Catch ex As Exception
                '        Factory.ShowBalloonTip(ex.Message)
                '    End Try

                'Else
                '    Factory.ShowBalloonTip(rs.message, "更新失敗")
                'End If
        End Select
    End Sub

    'Private Sub grdApp_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
    '    If grdApp.Selected.Rows.Count > 0 Then
    '        Dim app_code As String = grdApp.Selected.Rows(0).GetCellValue("app_code")
    '        Dim qry = permissionList.Where(Function(p) p.app_code = app_code).ToList
    '        dsPermission.Rows.SetCount(qry.Count)
    '        For i As Integer = 0 To qry.Count - 1
    '            With grdPermission.Rows(i)
    '                .Tag = qry(i)
    '                .Cells("pkey").Value = qry(i).pkey
    '                .Cells("position_id").Value = qry(i).position_id
    '                .Cells("position").Value = qry(i).position
    '                .Cells("enable_access").Value = qry(i).enable_access
    '                .Cells("enable_modify").Value = qry(i).enable_modify
    '                .Cells("enable_delete").Value = qry(i).enable_delete
    '                .Cells("enable_insert").Value = qry(i).enable_insert

    '                .Cells("is_deleted").Value = qry(i).is_deleted
    '                If Not qry(i).is_deleted Then
    '                    .Hidden = False
    '                Else
    '                    .Hidden = True
    '                End If
    '                If qry(i).position.Contains("系統管理") Then
    '                    ' .Activation = Activation.NoEdit
    '                End If
    '            End With
    '        Next
    '        If grdPermission.Selected.Rows.Count > 0 Then
    '            grdPermission.Selected.Rows(0).Selected = False
    '        End If

    '        'Dim qryAvailPos = positionList.Where(Function(p) qry.Where(Function(pp) pp.is_deleted = False).Select(Function(pp) pp.position_id).ToList().Contains(p.position_id) = False).ToList()
    '        'dsPosition.Rows.SetCount(qryAvailPos.Count)
    '        'For i As Integer = 0 To qryAvailPos.Count - 1
    '        '    With grdPosition.Rows(i)
    '        '        .Tag = qryAvailPos(i)
    '        '        .Cells("position_id").Value = qryAvailPos(i).position_id
    '        '        .Cells("position").Value = qryAvailPos(i).position
    '        '    End With
    '        'Next
    '        UpdateAvailablePositions()
    '    End If
    'End Sub

    Private Sub grdPermission_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdPermission.AfterCellUpdate
        Select Case e.Cell.Column.Key.ToLower()
            Case "enable_access"
                CType(e.Cell.Row.Tag, sec_positions_app).enable_access = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_modify"
                CType(e.Cell.Row.Tag, sec_positions_app).enable_modify = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_delete"
                CType(e.Cell.Row.Tag, sec_positions_app).enable_delete = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_insert"
                CType(e.Cell.Row.Tag, sec_positions_app).enable_insert = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_print"
                CType(e.Cell.Row.Tag, sec_positions_app).enable_print = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_viewall"
                CType(e.Cell.Row.Tag, sec_positions_app).enable_viewall = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
        End Select

    End Sub

    Private Sub grdPermission_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdPermission.AfterRowsDeleted
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
        UpdateAvailableList()
    End Sub


    Private Sub grdPermission_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdPermission.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Where(Function(p) p.Cells("position").Value.ToString().Contains("系統管理")).Any Then
            e.Cancel = True
            MessageBox.Show("[系統管理員] 無法被移除", "系統警告")
            Exit Sub
        End If
        If MessageBox.Show(String.Format("確定移除 [{0}] 個職位權限?", e.Rows.Count), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            For Each item In e.Rows
                CType(item.Tag, sec_positions_app).is_deleted = True
                is_data_dirty = True
            Next
        Else
            e.Cancel = True
        End If
    End Sub

    ''' <summary>
    ''' 更新可用的職位
    ''' </summary>
    ''' <remarks></remarks>
    Sub UpdateAvailableList()
        Dim qry = grdPermission.Rows.Select(Function(p) p.Tag).ToList()
        Dim qryAvailPos = positionList.Where(Function(p) qry.Where(Function(pp) pp.is_deleted = False).Select(Function(pp) pp.position_id).ToList().Contains(p.position_id) = False).ToList()
        dsPosition.Rows.Clear()
        dsPosition.Rows.SetCount(qryAvailPos.Count)
        For i As Integer = 0 To qryAvailPos.Count - 1
            Dim gr = grdPosition.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = qryAvailPos(i)
            dr.Tag = qryAvailPos(i)
            With gr
                .Cells("position_id").Value = qryAvailPos(i).position_id
                .Cells("position").Value = qryAvailPos(i).position
            End With
            gr.Update()
        Next
        If grdPosition.Selected.Rows.Count > 0 Then
            grdPosition.Selected.Rows(0).Selected = False
        End If

        Dim qryP As List(Of sec_users_app) = grdPermP.Rows.Select(Function(p) CType(p.Tag, sec_users_app)).ToList()
        Dim qryAvailEmp = EmpList.Where(Function(p) qryP.Where(Function(pp) pp.is_deleted = False).Select(Function(pp) pp.emp_id).ToList().Contains(p.code) = False).ToList()
        dsEmp.Rows.Clear()
        dsEmp.Rows.SetCount(qryAvailEmp.Count)
        For i As Integer = 0 To qryAvailEmp.Count - 1
            Dim gr = grdEmp.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = qryAvailEmp(i)
            dr.Tag = qryAvailEmp(i)
            With gr
                .Cells("emp_id").Value = qryAvailEmp(i).code
                .Cells("emp_name").Value = qryAvailEmp(i).descr
                .Tag = qryAvailEmp(i)
            End With
            gr.Update()
        Next
        If grdEmp.Selected.Rows.Count > 0 Then
            grdEmp.Selected.Rows(0).Selected = False
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub grdPosition_DragOver(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdPosition.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(sec_Position) Then
            e.Effect = DragDropEffects.None
        Else
            e.Effect = DragDropEffects.Move
        End If
    End Sub

    Private Sub grdPosition_SelectionDrag(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles grdPosition.SelectionDrag
        grdPosition.DoDragDrop(grdPosition.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdPermission_CellChange(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdPermission.CellChange
        e.Cell.Row.Update()
    End Sub

    Private Sub grdPermission_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdPermission.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim position_id As Integer
        For Each item As UltraGridRow In SelRows
            position_id = item.GetCellValue("position_id")
            Dim qry = grdPermission.Rows.Where(Function(p) p.GetCellValue("position_id") = position_id).ToList
            If qry.Count = 0 Then
                Dim dr = grdPermission.Rows.Band.AddNew
                Dim app_code As String = CType(treApps.ActiveNode.Tag, sec_app).app_code '   grdApp.Selected.Rows(0).GetCellValue("app_code")
                Dim perm As New sec_positions_app
                AddHandler CType(perm, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
                perm.pkey = Guid.NewGuid
                perm.position_id = position_id
                perm.position = item.GetCellValue("position")
                perm.app_code = app_code
                perm.enable_access = True
                If perm.position = "系統管理員" Then
                    perm.enable_modify = True
                    perm.enable_delete = True
                    perm.enable_insert = True
                    perm.enable_print = True
                    perm.enable_viewall = True
                Else
                    perm.enable_modify = False
                    perm.enable_delete = False
                    perm.enable_insert = False
                    perm.enable_print = False
                    perm.enable_viewall = False
                End If

                perm.is_deleted = False

                With perm
                    permissionList.Add(perm)
                    dr.Tag = perm
                    dr.Cells("pkey").Value = .pkey
                    dr.Cells("app_code").Value = .app_code
                    dr.Cells("position_id").Value = .position_id
                    dr.Cells("position").Value = .position
                    dr.Cells("enable_access").Value = .enable_access
                    dr.Cells("enable_modify").Value = .enable_modify
                    dr.Cells("enable_delete").Value = .enable_delete
                    dr.Cells("enable_insert").Value = .enable_insert
                    dr.Cells("enable_print").Value = .enable_print
                    dr.Cells("enable_viewall").Value = .enable_viewall
                    dr.Cells("is_deleted").Value = .is_deleted
                End With
                dr.Update()
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
            End If
        Next
        UpdateAvailableList()
    End Sub

    Private Sub grdPermission_DragOver(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdPermission.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(sec_positions_app) Then
            e.Effect = DragDropEffects.None
        Else
            e.Effect = DragDropEffects.Move
        End If
    End Sub


    Private Sub grdPermission_SelectionDrag(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles grdPermission.SelectionDrag
        grdPermission.DoDragDrop(grdPermission.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        For Each item In permissionList
            If Not item.enable_access.HasValue Then
                item.enable_access = False
            End If
            If Not item.enable_delete.HasValue Then
                item.enable_delete = False
            End If
            If Not item.enable_insert.HasValue Then
                item.enable_insert = False
            End If
            If Not item.enable_modify.HasValue Then
                item.enable_modify = False
            End If
            If Not item.enable_print.HasValue Then
                item.enable_print = False
            End If
            If Not item.enable_viewall.HasValue Then
                item.enable_viewall = False
            End If
        Next

        dim modAppList = AppList.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Modified).ToList
        Dim rs As new ReturnStatus() With {.IsSuccess = True }
        If modAppList.Count > 0 Then
            rs = Emp.UpdateAppDeviceLimited(modAppList)
            If rs.IsSuccess Then
                For each item In modAppList
                    item.RecordState = BaseBeauty.enuRecordState.None
                Next
            End If
        End If
        If rs.IsSuccess Then
            rs = Emp.UpdateDevicesInApp(DeviceList)
            If rs.IsSuccess Then
                rs = Emp.UpdatePositionsInApp(permissionList)
                If rs.IsSuccess Then
                    rs = Emp.UpdateUsersInApp(PermEmpList)
                End If
            End If
        End If

        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            UpdateBackToMain(e.Result)
                        End Sub)
        Else
            UpdateBackToMain(e.Result)
        End If
    End Sub

    Sub UpdateBackToMain(rs As ReturnStatus)
        pb.Hide()
        If rs.IsSuccess Then
            Try
                For Each item In permissionList.Where(Function(p) p.is_deleted = True).ToList()
                    permissionList.Remove(item)
                Next
                For Each item In PermEmpList.Where(Function(p) p.is_deleted - True).ToList
                    PermEmpList.Remove(item)
                Next
                Factory.ShowBalloonTip("職位權限列表更新完成")
                is_data_dirty = False
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False
            Catch ex As Exception
                Factory.ShowBalloonTip(ex.Message)
            End Try

        Else
            Factory.ShowBalloonTip(rs.message, "更新失敗")
        End If
    End Sub

    Private Sub bwLoadPosition_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPosition.DoWork
        positionList = Factory.GetPositions.Where(Function(p) p.position <> "系統管理員").ToList()
        EmpList = Emp.GetAvailableEmp.OrderBy(Function(p) p.descr).ToList
    End Sub

    Private Sub bwLoadPermission_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPermission.DoWork
        permissionList = Emp.GetPositionsInApp
        For Each item In permissionList
            If Not item.enable_print.HasValue Then
                item.enable_print = False
            End If
            If Not item.enable_viewall.HasValue Then
                item.enable_viewall = False
            End If
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
        Next

        PermEmpList = Emp.GetEmpsInApp()
        For Each item In PermEmpList
            If Not item.enable_viewall.HasValue Then
                item.enable_viewall = False
            End If
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
        Next
    End Sub

    Private Sub bwLoadApp_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadApp.DoWork
        Dim lst = Emp.GetApp
        DeviceList = Emp.GetDevicesInApp()
        For Each item In DeviceList
            item.RecordState = BaseBeauty.enuRecordState.None
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
        Next

        For Each item In lst
            item.RecordState = BaseBeauty.enuRecordState.None
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
        Next
        e.Result = lst
    End Sub

    Sub SetTreeNodes(ByRef parentNode As UltraTreeNode, appList As List(Of sec_app))
        Dim lvl = CType(parentNode.Tag, sec_app).lvl + 1
        'Dim grp As String = parentNode.Text
        Dim parent_code = CType(parentNode.Tag, sec_app).app_code
        Dim lvl1List = appList.Where(Function(p) p.disabled = False AndAlso p.lvl = lvl AndAlso (p.parent_code & "").ToLower = parent_code.ToLower).OrderBy(Function(p) p.sub_sort).ToList
        For Each lvl1 In lvl1List
            Dim app_code = lvl1.app_code
            If String.IsNullOrEmpty(app_code) Then
                Continue For
            End If
            Dim childNode As New UltraTreeNode(lvl1.app_code, String.Format("{0}({1})", lvl1.app_name, lvl1.app_code.ToUpper()))
            childNode.Tag = lvl1
            parentNode.Nodes.Add(childNode)
            If lvl1.is_menu Then
                SetTreeNodes(childNode, appList)
            End If
        Next
    End Sub

    Public Property AppList As List(Of sec_app)

    Private Sub bwLoadApp_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadApp.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          AppList = e.Result

                                          For Each item In AppList
                                              item.app_name = LangTo(item.app_name)
                                          Next

                                          Dim qryRoot = AppList.Where(Function(p) p.disabled = False AndAlso p.lvl = 0).OrderBy(Function(p) p.sub_sort).ToList
                                          For Each item In qryRoot
                                              Dim lvl As Integer = 0
                                              Dim RootNode As New UltraTreeNode
                                              RootNode.Text = String.Format("{0}({1})", item.app_name, item.app_code.ToUpper)
                                              If Not String.IsNullOrEmpty(item.app_code & "") Then
                                                  RootNode.Key = item.app_code
                                              End If
                                              RootNode.Tag = item

                                              treApps.Nodes.Add(RootNode)
                                              If item.is_menu Then
                                                  SetTreeNodes(RootNode, AppList)
                                              End If

                                          Next
                                          treApps.Update()


                                          If Not bwLoadApp.IsBusy _
                                              AndAlso Not bwLoadPermission.IsBusy _
                                              AndAlso Not bwLoadPosition.IsBusy Then
                                              pb.Hide()
                                              treApps.Enabled = True ' grdApp.Enabled = True
                                          End If
                                      End Sub))
    End Sub

    Private Sub bwLoadPosition_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadPosition.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          If Not bwLoadApp.IsBusy _
                                              AndAlso Not bwLoadPermission.IsBusy _
                                              AndAlso Not bwLoadPosition.IsBusy Then
                                              pb.Hide()
                                              treApps.Enabled = True ' grdApp.Enabled = True
                                          End If
                                      End Sub
                                      ))
    End Sub

    Private Sub bwLoadPermission_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadPermission.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          If Not bwLoadApp.IsBusy _
                                              AndAlso Not bwLoadPermission.IsBusy _
                                              AndAlso Not bwLoadPosition.IsBusy Then
                                              pb.Hide()
                                              'grdApp.Enabled = True
                                              treApps.Enabled = True
                                          End If
                                      End Sub
                                      ))
    End Sub

    Private Sub treApps_AfterSelect(sender As Object, e As SelectEventArgs) Handles treApps.AfterSelect
        If e.NewSelections.Count > 0 Then
            Dim cnode = e.NewSelections(0)
            Dim sa As sec_app = cnode.Tag
            Dim appCode = sa.app_code
            Dim dc = AppList.FirstOrDefault(Function(p) p.app_code = appCode)
            Dim app_code As String = appCode

            Dim lvl As Integer = dc.lvl

            Dim qry = permissionList.Where(Function(p) (p.app_code & "").ToLower = app_code.ToLower AndAlso p.is_deleted = False).ToList
            Dim qryP = PermEmpList.Where(Function(p) (p.app_code & "").ToLower = app_code.ToLower AndAlso p.is_deleted = False).ToList

            dsPermission.Rows.Clear()
            dsPermission.Rows.SetCount(qry.Count)
            If cnode.Tag IsNot Nothing Then
                Dim app As sec_app = cnode.Tag
                grdPermission.DisplayLayout.Bands(0).Header.Caption = String.Format("職稱權限列表 - {0}", app.app_name)
                grdPermP.DisplayLayout.Bands(0).Header.Caption = String.Format("個人權限列表 - {0}", app.app_name)
                lblDeviceLimited.Text = String.Format("啟動  [{0}]僅限於下列設備使用 ", app.app_name)
            Else
                grdPermission.DisplayLayout.Bands(0).Header.Caption = String.Format("職稱權限列表 - {0}", cnode.Text)
                grdPermP.DisplayLayout.Bands(0).Header.Caption = String.Format("個人權限列表 - {0}", cnode.Text)
                lblDeviceLimited.Text = String.Format("啟動  [{0}]僅限於下列設備使用 ", cnode.Text)
            End If

            For i As Integer = 0 To qry.Count - 1
                Dim gr = grdPermission.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = qry(i)
                dr.Tag = qry(i)
                With dr

                    .SetCellValue("pkey", qry(i).pkey)
                    .SetCellValue("position_id", qry(i).position_id)
                    .SetCellValue("position", qry(i).position)
                    .SetCellValue("enable_access", qry(i).enable_access)
                    .SetCellValue("enable_modify", qry(i).enable_modify)
                    .SetCellValue("enable_delete", qry(i).enable_delete)
                    .SetCellValue("enable_insert", qry(i).enable_insert)
                    .SetCellValue("enable_print", qry(i).enable_print)
                    .SetCellValue("enable_viewall", qry(i).enable_viewall)
                End With
                gr.Update()
            Next
            If grdPermission.Selected.Rows.Count > 0 Then
                grdPermission.Selected.Rows(0).Selected = False
            End If

            dsPermP.Rows.Clear()
            dsPermP.Rows.SetCount(qryP.Count)
            For i As Integer = 0 To qryP.Count - 1
                Dim gr = grdPermP.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = qryP(i)
                dr.Tag = qryP(i)
                With dr
                    .SetCellValue("pkey", qryP(i).pkey)
                    .SetCellValue("emp_id", qryP(i).emp_id)
                    .SetCellValue("emp_name", qryP(i).emp_name)
                    .SetCellValue("enable_access", qryP(i).enable_access)
                    .SetCellValue("enable_modify", qryP(i).enable_modify)
                    .SetCellValue("enable_delete", qryP(i).enable_delete)
                    .SetCellValue("enable_insert", qryP(i).enable_insert)
                    .SetCellValue("enable_print", qryP(i).enable_print)
                    .SetCellValue("enable_viewall", qryP(i).enable_viewall)
                End With
                gr.Update()
            Next
            If grdPermission.Selected.Rows.Count > 0 Then
                grdPermission.Selected.Rows(0).Selected = False
            End If

            If grdPermP.Selected.Rows.Count > 0 Then
                grdPermP.Selected.Rows(0).Selected = False
            End If

            'chkDeviceLimited.DataBindings.Add(New Binding("Checked",dc, "DeviceLimited"))

            chkDeviceLimited.Tag = dc
            chkDeviceLimited.Checked = dc.DeviceLimited

            If dc.DeviceLimited Then
                tabPermType.Tabs(2).Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                tabPermType.Tabs(2).Text = "[啟動] 僅限於指定的設備上使用"

            Else
                tabPermType.Tabs(2).Appearance.BackColor = Drawing.Color.Transparent
                tabPermType.Tabs(2).Text = "[關閉] 僅限於指定的設備上使用"
            End If

            LoadDeviceGrid()


            UpdateAvailableList()

        End If


    End Sub

    Private Sub treApps_Click(sender As Object, e As EventArgs) Handles treApps.Click

    End Sub

    'Private Function grdApp() As Object
    '    Throw New NotImplementedException
    'End Function

    Private Sub grdEmp_SelectionDrag(sender As Object, e As CancelEventArgs) Handles grdEmp.SelectionDrag
        CType(sender, UltraGrid).DoDragDrop(CType(sender, UltraGrid).Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdPermP_SelectionDrag(sender As Object, e As CancelEventArgs) Handles grdPermP.SelectionDrag
        CType(sender, UltraGrid).DoDragDrop(CType(sender, UltraGrid).Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdPermP_DragOver(sender As Object, e As DragEventArgs) Handles grdPermP.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(LookupString) Then
            e.Effect = DragDropEffects.Move
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdEmp_DragOver(sender As Object, e As DragEventArgs) Handles grdEmp.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(sec_users_app) Then
            e.Effect = DragDropEffects.Move
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdPermP_DragDrop(sender As Object, e As DragEventArgs) Handles grdPermP.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim emp_id As String
        Dim emp_name As String
        For Each item As UltraGridRow In SelRows
            Dim empObj As LookupString = item.Tag
            emp_id = empObj.code
            emp_name = empObj.descr
            If Not grdPermP.Rows.Where(Function(p) CType(p.Tag, sec_users_app).emp_id = emp_id).Any Then
                Dim gr = grdPermP.Rows.Band.AddNew
                Dim dr As UltraDataRow = gr.ListObject

                Dim app_code As String = CType(treApps.ActiveNode.Tag, sec_app).app_code '   grdApp.Selected.Rows(0).GetCellValue("app_code")
                Dim perm As New sec_users_app
                AddHandler CType(perm, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
                perm.pkey = Guid.NewGuid
                perm.emp_id = emp_id
                perm.emp_name = emp_name
                perm.app_code = app_code
                perm.enable_access = True
                perm.enable_modify = False
                perm.enable_delete = False
                perm.enable_insert = False
                perm.enable_print = False
                perm.enable_viewall = False
                perm.is_deleted = False
                gr.Tag = perm
                dr.Tag = perm
                With perm
                    PermEmpList.Add(perm)
                    gr.Cells("pkey").Value = .pkey
                    gr.Cells("app_code").Value = .app_code
                    gr.Cells("emp_id").Value = .emp_id
                    gr.Cells("emp_name").Value = .emp_name
                    gr.Cells("enable_access").Value = .enable_access
                    gr.Cells("enable_modify").Value = .enable_modify
                    gr.Cells("enable_delete").Value = .enable_delete
                    gr.Cells("enable_insert").Value = .enable_insert
                    gr.Cells("enable_print").Value = .enable_print
                    gr.Cells("enable_viewall").Value = .enable_viewall
                    gr.Cells("is_deleted").Value = .is_deleted
                End With
                gr.Update()
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
            End If
        Next
        UpdateAvailableList()
    End Sub

    Private Sub grdPermP_AfterCellUpdate(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdPermP.AfterCellUpdate
        Select Case e.Cell.Column.Key.ToLower()
            Case "enable_access"
                CType(e.Cell.Row.Tag, sec_users_app).enable_access = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_modify"
                CType(e.Cell.Row.Tag, sec_users_app).enable_modify = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_delete"
                CType(e.Cell.Row.Tag, sec_users_app).enable_delete = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_insert"
                CType(e.Cell.Row.Tag, sec_users_app).enable_insert = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_print"
                CType(e.Cell.Row.Tag, sec_users_app).enable_print = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
            Case "enable_viewall"
                CType(e.Cell.Row.Tag, sec_users_app).enable_viewall = IIf(e.Cell.Value Is DBNull.Value, False, e.Cell.Value)
        End Select
    End Sub

    Private Sub grdPermP_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdPermP.AfterRowsDeleted
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
        UpdateAvailableList()
    End Sub

    Private Sub grdPermP_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdPermP.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除 [{0}] 個個權限?", e.Rows.Count), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            For Each item In e.Rows
                CType(item.Tag, sec_users_app).is_deleted = True
                is_data_dirty = True
            Next
        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub grdPermP_CellChange(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdPermP.CellChange
        e.Cell.Row.Update()
    End Sub

    Private Sub treApps_EnabledChanged(sender As Object, e As EventArgs) Handles treApps.EnabledChanged
        If treApps.Enabled Then


            If Not String.IsNullOrEmpty(InitAppCode) Then
                Dim nodeObj = treApps.GetNodeByKey(InitAppCode)
                If nodeObj IsNot Nothing Then
                    Select Case CType(nodeObj.Tag, sec_app).lvl
                        Case 1
                            If nodeObj.Parent IsNot Nothing Then
                                nodeObj.Parent.Expanded = True
                            End If
                        Case 2
                            If nodeObj.Parent IsNot Nothing Then
                                nodeObj.Parent.Expanded = True
                                If nodeObj.Parent.Parent IsNot Nothing Then
                                    nodeObj.Parent.Parent.Expanded = True
                                End If
                            End If
                        Case 3
                            If nodeObj.Parent IsNot Nothing Then
                                nodeObj.Parent.Expanded = True
                                If nodeObj.Parent.Parent IsNot Nothing Then
                                    nodeObj.Parent.Parent.Expanded = True
                                    If nodeObj.Parent.Parent.Parent IsNot Nothing Then
                                        nodeObj.Parent.Parent.Parent.Expanded = True
                                    End If
                                End If
                            End If
                    End Select
                    nodeObj.Selected = True
                    treApps.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub chkDeviceLimited_Click(sender As Object, e As EventArgs) Handles chkDeviceLimited.Click

    End Sub

    Private Sub chkDeviceLimited_AfterCheckStateChanged(sender As Object, e As EventArgs) Handles chkDeviceLimited.AfterCheckStateChanged
        'Dim dc As sec_app = chkDeviceLimited.Tag
        'Dim appCode = dc.app_code
        'Dim app = AppList.FirstOrDefault(Function(p) p.app_code = appCode)
        'If app IsNot Nothing Then
        '    app.DeviceLimited = chkDeviceLimited.Checked
        '    app.RecordState = BaseBeauty.enuRecordState.Modified 
        'End If
    End Sub

    Private Sub chkDeviceLimited_CheckedValueChanged(sender As Object, e As EventArgs) Handles chkDeviceLimited.CheckedValueChanged
        Dim dc As sec_app = chkDeviceLimited.Tag
        Dim appCode = dc.app_code
        Dim app = AppList.FirstOrDefault(Function(p) p.app_code = appCode)
        If app IsNot Nothing Then
            app.DeviceLimited = chkDeviceLimited.Checked
            app.RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub chkDeviceLimited_Paint(sender As Object, e As PaintEventArgs) Handles chkDeviceLimited.Paint
        If chkDeviceLimited.Tag IsNot Nothing Then
            Dim dc As sec_app = chkDeviceLimited.Tag
            If dc.DeviceLimited Then
                tabPermType.Tabs(2).Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                tabPermType.Tabs(2).Text = "[啟動] 僅限於指定的設備上使用"

            Else
                tabPermType.Tabs(2).Appearance.BackColor = Drawing.Color.Transparent
                tabPermType.Tabs(2).Text = "[關閉] 僅限於指定的設備上使用"
            End If
        End If
    End Sub

    Public Property DeviceList As List(Of sec_devices_app)
    Private Sub btnAddCurrentComp_Click(sender As Object, e As EventArgs) Handles btnAddCurrentComp.Click
        Dim dc As sec_app = chkDeviceLimited.Tag
        Dim appCode = dc.app_code
        Dim currentComp = Trim(My.Computer.Name & "").ToUpper()
        Dim svrDate = Factory.ServerDateTime
        Dim currentUser = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
        Dim obj As New sec_devices_app With {
                .AppCode = appCode,
                .DeviceName = currentComp,
                .CreateUser = currentUser,
                .CreateDate = svrDate}

        OnINotifyPropertyChanged(Nothing, Nothing)
        DeviceList.Add(obj)

        LoadDeviceGrid()
    End Sub

    Sub LoadDeviceGrid()
        Dim dcApp As sec_app = chkDeviceLimited.Tag
        Dim appCode = dcApp.app_code
        If DeviceList Is Nothing Then
            DeviceList = New List(Of sec_devices_app)
        End If
        Dim lst = DeviceList.Where(Function(p) p.AppCode = appCode).OrderBy(Function(p) p.DeviceName)
        dsList.Rows.Clear()
        dsList.Rows.SetCount(lst.Count)

        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sec_devices_app = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("CompName", dc.DeviceName)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate.ToString("yyyy年MM月dd日"))
            gr.Update()

        Next
    End Sub

    Private Sub btnAddOtherComp_Click(sender As Object, e As EventArgs) Handles btnAddOtherComp.Click
        Dim dc As sec_app = chkDeviceLimited.Tag
        Dim appCode = dc.app_code
        Dim frm As New frmAddDeviceName
        frm.AppCode = appCode
        frm.ExecList = DeviceList.Where(Function(p) p.AppCode = appCode).ToList()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim item = frm.ReturnItem
            OnINotifyPropertyChanged(Nothing, Nothing)
            DeviceList.Add(item)
            LoadDeviceGrid()
        End If
    End Sub

    Private Sub btnRemoveComp_Click(sender As Object, e As EventArgs) Handles btnRemoveComp.Click
        If grdList.Selected.Rows.Count > 0 Then
            grdList.Selected.Rows(0).Delete(False)
        End If
    End Sub

    Private Sub grdList_Paint(sender As Object, e As PaintEventArgs) Handles grdList.Paint
        Dim currentComp = Trim(My.Computer.Name & "").ToUpper()
        Dim dc As sec_app = chkDeviceLimited.Tag
        Dim appCode = dc.app_code
        If DeviceList Is Nothing Then
            DeviceList = New List(Of sec_devices_app)
        End If
        If DeviceList.Where(Function(p) p.AppCode = appCode _
                              AndAlso Trim(p.DeviceName & "").ToUpper() = currentComp).Any Then
            btnAddCurrentComp.Enabled = False
        Else
            btnAddCurrentComp.Enabled = True
        End If
        If grdList.Selected.Rows.Count > 0 Then
            btnRemoveComp.Enabled = True
        Else
            btnRemoveComp.Enabled = False
        End If
    End Sub

    Private Sub grdList_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdList.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            Dim dc As sec_devices_app = e.Rows(0).Tag
            Dim compName = dc.DeviceName
            If MessageBox.Show(String.Format("確定移除電腦名稱[{0}]?", compName), "警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel = True
                Exit Sub
            End If

            DeviceList.Remove(dc)
        End If
    End Sub

    Private Sub grdList_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdList.AfterRowsDeleted
        OnINotifyPropertyChanged(Nothing, Nothing)
    End Sub
End Class