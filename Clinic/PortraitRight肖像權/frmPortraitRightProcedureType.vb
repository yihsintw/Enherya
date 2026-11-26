Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel



''' <summary>
''' 肖像權類別
''' </summary>
Public Class frmPortraitRightProcedureType
    Enum enuFormMode
        Setting
        Display
    End Enum

    Public Property FormMode As enuFormMode = enuFormMode.Display

    Public Property ProcedureTypeList() As List(Of PortraitRightProcedureType)

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuSave"
                grdList.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("儲存變更中..."))
                    bwUpdate.RunWorkerAsync()

                End If
            Case "AddProcedureType"
                '新增一個介面可以輸入手術類別(PortraitRightProcedureType.PortraitRightProcedureTypeName)
                'Dim typeName = InputBox("請輸入手術類別名稱" & Environment.NewLine & "(注意: 新增後不可更動)", "新增手術類別", "ok")
                'Dim frm As New frmPortraitRightProcedureTypeEdit(enuFormMode.Add)
                'frm.ShowDialog()
                AddNewProcedureType()
        End Select
    End Sub

    Sub AddNewProcedureType()
        Dim typeName = InputBox("請輸入手術類別名稱" & Environment.NewLine & "(注意: 新增後不可更動)", "新增手術類別")
        If String.IsNullOrEmpty(typeName) Then
            'MessageBox.Show("手術類別名稱不可為空")
            Return
        End If
        If ProcedureTypeList.Any(Function(x) x.ProcedureTypeName = typeName) Then
            MessageBox.Show("已存在相同名稱的手術類別")
            Return
        End If
        Dim newType As New PortraitRightProcedureType With {.ProcedureTypeName = typeName, .IsEnabled = True,
            .CreateUser = CurrentUser.instance.LoginInfo.emp_name,
            .CreateDate = DateTime.Now}

        newType.RecordState = BaseBeauty.enuRecordState.Inserted
        ProcedureTypeList.Add(newType)
        Dim gr = grdList.DisplayLayout.Bands(0).AddNew()
        Dim dr As UltraDataRow = gr.ListObject
        gr.Tag = newType
        dr.Tag = newType
        With dr
            .SetCellValue("ProcedureTypeName", newType.ProcedureTypeName)
            .SetCellValue("ProcedureTypeDescription", newType.ProcedureTypeDescription)
            .SetCellValue("IsEnabled", newType.IsEnabled)
        End With
        gr.Update()
    End Sub

    Private Sub frmPortraitRightProcedureType_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New(formMode As enuFormMode)
        Me.New()
        ' This call is required by the designer.
        Me.FormMode = formMode
    End Sub

    Sub InitLoad()
        Select Case Me.FormMode
            Case enuFormMode.Setting
                Me.Text = "肖像權手術類別設定"
            Case enuFormMode.Display
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("AddProcedureType").SharedProps.Visible = False
                Me.Text = "肖像權手術類別選取"
                grdList.DisplayLayout.Bands(0).Columns("IsEnabled").Hidden = True
                grdList.DisplayLayout.Bands(0).Columns("ProcedureTypeDescription").CellAppearance.BackColor = Color.Transparent
                grdList.DisplayLayout.Bands(0).Columns("ProcedureTypeDescription").CellActivation = Activation.NoEdit
                grdList.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.RowSelect
                Me.Width -= 50
        End Select
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If


    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As System.ComponentModel.PropertyChangedEventArgs)

    End Sub

    Private Sub grdList_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.AfterCellUpdate
        Dim dc As PortraitRightProcedureType = e.Cell.Row.Tag

        Select Case e.Cell.Column.Key
            Case "IsEnabled"
                dc.IsEnabled = e.Cell.Value
            Case "ProcedureTypeDescription"
                dc.ProcedureTypeDescription = e.Cell.Value
        End Select
        If dc.RecordState = BaseBeauty.enuRecordState.None Then
            dc.RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub grdList_CellChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.CellChange
        Select Case e.Cell.Column.Key
            Case "heal_record"
                grdList.PerformAction(UltraGridAction.ExitEditMode)
            Case Else
                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
        End Select


    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        ProcedureTypeList = eDocFactory.instance.GetProtraitRightProcedureTypeList()
        'If ProcedureTypeList.Count = 0 Then
        '    ProcedureTypeList.Add(New PortraitRightProcedureType() With {.PortraitRightProcedureTypeId = 1, .ProcedureTypeName = "AA", .ProcedureTypeDescription = "AA", .IsEnabled = True})
        '    ProcedureTypeList.Add(New PortraitRightProcedureType() With {.PortraitRightProcedureTypeId = 2, .ProcedureTypeName = "BB", .ProcedureTypeDescription = "BB", .IsEnabled = True})
        '    ProcedureTypeList.Add(New PortraitRightProcedureType() With {.PortraitRightProcedureTypeId = 3, .ProcedureTypeName = "CC", .ProcedureTypeDescription = "CC", .IsEnabled = True})

        'End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False

                        dsList.Rows.Clear()
                        dsList.Rows.SetCount(ProcedureTypeList.Count)
                        For i As Integer = 0 To ProcedureTypeList.Count - 1
                            Dim dc As PortraitRightProcedureType = ProcedureTypeList(i)
                            Dim gr = grdList.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = dc
                            dr.Tag = dc

                            With dr
                                .SetCellValue("ProcedureTypeName", dc.ProcedureTypeName)
                                .SetCellValue("ProcedureTypeDescription", dc.ProcedureTypeDescription)
                                .SetCellValue("IsEnabled", dc.IsEnabled)
                            End With
                            gr.Update()
                        Next
                        Select Case Me.FormMode
                            Case enuFormMode.Setting
                                grdList.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.Yes
                            Case Else
                                grdList.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                        End Select
                        grdList.Update()

                        For Each item In ProcedureTypeList
                            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
                        Next
                    End Sub)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = eDocFactory.instance.UpdatePortraitRightProcedureTypes(ProcedureTypeList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("更新成功"))
                            Me.Close()
                        Else
                            Factory.ShowBalloonTip(rs.message, LangTo("更新失敗"))
                        End If
                    End Sub)
    End Sub

    Private Sub bwUpdateHealRecord_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateHealRecord.DoWork
        'e.Result = Treatment.instance.UpdateHealRecord(prod)
    End Sub

    Private Sub bwUpdateHealRecord_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateHealRecord.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("儲存變更成功"))
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("儲存失敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub frmOperateCostSetting_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Public Event OnItemSelected(sender As Object, e As PortraitRightProcedureType)
    Public Property SelectedRow As PortraitRightProcedureType = Nothing
    Private Sub grdList_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdList.DoubleClickRow
        Dim dc As PortraitRightProcedureType = e.Row.Tag
        If dc IsNot Nothing Then
            SelectedRow = dc
            RaiseEvent OnItemSelected(Me, dc)
            DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("請選擇一筆資料", "系統提示", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub grdList_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdList.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim dc As PortraitRightProcedureType = e.Rows(0).Tag
        If MessageBox.Show("移除此手術類別?", "系統警告", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
            e.Cancel = True
            Exit Sub
        End If
        dc.RecordState = BaseBeauty.enuRecordState.Deleted
    End Sub

    Private Sub grdList_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdList.AfterRowsDeleted
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
    End Sub
End Class