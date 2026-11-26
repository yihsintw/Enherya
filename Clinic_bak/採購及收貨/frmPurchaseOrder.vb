Imports BeautyDAL
Imports BeautyBase
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinGrid

Public Class frmPurchaseOrder
    Enum enuFormMode
        create
        modfiy
    End Enum

    Private _formMode As enuFormMode = enuFormMode.create
    Public Property formMode() As enuFormMode
        Get
            Return _formMode
        End Get
        Set(ByVal value As enuFormMode)
            _formMode = value
        End Set
    End Property

    Private _posObj As BeautyDAL.pos010
    Public Property posObj() As BeautyDAL.pos010
        Get
            Return _posObj
        End Get
        Set(ByVal value As BeautyDAL.pos010)
            _posObj = value
        End Set
    End Property

    Private _PosItems As List(Of pos010_item)
    Public Property PosItems() As List(Of pos010_item)
        Get
            Return _PosItems
        End Get
        Set(ByVal value As List(Of pos010_item))
            _PosItems = value
        End Set
    End Property


    Dim pb As New frmLoadingData
    Dim ClickAction As String = ""
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        ClickAction = e.Tool.Key
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuModify", "mnuPrint"
                grdPosItems.PerformAction(UltraGridAction.ExitEditMode)
                If grdPosItems.Rows.Count = 0 Then
                    MessageBox.Show("至少必須選取一項採購項目", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
                For Each gr In grdPosItems.Rows
                    Dim obj As pos010_item = gr.Tag
                    If Not obj.unit_price.HasValue Then
                        obj.unit_price = 0
                    End If
                    'If obj.unit_price = 0 Then
                    '    MessageBox.Show("採購單位價格必須填寫" & vbCrLf & "必須要有[採購單價格設定]權限的人來設定單價", "系統提示", MessageBoxButtons.OK)
                    '    gr.Cells("unit_price").Activated = True
                    '    grdPosItems.PerformAction(UltraGridAction.EnterEditMode)
                    '    gr.Cells("unit_price").SelectAll()
                    '    Exit Sub
                    'End If
                Next

                Dim svrDate = Factory.ServerDateTime
                posObj.update_id = CurrentUser.instance.LoginInfo.emp_id
                posObj.update_name = CurrentUser.instance.LoginInfo.emp_name
                posObj.update_date = svrDate

                PosItems = New List(Of pos010_item)
                For Each item As UltraDataRow In UltraDataSource1.Rows
                    PosItems.Add(item.Tag)
                Next

                If Not bwUpdate.IsBusy Then
                    Select Case formMode
                        Case enuFormMode.create
                            pb.ShowLoadingBar("建立資料中...")
                        Case Else
                            pb.ShowLoadingBar("更新資料中...")
                    End Select
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub frmPurchaseOrder_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Select Case formMode
            Case enuFormMode.create
                Dim svrdate = Factory.ServerDateTime

                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Caption = "產生採購單"
                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = True
                btnAddItem.Visible = True
                btnRemoveItem.Visible = True

                posObj = New pos010
                posObj.pos_no = BeautyBase.Factory.GetNextNum("POS")
                posObj.req_date = DateTime.Today
                posObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                posObj.create_name = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
                posObj.create_date = svrdate
                posObj.update_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                posObj.update_name = BeautyBase.CurrentUser.instance.LoginInfo.emp_name
                posObj.update_date = svrdate
                posObj.update_name = BeautyBase.CurrentUser.instance.LoginInfo.emp_name

                If posObj IsNot Nothing Then
                    Me.Text = String.Format("新增採購單 [{0}]", posObj.pos_no)
                End If
            Case enuFormMode.modfiy
                Dim svrdate = Factory.ServerDateTime
                UltraToolbarsManager1.Tools("mnuModify").SharedProps.Caption = "更新採購單"

                btnSelect.Visible = False
                If posObj IsNot Nothing AndAlso posObj.from_timei = True Then
                    grdPosItems.Rows.Band.Columns("qty").CellActivation = Activation.Disabled
                    grdPosItems.Rows.Band.Columns("qty").CellAppearance.BackColor = Drawing.Color.Transparent
                    btnAddItem.Visible = False
                    btnRemoveItem.Visible = False
                    grdPosItems.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    dtpReqDate.Enabled = False
                    UltraToolbarsManager1.Tools("mnuModify").SharedProps.Visible = False

                    txtSupNo.TabStop = False
                    txtSupOrderNo.TabStop = False
                    txtSupName.TabStop = False

                    txtContact.ReadOnly = True
                    txtContact.TabStop = False
                    txtComment.ReadOnly = True
                    txtComment.TabStop = False
                    txtContactPhone.ReadOnly = True
                    txtContactPhone.TabStop = False
                    txtContactEmail.ReadOnly = True
                    txtContactEmail.TabStop = False
                    txtContactPhoneExt.ReadOnly = True
                    txtContactPhoneExt.TabStop = False
                End If

                If posObj IsNot Nothing Then
                    Me.Text = String.Format("修改採購單 [{0}]", posObj.pos_no)
                End If
        End Select
        InitLoad()
    End Sub

    Sub InitLoad()
        BindingControls()

        If formMode = enuFormMode.modfiy Then
            If posObj IsNot Nothing Then
                If Not bwLoadPosItems.IsBusy Then
                    pb.ShowLoadingBar("載入資料 ...")
                    bwLoadPosItems.RunWorkerAsync()
                End If
            End If

        End If

        Dim calc = UltraCalcManager1.GetCalcSettings(txtTotalPrice)
        calc.PropertyName = "Text"
        calc.Formula = "SUM([//grdPosItems/pos_items/pos_price])"

        UnitPriceDisplayPermission()
    End Sub

    Sub UnitPriceDisplayPermission()
        If Emp.Permission("PosUnitPrice", Emp.enuPermissionType.enable_access, False) Then
            If posObj.from_timei Then
                grdPosItems.Rows.Band.Columns("unit_price").Hidden = True
                grdPosItems.Rows.Band.Columns("pos_price").Hidden = True
            Else
                grdPosItems.Rows.Band.Columns("unit_price").Hidden = False
                grdPosItems.Rows.Band.Columns("pos_price").Hidden = False
            End If
            

            lblTotalPrice.Visible = True
            txtTotalPrice.Visible = True

            If Emp.Permission("PosUnitPrice", Emp.enuPermissionType.enable_modify, False) Then
                grdPosItems.Rows.Band.Columns("unit_price").CellActivation = Activation.AllowEdit
                grdPosItems.Rows.Band.Columns("pos_price").CellActivation = Activation.AllowEdit
            Else
                grdPosItems.Rows.Band.Columns("unit_price").CellActivation = Activation.NoEdit
                grdPosItems.Rows.Band.Columns("pos_price").CellActivation = Activation.NoEdit
            End If
        Else
            grdPosItems.Rows.Band.Columns("unit_price").Hidden = True
            grdPosItems.Rows.Band.Columns("pos_price").Hidden = True

            lblTotalPrice.Visible = False
            txtTotalPrice.Visible = False
        End If
    End Sub

    Sub LoadPOS_Items()

    End Sub

    Sub BindingControls()
        txtPosNo.DataBindings.Add("text", posObj, "pos_no")
        txtUpdateName.DataBindings.Add("text", posObj, "create_name")
        txtUpdateDate.DataBindings.Add("text", posObj, "create_date", True, DataSourceUpdateMode.OnPropertyChanged, DateTime.Now, "yyyy/MM/dd")
        dtpReqDate.DataBindings.Add("value", posObj, "req_date", True, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today)
        txtSupNo.DataBindings.Add("text", posObj, "sup_no", True)
        txtSupName.DataBindings.Add("text", posObj, "sup_name", True)
        txtSupOrderNo.DataBindings.Add("text", posObj, "sup_order_no", True)
        txtContact.DataBindings.Add("text", posObj, "contact", True)
        txtContactPhone.DataBindings.Add("text", posObj, "contact_phone", True)
        txtContactPhoneExt.DataBindings.Add("text", posObj, "contact_phone_ext", True)
        txtContactEmail.DataBindings.Add("text", posObj, "contact_email", True)
        txtComment.DataBindings.Add("text", posObj, "comment", True)
        txtTotalPrice.DataBindings.Add("text", posObj, "purchase_price", True)

    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        Dim frm As New frmSupplierSearch
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim strSupNo As String = frm.sup_no
            Dim strSupName As String = frm.sup_name
            Dim supObj As sup010 = SupFactory.GetSupplier(strSupNo)

            'txtSupName.Text = strSupName
            posObj.sup_name = strSupName
            'txtSupNo.Text = strSupNo
            posObj.sup_no = strSupNo
            If supObj IsNot Nothing Then
                'txtContact.Text = supObj.contact
                'txtContactPhone.Text = supObj.contact_phone_work
                'txtContactPhoneExt.Text = supObj.contact_phone_work_ext
                'txtContactEmail.Text = supObj.contact_email

                posObj.contact = supObj.contact
                posObj.contact_phone = supObj.contact_phone_work
                posObj.contact_phone_ext = supObj.contact_phone_work_ext
                posObj.contact_email = supObj.contact_email
            End If

            UltraDataSource1.Rows.Clear()
            frm.Dispose()
        End If
    End Sub

    Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim frm As New frmItemSelect
        frm.sup_no = txtSupNo.Value
        frm.sup_name = txtSupName.Value
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim prodObj As v_prod_sup = frm.prodSupObj
            If prodObj IsNot Nothing Then
                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If Trim(item.GetCellValue("prod_no") & "") = Trim(prodObj.prod_no & "") Then
                        Factory.ShowBalloonTip(String.Format("產品代碼 [{0}] 已經存在", prodObj.prod_no))
                        Exit Sub
                    End If
                Next

                Dim gr = grdPosItems.Rows.Band.AddNew
                Dim dr As UltraDataRow = gr.ListObject

                Dim itemObj As New pos010_item
                With itemObj
                    .pkey = Guid.NewGuid
                    .pos_no = posObj.pos_no
                    .prod_no = prodObj.prod_no
                    .sup_prod_no = prodObj.sup_prod_no
                    .prod_name = prodObj.prod_name
                    .prod_spec = prodObj.prod_spec
                    .prod_unit = prodObj.prod_unit
                    .unit_price = 0 'prodObj.sup_price
                    .qty = 1
                    .sub_total = 0 'prodObj.sup_price
                    .create_id = CurrentUser.instance.LoginInfo.emp_id

                    .create_date = DateTime.Now
                End With

                gr.Tag = itemObj
                dr.Tag = itemObj

                With dr
                    .SetCellValue("pkey", itemObj.pkey)
                    .SetCellValue("pos_no", itemObj.pos_no)
                    .SetCellValue("prod_no", itemObj.prod_no)
                    .SetCellValue("sup_prod_no", itemObj.sup_prod_no)
                    .SetCellValue("prod_name", itemObj.prod_name)
                    .SetCellValue("prod_spec", itemObj.prod_spec)
                    .SetCellValue("prod_unit", itemObj.prod_unit)
                    .SetCellValue("unit_price", itemObj.unit_price)
                    .SetCellValue("qty", itemObj.qty)
                    .SetCellValue("pos_price", itemObj.qty * itemObj.unit_price)
                End With

                gr.Update()
                gr.Cells("qty").Activated = True
                grdPosItems.PerformAction(UltraGridAction.EnterEditMode)
                gr.Cells("qty").SelectAll()

            End If
        End If
        frm.Dispose()
        txtItemCount.Value = UltraDataSource1.Rows.Count
    End Sub

    Private Sub txtSupNo_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupNo.ValueChanged
        If Not String.IsNullOrEmpty(txtSupNo.Value) Then
            btnAddItem.Enabled = True
        Else
            btnAddItem.Enabled = False
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        If grdPosItems.Selected.Rows.Count > 0 Then
            btnRemoveItem.Enabled = True
        End If
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        If e.Rows.Count > 0 Then
            Dim prod_no As String = e.Rows(0).GetCellValue("prod_no")
            Dim prod_name As String = e.Rows(0).GetCellValue("prod_name")

            e.DisplayPromptMsg = False
            If MessageBox.Show(String.Format("確定要移除此項 {0} [{1}]", prod_name, prod_no), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
            End If

        End If

    End Sub

    Private Sub btnRemoveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveItem.Click
        If grdPosItems.ActiveRow IsNot Nothing Then
            grdPosItems.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub UltraGrid1_AfterRowInsert(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.RowEventArgs)
        txtItemCount.Value = grdPosItems.Rows.Count
    End Sub

    Private Sub UltraGrid1_AfterRowsDeleted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        txtItemCount.Value = grdPosItems.Rows.Count
        Dim dblTotal As Double = 0
        For Each item As UltraGridRow In grdPosItems.Rows
            dblTotal += item.GetCellValue("pos_price")
        Next
        'txtTotalPrice.Value = dblTotal
        posObj.purchase_price = dblTotal
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        'Dim obj As pos010_item = UltraDataSource1.Rows(e.Cell.Row.Index).Tag
        'If obj IsNot Nothing Then
        '    obj.sup_prod_no = ""
        '    obj.unit_price = 0
        '    obj.qty = 0
        '    obj.sub_total = 0
        'End If
        CType(UltraDataSource1.Rows(e.Cell.Row.Index).Tag, pos010_item).update_date = DateTime.Now
        CType(UltraDataSource1.Rows(e.Cell.Row.Index).Tag, pos010_item).update_id = CurrentUser.instance.LoginInfo.emp_id
    End Sub

    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        Dim dblTotal As Double = 0
        For Each dr As UltraGridRow In grdPosItems.Rows
            If dr.GetCellValue("sub_total") Is DBNull.Value Then
                dr.Cells("sub_total").Value = 0
            End If
            If dr.GetCellValue("pos_price") Is DBNull.Value Then
                dr.Cells("pos_price").Value = 0
            End If

            dblTotal += dr.GetCellValue("pos_price")
        Next
        'txtTotalPrice.Value = dblTotal
        posObj.purchase_price = dblTotal
        Dim item As pos010_item = e.Row.Tag
        If item IsNot Nothing Then
            Select Case e.Column.Key
                Case "sup_prod_no"
                    item.sup_prod_no = e.Row.GetCellValue("sup_prod_no")
                Case "unit_price"
                    item.unit_price = e.Row.GetCellValue(e.Column.Key)
                Case "qty"
                    item.qty = e.Row.GetCellValue(e.Column.Key)
                Case "sub_total"
                    item.sub_total = e.Row.GetCellValue(e.Column.Key)
            End Select
        End If

    End Sub

    Private Sub UltraDataSource1_RowAdded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowAddedEventArgs) Handles UltraDataSource1.RowAdded

    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        posObj.comment = txtComment.Value
    End Sub

    Private Sub txtSupOrderNo_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupOrderNo.ValueChanged
        posObj.sup_order_no = txtSupOrderNo.Text
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = SupFactory.UpdatePOS(posObj)
        Try
            If rs.IsSuccess Then
                rs = SupFactory.UpdatePOS_Items(PosItems)
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then

                                              Select Case ClickAction
                                                  Case "mnuPrint"
                                                      Dim pos_no As String = posObj.pos_no
                                                      Dim frm As New ReportViewer(pos_no, ReportViewer.enuFormName.PurchaseOrder)
                                                      frm.ShowDialog()
                                                  Case Else
                                                      Select Case formMode
                                                          Case enuFormMode.create
                                                              Factory.ShowBalloonTip("新增完成")
                                                          Case enuFormMode.modfiy
                                                              Factory.ShowBalloonTip("變更完成")
                                                      End Select
                                                      Me.DialogResult = Windows.Forms.DialogResult.OK
                                                      Me.Close()
                                              End Select
                                          Else
                                              MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                                          End If
                                      End Sub))
    End Sub

    Private Sub grdPosItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdPosItems.AfterCellUpdate
        Select Case e.Cell.Column.Key
            'Case "sub_total"
            '    If e.Cell.Value Is DBNull.Value Then
            '        e.Cell.Value = 0
            '    End If
            '    Dim dc As pos010_item = e.Cell.Row.Tag
            '    dc.sub_total = e.Cell.Value
            '    dc.discount = 0
            '    dc.pos_price = Convert.ToInt32(e.Cell.Value)
            '    e.Cell.Row.Cells("pos_price").Value = dc.pos_price
            '    e.Cell.Row.Cells("discount").Value = dc.discount
            Case "unit_price"
                CType(e.Cell.Row.Tag, pos010_item).unit_price = e.Cell.Value
            Case "pos_price"
                CType(e.Cell.Row.Tag, pos010_item).pos_price = e.Cell.Value
                Dim pos_price As Integer = e.Cell.Value
                Dim qty As Integer = CType(e.Cell.Row.Tag, pos010_item).qty
                Dim unit_price As Integer = 0
                If qty > 0 Then
                    unit_price = Math.Round(pos_price / qty, 0)
                End If
                CType(e.Cell.Row.Tag, pos010_item).unit_price = unit_price
                e.Cell.Row.Cells("unit_price").Value = unit_price
                'Case "discount"
                '    CType(e.Cell.Row.Tag, pos010_item).discount = e.Cell.Value
        End Select
    End Sub

    Private Sub grdPosItems_BeforeCellDeactivate(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdPosItems.BeforeCellDeactivate
        Select Case grdPosItems.ActiveCell.Column.Key
            Case "unit_price"
                Dim c = grdPosItems.ActiveCell
                Dim unit_price As Integer = grdPosItems.ActiveCell.Value
                Dim qty As Integer = CType(c.Row.Tag, pos010_item).qty
                Dim pos_price As Integer = qty * unit_price
                CType(c.Row.Tag, pos010_item).pos_price = pos_price
                c.Row.Cells("pos_price").Value = pos_price
            Case "qty"
                If formMode = enuFormMode.create Then
                    Dim c = grdPosItems.ActiveCell
                    Dim qty As Integer = grdPosItems.ActiveCell.Value
                    Dim unit_price As Integer = CType(c.Row.Tag, pos010_item).unit_price
                    Dim pos_price As Integer = qty * unit_price
                    CType(c.Row.Tag, pos010_item).pos_price = pos_price
                    c.Row.Cells("pos_price").Value = pos_price
                End If
        End Select
    End Sub

    Private Sub grdPosItems_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdPosItems.BeforeRowsDeleted
        If MessageBox.Show(String.Format("確定移除此採購項目[{0}]?", e.Rows(0).Cells("prod_name").Value), "項目移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        Else

        End If
    End Sub

    Private Sub grdPosItems_KeyDown(sender As Object, e As KeyEventArgs) Handles grdPosItems.KeyDown
        If grdPosItems.ActiveCell IsNot Nothing Then
            If e.KeyCode = Keys.Tab OrElse e.KeyCode = Keys.Enter Then
                If grdPosItems.ActiveCell.IsInEditMode Then
                    Select Case grdPosItems.ActiveCell.Column.Key
                        Case "pos_price"
                            grdPosItems.PerformAction(UltraGridAction.ExitEditMode)
                            e.Handled = True
                    End Select
                End If
            End If
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPosItems.DoWork
        Dim pos_no As String = posObj.pos_no
        e.Result = SupFactory.GetPOS_Items(pos_no)


    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPosItems.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim qry As List(Of pos010_item) = e.Result
                                          UltraDataSource1.Rows.SetCount(qry.Count)
                                          For i As Integer = 0 To qry.Count - 1
                                              Dim gr = grdPosItems.Rows(i)
                                              Dim dr As UltraDataRow = gr.ListObject
                                              UltraDataSource1.Rows(i).Tag = qry(i)
                                              With dr
                                                  gr.Tag = qry(i)
                                                  .Tag = qry(i)
                                                  .SetCellValue("pkey", qry(i).pkey)
                                                  .SetCellValue("pos_no", qry(i).pos_no)
                                                  .SetCellValue("prod_no", qry(i).prod_no)
                                                  .SetCellValue("sup_prod_no", qry(i).sup_prod_no)
                                                  .SetCellValue("prod_name", qry(i).prod_name)
                                                  .SetCellValue("prod_spec", qry(i).prod_spec)
                                                  .SetCellValue("prod_unit", qry(i).prod_unit)
                                                  .SetCellValue("unit_price", qry(i).unit_price)
                                                  .SetCellValue("qty", qry(i).qty)
                                                  .SetCellValue("sub_total", qry(i).sub_total)

                                                  .SetCellValue("discount", qry(i).discount)
                                                  .SetCellValue("pos_price", qry(i).pos_price)

                                              End With
                                              gr.Update()
                                          Next

                                          txtItemCount.Value = qry.Count
                                      End Sub))
    End Sub

    Private Sub grdPosItems_Paint(sender As Object, e As PaintEventArgs) Handles grdPosItems.Paint
        If grdPosItems.ActiveRow IsNot Nothing Then
            btnRemoveItem.Enabled = True
        Else
            btnRemoveItem.Enabled = False
        End If
    End Sub
End Class