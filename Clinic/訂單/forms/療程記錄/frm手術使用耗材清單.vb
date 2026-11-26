Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class frm手術使用耗材清單
        Public existItems As List(Of String) = Nothing
        Private _positionList As List(Of String)
        Private _ProdRecords As List(Of prod_record)
        Public Property ProdRecords() As List(Of prod_record)
            Get
                Return _ProdRecords
            End Get
            Set(ByVal value As List(Of prod_record))
                _ProdRecords = value
            End Set
        End Property

        Private _returnRows As List(Of prod_record)
        Public Property returnRows() As List(Of prod_record)
            Get
                Return _returnRows
            End Get
            Set(ByVal value As List(Of prod_record))
                _returnRows = value
            End Set
        End Property

        Private _ReceiveItems As List(Of record_item_prod)
        Public Property ReceiveItems() As List(Of record_item_prod)
            Get
                Return _ReceiveItems
            End Get
            Set(ByVal value As List(Of record_item_prod))
                _ReceiveItems = value
            End Set
        End Property

        Private Sub EmployeeSelectWithPosition_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            InitLoad()
        End Sub
        Dim pb As frmLoadingData = My.Forms.frmLoadingData
        Sub InitLoad()
            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If

        End Sub

        Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
            DialogResult = Windows.Forms.DialogResult.Cancel
        End Sub

        Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
            Select Case e.Cell.Column.Key
                Case "qty"
                    Dim dc As prod_record = e.Cell.Row.Tag
                    If e.Cell.Value IsNot DBNull.Value Then
                        dc.qty = e.Cell.Value
                    Else
                        dc.qty = Nothing
                    End If
            End Select
        End Sub

        Private Sub grdResult_CellChange(sender As Object, e As CellEventArgs) Handles grdResult.CellChange
            'Select Case e.Cell.Column.Key
            '    Case "is_checked"
            '        e.Cell.Row.Update()
            '        grdResult.PerformAction(UltraGridAction.ExitEditMode)
            'End Select
        End Sub

        Private Sub grdEmpList_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
            'If grdResult.ActiveRow IsNot Nothing Then
            '    returnRows = New List(Of practitioner_service)
            '    returnRows.Add(grdResult.ActiveRow.Tag)
            '    DialogResult = Windows.Forms.DialogResult.OK
            'End If
        End Sub

        Dim empList As List(Of empp010)
        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            ProdRecords = Treatment.instance.GetProdRecords(record_item_id)
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            Dim lst = ProdRecords
                            If ReceiveItems IsNot Nothing Then
                                For Each item In lst
                                    Dim prod_name As String = item.prod_name
                                    Dim prod_spec As String = item.prod_spec
                                    Dim prod_unit As String = item.prod_unit

                                    Dim qry = ReceiveItems.Where(Function(p) p.prod_name = prod_name AndAlso
                                                                     p.prod_spec = prod_spec AndAlso
                                                                     p.prod_unit = prod_unit).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        item.qty = qry.qty
                                    End If
                                Next
                            End If
                            dsProdRecord.Rows.Clear()
                            dsProdRecord.Rows.SetCount(lst.Count)
                            For i As Integer = 0 To lst.Count - 1
                                Dim gr = grdResult.Rows(i)
                                Dim dr As UltraDataRow = gr.ListObject
                                Dim em = lst(i)
                                gr.Tag = em
                                dr.Tag = em

                                gr.Cells("prod_name").Value = em.prod_name
                                gr.Cells("prod_unit").Value = em.prod_unit
                                gr.Cells("prod_spec").Value = em.prod_spec
                                gr.Cells("prod_no").Value = em.prod_no
                                If em.qty.HasValue Then
                                    gr.Cells("qty").Value = em.qty
                                End If
                                gr.Update()
                            Next
                            grdResult.DisplayLayout.Bands(0).Columns("prod_name").SortIndicator = SortIndicator.Ascending
                            grdResult.Update()

                            If lst.Count = 0 Then
                                MessageBox.Show(LangTo("搜尋不到可用資訊"), LangTo("系統提示"), MessageBoxButtons.OK)
                                Me.Close()
                            End If
                        End Sub)
        End Sub

        Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "確認選取項目"
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)

                    returnRows = New List(Of prod_record)
                    For Each item In ProdRecords
                        If item.qty.HasValue AndAlso item.qty.Value > 0 Then
                            returnRows.Add(item)
                        End If
                    Next
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                    Me.Close()
                Case "關閉"
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel
                    Me.Close()
            End Select
        End Sub

        Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
            'Dim selectedItems = grdResult.Rows.Where(Function(p) p.Cells("is_checked").Value = True).ToList()
            'If selectedItems.Count > 0 Then
            '    UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = True
            'Else
            '    UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = False
            'End If
        End Sub
        Private _record_item_id As Integer
        Public Property record_item_id() As Integer
            Get
                Return _record_item_id
            End Get
            Set(ByVal value As Integer)
                _record_item_id = value
            End Set
        End Property

        Public Sub New(recordItemId As Integer)

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            Me.record_item_id = recordItemId
        End Sub

    End Class


End Namespace
