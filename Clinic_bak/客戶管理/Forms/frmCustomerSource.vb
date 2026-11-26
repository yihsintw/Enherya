Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmCustomerSource

    Private _sourceObj As List(Of customer_source)
    Public Property sourceObj() As List(Of customer_source)
        Get
            Return _sourceObj
        End Get
        Set(ByVal value As List(Of customer_source))
            _sourceObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("source") & "") Then
                        MessageBox.Show("客戶來源名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存資料中...")
                    bwUpdate.RunWorkerAsync()
                End If
            Case "mnuAdd"
                Dim obj As New customer_source
                obj.pkey = Guid.NewGuid
                obj.deleted = False
                sourceObj.Add(obj)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey", obj.pkey)
                dr.SetCellValue("deleted", obj.deleted)
                dr.Tag = obj
                'UltraGrid1.Rows(0).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmCustomerSource_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bwLoad = Nothing
        bwUpdate = Nothing
        If pb IsNot Nothing Then
            pb.Hide()
            pb = Nothing
        End If
    End Sub
    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
        
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, customer_source).source = e.Row.GetCellValue("source")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("source")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles UltraGrid1.AfterSelectChange
        If UltraGrid1.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles UltraDataSource1.RowDeleted
        e.Row.SetCellValue("deleted", True)
        CType(e.Row.Tag, customer_source).deleted = True
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "source"
                Dim obj As customer_source = e.Cell.Row.Tag
                obj.source = e.Cell.Value
            Case "item_no"
                Dim obj As customer_source = e.Cell.Row.Tag
                obj.item_no = e.Cell.Value
                UltraGrid1.DisplayLayout.SortedBands(0).Columns("item_no").SortIndicator = SortIndicator.Ascending
        End Select
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        sourceObj = CustFactory.instance.GetCustomerSources
        
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           UltraDataSource1.Rows.Clear()
                           UltraDataSource1.Rows.SetCount(sourceObj.Count)
                           For i As Integer = 0 To sourceObj.Count - 1
                               Dim gr = UltraGrid1.Rows(i)
                               Dim dr As UltraDataRow = gr.ListObject()
                               gr.Tag = sourceObj(i)
                               dr.Tag = sourceObj(i)
                               dr.SetCellValue("pkey", sourceObj(i).pkey)
                               dr.SetCellValue("source", sourceObj(i).source)
                               If Not sourceObj(i).item_no.HasValue Then
                                   sourceObj(i).item_no = 1
                               End If
                               UltraDataSource1.Rows(i).SetCellValue("item_no", sourceObj(i).item_no)
                               'UltraGrid1.Rows(i).Cells("source").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                           Next
                       End Sub)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = CustFactory.UpdateCustomerSource(sourceObj)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           If rs.IsSuccess Then
                               Factory.ShowBalloonTip("客戶來源變更成功")
                               Me.DialogResult = Windows.Forms.DialogResult.OK
                           Else
                               MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                           End If
                       End Sub)
    End Sub
End Class