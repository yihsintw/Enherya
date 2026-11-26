Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource

Public Class frmBankInfo

    Private _bankObj As List(Of sys_bank)
    Public Property BankObj() As List(Of sys_bank)
        Get
            Return _bankObj
        End Get
        Set(ByVal value As List(Of sys_bank))
            _bankObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                grdBank.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

                For Each item In BankObj
                    If item.RecordState = BaseBeauty.enuRecordState.Deleted Then
                        Continue For
                    End If
                    If String.IsNullOrEmpty(item.route_num) Then
                        MessageBox.Show("銀行代碼不可空白", "系統警告")
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(item.bank_name) Then
                        MessageBox.Show("銀行名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                Factory.UpdateBankInfo(BankObj)

                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim bk As New sys_bank
                bk.pkey = Guid.NewGuid
                bk.RecordState = BaseBeauty.enuRecordState.Inserted
                BankObj.Add(bk)

                Dim gr = grdBank.Rows.Band.AddNew
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = bk
                dr.Tag = bk
                gr.Cells("pkey").Value = bk.pkey
                gr.Cells("bank_name").Value = bk.bank_name
                gr.Cells("route_num").Value = bk.route_num
                gr.Update()
                grdBank.ActiveCell = gr.Cells("route_num")
                grdBank.PerformAction(UltraGridAction.EnterEditMode)
                grdBank.ActiveCell.SelectAll()
            Case "mnuDelete"
                If grdBank.Selected.Rows.Count > 0 Then
                    grdBank.DeleteSelectedRows(False)
                ElseIf grdBank.ActiveRow IsNot Nothing Then
                    grdBank.ActiveRow.Delete(False)
                End If
        End Select
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BankObj = Factory.GetBanksInfo
        UltraDataSource1.Rows.SetCount(BankObj.Count)
        For i As Integer = 0 To BankObj.Count - 1
            Dim gr = grdBank.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            dr.Tag = BankObj(i)
            gr.Tag = BankObj(i)
            gr.Cells("pkey").Value = BankObj(i).pkey
            gr.Cells("bank_name").Value = BankObj(i).bank_name
            gr.Cells("route_num").Value = BankObj(i).route_num
            gr.Update()
        Next
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdBank.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "route_num"
                CType(e.Cell.Row.Tag, sys_bank).route_num = e.Cell.Value
                CType(e.Cell.Row.Tag, sys_bank).display_name = String.Format("{0} [{1}]", e.Cell.Row.Cells("bank_name").Value, e.Cell.Value)
            Case "bank_name"
                CType(e.Cell.Row.Tag, sys_bank).bank_name = e.Cell.Value
                CType(e.Cell.Row.Tag, sys_bank).display_name = String.Format("{0} [{1}]", e.Cell.Value, e.Cell.Row.Cells("route_num").Value)
        End Select
        If CType(e.Cell.Row.Tag, sys_bank).RecordState = BaseBeauty.enuRecordState.None Then
            CType(e.Cell.Row.Tag, sys_bank).RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdBank.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除選取的 {0}個刷卡銀行?", e.Rows.Count), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
            Else
                For Each item In e.Rows
                    CType(item.Tag, sys_bank).RecordState = BaseBeauty.enuRecordState.Deleted
                Next
            End If
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdBank.AfterSelectChange
        If grdBank.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub grdBank_BeforeCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeCellUpdateEventArgs) Handles grdBank.BeforeCellUpdate
        Select Case e.Cell.Column.Key
            Case "route_num"
                Dim route_num As String = e.Cell.Value & ""
                If Not String.IsNullOrEmpty(route_num) Then
                    Dim qry = BankObj.Where(Function(p) p.route_num = route_num).ToList()
                    If qry.Count > 0 Then
                        Factory.ShowBalloonTip("銀行代碼 [{0}] 已經存在", route_num)
                        e.Cancel = True
                        Exit Sub
                    End If
                End If
        End Select
    End Sub

    Private Sub grdBank_Paint(sender As Object, e As PaintEventArgs) Handles grdBank.Paint
        If grdBank.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If
    End Sub
End Class