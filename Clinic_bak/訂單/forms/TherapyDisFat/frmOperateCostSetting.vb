Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel

Public Class frmOperateCostSetting

    Private _operateCostList As List(Of prod010)
    Public Property operateCostList() As List(Of prod010)
        Get
            Return _operateCostList
        End Get
        Set(ByVal value As List(Of prod010))
            _operateCostList = value
        End Set
    End Property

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
        End Select
    End Sub

    Private Sub frmOperateCostSetting_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
        

    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As System.ComponentModel.PropertyChangedEventArgs)
        Select Case e.PropertyName
            Case "operate_cost"
                CType(sender, prod010).record_state = enuRecordState.Modified
        End Select
    End Sub

    Private Sub grdList_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "operate_cost"
                CType(e.Cell.Row.Tag, prod010).operate_cost = e.Cell.Value
            Case "heal_record"
                CType(e.Cell.Row.Tag, prod010).heal_record = e.Cell.Value
                If Not bwUpdateHealRecord.IsBusy Then
                    pb.ShowLoadingBar(LangTo("變更狀態中..."))
                    bwUpdateHealRecord.RunWorkerAsync(e.Cell.Row.Tag)
                End If

        End Select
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
        operateCostList = Treatment.instance.GetOperateCostProdItemList()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False

                        dsList.Rows.SetCount(operateCostList.Count)
                        For i As Integer = 0 To operateCostList.Count - 1
                            Dim gr = grdList.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Dim prod As prod010 = operateCostList(i)
                            gr.Tag = prod
                            dr.Tag = prod

                            With prod
                                gr.Cells("prod_sub_cat").Value = .prod_sub_cat
                                gr.Cells("prod_no").Value = .prod_no
                                gr.Cells("prod_name").Value = .prod_name
                                If Not .operate_cost.HasValue Then
                                    .operate_cost = 0
                                End If
                                gr.Cells("operate_cost").Value = .operate_cost
                                gr.Cells("heal_record").Value = .heal_record
                            End With
                            gr.Update()
                        Next
                        grdList.DisplayLayout.Bands(0).SortedColumns.Add("prod_sub_cat", True, True)

                        grdList.Rows.ExpandAll(False)


                        For Each item In operateCostList
                            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
                        Next
                    End Sub)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = Treatment.instance.UpdateOperateCostProdItems(operateCostList)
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
        Dim prod As prod010 = e.Argument
        e.Result = Treatment.instance.UpdateHealRecord(prod)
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
                Me.Close()
        End Select
    End Sub
End Class