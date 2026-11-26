Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinGrid

Public Class frmPosPermissionInApp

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
    End Sub

    Private Sub frmPosPermissionInApp_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        pb.ShowLoadingBar()
        grdApp.Enabled = False
        bwLoadPosition.RunWorkerAsync()
        bwLoadApp.RunWorkerAsync()
        bwLoadPermission.RunWorkerAsync()
    End Sub

    Sub LoadPositions()
        positionList = Factory.GetPositions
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


    ''' <summary>
    ''' 載入程式列表
    ''' </summary>
    ''' <remarks></remarks>
    Sub LoadApp()
        Dim qry = Emp.GetApp
        grdApp.DataSource = qry
        dsApp.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            grdApp.Rows(i).Tag = qry(i)
            With grdApp.Rows(i)
                .Cells("app_code").Value = qry(i).app_code
                .Cells("app_group").Value = qry(i).app_group
                .Cells("app_name").Value = qry(i).app_name
            End With
        Next
    End Sub

    Dim pb As New frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "mnuSave"
                grdPermission.PerformAction(UltraGridAction.ExitEditMode)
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

    Private Sub grdApp_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdApp.AfterSelectChange
        If grdApp.Selected.Rows.Count > 0 Then
            Dim app_code As String = grdApp.Selected.Rows(0).GetCellValue("app_code")
            Dim qry = permissionList.Where(Function(p) p.app_code = app_code).ToList
            dsPermission.Rows.SetCount(qry.Count)
            For i As Integer = 0 To qry.Count - 1
                With grdPermission.Rows(i)
                    .Tag = qry(i)
                    .Cells("pkey").Value = qry(i).pkey
                    .Cells("position_id").Value = qry(i).position_id
                    .Cells("position").Value = qry(i).position
                    .Cells("enable_access").Value = qry(i).enable_access
                    .Cells("enable_modify").Value = qry(i).enable_modify
                    .Cells("enable_delete").Value = qry(i).enable_delete
                    .Cells("enable_insert").Value = qry(i).enable_insert

                    .Cells("is_deleted").Value = qry(i).is_deleted
                    If Not qry(i).is_deleted Then
                        .Hidden = False
                    Else
                        .Hidden = True
                    End If
                    If qry(i).position.Contains("系統管理") Then
                        ' .Activation = Activation.NoEdit
                    End If
                End With
            Next
            If grdPermission.Selected.Rows.Count > 0 Then
                grdPermission.Selected.Rows(0).Selected = False
            End If

            'Dim qryAvailPos = positionList.Where(Function(p) qry.Where(Function(pp) pp.is_deleted = False).Select(Function(pp) pp.position_id).ToList().Contains(p.position_id) = False).ToList()
            'dsPosition.Rows.SetCount(qryAvailPos.Count)
            'For i As Integer = 0 To qryAvailPos.Count - 1
            '    With grdPosition.Rows(i)
            '        .Tag = qryAvailPos(i)
            '        .Cells("position_id").Value = qryAvailPos(i).position_id
            '        .Cells("position").Value = qryAvailPos(i).position
            '    End With
            'Next
            UpdateAvailablePositions()
        End If
    End Sub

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
        End Select

    End Sub


    Private Sub grdPermission_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdPermission.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count = 1 AndAlso e.Rows(0).Cells("position").Value.ToString().Contains("系統管理") Then
            e.Cancel = True
            MessageBox.Show("[系統管理員] 無法被移除", "系統警告")
            Exit Sub
        End If
        If MessageBox.Show(String.Format("確定移除 [{0}] 個職位權限?", e.Rows.Count), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            For Each item In e.Rows
                If item.GetCellValue("position").ToString().Contains("系統管理") Then
                    Factory.ShowBalloonTip("[系統管理員] 無法被移除")
                    Continue For
                End If
                item.Cells("is_deleted").Value = True
                CType(item.Tag, sec_positions_app).is_deleted = True
                is_data_dirty = True
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
                item.Hidden = True
            Next
            If is_data_dirty Then
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
            End If
            UpdateAvailablePositions()
        End If
        e.Cancel = True
    End Sub

    ''' <summary>
    ''' 更新可用的職位
    ''' </summary>
    ''' <remarks></remarks>
    Sub UpdateAvailablePositions()
        Dim qry = grdPermission.Rows.Select(Function(p) p.Tag).ToList()
        Dim qryAvailPos = positionList.Where(Function(p) qry.Where(Function(pp) pp.is_deleted = False).Select(Function(pp) pp.position_id).ToList().Contains(p.position_id) = False).ToList()
        dsPosition.Rows.SetCount(qryAvailPos.Count)
        For i As Integer = 0 To qryAvailPos.Count - 1
            With grdPosition.Rows(i)
                .Tag = qryAvailPos(i)
                .Cells("position_id").Value = qryAvailPos(i).position_id
                .Cells("position").Value = qryAvailPos(i).position
            End With
        Next
        If grdPosition.Selected.Rows.Count > 0 Then
            grdPosition.Selected.Rows(0).Selected = False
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

    Private Sub grdPermission_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles grdPermission.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim position_id As Integer
        For Each item As UltraGridRow In SelRows
            position_id = item.GetCellValue("position_id")
            Dim qry = grdPermission.Rows.Where(Function(p) p.GetCellValue("position_id") = position_id).ToList
            If qry.Count = 0 Then
                Dim dr = grdPermission.Rows.Band.AddNew
                Dim app_code As String = grdApp.Selected.Rows(0).GetCellValue("app_code")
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
                Else
                    perm.enable_modify = False
                    perm.enable_delete = False
                    perm.enable_insert = False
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
                    dr.Cells("is_deleted").Value = .is_deleted
                End With
                dr.Update()
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
            End If
        Next
        UpdateAvailablePositions()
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
        e.Result = Emp.UpdatePositionsInApp(permissionList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              Try
                                                  For Each item In permissionList.Where(Function(p) p.is_deleted = True).ToList()
                                                      permissionList.Remove(item)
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

                                      End Sub))
    End Sub

    Private Sub bwLoadPosition_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPosition.DoWork
        positionList = Factory.GetPositions
    End Sub

    Private Sub bwLoadPermission_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPermission.DoWork
        permissionList = Emp.GetPositionsInApp
        For Each item In permissionList
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnINotifyPropertyChanged
        Next
    End Sub

    Private Sub bwLoadApp_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadApp.DoWork
        e.Result = Emp.GetApp

    End Sub

    Private Sub bwLoadApp_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadApp.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()

                                          Dim qry As List(Of sec_app) = e.Result
                                          grdApp.DataSource = qry
                                          dsApp.Rows.SetCount(qry.Count)
                                          For i As Integer = 0 To qry.Count - 1
                                              grdApp.Rows(i).Tag = qry(i)
                                              With grdApp.Rows(i)
                                                  .Cells("app_code").Value = qry(i).app_code
                                                  .Cells("app_group").Value = qry(i).app_group
                                                  .Cells("app_name").Value = qry(i).app_name
                                              End With
                                          Next

                                          If Not bwLoadApp.IsBusy _
                                              AndAlso Not bwLoadPermission.IsBusy _
                                              AndAlso Not bwLoadPosition.IsBusy Then
                                              pb.Hide()
                                              grdApp.Enabled = True
                                          End If
                                      End Sub))
    End Sub

    Private Sub bwLoadPosition_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadPosition.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          If Not bwLoadApp.IsBusy _
                                              AndAlso Not bwLoadPermission.IsBusy _
                                              AndAlso Not bwLoadPosition.IsBusy Then
                                              pb.Hide()
                                              grdApp.Enabled = True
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
                                              grdApp.Enabled = True
                                          End If
                                      End Sub
                                      ))
    End Sub
End Class