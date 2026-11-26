Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Namespace Selectors
    Public Class frmNonOrderCategory
        Enum enuFormMode
            Display
            Modify
        End Enum


        Private _returnNonOrderCat As customer_nonorder_cat
        Public Property ReturnNonOrderCat() As customer_nonorder_cat
            Get
                Return _returnNonOrderCat
            End Get
            Set(ByVal value As customer_nonorder_cat)
                _returnNonOrderCat = value
            End Set
        End Property

        Private _formMode As enuFormMode = enuFormMode.Display
        Public Property FormMode() As enuFormMode
            Get
                Return _formMode
            End Get
            Set(ByVal value As enuFormMode)
                _formMode = value
            End Set
        End Property

        Private _catObj As List(Of customer_nonorder_cat)
        Public Property CatObj() As List(Of customer_nonorder_cat)
            Get
                Return _catObj
            End Get
            Set(ByVal value As List(Of customer_nonorder_cat))
                _catObj = value
            End Set
        End Property

        Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "mnuClose"
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Case "mnuSave"
                    UltraGrid1.PerformAction(UltraGridAction.ExitEditMode)

                    For Each item As UltraDataRow In UltraDataSource1.Rows
                        If String.IsNullOrEmpty(item.GetCellValue("nonorder_cat") & "") Then
                            MessageBox.Show("分類名稱不可空白", "系統警告")
                            Exit Sub
                        End If
                    Next
                    Dim rs = CustFactory.instance.UpdateNonOrderReasonCategory(CatObj)
                    If rs.IsSuccess Then
                        For i As Int32 = CatObj.Count - 1 To 0 Step -1
                            If CatObj(i).RecordState = BaseBeauty.enuRecordState.Deleted Then
                                CatObj.Remove(CatObj(i))
                            Else
                                CatObj(i).RecordState = BaseBeauty.enuRecordState.None
                            End If
                        Next
                    Else
                        Throw New Exception(rs.message)
                    End If
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Case "mnuAdd"
                    Dim cat As New customer_nonorder_cat
                    cat.pkey_nonorder_cat = Guid.NewGuid
                    cat.RecordState = BaseBeauty.enuRecordState.Inserted
                    CatObj.Add(cat)
                    Dim dr As UltraDataRow = UltraDataSource1.Rows.Add()
                    dr.SetCellValue("pkey_nonorder_cat", cat.pkey_nonorder_cat)
                    dr.Tag = cat
                Case "mnuDelete"
                    If UltraGrid1.Selected.Rows.Count > 0 Then
                        UltraGrid1.Selected.Rows(0).Delete()
                    End If
            End Select
        End Sub

        Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            CatObj = CustFactory.instance.GetNonOrderReasonCategory()
            UltraDataSource1.Rows.SetCount(CatObj.Count)
            For i As Integer = 0 To CatObj.Count - 1
                UltraDataSource1.Rows(i).Tag = CatObj(i)
                UltraGrid1.Rows(i).Tag = CatObj(i)
                UltraDataSource1.Rows(i).SetCellValue("nonorder_cat", CatObj(i).nonorder_cat)
                UltraDataSource1.Rows(i).SetCellValue("pkey_nonorder_cat", CatObj(i).pkey_nonorder_cat)
            Next

            InitLoad()
        End Sub

        Sub InitLoad()
            Select Case FormMode
                Case enuFormMode.Display
                    For Each item In UltraGrid1.Rows
                        item.Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                    Next
                    UltraGrid1.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
                    UltraToolbarsManager1.Tools("mnuAdd").SharedProps.Visible = False
                    UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
                Case Else
            End Select
        End Sub

        Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
            CType(e.Row.Tag, customer_nonorder_cat).nonorder_cat = e.Row.GetCellValue("nonorder_cat")
            CType(e.Row.Tag, customer_nonorder_cat).RecordState = BaseBeauty.enuRecordState.Modified
        End Sub

        Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
            e.DisplayPromptMsg = False
            If e.Rows.Count > 0 Then
                If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("nonorder_cat")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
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
            CType(e.Row.Tag, customer_nonorder_cat).RecordState = BaseBeauty.enuRecordState.Deleted
        End Sub

        Private Sub UltraGrid1_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
            Select Case FormMode
                Case enuFormMode.Display
                    If UltraGrid1.ActiveRow IsNot Nothing Then
                        ReturnNonOrderCat = UltraDataSource1.Rows(UltraGrid1.ActiveRow.Index).Tag
                        DialogResult = Windows.Forms.DialogResult.OK
                    End If
            End Select
        End Sub
    End Class
End Namespace