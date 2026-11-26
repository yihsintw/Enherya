Imports System.ComponentModel
Imports BeautyBase
Imports BeautyDAL
Imports Microsoft.ReportingServices.Rendering.WordRenderer.WordOpenXmlRenderer.Parser
Namespace Selectors
    Public Class frm連結療程項目_耗材
        Public existItems As List(Of String) = Nothing
        Private _positionList As List(Of String)
        Private _ProdRecords As List(Of prod_record)

        Public Property LinkedProdOrderItems As List(Of record_item_prod_ord_item)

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
            LoadHealItems()

            If Not bwLoad.IsBusy Then
                pb.ShowLoadingBar()
                bwLoad.RunWorkerAsync()
            End If

        End Sub

        Sub LoadHealItems()
            dsHealItems.Rows.Clear()
            dsHealItems.Rows.SetCount(ComboOrderItems.Count)

            For i As Integer = 0 To ComboOrderItems.Count - 1
                Dim dc As ord010_item = ComboOrderItems(i)
                Dim gr As UltraGridRow = grdResult.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = dc
                dr.Tag = dc
                dr.SetCellValue("heal_detail_no", dc.heal_detail_no)
                dr.SetCellValue("item_name", dc.full_name)

                dr.SetCellValue("is_checked", False)

                gr.Update()

            Next

            grdResult.Update()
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

        Dim empList As List(Of empp010)
        Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
            LinkedProdOrderItems = Treatment.instance.GetLinkedOrderItems(pkey_record_item_prod)
            e.Result = LinkedProdOrderItems
        End Sub

        Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            For Each item In dsHealItems.Rows
                                Dim dr As UltraDataRow = item
                                Dim dc As ord010_item = dr.Tag
                                Dim record_item_id As Guid = dc.record_item_id
                                If LinkedProdOrderItems.Where(Function(f) f.record_item_id = record_item_id).Any Then
                                    dr.SetCellValue("is_checked", True)
                                Else
                                    dr.SetCellValue("is_checked", False)
                                End If
                            Next
                            grdResult.Update()

                        End Sub)
        End Sub

        Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
            Select Case e.Tool.Key
                Case "確認選取項目"
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)

                    'returnRows = New List(Of record_item_prod_ord_item)
                    For Each gr As UltraGridRow In grdResult.Rows
                        Dim dr As UltraDataRow = gr.ListObject
                        Dim dc As ord010_item = dr.Tag
                        Dim record_item_id As Guid = dc.record_item_id

                        Dim isChecked As Boolean? = dr.GetCellValue("is_checked")
                        If Not isChecked.HasValue Then
                            isChecked = False
                        End If

                        Dim linkedItem As record_item_prod_ord_item = LinkedProdOrderItems.FirstOrDefault(Function(f) f.record_item_id = record_item_id)
                        If linkedItem IsNot Nothing Then
                            If Not isChecked Then
                                linkedItem.RecordState = BaseBeauty.enuRecordState.Deleted
                            End If
                        Else
                            If isChecked Then
                                linkedItem = New record_item_prod_ord_item()
                                linkedItem.RecordState = BaseBeauty.enuRecordState.Inserted

                                With linkedItem
                                    .pkey = Guid.NewGuid
                                    .pkey_record_item_prod = pkey_record_item_prod
                                    .record_item_id = record_item_id
                                    .create_user = CurrentUser.instance.LoginInfo.emp_name
                                    .create_date = DateTime.Now
                                End With
                                LinkedProdOrderItems.Add(linkedItem)
                            End If
                        End If
                    Next

                    Dim notExistItems = LinkedProdOrderItems.Where(Function(p) Not OrderItems.Any(Function(p1) p1.record_item_id = p.record_item_id)).ToList()
                    For Each item1 In notExistItems
                        item1.RecordState = BaseBeauty.enuRecordState.Deleted
                    Next

                    If Not bwConfirm.IsBusy Then
                        pb.ShowLoadingBar("確認中...")
                        bwConfirm.RunWorkerAsync()
                    End If

                Case "關閉"
                    Me.DialogResult = Windows.Forms.DialogResult.Cancel
                    Me.Close()
            End Select
        End Sub

        Public Property pkey_record_item_prod As Guid
        Public Property pkey_prod_record As Guid
        Public Property ComboOrderItems As List(Of ord010_item)

        Public Sub New(orderItems As List(Of ord010_item), pkeyRecordItemProd As Guid, pkeyProdRecord As Guid)

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            'LMe.record_item_id = recordItemId
            ComboOrderItems = orderItems

            pkey_record_item_prod = pkeyRecordItemProd
            '消耗項目設定成本
            pkey_prod_record = pkeyProdRecord
        End Sub

        Private Sub frm連結療程項目_耗材_Layout(sender As Object, e As LayoutEventArgs) Handles MyBase.Layout

        End Sub

        Private Sub frm連結療程項目_耗材_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp

        End Sub

        Private Sub frm連結療程項目_耗材_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        End Sub

        Private Sub bwConfirm_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwConfirm.DoWork
            e.Result = BeautyBase.Treatment.instance.UpdateLinkedOrderItems(LinkedProdOrderItems)
        End Sub

        Private Sub bwConfirm_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwConfirm.RunWorkerCompleted
            BeginInvoke(Sub()
                            pb.Hide()

                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                Me.DialogResult = Windows.Forms.DialogResult.OK
                                RaiseEvent onConfirmItem(Me, LinkedProdOrderItems)
                                Me.Close()
                            Else
                                MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                            End If
                        End Sub)
        End Sub

        Public Event onConfirmItem(frm As Form, linkedProdOrderItems As List(Of record_item_prod_ord_item))

    End Class


End Namespace
