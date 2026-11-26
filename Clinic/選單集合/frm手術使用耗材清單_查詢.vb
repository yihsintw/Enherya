Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class frm手術使用耗材清單_查詢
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

        Public Property returnRows() As List(Of prod_record)

        Public Property NewProperty() As String
            Get
                Return newPropertyValue
            End Get
            Set(ByVal value As String)
                newPropertyValue = value
            End Set
        End Property

        Public Property PickedProdItems() As List(Of prod_record)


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
                'Case "is_checked"
                '    Dim dc As prod_record = e.Cell.Row.Tag
                '    Dim prodName As String = dc.prod_name
                '    Dim prodSpec As String = dc.prod_spec
                '    If e.Cell.Value IsNot DBNull.Value AndAlso e.Cell.Value Then
                '        If Not PickedProdItems.Any(Function(f) f.prod_name = prodName AndAlso f.prod_spec = prodSpec) Then
                '            Dim inst As New prod_record
                '            PickedProdItems.Add(inst)
                '            With inst
                '                .pkey = Guid.NewGuid
                '                .is_deleted = False
                '                .prod_name = dc.prod_name
                '                .prod_spec = dc.prod_spec
                '                .prod_unit = dc.prod_unit
                '                .qty = dc.qty
                '            End With

                '        End If
                '    Else
                '        Dim qry = PickedProdItems.FirstOrDefault(Function(f) f.prod_name = prodName AndAlso f.prod_spec = prodSpec)
                '        If qry IsNot Nothing Then
                '            PickedProdItems.Remove(qry)
                '        End If

                '    End If

            End Select
        End Sub

        Dim empList As List(Of empp010)
        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            ProdRecords = Treatment.instance.GetProdRecords(Nothing)
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            LoadGrid()
                        End Sub)
        End Sub

        Sub LoadGrid()
            Dim lst = ProdRecords
            Dim filter As String = Trim(txtFilter.Text & "")

            If Not String.IsNullOrEmpty(filter) Then
                lst = lst.Where(Function(p) p.prod_name.Contains(filter)).ToList()
            End If
            'If ReceiveItems IsNot Nothing Then
            '    For Each item In lst
            '        Dim prod_name As String = item.prod_name
            '        Dim prod_spec As String = item.prod_spec
            '        Dim prod_unit As String = item.prod_unit

            '        Dim qry = ReceiveItems.Where(Function(p) p.prod_name = prod_name AndAlso
            '                                         p.prod_spec = prod_spec AndAlso
            '                                         p.prod_unit = prod_unit).FirstOrDefault
            '        If qry IsNot Nothing Then
            '            item.qty = qry.qty
            '        End If
            '    Next
            'End If
            dsProdRecord.Rows.Clear()
            dsProdRecord.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim gr = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                Dim em = lst(i)
                Dim prodName = em.prod_name & ""
                Dim prodSpec = em.prod_spec & ""
                gr.Tag = em
                dr.Tag = em

                gr.Cells("is_checked").Value = False
                If PickedProdItems.Any(Function(p) p.prod_name = prodName AndAlso p.prod_spec = prodSpec) Then
                    gr.Cells("is_checked").Value = True
                End If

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
        End Sub

        Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "確認選取項目"
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)

                    returnRows = New List(Of prod_record)
                    For Each item In grdResult.Rows
                        If item.Cells("is_checked").Value Then
                            returnRows.Add(item.Tag)
                        End If

                    Next
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                    Me.Close()
                Case "關閉"
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel
                    Me.Close()
            End Select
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

        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()


        End Sub

        Private Sub grdResult_CellChange(sender As Object, e As CellEventArgs) Handles grdResult.CellChange
            grdResult.PerformAction(UltraGridAction.ExitEditMode)
        End Sub

        Private Sub UltraTextEditor1_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
            LoadGrid()
        End Sub
    End Class


End Namespace
