Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class frm使用耗材清單_查詢
        Public existItems As List(Of String) = Nothing
        Private _positionList As List(Of String)
        Private _prodList As List(Of prod_record)
        Public Property ProdList() As List(Of prod_record)
            Get
                Return _prodList
            End Get
            Set(ByVal value As List(Of prod_record))
                _prodList = value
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

        Private Sub grdResult_CellChange(sender As Object, e As CellEventArgs) Handles grdResult.CellChange
            Select Case e.Cell.Column.Key
                Case "is_checked"
                    e.Cell.Row.Update()
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)
            End Select
        End Sub

        Private Sub grdEmpList_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdResult.DoubleClickRow
            If grdResult.ActiveRow IsNot Nothing Then
                returnRows = New List(Of prod_record)
                returnRows.Add(grdResult.ActiveRow.Tag)
                DialogResult = Windows.Forms.DialogResult.OK
            End If
        End Sub

        Dim empList As List(Of empp010)
        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            ProdList = Treatment.instance.GetProdRecords
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            Dim lst = ProdList
                            If existItems IsNot Nothing Then
                                lst = lst.Where(Function(p) Not existItems.Contains(p.prod_no)).ToList()
                            End If
                            dsProdItems.Rows.Clear()
                            dsProdItems.Rows.SetCount(lst.Count)
                            For i As Integer = 0 To lst.Count - 1
                                Dim gr = grdResult.Rows(i)
                                Dim dr As UltraDataRow = gr.ListObject
                                Dim em = lst(i)
                                gr.Tag = em
                                dr.Tag = em

                                gr.Cells("prod_no").Value = em.prod_no
                                gr.Cells("prod_name").Value = em.prod_name
                                gr.Cells("prod_spec").Value = em.prod_spec
                                gr.Cells("prod_unit").Value = em.prod_unit
                                gr.Cells("is_checked").Value = True
                                gr.Update()
                            Next

                            If lst.Count = 0 Then
                                MessageBox.Show(LangTo("搜尋不到可用資訊"), LangTo("系統提示"), MessageBoxButtons.OK)
                                Me.Close()
                            End If
                        End Sub)
        End Sub

        Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "確認選取項目"
                    Dim selectedItems = grdResult.Rows.Where(Function(p) p.Cells("is_checked").Value = True).ToList()
                    If selectedItems.Count = 0 Then
                        Dim msg As String = LangTo("至少要選取一個項目")
                        MessageBox.Show(msg, "系統提示", MessageBoxButtons.OK)
                        Exit Sub
                    End If
                    returnRows = New List(Of prod_record)
                    For Each item In selectedItems
                        returnRows.Add(item.Tag)
                    Next
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                    Me.Close()
                Case "關閉"
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel
                    Me.Close()
            End Select
        End Sub

        Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
            Dim selectedItems = grdResult.Rows.Where(Function(p) p.Cells("is_checked").Value = True).ToList()
            If selectedItems.Count > 0 Then
                UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = False
            End If
        End Sub
    End Class


End Namespace
