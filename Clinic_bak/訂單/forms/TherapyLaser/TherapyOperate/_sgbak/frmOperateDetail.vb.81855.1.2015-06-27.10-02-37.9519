Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinCalcManager

Public Class frmOperateDetail
    Enum enuFormMode
        create
        modify
    End Enum

    Private _detailObj As heal_detail
    Public Property detailObj() As heal_detail
        Get
            Return _detailObj
        End Get
        Set(ByVal value As heal_detail)
            _detailObj = value
        End Set
    End Property

    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _pkey As Guid
    Public Property pkey() As Guid
        Get
            Return _pkey
        End Get
        Set(ByVal value As Guid)
            _pkey = value
        End Set
    End Property

    Private _pkey_operate As Guid
    Public Property pkey_operate() As Guid
        Get
            Return _pkey_operate
        End Get
        Set(ByVal value As Guid)
            _pkey_operate = value
        End Set
    End Property

    Private _operateLog As therapy_operate_log
    Public Property operateLog() As therapy_operate_log
        Get
            Return _operateLog
        End Get
        Set(ByVal value As therapy_operate_log)
            _operateLog = value
        End Set
    End Property


    Private _asstLst As List(Of therapy_operate_assistant)
    Public Property asstLst() As List(Of therapy_operate_assistant)
        Get
            Return _asstLst
        End Get
        Set(ByVal value As List(Of therapy_operate_assistant))
            _asstLst = value
        End Set
    End Property

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="p">主表Pkey</param>
    ''' <remarks></remarks>
    Sub New(ByVal p As Guid, ByVal strHealDetailNO As String)
        InitializeComponent()
        pkey_operate = p
        heal_detail_no = strHealDetailNO
    End Sub

    Private _formMode As enuFormMode
    Public Property formMode() As enuFormMode
        Get
            Return _formMode
        End Get
        Set(ByVal value As enuFormMode)
            _formMode = value
        End Set
    End Property

    Private _custOb As customer = Nothing
    Public Property custObj() As customer
        Get
            Return _custOb
        End Get
        Set(ByVal value As customer)
            _custOb = value
        End Set
    End Property

    'Private _orderObj As BeautyDAL.ord020
    'Public Property orderObj() As BeautyDAL.ord020
    '    Get
    '        Return _orderObj
    '    End Get
    '    Set(ByVal value As BeautyDAL.ord020)
    '        _orderObj = New ord020
    '        With _orderObj
    '            .pkey = value.pkey
    '            .orderP_num = value.orderP_num
    '            .cust_name = value.cust_name
    '            .cust_id = value.cust_id
    '            .phone_work = value.phone_work
    '            .phone_home = value.phone_home
    '            .phone_mobile = value.phone_mobile
    '            .comment = value.comment
    '            .sale_price = value.sale_price
    '            .payment_type = value.payment_type
    '            .is_claimed = value.is_claimed
    '            .is_closed = value.is_closed
    '            .is_paidoff = value.is_paidoff
    '            .create_date = value.create_date
    '            .create_id = value.create_id
    '            .update_id = value.update_id
    '            .update_date = value.update_date
    '            .update_name = value.update_name
    '            .claim_status = value.claim_status
    '        End With
    '        '_orderObj = value
    '    End Set
    'End Property


    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuPrint"
                UpdateOrderData(True)
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuUpdate"
                DialogResult = Windows.Forms.DialogResult.OK

        End Select
    End Sub

    Sub UpdateOrderData(Optional ByVal isPrint As Boolean = False)
        'If grdProdList.Rows.Count = 0 Then
        '    MessageBox.Show("至少新增一筆產品明細", "系統警告", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        'Dim isClaimedCompleted As Boolean = True
        'For Each item In grdProdList.Rows
        '    If Not item.Cells("is_claimed").Value Then
        '        isClaimedCompleted = False
        '        Exit For
        '    End If
        'Next

        'If (orderObj.is_paidoff <> Nothing AndAlso orderObj.is_paidoff) _
        'AndAlso isClaimedCompleted Then
        '    orderObj.is_closed = True
        '    If MessageBox.Show("此訂單[款項已付清]且[已領取產品]" & vbCrLf & "訂單狀態將自動變更為[已結案]" & vbCrLf & vbCrLf & "是否繼續?", "結案通知", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
        '        Exit Sub
        '    End If
        'ElseIf txtBalance.Text > 0 Then
        '    Dim msg As String = ""
        '    msg = "此訂單尚未結清款項" & vbCrLf & "(如已結清,請選擇付款方式)"
        '    If Not String.IsNullOrEmpty(msg) Then
        '        msg &= vbCrLf & vbCrLf & "是否繼續?"
        '    End If
        '    If Not String.IsNullOrEmpty(msg) AndAlso MessageBox.Show(msg, "系統警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
        '        Exit Sub
        '    End If
        'End If

        'If txtBalance.Text <= 0 Then
        '    orderObj.is_paidoff = True
        'End If

        'orderObj.sale_price = Convert.ToDouble(lblTotalPrice.Text)
        'If rbnMember.Checked Then
        '    orderObj.price_type = "M"
        'ElseIf rbnNonmember.Checked Then
        '    orderObj.price_type = "N"
        'End If

        'Dim rs = OrderFactory.UpdateOrder020(orderObj)
        'If rs.IsSuccess Then
        '    Dim itm As ord020_item
        '    Dim itms As New List(Of ord020_item)
        '    For Each item As UltraGridRow In grdProdList.Rows
        '        itm = New ord020_item
        '        itm.pkey = item.GetCellValue("pkey")
        '        itm.orderP_num = orderObj.orderP_num
        '        itm.prod_no = item.GetCellValue("prod_no")
        '        itm.prod_name = item.GetCellValue("prod_name")
        '        itm.prod_spec = item.GetCellValue("prod_spec")
        '        itm.prod_unit = item.GetCellValue("prod_unit")
        '        itm.qty = item.GetCellValue("qty")
        '        itm.unit_price = item.GetCellValue("unit_price")
        '        itm.is_claimed = item.GetCellValue("is_claimed")
        '        If itm.is_claimed Then
        '            item.Cells("is_claimed1").Activation = Activation.Disabled
        '        End If
        '        itms.Add(itm)
        '    Next

        '    rs = OrderFactory.UpdateOrder020Items(orderObj.orderP_num, itms)
        '    For Each p As UltraGridRow In grdPayments.Rows
        '        OrderFactory.UpdateOrd020Payments(p.Tag)
        '    Next

        '    If rs.IsSuccess Then

        '        Select Case FormMode
        '            Case enuFormMode.create
        '                Factory.ShowBalloonTip(String.Format("訂單 [{0}] 新增完成", orderObj.orderP_num))
        '            Case enuFormMode.modify
        '                Factory.ShowBalloonTip(String.Format("訂單 [{0}] 更新完成", orderObj.orderP_num))
        '        End Select
        '        If isPrint Then
        '            Dim orderP_num As String = orderObj.orderP_num
        '            Dim frm As New ReportViewer(orderP_num, ReportViewer.enuFormName.ProdOrder)
        '            frm.ShowDialog(Me)
        '        Else
        '            DialogResult = Windows.Forms.DialogResult.OK
        '        End If

        '    Else
        '        'Factory.ShowBalloonTip(rs.message, "系統錯誤")
        '        MessageBox.Show(rs.message)
        '    End If
        'Else
        '    Factory.ShowBalloonTip(rs.message, "系統錯誤")

        'End If
    End Sub

    Sub LoadInit()
        Dim lst = Treatment.instance.GetHealItems("S000001")
        'cbxOperateClass.DataSource = lst
        'cbxOperateClass.DisplayMember = "item_name"
        'cbxOperateClass.ValueMember = "heal_item_no"

        'Dim healDetail = Treatment.instance.GetHealDetail(heal_detail_no)
        'If healDetail IsNot Nothing Then
        '    Dim heal_item_no = healDetail.heal_item_no
        '    cbxOperateClass.Value = heal_item_no
        '    cbxOperateItem.Value = heal_detail_no
        'End If

        Dim doctorList = LookupFactory.GetEmpListByPosName("醫生")
        cbxDoctor.DataSource = doctorList
        cbxDoctor.DisplayMember = "descr"
        cbxDoctor.ValueMember = "code"
        cbxDoctor.Value = CurrentUser.instance.LoginInfo.emp_id

        Dim nurseList = LookupFactory.GetEmpListByPosName("護士")
        nurseList.Insert(0, New LookupString() With {.code = "", .descr = "-請選擇-"})
        cbxNurse.DataSource = nurseList
        cbxNurse.DisplayMember = "descr"
        cbxNurse.ValueMember = "code"
        cbxNurse.SelectedIndex = 0
    End Sub

    Private Sub frmProdOrderDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        Select Case formMode
            Case enuFormMode.create
                operateLog = New therapy_operate_log
                operateLog.pkey = Guid.NewGuid
                operateLog.pkey_operate = pkey_operate
                operateLog.operate_start_hour = DateTime.Now.Hour
                operateLog.operate_start_minute = DateTime.Now.Minute
                operateLog.operate_end_hour = DateTime.Now.Hour
                operateLog.operate_end_minute = DateTime.Now.Minute
                operateLog.operate_date = DateTime.Now
                operateLog.doctor = CurrentUser.instance.LoginInfo.emp_id
                operateLog.doctor_name = CurrentUser.instance.LoginInfo.emp_name

                Dim detailObj = Treatment.instance.GetHealDetail(heal_detail_no)
                If detailObj IsNot Nothing Then
                    operateLog.operate_class = detailObj.heal_item_no
                    operateLog.operate_item = heal_detail_no
                    operateLog.operate_item_name = detailObj.detail_name
                End If
                asstLst = New List(Of therapy_operate_assistant)
                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Caption = "新增後關閉"
            Case enuFormMode.modify
                'operateLog = Treatment.instance.GetOperateItem(pkey)
                UltraToolbarsManager1.Tools("mnuUpdate").SharedProps.Caption = "更新後關閉"
        End Select

        BindControls()
        LoadAssistants()
    End Sub

    Sub LoadAssistants()
        lvAssistants.Items.Clear()
        For Each item In asstLst
            Dim newItem As New ListViewItem With {.ImageKey = item.emp_id, .Text = item.emp_id}
            lvAssistants.Items.Add(newItem)
        Next
    End Sub

    Sub BindControls()
        dtpOperateDate.DataBindings.Add("value", operateLog, "operate_date", True, DataSourceUpdateMode.OnPropertyChanged)

        'cbxOperateClass.DataBindings.Add("value", operateLog, "operate_class", True, DataSourceUpdateMode.OnPropertyChanged)
        'cbxOperateItem.DataBindings.Add("value", operateLog, "operate_item", True, DataSourceUpdateMode.OnPropertyChanged)
        txtHealDetailNo.Text = detailObj.heal_detail_no
        txtMasterName.Text = detailObj.master_name
        txtItemName.Text = detailObj.item_name
        txtDetailName.Text = detailObj.detail_name

        txtOperateDescription.DataBindings.Add("value", operateLog, "operate_description", True, DataSourceUpdateMode.OnPropertyChanged)

        txtStartHour.DataBindings.Add("value", operateLog, "operate_start_hour", True, DataSourceUpdateMode.OnPropertyChanged)
        txtStartMinute.DataBindings.Add("value", operateLog, "operate_start_minute", True, DataSourceUpdateMode.OnPropertyChanged)
        txtEndHour.DataBindings.Add("value", operateLog, "operate_end_hour", True, DataSourceUpdateMode.OnPropertyChanged)
        txtEndMinute.DataBindings.Add("value", operateLog, "operate_end_minute", True, DataSourceUpdateMode.OnPropertyChanged)

        cbxDoctor.DataBindings.Add("value", operateLog, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        'cbxNurse.DataBindings.Add("value", operateLog, "nurse", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Sub InitAutoCompleted()
        Dim cstLst = CustFactory.instance.GetCustomers().ToList
        'Dim acscustID As New AutoCompleteStringCollection
        'acscustID.AddRange((From cst In cstLst Select cst.cust_id).ToArray)
        'txtCustID.AutoCompleteCustomSource = acscustID

        'Dim acsCustName As New AutoCompleteStringCollection
        'acsCustName.AddRange((From cst In cstLst Where (cst.cust_name & "") <> "" Select cst.cust_name).ToArray)
        'txtCustName.AutoCompleteCustomSource = acsCustName
    End Sub

    Sub LoadItems()
        'If orderObj IsNot Nothing Then
        '    Dim orderP_num As String = orderObj.orderP_num
        '    Dim qry = OrderFactory.GetProdOrderItems(orderP_num)
        '    dsBodyItems.Rows.SetCount(qry.Count)
        '    For i As Integer = 0 To qry.Count - 1
        '        grdProdList.Rows(i).Tag = qry(i)
        '        With grdProdList.Rows(i)
        '            .Cells("pkey").Value = qry(i).pkey
        '            .Cells("orderP_num").Value = qry(i).orderP_num
        '            .Cells("prod_no").Value = qry(i).prod_no
        '            .Cells("prod_name").Value = qry(i).prod_name
        '            .Cells("prod_spec").Value = qry(i).prod_spec
        '            .Cells("prod_unit").Value = qry(i).prod_unit
        '            .Cells("qty").Value = qry(i).qty
        '            .Cells("unit_price").Value = qry(i).unit_price
        '            .Cells("img_id").Value = qry(i).img_id
        '            If qry(i).is_claimed.HasValue() Then
        '                .Cells("is_claimed").Value = qry(i).is_claimed
        '            Else
        '                .Cells("is_claimed").Value = False
        '            End If
        '            If qry(i).is_claimed.HasValue AndAlso qry(i).is_claimed Then
        '                .Cells("is_claimed1").Activation = Activation.Disabled
        '            End If
        '        End With
        '        grdProdList.Rows(i).Update()
        '    Next
        '    Dim qryP = OrderFactory.GetProdPaymentByOrderNum(orderP_num)
        '    bsPayment.Rows.SetCount(qryP.Count)
        '    For i As Integer = 0 To qryP.Count - 1
        '        grdPayments.Rows(i).Tag = qryP(i)
        '        With grdPayments.Rows(i)
        '            .Cells("pkey").Value = qryP(i).pkey
        '            .Cells("orderP_num").Value = qryP(i).orderP_num
        '            .Cells("payment_type").Value = qryP(i).payment_type
        '            .Cells("amount").Value = qryP(i).amount
        '            .Cells("create_id").Value = qryP(i).create_id
        '            .Cells("create_date").Value = qryP(i).create_date
        '            .Cells("invoice_no").Value = qryP(i).invoice_no
        '            .Cells("invoice_type").Value = qryP(i).invoice_type
        '        End With
        '        grdPayments.Rows(i).Update()
        '    Next
        'End If
    End Sub

    Sub BindingControls()
        'txtOrderPNum.DataBindings.Add("text", orderObj, "orderP_num")
        'txtCustID.DataBindings.Add("text", orderObj, "cust_id")
        'txtCustName.DataBindings.Add("text", orderObj, "cust_name")
        'txtPhoneHome.DataBindings.Add("text", orderObj, "phone_home")
        'txtPhoneMobile.DataBindings.Add("text", orderObj, "phone_mobile")
        'txtPhoneWork.DataBindings.Add("text", orderObj, "phone_work")
        'txtComment.DataBindings.Add("text", orderObj, "comment")
        'lblTotalPrice.DataBindings.Add("text", orderObj, "sale_price")

        ''cbxPaymentType.DataBindings.Add("value", orderObj, "payment_type", True, DataSourceUpdateMode.OnPropertyChanged)

        'chkIsPaidOff.DataBindings.Add("Checked", orderObj, "is_paidoff")
        'chkIsClosed.DataBindings.Add("Checked", orderObj, "is_closed")
        'cbxUpdateID.DataBindings.Add("value", orderObj, "update_id")
    End Sub

    'Private Sub btnCustSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim frm As New frmSelectCustomer
    '    If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
    '        If frm.returnCustomer IsNot Nothing Then
    '            orderObj.cust_id = frm.returnCustomer.cust_id
    '            orderObj.cust_name = frm.returnCustomer.cust_name
    '            orderObj.phone_work = frm.returnCustomer.phone_work
    '            orderObj.phone_home = frm.returnCustomer.phone_home
    '            orderObj.phone_mobile = frm.returnCustomer.phone_mobile
    '        End If
    '    Else
    '        orderObj.cust_id = String.Empty
    '        orderObj.cust_name = String.Empty
    '        orderObj.phone_work = String.Empty
    '        orderObj.phone_home = String.Empty
    '        orderObj.phone_mobile = String.Empty
    '    End If
    '    frm.Dispose()
    'End Sub

    Private Sub btnItemAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim frm As New frmInvStockSearch
        'If rbnMember.Checked Then
        '    frm.PriceMode = frmInvStockSearch.enuPriceMode.Member
        'Else
        '    frm.PriceMode = frmInvStockSearch.enuPriceMode.Nonmember
        'End If

        'If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
        '    Dim orderItemObj = frm.orderObj
        '    Dim isExisted As Boolean = False
        '    For Each item In grdProdList.Rows
        '        If item.GetCellValue("prod_no") = orderItemObj.prod_no Then
        '            item.Cells("qty").Value = item.Cells("qty").Value + orderItemObj.qty
        '            isExisted = True
        '        End If
        '    Next
        '    If Not isExisted Then
        '        Dim dr As UltraGridRow = grdProdList.Rows.Band.AddNew
        '        dr.Cells("pkey").Value = Guid.NewGuid
        '        dr.Cells("orderP_num").Value = orderObj.orderP_num
        '        dr.Cells("prod_no").Value = orderItemObj.prod_no
        '        dr.Cells("prod_name").Value = orderItemObj.prod_name
        '        dr.Cells("prod_spec").Value = orderItemObj.prod_spec
        '        dr.Cells("prod_unit").Value = orderItemObj.prod_unit
        '        dr.Cells("qty").Value = orderItemObj.qty
        '        dr.Cells("unit_price").Value = orderItemObj.unit_price
        '        dr.Cells("img_id").Value = orderItemObj.img_id
        '        dr.Cells("is_claimed").Value = False
        '    End If
        'End If
        'frm.Dispose()
    End Sub

    Private Sub grdProdList_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs)
        'If Not (orderObj.is_closed OrElse orderObj.is_claimed OrElse orderObj.is_paidoff) Then
        '    If grdProdList.Selected.Rows.Count > 0 Then
        '        btnItemRemove.Enabled = True
        '    Else
        '        btnItemRemove.Enabled = False
        '    End If
        'End If
    End Sub

    Private Sub grdProdList_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        Dim prod_no As String = e.Rows(0).GetCellValue("prod_no")
        Dim prod_name As String = e.Rows(0).GetCellValue("prod_name")
        Dim qty As Integer = e.Rows(0).GetCellValue("qty")

        If MessageBox.Show(String.Format("產品代碼:{0}" & vbCrLf & "產品名稱:{1}" & vbCrLf & "訂購數量:{2}" & vbCrLf & vbCrLf & "確定移除此項目?", prod_no, prod_name, qty), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If

    End Sub

    Private Sub grdProdList_ClickCellButton(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs)
        Select Case e.Cell.Column.Key
            Case "is_claimed1"
                If e.Cell.Row.Cells("is_claimed").Value Is Nothing Then
                    e.Cell.Row.Cells("is_claimed").Value = True
                Else
                    e.Cell.Row.Cells("is_claimed").Value = Not e.Cell.Row.Cells("is_claimed").Value
                End If

                If e.Cell.Row.Cells("is_claimed").Value Then
                    e.Cell.Row.Cells("is_claimed1").ButtonAppearance.BackColor = Color.FromArgb(255, 225, 225, 225)
                Else
                    e.Cell.Row.Cells("is_claimed1").ButtonAppearance.BackColor = Color.FromArgb(255, 255, 192, 192)
                End If
            Case "btnImage"
                Dim img_id As String = e.Cell.Row.GetCellValue("img_id")
                If Not String.IsNullOrEmpty(img_id) Then
                    Dim frm As New ViewImage
                    Dim irObj = ImageFactory.GetImageByID(img_id)
                    frm.SetImage(irObj)
                    frm.ShowDialog(Me)
                End If
        End Select
    End Sub

    Private Sub grdProdList_InitializeLayout(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)
        'Dim intBalance As Double = 0
        'For Each item As UltraGridRow In grdProdList.Rows
        '    intBalance += item.GetCellValue("balance")
        'Next
        'lblTotalPrice.Text = intBalance
    End Sub

    Private Sub grdProdList_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs)
        If Not String.IsNullOrEmpty(e.Row.GetCellValue("img_id") & "") Then
            e.Row.Cells("btnImage").Activation = Activation.ActivateOnly
        Else
            e.Row.Cells("btnImage").Activation = Activation.Disabled
        End If
    End Sub

    Private Sub btnItemRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdProdList.Selected.Rows.Count > 0 Then
        '    grdProdList.Selected.Rows(0).Delete(False)
        'End If
    End Sub

    Private Sub txtPhoneWork_TextChanged(ByVal sender As System.Object, ByVal e As EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.phone_work = txtPhoneWork.Text
        'End If
    End Sub

    Private Sub txtPhoneMobile_TextChanged(ByVal sender As System.Object, ByVal e As EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.phone_mobile = txtPhoneMobile.Text
        'End If
    End Sub

    Private Sub txtPhoneHome_TextChanged(ByVal sender As System.Object, ByVal e As EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.phone_home = txtPhoneHome.Text
        'End If
    End Sub

    'Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If orderObj IsNot Nothing Then
    '        orderObj.comment = txtOperateDescription.Text
    '    End If
    'End Sub

    Private Sub chkIsPaidOff_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.is_paidoff = chkIsPaidOff.Checked
        '    If orderObj.is_paidoff AndAlso orderObj.is_claimed Then
        '        orderObj.is_closed = True
        '    Else
        '        orderObj.is_closed = False
        '    End If
        'End If
    End Sub

    Private Sub cbxPaymentType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    If cbxPaymentType.SelectedIndex > -1 Then
        '        orderObj.payment_type = cbxPaymentType.Value
        '        If Not String.IsNullOrEmpty(orderObj.payment_type & "") Then
        '            orderObj.is_paidoff = True
        '        Else
        '            orderObj.is_paidoff = False
        '        End If
        '    End If
        'End If
    End Sub

    Private Sub txtCustName_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.cust_name = txtCustName.Text
        'End If
    End Sub

    Private Sub txtCustID_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.cust_id = txtCustID.Text
        'End If
    End Sub

    Private Sub txtCustID_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim strCustID As String = txtCustID.Text
        'If Not String.IsNullOrEmpty(strCustID) Then
        '    Dim qry = CustFactory.instance.GetCustomer(strCustID)
        '    If qry IsNot Nothing Then
        '        orderObj.cust_id = qry.cust_name
        '    End If
        'End If
    End Sub

    Private Sub TextBox1_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim strCustName As String = txtCustName.Text
        'If Not String.IsNullOrEmpty(strCustName) Then
        '    Dim qry = CustFactory.instance.GetCustomerByCustName(strCustName)
        '    If qry.Count = 1 Then
        '        orderObj.cust_id = qry(0).cust_id
        '    End If
        'End If
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.cust_name = txtCustName.Text
        'End If
    End Sub

    Private Sub TextBox1_TextChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.cust_id = txtCustID.Text
        'End If
        'If Not String.IsNullOrEmpty(txtCustID.Text) Then
        '    rbnMember.Checked = True
        'Else
        '    rbnNonmember.Checked = True
        'End If
    End Sub

    Private Sub TextBox1_Leave_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim strCustID As String = txtCustID.Text
        'If Not String.IsNullOrEmpty(strCustID) Then
        '    Dim qry = CustFactory.instance.GetCustomer(strCustID)
        '    If qry IsNot Nothing Then
        '        orderObj.cust_id = qry.cust_name
        '    End If
        'End If
    End Sub

    Private Sub UltraCalcManager1_FormatValue(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinCalcManager.FormatValueEventArgs) Handles UltraCalcManager1.FormatValue
        'Select Case e.Control.Name
        '    Case "lblTotalPrice"
        '        orderObj.sale_price = e.CalcValue.Value
        '    Case "txtBalance"
        '        If e.CalcValue.Value <= 0 Then
        '            chkIsPaidOff.Checked = True
        '            chkIsClosed.Checked = True
        '        Else
        '            chkIsPaidOff.Checked = False
        '            chkIsClosed.Checked = False
        '        End If
        'End Select
    End Sub

    Private Sub cbxUpdateID_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If orderObj IsNot Nothing Then
        '    orderObj.update_id = cbxUpdateID.Value
        '    Dim obj = Emp.GetEmpByEmpID(orderObj.update_id)
        '    If obj IsNot Nothing Then
        '        orderObj.update_name = obj.emp_name
        '        orderObj.emp_code = obj.emp_code
        '    End If
        'End If
    End Sub

    Private Sub grdPayments_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)

    End Sub

    Private Sub btnAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If String.IsNullOrEmpty(txtPayment.Value) Then
        '    Factory.ShowBalloonTip("付款金額不可空白")
        '    Exit Sub
        'ElseIf Not IsNumeric(txtPayment.Value) Then
        '    Factory.ShowBalloonTip("付款金額不可填入非數字文字")
        '    Exit Sub
        'End If
        'Dim newPayment As ord020_payment = Nothing
        'If btnAddPayment.Tag IsNot Nothing Then
        '    newPayment = CType(btnAddPayment.Tag, UltraGridRow).Tag
        'Else
        '    newPayment = New ord020_payment
        '    newPayment.pkey = Guid.NewGuid
        '    newPayment.orderP_num = txtOrderPNum.Text
        'End If
        'newPayment.payment_type = cbxPaymentType.Value
        'newPayment.payment_descr = cbxPaymentType.Text

        'newPayment.amount = Convert.ToInt32(txtPayment.Value)
        'newPayment.create_date = dtpInvoiceDate.Value
        'newPayment.create_id = CurrentUser.instance.LoginInfo.emp_id
        'newPayment.invoice_type = cbxInvoiceType.Value
        'newPayment.invoice_no = txtInvoiceNo.Value

        'If btnAddPayment.Tag IsNot Nothing Then
        '    Dim dr = btnAddPayment.Tag
        '    dr.Tag = newPayment
        '    With newPayment
        '        dr.Cells("payment_type").Value = .payment_type
        '        dr.Cells("amount").Value = .amount
        '        dr.Cells("create_id").Value = .create_id
        '        dr.Cells("create_date").Value = .create_date
        '        dr.Cells("payment_descr").Value = .payment_descr
        '        dr.Cells("create_name").Value = .create_name
        '        dr.Cells("invoice_type").Value = .invoice_type
        '        dr.Cells("invoice_no").Value = .invoice_no
        '    End With
        '    dr.Update()
        '    ' orderPayments.Add(newPayment)
        '    'Dim rs = OrderFactory.UpdateOrd020Payments(newPayment)
        '    'If Not rs.IsSuccess Then
        '    '    Factory.ShowBalloonTip(rs.message, "修改付款明細失敗")
        '    'End If
        'Else
        '    Dim dr = grdPayments.Rows.Band.AddNew()
        '    dr.Tag = newPayment
        '    With newPayment
        '        dr.Cells("pkey").Value = newPayment.pkey
        '        dr.Cells("orderP_num").Value = newPayment.orderP_num
        '        dr.Cells("payment_type").Value = .payment_type
        '        dr.Cells("amount").Value = .amount
        '        dr.Cells("create_id").Value = .create_id
        '        dr.Cells("create_date").Value = .create_date
        '        dr.Cells("payment_descr").Value = .payment_descr
        '        dr.Cells("create_name").Value = .create_name
        '        dr.Cells("invoice_type").Value = .invoice_type
        '        dr.Cells("invoice_no").Value = .invoice_no
        '    End With
        '    'grdPayments.Update()
        '    dr.Update()
        '    'grdPayments.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)


        '    'Dim rs = OrderFactory.UpdateOrd020Payments(newPayment)
        '    'If Not rs.IsSuccess Then
        '    '    dr.Delete()
        '    '    Factory.ShowBalloonTip(rs.message, "新增付款明細失敗")
        '    'End If
        'End If

        'txtPayment.Value = 0
        'txtInvoiceNo.Text = String.Empty
        'dtpInvoiceDate.Value = DateTime.Today
        'cbxInvoiceType.Value = 2


        'btnAddPayment.Tag = Nothing
        'btnAddPayment.Text = "新增"

        ''Dim intPaidAmount As Integer = (From p In orderPayments Select p.amount).Sum
        ''txtPaidAmount.Text = intPaidAmount
    End Sub

    Private Sub grdPayments_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs)
        'Dim obj As ord020_payment = e.Row.Tag
        'cbxInvoiceType.Value = obj.invoice_type
        'txtInvoiceNo.Value = obj.invoice_no
        'cbxPaymentType.Value = obj.payment_type
        'txtPayment.Text = obj.amount
        'dtpInvoiceDate.Value = obj.create_date

        'btnAddPayment.Tag = e.Row
        'btnAddPayment.Text = "修改"
    End Sub

    Private Sub grdPayments_BeforeRowUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs)
    End Sub

    Private Sub grdPayments_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        If MessageBox.Show("確定移除此筆支付款項?", "移除警告", MessageBoxButtons.OKCancel) <> DialogResult.OK Then
            'For Each item In e.Rows
            '    item.Delete()
            'Next
            'txtPaidAmount.Text = (From p In orderPayments Select p.amount).Sum()
            'grdPayments.DataSource = (From p In orderPayments).ToList()
            'If grdPayments.Rows.Count > 0 Then
            '    grdPayments.Rows(0).Selected = True
            'End If
            e.Cancel = True
        End If



    End Sub

    Private Sub grdPayments_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdPayments.ActiveRow IsNot Nothing Then
        '    btnRemvePayment.Enabled = True
        'Else
        '    btnRemvePayment.Enabled = False
        'End If
    End Sub

    Private Sub btnRemvePayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If grdPayments.ActiveRow IsNot Nothing Then
        '    grdPayments.ActiveRow.Delete()
        'End If
    End Sub

    Private Sub cbxOperateClass_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub

    Private Sub cbxOperateClass_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim master_no As String = cbxOperateClass.Value
        'Dim lst = Treatment.instance.GetHealDetails(master_no)
        'cbxOperateItem.DataSource = lst
        'cbxOperateItem.DisplayMember = "detail_name"
        'cbxOperateItem.ValueMember = "heal_detail_no"
    End Sub

    Private Sub cbxOperateItem_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'operateLog.operate_item_name = cbxOperateItem.Text
    End Sub

    Private Sub cbxDoctor_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxDoctor.SelectionChangeCommitted
        operateLog.doctor_name = cbxDoctor.Text
    End Sub

    Private Sub cbxNurse_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxNurse.SelectionChangeCommitted
        'operateLog.nurse_name = cbxNurse.Text
        Dim emp_id As String = cbxNurse.Value
        Dim emp_name As String = cbxNurse.Text
        If Not String.IsNullOrEmpty(emp_id) Then
            'Dim emp As empp010 = cboAssistants.SelectedItem.ListObject
            For Each item As ListViewItem In lvAssistants.Items
                If item.ImageKey = emp_id Then
                    Factory.ShowBalloonTip(String.Format("跟診人員[{0}]已經存在", emp_name))
                    Exit Sub
                End If
            Next
            Dim itm As New ListViewItem With {.Text = emp_name, .ImageKey = emp_id}
            itm.Tag = Guid.NewGuid
            lvAssistants.Items.Add(itm)
            cbxNurse.SelectedIndex = 0
        End If

        cbxNurse.SelectedIndex = 0
    End Sub

    Public Function GetAssistants() As List(Of therapy_operate_assistant)
        Dim retVal As New List(Of therapy_operate_assistant)
        For Each item As ListViewItem In lvAssistants.Items
            Dim obj As New therapy_operate_assistant
            obj.pkey = Guid.NewGuid
            obj.pkey_log = operateLog.pkey
            obj.emp_id = item.ImageKey
            obj.emp_name = item.Text
            retVal.Add(obj)
        Next
        Return retVal
    End Function

    Private Sub lvAssistants_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles lvAssistants.KeyDown
        If e.KeyCode = Keys.Delete Then
            If lvAssistants.SelectedIndices.Count > 0 Then
                lvAssistants.SelectedItems(0).Remove()
            End If
        End If
    End Sub
End Class