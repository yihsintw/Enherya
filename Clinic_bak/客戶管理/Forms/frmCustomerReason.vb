Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmCustomerReason

    Private _reasonObj As List(Of customer_reason)
    Public Property reasonObj() As List(Of customer_reason)
        Get
            Return _reasonObj
        End Get
        Set(ByVal value As List(Of customer_reason))
            _reasonObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("reason") & "") Then
                        MessageBox.Show("未成交理由不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                CustFactory.UpdateCustomerReason(reasonObj)
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim obj As New customer_reason
                obj.pkey = Guid.NewGuid
                obj.deleted = False
                reasonObj.Add(obj)
                Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                dr.SetCellValue("pkey", obj.pkey)
                dr.SetCellValue("deleted", obj.deleted)
                dr.Tag = obj
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        reasonObj = CustFactory.instance.GetCustomerReason
        UltraDataSource1.Rows.SetCount(reasonObj.Count)
        For i As Integer = 0 To reasonObj.Count - 1
            UltraDataSource1.Rows(i).Tag = reasonObj(i)
            UltraDataSource1.Rows(i).SetCellValue("pkey", reasonObj(i).pkey)
            UltraDataSource1.Rows(i).SetCellValue("reason", reasonObj(i).reason)
            'UltraGrid1.Rows(i).Cells("unit").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Next
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, customer_reason).reason = e.Row.GetCellValue("reason")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("reason")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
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
        CType(e.Row.Tag, customer_reason).deleted = True
    End Sub
End Class