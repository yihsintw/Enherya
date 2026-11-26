Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frm新客來源清單維護

    Private _sourceObj As List(Of NewCust_SourceFrom)
    Public Property sourceObj() As List(Of NewCust_SourceFrom)
        Get
            Return _sourceObj
        End Get
        Set(ByVal value As List(Of NewCust_SourceFrom))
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
                CustFactory.UpdateNewCustomerSource(sourceObj)
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim obj As New NewCust_SourceFrom
                obj.pkey = Guid.NewGuid
                obj.deleted = False
                Dim sortList = sourceObj.Where(Function(p) p.deleted = False AndAlso p.ItemSort.HasValue).Select(Function(p) p.ItemSort).ToList
                Dim nextNum As Integer
                If sortList.Count > 0 Then
                    nextNum = sortList.Max() + 1
                Else
                    nextNum = 1
                End If
                obj.ItemSort = nextNum
                sourceObj.Add(obj)
                Dim gr = UltraGrid1.Rows.Band.AddNew
                Dim dr As UltraDataRow = gr.ListObject
                dr.SetCellValue("pkey", obj.pkey)
                gr.Tag = obj
                dr.Tag = obj

                dr.SetCellValue("deleted", obj.deleted)
                dr.SetCellValue("item_no", obj.ItemSort)
                gr.Cells("source").Activated = True
                UltraGrid1.PerformAction(UltraGridAction.EnterEditMode)
                

            Case "mnuDelete"
                If UltraGrid1.ActiveRow IsNot Nothing Then
                    UltraGrid1.ActiveRow.Delete()
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        sourceObj = CustFactory.instance.GetNewCustSourceFrom
        UltraDataSource1.Rows.SetCount(sourceObj.Count)
        For i As Integer = 0 To sourceObj.Count - 1
            Dim gr = UltraGrid1.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = sourceObj(i)
            dr.Tag = sourceObj(i)

            dr.SetCellValue("pkey", sourceObj(i).pkey)
            dr.SetCellValue("source", sourceObj(i).SourceFrom)
            If Not sourceObj(i).ItemSort.HasValue Then
                sourceObj(i).ItemSort = 1
            End If
            dr.SetCellValue("item_no", sourceObj(i).ItemSort)
        Next
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        CType(e.Row.Tag, NewCust_SourceFrom).SourceFrom = e.Row.GetCellValue("source")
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
        

    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles UltraDataSource1.RowDeleted
        e.Row.SetCellValue("deleted", True)
        CType(e.Row.Tag, NewCust_SourceFrom).deleted = True
    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles UltraGrid1.Paint
        If UltraGrid1.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If
    End Sub
End Class