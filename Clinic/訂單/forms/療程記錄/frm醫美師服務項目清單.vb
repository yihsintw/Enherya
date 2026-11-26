Imports BeautyBase
Imports BeautyDAL
Namespace Selectors
    Public Class frm醫美師服務項目清單
        Public existItems As List(Of String) = Nothing
        Private _positionList As List(Of String)
        Private _PractitionerServices As List(Of practitioner_service)
        Public Property PractitionerServices() As List(Of practitioner_service)
            Get
                Return _PractitionerServices
            End Get
            Set(ByVal value As List(Of practitioner_service))
                _PractitionerServices = value
            End Set
        End Property

        Private _returnRows As List(Of practitioner_service)
        Public Property returnRows() As List(Of practitioner_service)
            Get
                Return _returnRows
            End Get
            Set(ByVal value As List(Of practitioner_service))
                _returnRows = value
            End Set
        End Property

        Private _ReceiveItems As List(Of record_item_practitioner_service)
        Public Property ReceiveItems() As List(Of record_item_practitioner_service)
            Get
                Return _ReceiveItems
            End Get
            Set(ByVal value As List(Of record_item_practitioner_service))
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
                    Dim dc As practitioner_service = e.Cell.Row.Tag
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
            PractitionerServices = Treatment.instance.GetPractitionerServices(record_item_id)
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            Dim lst = PractitionerServices
                            If ReceiveItems IsNot Nothing Then
                                For Each item In lst
                                    Dim service_name As String = item.service_name
                                    Dim qry = ReceiveItems.Where(Function(p) p.service_name = service_name).FirstOrDefault
                                    If qry IsNot Nothing Then
                                        item.qty = qry.qty
                                    End If
                                Next
                            End If
                            dsPractitionerServices.Rows.Clear()
                            dsPractitionerServices.Rows.SetCount(lst.Count)
                            For i As Integer = 0 To lst.Count - 1
                                Dim gr = grdResult.Rows(i)
                                Dim dr As UltraDataRow = gr.ListObject
                                Dim em = lst(i)
                                gr.Tag = em
                                dr.Tag = em

                                gr.Cells("service_name").Value = em.service_name
                                gr.Cells("unit").Value = em.unit
                                gr.Cells("is_checked").Value = True
                                If em.qty.HasValue Then
                                    gr.Cells("qty").Value = em.qty
                                End If
                                gr.Cells("unit_price").Value = em.unit_price
                                Dim position As String = em.position
                                Select Case position
                                    Case "護士"
                                        position = "護理師"
                                    Case "醫美師"
                                        position = "美容師"
                                End Select
                                gr.Cells("position").Value = position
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
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)

                    returnRows = New List(Of practitioner_service)
                    For Each item In PractitionerServices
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
            Dim selectedItems = grdResult.Rows.Where(Function(p) p.Cells("is_checked").Value = True).ToList()
            If selectedItems.Count > 0 Then
                UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("確認選取項目").SharedProps.Enabled = False
            End If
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
