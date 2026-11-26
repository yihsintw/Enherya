Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Namespace Selectors
    Public Class frmNonemployeeReferralRate
        Enum enuFormMode
            Display
            Modify
        End Enum


        Public Property ReturnItem As ord010_ReferralRate = Nothing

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
                    grdNonemployeeReferralRate.PerformAction(UltraGridAction.ExitEditMode)

                    For Each item As UltraDataRow In dsNonemployeeReferralRate.Rows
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
                    Dim dr As UltraDataRow = dsNonemployeeReferralRate.Rows.Add()
                    dr.SetCellValue("pkey_nonorder_cat", cat.pkey_nonorder_cat)
                    dr.Tag = cat
                Case "mnuDelete"
                    If grdNonemployeeReferralRate.Selected.Rows.Count > 0 Then
                        grdNonemployeeReferralRate.Selected.Rows(0).Delete()
                    End If
            End Select
        End Sub

        Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            InitLoad()
        End Sub

        Sub InitLoad()
            If Not bwLoad.IsBusy Then
                bwLoad.RunWorkerAsync()
            End If
        End Sub

        Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles dsNonemployeeReferralRate.CellDataUpdated
            CType(e.Row.Tag, customer_nonorder_cat).nonorder_cat = e.Row.GetCellValue("nonorder_cat")
            CType(e.Row.Tag, customer_nonorder_cat).RecordState = BaseBeauty.enuRecordState.Modified
        End Sub

        Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdNonemployeeReferralRate.BeforeRowsDeleted
            e.DisplayPromptMsg = False
            If e.Rows.Count > 0 Then
                If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("nonorder_cat")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    e.Cancel = True
                End If
            End If
        End Sub

        Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdNonemployeeReferralRate.AfterSelectChange
            If grdNonemployeeReferralRate.Selected.Rows.Count > 0 Then
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
            End If

        End Sub

        Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles dsNonemployeeReferralRate.RowDeleted
            CType(e.Row.Tag, customer_nonorder_cat).RecordState = BaseBeauty.enuRecordState.Deleted
        End Sub

        Dim NonemployeeReferralRates As New List(Of ord010_ReferralRate)
        Private Sub UltraGrid1_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdNonemployeeReferralRate.DoubleClickRow
            ReturnItem = e.Row.Tag
            DialogResult = Windows.Forms.DialogResult.OK
        End Sub

        Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
            NonemployeeReferralRates = CommFactory.Get外部人員轉介清單()
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            LoadData()
                            txtName.Appearance.BackColor = Color.FromArgb(255, 204, 255, 204)
                            txtName.Focus()
                            txtName.SelectAll()

                        End Sub)
        End Sub

        Sub LoadData()
            Dim lst = NonemployeeReferralRates
            Dim referralName As String = (txtName.Text & "").Trim()
            If Not String.IsNullOrWhiteSpace(referralName) Then
                lst = lst.Where(Function(p) p.ReferralUserName.Contains(referralName)).ToList()
            End If

            dsNonemployeeReferralRate.Rows.Clear()
            dsNonemployeeReferralRate.Rows.SetCount(lst.Count)

            For i As Integer = 0 To lst.Count - 1
                Dim dc As ord010_ReferralRate = lst(i)
                Dim gr = grdNonemployeeReferralRate.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = dc
                dr.Tag = dc
                dr.SetCellValue("ReferralUserName", dc.ReferralUserName)
                dr.SetCellValue("ReferralRate", dc.ReferralRate)
                dr.SetCellValue("ReferralCount", dc.ReferralCount)
                gr.Update()

            Next
            grdNonemployeeReferralRate.DisplayLayout.Bands(0).Columns("ReferralCount").SortIndicator = SortIndicator.Descending

            grdNonemployeeReferralRate.Update()
        End Sub

        Private Sub frmNonemployeeReferralRate_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
            Select Case e.KeyCode
                Case Keys.Escape
                    Me.DialogResult = DialogResult.Cancel
                    Me.Close()
            End Select
        End Sub

        Private Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged
            LoadData()
        End Sub
    End Class
End Namespace