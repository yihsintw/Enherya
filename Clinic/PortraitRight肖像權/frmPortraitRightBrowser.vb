Imports System.ComponentModel

Public Class frmPortraitRightBrowser
    Public Property MasterObj() As List(Of heal_master)
    Public Property itemObj() As List(Of heal_item)

    Public Property pb As frmLoadingData = My.Forms.frmLoadingData
    Dim procedureTypeList As New List(Of PortraitRightProcedureType)

    Public Property MasterList As List(Of heal_master)
    Public Property ItemList As List(Of heal_item)
    Public Property DetailList As List(Of heal_detail)
    Public Property PartList As List(Of heal_part)


    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "ExportToExcel"
                'Export Sorted Grid Rows to Excel 
                Dim saveFileDialog As New SaveFileDialog()
                saveFileDialog.Filter = "Excel Files|*.xlsx"
                saveFileDialog.Title = "Save an Excel File"
                saveFileDialog.FileName = $"肖像權查詢報表-{(DateTime.Today.Year - 1911).ToString() + DateTime.Today.ToString("MMdd")}.xlsx"
                If saveFileDialog.ShowDialog() = DialogResult.OK Then
                    If Not bwExportToExcel.IsBusy Then
                        pb.ShowLoadingBar("匯出到Excel中...")
                        'Export to Excel logic here
                        Dim filePath As String = saveFileDialog.FileName

                        bwExportToExcel.RunWorkerAsync(filePath)
                    End If


                End If

        End Select
    End Sub

    Private Sub frmPortraitRightBrowser_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Sub InitLoad()
        With DateTime.Today
            dtpOrderDateFrom.Year = .Year
            dtpOrderDateFrom.Month = .Month
            dtpOrderDateEnd.Year = .Year
            dtpOrderDateEnd.Month = .Month
        End With

        UltraToolbarsManager1.Tools("ExportToExcel").SharedProps.Enabled = False
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork

        MasterList = Treatment.instance.GetHealMasters() '.Where(Function(f) {"01", "02"}.Contains(f.heal_no)).ToList()
        ItemList = Treatment.instance.GetHealItems()
        DetailList = Treatment.instance.GetHealDetails()
        PartList = Treatment.instance.GetHealParts(Nothing)

        For Each item In MasterList
            Dim cnt = DetailList.Where(Function(p) p.heal_no = item.heal_no).Count
            item.item_name = String.Format("{0}[{1}]({2})", item.item_name, item.heal_no, cnt)
        Next

        For Each item In ItemList
            Dim cnt = DetailList.Where(Function(p) p.heal_item_no = item.heal_item_no).Count
            item.item_name = String.Format("{0}[{1}]({2})", item.item_name, item.heal_item_no, cnt)
        Next

        For Each item In PartList
            item.item_name = String.Format("{0}[{1}]", item.item_name, item.heal_part_no)
        Next

        For Each item In DetailList
            item.detail_name = String.Format("{0}[{1}]", item.detail_name, item.heal_detail_no)
        Next

        'If MasterObj Is Nothing Then
        '    MasterObj = BeautyBase.Treatment.instance.GetHealMasters()
        '    For Each item In MasterObj
        '        If item.event_combo Then
        '            item.ItemNamewNo = String.Format("{1}-[x]{0}", item.item_name, item.heal_no)
        '        Else
        '            item.ItemNamewNo = String.Format("{1}-{0}", item.item_name, item.heal_no)
        '        End If

        '    Next
        'End If
        'If itemObj Is Nothing Then
        '    itemObj = Treatment.instance.GetHealItems
        '    For Each item In itemObj
        '        item.ItemNamewNo = String.Format("{1}-{0}", item.item_name, item.heal_item_no.Replace(item.heal_no & "-", "").PadLeft(2, "0"))
        '    Next
        'End If

        'procedureTypeList = eDocFactory.instance.GetProtraitRightProcedureTypeList()
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        'cbxHealNo.DataSource = MasterObj
                        'cbxHealNo.ValueMember = "heal_no"
                        'cbxHealNo.DisplayMember = "ItemNamewNo"

                        ''cbxHealItemNo.DataSource = itemObj
                        'cbxHealItemNo.ValueMember = "heal_item_no"
                        'cbxHealItemNo.DisplayMember = "ItemNamewNo"

                        'cbxProcedureType.DataSource = procedureTypeList
                        'cbxProcedureType.ValueMember = "ProcedureTypeName"
                        'cbxProcedureType.DisplayMember = "ProcedureTypeName"

                        Dim lst = MasterList.ToList()
                        lst.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
                        cboHealMaster.DataSource = lst
                        cboHealMaster.DisplayMember = "item_name"
                        cboHealMaster.ValueMember = "heal_no"
                        cboHealMaster.SelectedIndex = 0
                        cboHealMaster_SelectionChangeCommitted(cboHealMaster, Nothing)

                        btnFind.Enabled = True
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub cbxHealNo_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxHealNo.SelectionChangeCommitted
        If cbxHealNo.SelectedIndex > -1 Then
            Dim strHealNo As String = cbxHealNo.Value
            Dim itemList = itemObj.Where(Function(p) p.heal_no = strHealNo).ToList()
            For Each item In itemList
                Dim heal_item_no As String = item.heal_item_no
                Dim item_no As String = heal_item_no.Replace(item.heal_no & "-", "")
                'Dim detail_count = detailObj.Where(Function(p) p.heal_item_no = heal_item_no).Count
                item.ItemNamewNo = String.Format("{0}-{1}", item_no, item.item_name)
            Next
            cbxHealItemNo.DataSource = itemList
            If cbxHealItemNo.Items.Count > 0 Then
                cbxHealItemNo.SelectedIndex = 0

            End If


        End If
    End Sub

    Private Sub btnDoctorSearch_Click(sender As Object, e As EventArgs) Handles btnDoctorSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        Dim posList As List(Of String) = {"醫師", "醫生"}.ToList
        frm.positionList = posList

        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selEmp = frm.returnRows(0)
            Dim emp_name = selEmp.emp_name
            Dim emp_id = selEmp.emp_id
            txtDocName.Text = emp_name
            txtDocName.Tag = emp_id
        End If
    End Sub

    Private Sub btnClearDocName_Click(sender As Object, e As EventArgs) Handles btnClearDocName.Click
        txtDocName.Text = String.Empty
        txtDocName.Tag = Nothing
    End Sub

    Private Sub btnRemoveReferralName_Click(sender As Object, e As EventArgs) Handles btnRemoveReferralName.Click
        txtEmpName.Text = String.Empty
        txtEmpName.Tag = Nothing
    End Sub

    Private Sub btnEmpSearch_Click(sender As Object, e As EventArgs) Handles btnEmpSearch.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        Dim exclist = New String() {"系統管理員", "庫存管理", "委外"}.ToList()
        frm.ExcludeList = exclist
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim selEmp = frm.returnRows(0)
            Dim emp_name = selEmp.emp_name
            Dim emp_id = selEmp.emp_id
            txtEmpName.Text = emp_name
            txtEmpName.Tag = emp_id
        End If
    End Sub

    Private Sub frmPortraitRightBrowser_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                'Me.Close()
            Case Keys.Enter
                FindPortraitRight()
        End Select
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        FindPortraitRight()
    End Sub

    Dim orderDateFrom As Date?
    Dim orderDateTo As Date?
    Dim healNo As String = String.Empty
    Dim healItemNo As String = String.Empty
    Dim healPartNo As String = String.Empty
    Dim healDetailNo As String = String.Empty

    Dim orderCreateId As String
    Dim doctorId As String

    Dim portraitRightType As String
    Dim portraitRightNum As String
    Dim procedureTypeName As String
    Dim customerId As String
    Dim displayAll As Boolean = False

    Sub FindPortraitRight()
        orderDateFrom = New Date(dtpOrderDateFrom.Year, dtpOrderDateFrom.Month, 1)
        orderDateTo = New Date(dtpOrderDateEnd.Year, dtpOrderDateEnd.Month, 1).AddMonths(1).AddDays(-1)
        healNo = cboHealMaster.Value
        healItemNo = cboHealItem.Value
        healPartNo = cboHealPart.Value
        healDetailNo = cboHealDetail.Value
        If String.IsNullOrEmpty(healDetailNo) Then
            If Not String.IsNullOrEmpty(healPartNo) Then
                healDetailNo = $"{healItemNo}-{healPartNo}"
            Else
                If Not String.IsNullOrEmpty(healItemNo) Then
                    healDetailNo = healItemNo
                Else
                    If Not String.IsNullOrEmpty(healNo) Then
                        healDetailNo = healNo
                    End If
                End If
            End If

        End If

        orderCreateId = txtDocName.Tag
        doctorId = txtEmpName.Tag

        portraitRightType = cbxPortraitRightType.Value
        portraitRightNum = txtPortraitRightNumber.Text
        procedureTypeName = cbxProcedureType.Value
        'healDetailNo = healNo & IIf(Not String.IsNullOrEmpty(healItemNo), "-" & healItemNo, "")
        customerId = ""
        If txtCustName.Tag IsNot Nothing Then
            customerId = CType(txtCustName.Tag, customer).cust_id
        End If
        displayAll = chkDisplayAll.Checked

        If Not bwFind.IsBusy Then
            pb.ShowLoadingBar()
            bwFind.RunWorkerAsync()
        End If



    End Sub

    Dim portraitRightList As New List(Of sp_FindPortraitRightResult)
    Private Sub bwFind_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwFind.DoWork

        portraitRightList = eDocFactory.instance.FindPortraitRights(orderDateFrom,
                                                                              orderDateTo,
                                                                              doctorId,
                                                                              orderCreateId,
                                                                              portraitRightType,
                                                                              portraitRightNum,
                                                                              procedureTypeName,
                                                                              healDetailNo,
                                                                              customerId,
                                                                              displayAll)


    End Sub

    Private Sub bwFind_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwFind.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        UltraToolbarsManager1.Tools("ExportToExcel").SharedProps.Enabled = True
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        dsPortraitRight.Rows.Clear()
        dsPortraitRight.Rows.SetCount(portraitRightList.Count)
        For i As Integer = 0 To portraitRightList.Count - 1
            Dim dc As sp_FindPortraitRightResult = portraitRightList(i)
            Dim gr As UltraGridRow = grdProdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("PortraitRightSystemNumber", dc.PortraitRightSystemNumber)
            dr.SetCellValue("CustomerName", dc.CustomerName)
            dr.SetCellValue("PortraitRightNumber", dc.PortraitRightNumber)
            dr.SetCellValue("PortraitRightType", dc.PortraitRightType)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate)
            dr.SetCellValue("UpdateUser", dc.UpdateUser)
            dr.SetCellValue("UpdateDate", dc.UpdateDate)

            dr.SetCellValue("OrderNumber", dc.OrderNum)
            dr.SetCellValue("OrderDate", dc.OrderDate)

            dr.SetCellValue("ProcedureTypeName", dc.ProcedureTypeName)
            dr.SetCellValue("DoctorNames", dc.DoctorNames)
            dr.SetCellValue("LastProcedureDate", dc.LastProcedureDate)
            dr.SetCellValue("OrderCreateUser", dc.OrderCreateName)

            dr.SetCellValue("Status", dc.Status)
            If dc.CancellationDate.HasValue Then
                gr.Appearance.BackColor = Color.FromArgb(255, 168, 168, 168)
                gr.Cells("Status").Appearance.BackColor = Color.FromArgb(255, 255, 128, 128)
                gr.Cells("Status").ToolTipText = $"取消時間:{dc.CancellationDate}"

            End If
            gr.Cells("btnView").Activation = Activation.ActivateOnly
            gr.Cells("btnView").Value = $"({dc.AttachmentCount})"
            If dc.AttachmentCount > 0 Then
                gr.Cells("btnView").Hidden = False
            Else
                gr.Cells("btnView").Hidden = True
            End If

        Next
        grdProdList.DisplayLayout.Bands(0).Columns("PortraitRightSystemNumber").SortIndicator = SortIndicator.Descending
        grdProdList.Update()


    End Sub

    Private Sub grdProdList_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdProdList.BeforeRowExpanded
        'Dim dc As sp_FindPortraitRightResult = e.Row.Tag
        Dim gr As UltraGridRow = e.Row
        If Not bwLoadOrderItems.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadOrderItems.RunWorkerAsync(gr)
        End If

    End Sub

    Private Sub grdProdList_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdProdList.DoubleClickRow
        If e.Row.ParentRow Is Nothing Then
            e.Row.Expanded = Not e.Row.Expanded
        End If
    End Sub

    Private Sub bwLoadOrderItems_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadOrderItems.DoWork
        Dim gr As UltraGridRow = e.Argument
        Dim dc As sp_FindPortraitRightResult = gr.Tag
        Dim orderNum As String = dc.OrderNum

        Dim rs As New ReturnStatus
        rs.Tag = OrderFactory.PR_GetOrderItemsByOrderNum(orderNum)
        rs.Tag1 = gr
        e.Result = rs
    End Sub

    Private Sub bwLoadOrderItems_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadOrderItems.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result

                        Dim orderItems As List(Of sp_PR_GetOrderItemsByOrderNumResult) = rs.Tag
                        Dim gr As UltraGridRow = rs.Tag1
                        LoadSubGrid(gr, orderItems)
                        pb.Hide()

                    End Sub)
    End Sub

    Private Sub LoadSubGrid(gr As UltraGridRow, orderItems As List(Of sp_PR_GetOrderItemsByOrderNumResult))
        Dim dr As UltraDataRow = gr.ListObject
        dr.GetChildRows("ord010_items").Clear()
        dr.GetChildRows("ord010_items").SetCount(orderItems.Count)
        For i As Integer = 0 To orderItems.Count - 1
            Dim dc As sp_PR_GetOrderItemsByOrderNumResult = orderItems(i)
            Dim cgr = gr.ChildBands("ord010_items").Rows(i)
            Dim cdr As UltraDataRow = dr.GetChildRows("ord010_items")(i)
            cgr.Tag = dc
            cdr.Tag = dc
            cdr.SetCellValue("HealDetailNo", dc.HealDetailNo)
            cdr.SetCellValue("FullName", dc.FullName)

            cdr.SetCellValue("DoctorName", dc.DoctorName)
            cdr.SetCellValue("LastExecuteDate", dc.LastExecuteDate)


            cgr.Update()
        Next
        grdProdList.Update()

    End Sub

    Private Sub grdProdList_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdProdList.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "OrderNumber"
                Dim dc As sp_FindPortraitRightResult = e.Cell.Row.Tag
                Dim orderNum As String = dc.OrderNum
                If Not String.IsNullOrEmpty(orderNum) Then
                    If OpenOrder(Me, orderNum, Factory.enuFormMode.Display) = DialogResult.OK Then
                        FindPortraitRight()
                    End If
                End If

            Case "CustomerName"
                Dim dc As sp_FindPortraitRightResult = e.Cell.Row.Tag
                Dim customerId As String = dc.CustomerId
                If Not String.IsNullOrEmpty(customerId) Then
                    ViewCustomer(Me, customerId)
                End If

            Case "btnView"
                Dim dc As sp_FindPortraitRightResult = e.Cell.Row.Tag
                If Not bwLoadPortraitRightData.IsBusy Then
                    bwLoadPortraitRightData.RunWorkerAsync(dc)
                End If
        End Select

    End Sub

    Private Sub bwLoadPortraitRightData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadPortraitRightData.DoWork
        Dim dc As sp_FindPortraitRightResult = e.Argument
        Dim orderNum As String = dc.OrderNum
        Dim portraitRightId = dc.PortraitRightId
        e.Result = eDocFactory.instance.GetPortraitRightAttachmentsByPortraitRightId(portraitRightId)
    End Sub

    Private Sub bwLoadPortraitRightData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadPortraitRightData.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim attachmentList As Data.Linq.EntitySet(Of PortraitRightAttachment) = e.Result
                        Dim frm As New frmPortraitRightAttachment(attachmentList, frmPortraitRightAttachment.enuFormMode.DisplayOnly)

                        If frm.ShowDialog(Me) = DialogResult.OK Then

                        End If
                    End Sub)
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        cbxHealNo.SelectedIndex = -1
        cbxHealItemNo.DataSource = Nothing
    End Sub

    Private Sub btnClearOrderDate_Click(sender As Object, e As EventArgs) Handles btnClearOrderDate.Click
        With DateTime.Today
            dtpOrderDateFrom.Year = .Year
            dtpOrderDateFrom.Month = .Month
            dtpOrderDateEnd.Year = .Year
            dtpOrderDateEnd.Month = .Month
        End With
    End Sub

    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        Dim frm As New frm客戶清單 ' Selectors.frmSelectCustomer
        'Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.ReturnItem IsNot Nothing Then
                Dim cust = frm.ReturnItem
                CustID = cust.cust_id
                txtCustName.Value = cust.cust_name
                txtCustName.Tag = cust
            End If
        End If
    End Sub

    Private Sub btnClearPortraitRightNumber_Click(sender As Object, e As EventArgs) Handles btnClearPortraitRightNumber.Click
        txtPortraitRightNumber.Text = String.Empty
    End Sub

    Private Sub btnClearCustomer_Click(sender As Object, e As EventArgs) Handles btnClearCustomer.Click
        txtCustName.Text = String.Empty
        txtCustName.Tag = Nothing
    End Sub

    Private Sub btnClearProcedureType_Click(sender As Object, e As EventArgs) Handles btnClearProcedureType.Click
        cbxProcedureType.Value = Nothing
    End Sub

    Private Sub btnClearProtrailRightType_Click(sender As Object, e As EventArgs) Handles btnClearProtrailRightType.Click
        cbxPortraitRightType.Value = Nothing
    End Sub

    Private Sub btnClearProcedureType_Click_1(sender As Object, e As EventArgs) Handles btnClearProcedureType.Click

    End Sub

    Private Sub bwExportToExcel_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwExportToExcel.DoWork
        Dim filePath As String = e.Argument
        Dim exportOptions As New Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter()
        exportOptions.Export(grdProdList, filePath)
        e.Result = filePath
    End Sub

    Private Sub bwExportToExcel_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwExportToExcel.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim filePath As String = e.Result
                        Factory.OpenFile(filePath)
                    End Sub)
    End Sub

    Private Sub cboHealMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealMaster.SelectionChangeCommitted
        Dim heal_no As String = cboHealMaster.Value
        If Not String.IsNullOrEmpty(heal_no) Then
            Dim tempItem As New List(Of heal_item)
            tempItem = ItemList.Where(Function(p) p.heal_no = heal_no).ToList
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboHealItem.DataSource = tempItem
            cboHealItem.DisplayMember = "item_name"
            cboHealItem.ValueMember = "heal_item_no"
            cboHealItem.SelectedIndex = 0

            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        Else
            Dim tempItem As New List(Of heal_item)
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboHealItem.DataSource = tempItem
            cboHealItem.DisplayMember = "item_name"
            cboHealItem.ValueMember = "heal_item_no"
            cboHealItem.SelectedIndex = 0

            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub cboHealItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboHealItem.Value
        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim tempPart As New List(Of heal_part)
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).ToList
            Dim part_nos = tempDetail.Select(Function(p) p.heal_part_no).ToList()
            tempPart = PartList.Where(Function(p) part_nos.Contains(p.heal_part_no)).ToList()

            For Each item In tempPart
                Dim heal_part_no As String = item.heal_part_no
                Dim dtl_cnt = tempDetail.Where(Function(p) p.heal_part_no = heal_part_no).ToList().Count
                item.item_name = String.Format("{0}({2})", item.item_name, heal_part_no, dtl_cnt)
            Next
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            tempDetail = New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        Else
            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboHealPart.DataSource = tempPart
            cboHealPart.DisplayMember = "item_name"
            cboHealPart.ValueMember = "heal_part_no"
            cboHealPart.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub cboHealPart_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboHealPart.SelectionChangeCommitted
        Dim heal_part_no As String = cboHealPart.Value
        Dim heal_item_no As String = cboHealItem.Value
        If Not String.IsNullOrEmpty(heal_part_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        Else
            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboHealDetail.DataSource = tempDetail
            cboHealDetail.DisplayMember = "detail_name"
            cboHealDetail.ValueMember = "heal_detail_no"
            cboHealDetail.SelectedIndex = 0
        End If
    End Sub

    Private Sub UltraButton6_Click(sender As Object, e As EventArgs) Handles UltraButton6.Click
        cboHealMaster.SelectedIndex = 0
        cboHealMaster_SelectionChangeCommitted(cboHealMaster, Nothing)
    End Sub
End Class