Imports System.ComponentModel
Imports Infragistics.Win.UltraWinToolbars
Imports Microsoft.Office.Interop.Excel

Public Class frm資料庫工具

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "稽查工具"

                'UltraTabControl1.Tabs("auditTool").Visible = True
                'UltraTabControl1.Tabs("auditTool").Selected = True
                'UltraTabControl1.Tabs("delPay").Visible = True
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub frm使用者登入查詢_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Pb IsNot Nothing Then
            Pb.Hide()
            Pb.Dispose()
            Pb = Nothing
        End If
    End Sub

    Private Sub frm使用者登入查詢_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UltraTabControl1.Tabs("auditTool").Selected = True

        UltraTabControl1.Tabs("delPay").Visible = True
        'If CurrentUser.instance.LoginInfo.emp_id = "liny" Then
        '    UltraTabControl1.Tabs("delPay").Visible = True
        'Else
        '    UltraTabControl1.Tabs("delPay").Visible = False
        'End If

        Dim currentDate = Factory.ServerDateTime
        dteDateEnd.Value = currentDate
        dteDateFrom.Value = currentDate
        'dteYrMon.Year = currentDate.Year
        'dteYrMon.Month = currentDate.Month
        dtpYrMnDelPay.Year = currentDate.Year
        dtpYrMnDelPay.Month = currentDate.Month

        cboAction.SelectedIndex = 0
        btnLoad.PerformClick()

        If Not bwLoadException.IsBusy Then
            bwLoadException.RunWorkerAsync()
        End If

        btnRestoreAll.Visible = False

        Factory.SetUcYearMonthPermission(ucYM, True)
        Factory.SetUcYearMonthPermission(dtpYrMnDelPay, True)
    End Sub

    Dim Pb As frmLoadingData = My.Forms.frmLoadingData
    Dim _dateFrom As DateTime?
    Dim _dateEnd As DateTime?
    Dim _action As String
    Dim _userName As String
    Dim _applicationName As String
    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If Not bwLoad.IsBusy Then
            _dateFrom = dteDateFrom.Value
            _dateEnd = dteDateEnd.Value
            _action = cboAction.Value
            _userName = txtUserName.Text
            _applicationName = txtApplicationName.Text


            Pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(New Object() {dteDateFrom.Value, dteDateEnd.Value})
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim arr() As Object = e.Argument

        Dim lst = Factory.GetApplicationAccessLogs(_dateFrom,
                                                    _dateEnd,
                                                    _action,
                                                    _userName,
                                                    _applicationName)

        e.Result = lst.Where(Function(p) p.AccessDateTime.HasValue).OrderByDescending(Function(p) p.AccessDateTime).ToList()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            LoadBackToMain(e.Result)
                        End Sub)
        Else
            LoadBackToMain(e.Result)
        End If
    End Sub

    Sub LoadBackToMain(lst As List(Of ApplicationAccessLog))
        Pb.Hide()

        dsLog.Rows.Clear()

        dsLog.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("AccessDateTime", lst(i).AccessDateTime.Value.ToString("yyyy/MM/dd HH:mm:ss"))
            dr.SetCellValue("EmpName", lst(i).EmpName)
            dr.SetCellValue("EmpId", lst(i).EmpId)

            dr.SetCellValue("AppName", lst(i).AppName)
            dr.SetCellValue("MachineName", lst(i).MachineName)
            dr.SetCellValue("MachineIp", lst(i).MachineIp)
            dr.SetCellValue("PermissionType", lst(i).PermissionType)
            dr.SetCellValue("AccessStatus", lst(i).AccessStatus)
            dr.SetCellValue("Comment", lst(i).Comment)
            gr.Update()
        Next
        grdResult.DisplayLayout.Bands(0).Columns("AccessDateTime").SortIndicator = SortIndicator.Descending
    End Sub
    Dim _parsePath As String = ""
    Dim sheet As Worksheet
    Dim hasColumnHeader As Boolean = True
    Dim w As Workbook
    Private Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click

        btnDelete.Visible = False

        If Not Emp.Permission("AudTool", Emp.enuPermissionType.enable_insert) Then
            MessageBox.Show("目前使用者無[新增資料]權限", "權限控管", MessageBoxButtons.OK)
            Exit Sub
        End If

        If Not bwParsing.IsBusy Then
            Dim dlg As New OpenFileDialog
            dlg.Filter = "Excel(All)|*.xls;*.xlsx|XLS|*.xls|Excel(XLSX)|*.xlsx"
            If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                btnSave.Enabled = False
                dsReviewFilter.Rows.Clear()

                _parsePath = dlg.FileName
                GetExcelData(_parsePath)

                'Pb.ShowLoadingBar("讀取檔案中...")
                'Dim excel As Application = New Application
                'w = excel.Workbooks.Open(_parsePath)

                '' Loop over all sheets.
                'If w.Sheets.Count = 0 Then
                '    Pb.Hide()
                '    MessageBox.Show("找不到資料表")
                '    Exit Sub
                'End If

                'If w.Sheets.Count > 1 Then
                '    Pb.Hide()
                '    Dim sheetList As New List(Of LookupString)
                '    For i As Integer = 1 To w.Sheets.Count
                '        sheetList.Add(New LookupString With {.descr = w.Sheets(i).Name, .code = i})
                '    Next
                '    Dim frm As New frm選取工作表
                '    frm.SheetList = sheetList
                '    If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.Cancel Then
                '        Exit Sub
                '    End If
                '    sheet = w.Sheets(frm.ReturnSheet)
                '    hasColumnHeader = frm.hasColumnHeader
                'Else
                '    sheet = w.Sheets(1)
                'End If

                'Pb.ShowLoadingBar("讀入資料中")
                'bwParsing.RunWorkerAsync()
            End If
        End If

    End Sub


    Sub LoadGrid()
        grdReviewFilter.Visible = True
        dsReviewFilter.Rows.Clear()
        dsReviewFilter.Rows.SetCount(ImportList.Count)
        For i As Integer = 0 To ImportList.Count - 1
            Dim gr = grdReviewFilter.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = ImportList(i)
            dr.Tag = ImportList(i)
            gr.Cells("PaymentDate").Value = ImportList(i).PaymentDate
            gr.Cells("OrderNum").Value = ImportList(i).OrderNum
            gr.Cells("Amount").Value = ImportList(i).Amount
            gr.Cells("CustName").Value = ImportList(i).CustName
            If Not ImportList(i).NotMatched.HasValue Then
                ImportList(i).NotMatched = False
            End If
            Dim NotMatched = ImportList(i).NotMatched
            gr.Cells("NotMatched").Value = ImportList(i).NotMatched
            gr.Cells("Action").Value = ImportList(i).Action
            gr.Cells("RowNum").Value = ImportList(i).RowNum
            gr.Cells("Comment").Value = ImportList(i).Comment

            If NotMatched Then
                gr.Appearance.BackColor = Color.FromArgb(255, 255, 204, 204)
            End If
            gr.Update()
        Next
        grdReviewFilter.DisplayLayout.Bands(0).Columns("RowNum").Hidden = False
        grdReviewFilter.DisplayLayout.Bands(0).Columns("NotMatched").Hidden = False
        grdReviewFilter.DisplayLayout.Bands(0).Columns("Comment").Hidden = False
        grdReviewFilter.DisplayLayout.Bands(0).Columns("IsChecked").Hidden = True
    End Sub

    Private Sub bwParsing_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwParsing.DoWork
        Dim rs As ReturnStatus = ParseData(_parsePath)
        e.Result = rs
    End Sub

    Public Bkey As Guid
    Public Property ImportList As List(Of sp_ImportReviewFilterResult)

    Function ParseData(FilePath As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim r As Range = sheet.UsedRange

            ' Load all cells into 2d array.
            Dim array(,) As Object = r.Value(XlRangeValueDataType.xlRangeValueDefault)
            ' Scan the cells.
            If array IsNot Nothing Then
                Dim bound0 As Integer = array.GetUpperBound(0)
                Dim bound1 As Integer = array.GetUpperBound(1)

                Dim reviewFilterImportList = New List(Of ReviewFilterImport)


                Bkey = Guid.NewGuid()
                For j As Integer = 1 To bound0
                    If hasColumnHeader Then
                        If j = 1 Then
                            Continue For
                        End If
                    End If
                    Dim newImport As New ReviewFilterImport
                    Dim paymentDate As String = ""
                    Dim orderNum As String = ""
                    Dim amount As String = ""
                    Dim custName As String = ""

                    For x As Integer = 1 To bound1
                        Dim s1 As String = array(j, x) & ""
                        Select Case x
                            Case 1
                                '收款日期
                                paymentDate = s1
                            Case 2
                                '訂單編號
                                orderNum = s1
                            Case 3
                                '收款金額
                                amount = s1
                            Case 4
                                '客戶名稱
                                custName = s1
                        End Select
                    Next

                    newImport.Pkey = Guid.NewGuid
                    newImport.RowNum = j
                    newImport.PaymentDate = paymentDate
                    newImport.OrderNum = orderNum
                    Dim intVal As Integer
                    If Not String.IsNullOrEmpty(paymentDate) AndAlso
                        Integer.TryParse(amount, intVal) Then
                        newImport.Amount = intVal
                    End If

                    newImport.CustName = custName
                    newImport.Action = "新增"
                    newImport.Bkey = Bkey
                    reviewFilterImportList.Add(newImport)
                Next
                Dim impList = reviewFilterImportList.Where(Function(f) Not String.IsNullOrEmpty(f.PaymentDate) AndAlso Not String.IsNullOrEmpty(f.OrderNum)).ToList()
                For Each item In impList
                    Dim msg As New List(Of String)
                    Dim NotMatched As Boolean = False
                    If String.IsNullOrEmpty(item.PaymentDate) Then
                        msg.Add("收款日期不可空白")
                        NotMatched = True
                    Else
                        If item.PaymentDate.Length <> 4 Then
                            msg.Add("收款日期必須4位數(MMdd")
                            NotMatched = True
                        Else
                            Dim MM As String = item.PaymentDate.Substring(0, 2)
                            Dim dd As String = item.PaymentDate.Substring(2, 2)
                            Dim intMM As Integer, intdd As Integer
                            If Not Integer.TryParse(MM, intMM) OrElse
                                Not Integer.TryParse(dd, intdd) Then
                                msg.Add("月(MM)和日(dd)必須為數字")
                                NotMatched = True
                            Else
                                If intMM < 1 OrElse intMM > 12 Then
                                    msg.Add("月份必須介於01-12")
                                    NotMatched = True
                                End If
                                If intMM = 12 Then
                                    intMM = 0
                                End If
                                Dim lastDay = New Date(2000, intMM + 1, 1).AddDays(-1).Day
                                If intdd < 1 OrElse intdd > lastDay Then
                                    msg.Add(String.Format("日必須介於01-{0}", lastDay))
                                    NotMatched = True
                                End If
                            End If
                        End If
                    End If
                    If String.IsNullOrEmpty(item.OrderNum) Then
                        NotMatched = True
                        msg.Add("訂單號碼不可空白")
                    Else
                        Dim intVal As Integer = 0
                        If Not Integer.TryParse(item.OrderNum, intVal) Then
                            msg.Add("訂單編號必須為數字")
                            NotMatched = True
                        End If
                    End If
                    If String.IsNullOrEmpty(item.Amount) Then
                        NotMatched = True
                        msg.Add("收款金額不可空白")
                    Else
                        Dim intVal As Integer = 0
                        If Not Integer.TryParse(item.Amount, intVal) Then
                            msg.Add("收款金額必須為數字")
                            NotMatched = True
                        End If
                    End If
                    If String.IsNullOrEmpty(item.CustName) Then

                    End If

                    item.NotMatched = NotMatched
                    If msg.Count > 0 Then
                        item.Comment = String.Join("/", msg.ToArray)
                    End If
                Next
                If impList.Count > 0 Then
                    rs = OrderFactory.ImportReviewFilter(impList)
                Else
                    Throw New Exception("必須至少提供一筆資料")
                End If

                rs.IsSuccess = True
            End If

            w.Close()
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Private Sub bwParsing_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwParsing.RunWorkerCompleted
        BeginInvoke(Sub()
                        Pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            ImportList = rs.Tag
                            Dim superusers As String() = {"liny", "rdchung"}
                            If Not ImportList.Where(Function(p) p.NotMatched.HasValue AndAlso p.NotMatched.Value).Any _
                            OrElse superusers.Contains(CurrentUser.instance.LoginInfo.emp_id.ToLower()) Then
                                btnSave.Enabled = True
                            Else
                                btnSave.Enabled = False
                            End If

                            LoadGrid()
                        Else
                            MessageBox.Show(rs.message, "讀檔失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub bwImport_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwImport.DoWork

    End Sub

    Private Sub bwImport_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwImport.RunWorkerCompleted

    End Sub

    Private Sub grdReviewFilter_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdReviewFilter.InitializeLayout

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If ImportList.Where(Function(p) p.NotMatched.HasValue AndAlso p.NotMatched.Value).Any Then
            If MessageBox.Show("匯入的清單含有不符系統條件的訂單" & vbCrLf & vbCrLf & "仍繼續[匯入]?", "系統警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If
        End If
        If Not bwUpdateImport.IsBusy Then
            Pb.ShowLoadingBar("儲存資料中...")
            bwUpdateImport.RunWorkerAsync()
        End If

    End Sub

    Private Sub bwUpdateImport_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateImport.DoWork
        Dim rs = OrderFactory.UpdateReviewFilter(Bkey)
        e.Result = rs
    End Sub

    Private Sub bwUpdateImport_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateImport.RunWorkerCompleted
        BeginInvoke(Sub()
                        Pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("檔案匯入成功" & vbCrLf & rs.Tag)
                            btnSave.Enabled = False
                        Else
                            MessageBox.Show(rs.message, "儲存失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Dim searchDate As String = ""
    Dim orderNum As String = ""
    Private Sub UltraButton1_Click_1(sender As Object, e As EventArgs) Handles btnSearch.Click
        If Not bwSearch.IsBusy Then
            grdReviewFilter.DisplayLayout.Bands(0).Columns("RowNum").Hidden = True
            grdReviewFilter.DisplayLayout.Bands(0).Columns("NotMatched").Hidden = True
            grdReviewFilter.DisplayLayout.Bands(0).Columns("Comment").Hidden = True
            grdReviewFilter.DisplayLayout.Bands(0).Columns("IsChecked").Hidden = False

            orderNum = txtOrderNum.Text & ""
            If rbnSpecificDate.Checked Then
                searchDate = ucYM.GetYyyyMm ' CType(dteYrMon.DataValue, Date).ToString("yyyyMM")
            Else
                searchDate = String.Empty
            End If
            dsReviewFilter.Rows.Clear()
            Pb.ShowLoadingBar("載入資料...")
            bwSearch.RunWorkerAsync()
        End If
    End Sub

    Public Property ReviewFilterList As List(Of ReviewFilter)
    Private Sub bwSearch_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwSearch.DoWork
        ReviewFilterList = OrderFactory.GetReviewFilters(orderNum, searchDate)
        e.Result = ReviewFilterList
    End Sub

    Private Sub bwSearch_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSearch.RunWorkerCompleted
        BeginInvoke(Sub()
                        btnDelete.Visible = True
                        LoadSearchResult()
                        Pb.Hide()
                    End Sub)
    End Sub

    Sub LoadSearchResult()
        dsReviewFilter.Rows.Clear()
        dsReviewFilter.Rows.SetCount(ReviewFilterList.Count)
        For i As Integer = 0 To ReviewFilterList.Count - 1
            Dim gr = grdReviewFilter.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As ReviewFilter = ReviewFilterList(i)
            gr.Tag = dc
            dr.Tag = dc
            'If dc.PayDate.HasValue Then
            '    dr.SetCellValue("PaymentDate", dc.PayDate.Value.ToString("yyyy年MM月dd日"))
            'End If
            dr.SetCellValue("PaymentDate", dc.PaymentDate)
            dr.SetCellValue("OrderNum", dc.OrderNum)
            dr.SetCellValue("Amount", dc.Amount)
            dr.SetCellValue("CustName", dc.CustName)
            dr.SetCellValue("IsChecked", False)
            gr.Update()
        Next

        Dim msg As String = String.Format("共搜尋到 {0} 筆資料", ReviewFilterList.Count)
        Factory.ShowBalloonTip(msg)
    End Sub

    Private Sub grdReviewFilter_Paint(sender As Object, e As PaintEventArgs) Handles grdReviewFilter.Paint
        If btnDelete.Visible = True Then
            Dim cnt = grdReviewFilter.Rows.Where(Function(g) g.Cells("IsChecked").Value).Count
            If cnt > 0 Then
                btnDelete.Enabled = True
                btnDelete.Text = String.Format("刪除條件值({0})", cnt)
            Else
                btnDelete.Text = "刪除條件值"
                btnDelete.Enabled = False
            End If
        End If

    End Sub

    Private Sub grdReviewFilter_CellChange(sender As Object, e As CellEventArgs) Handles grdReviewFilter.CellChange
        grdReviewFilter.PerformAction(UltraGridAction.ExitEditMode)
    End Sub

    Private Sub grdReviewFilter_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdReviewFilter.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                'If e.Cell.Row.Tag IsNot Nothing Then
                '    If TypeOf (e.Cell.Row.Tag) Is ReviewFilter Then
                '        Dim dc As ReviewFilter = e.Cell.Row.Tag

                '    End If
                'End If
        End Select
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Not Emp.Permission("AudTool", Emp.enuPermissionType.enable_delete) Then
            MessageBox.Show("目前使用者無[刪除記錄]權限", "權限控管", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim grs = grdReviewFilter.Rows.Where(Function(p) p.Cells("IsChecked").Value).ToList()
        Dim cnt = grs.Count
        If cnt > 0 Then
            If MessageBox.Show(String.Format("確定刪除 {0}個選定的記錄?", cnt), "刪除確認", MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If
            For Each item In grdReviewFilter.Rows
                If grs.Contains(item) Then
                    item.Selected = True
                End If
            Next
            grdReviewFilter.DeleteSelectedRows(False)
        End If

    End Sub

    Private Sub grdReviewFilter_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdReviewFilter.AfterRowsDeleted

    End Sub

    Private Sub grdReviewFilter_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdReviewFilter.BeforeRowsDeleted
        Dim pKeys = e.Rows.Select(Function(p) CType(p.Tag, ReviewFilter).Pkey).Distinct().ToList()
        Dim rs = OrderFactory.DeleteReviewFilters(pKeys)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip(String.Format("己刪除 {0}筆 收款記錄", pKeys.Count))
        Else
            e.Cancel = True
            MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
        End If
    End Sub

    Dim DelPaySearchType As String
    Dim DelPayYr As Integer?
    Dim DelPayMon As Integer?
    Dim DelPayOrderNum As String

    Private Sub btnLoadDelPay_Click(sender As Object, e As EventArgs) Handles btnLoadDelPay.Click
        LoadDelPayList()
    End Sub

    Sub LoadDelPayList()
        If Not bwLoadDelPay.IsBusy Then
            Pb.ShowLoadingBar("載入己刪除收款")
            DelPaySearchType = ""
            If rbnNoDate.Checked Then
                DelPaySearchType = ""
            ElseIf rbnOrderDate.Checked Then
                DelPaySearchType = "O"
            ElseIf rbnPayDate.Checked Then
                DelPaySearchType = "P"
            End If
            DelPayYr = Nothing
            DelPayMon = Nothing
            If Not String.IsNullOrEmpty(DelPaySearchType) Then
                DelPayYr = dtpYrMnDelPay.Year
                DelPayMon = dtpYrMnDelPay.Month
            End If
            DelPayOrderNum = txtOrderNumDelPay.Text
            bwLoadDelPay.RunWorkerAsync()
        End If
    End Sub

    Public DelPayList As List(Of sp_DelPaySearchResult)
    Private Sub bwLoadDelPay_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadDelPay.DoWork
        DelPayList = OrderFactory.Get己刪除收款項目(DelPaySearchType, DelPayYr, DelPayMon, DelPayOrderNum)
    End Sub

    Private Sub bwLoadDelPay_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadDelPay.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsDelPay.Rows.Clear()
                        dsDelPay.Rows.SetCount(DelPayList.Count)
                        For i As Integer = 0 To DelPayList.Count - 1
                            Dim gr = grdDelPay.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Dim dc As sp_DelPaySearchResult = DelPayList(i)
                            gr.Tag = dc
                            dr.Tag = dc
                            dr.SetCellValue("OrderDate", dc.OrderDate)
                            dr.SetCellValue("OrderNum", dc.order_num)
                            dr.SetCellValue("CustName", dc.CustName)
                            dr.SetCellValue("PaymentType", dc.PaymentType)
                            dr.SetCellValue("CreateDate", dc.create_date)
                            dr.SetCellValue("OrderEmpName", dc.OrderEmpName)
                            dr.SetCellValue("Amount", dc.amount)
                            dr.SetCellValue("PayEmpName", dc.PayEmpName)
                            dr.SetCellValue("IsChecked", dc.IsChecked)
                        Next
                        grdDelPay.Update()
                        Pb.Hide()
                    End Sub)
    End Sub

    Private Sub grdDelPay_Paint(sender As Object, e As PaintEventArgs) Handles grdDelPay.Paint

        Dim cnt = grdDelPay.Rows.Where(Function(g) g.Cells("IsChecked").Value).Count
        If cnt > 0 Then
            btnRestore.Visible = True
            btnRestore.Enabled = True
            btnRestore.Text = String.Format("還原({0})", cnt)
        Else
            'btnRestore.Visible = False
            btnRestore.Text = "還原"
            btnRestore.Enabled = False
        End If
    End Sub

    Public Property MoveToException As Boolean = False
    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        'Dim grs = grdDelPay.Rows.Where(Function(p) p.Cells("IsChecked").Value).ToList()
        Dim selItems = grdDelPay.Rows.Where(Function(p) p.Cells("IsChecked").Value).Select(Function(p) CType(p.Tag, sp_DelPaySearchResult)).ToList()
        Dim cnt = selItems.Count
        If cnt > 0 Then
            If MessageBox.Show(String.Format("確定還原 {0}個選定的記錄?", cnt), "還原確認", MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If
            Dim selectedItems As New List(Of zzOrd010PaymentSelect)
            'Dim pkeySelect As Guid = Guid.NewGuid
            Dim createId As String = CurrentUser.instance.LoginInfo.emp_id
            Dim svrDate = Factory.ServerDateTime
            For Each selItem In selItems
                Dim newItem As New zzOrd010PaymentSelect
                newItem.Pkey = selItem.pkey
                'newItem.PkeySelect = pkeySelect
                newItem.Amount = selItem.amount
                newItem.CreateDate = svrDate
                newItem.CreateID = createId
                newItem.OrderNum = selItem.order_num
                newItem.PaymentType = selItem.payment_type
                newItem.PaymentDate = selItem.create_date
                selectedItems.Add(newItem)
            Next
            If Not bwRestoreDelPay.IsBusy Then
                MoveToException = chkMoveToException.Checked

                Pb.ShowLoadingBar("還原收款項目中...")
                bwRestoreDelPay.RunWorkerAsync(selectedItems)
            End If
        End If
    End Sub

    Private Sub bwRestoreDelPay_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwRestoreDelPay.DoWork
        Dim selectedItems As List(Of zzOrd010PaymentSelect) = e.Argument
        Dim rs As ReturnStatus = OrderFactory.RestoreDelPay(selectedItems, MoveToException)
        e.Result = rs
    End Sub

    Private Sub bwRestoreDelPay_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwRestoreDelPay.RunWorkerCompleted
        BeginInvoke(Sub()
                        Pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            LoadDelPayList()
                            Factory.ShowBalloonTip("還原成功")
                            LoadExceptionList()
                        Else
                            MessageBox.Show(rs.message, "還原失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Sub LoadExceptionList()
        If Not bwLoadException.IsBusy Then
            bwLoadException.RunWorkerAsync()
        End If
    End Sub

    Private Sub grdDelPay_CellChange(sender As Object, e As CellEventArgs) Handles grdDelPay.CellChange
        grdDelPay.PerformAction(UltraGridAction.ExitEditMode)
    End Sub

    Private Sub btnExecDelPay_Click(sender As Object, e As EventArgs) Handles btnExecDelPay.Click
        If Not Emp.Permission("AudTool", Emp.enuPermissionType.enable_delete) Then
            MessageBox.Show("目前使用者無[刪除記錄]權限", "權限控管", MessageBoxButtons.OK)
            Exit Sub
        End If

        If MessageBox.Show("確定繼嬻執行?" & vbCrLf & "收款項目將從目前資料庫永遠移除", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        If Not bwExecDelPay.IsBusy Then
            Pb.ShowLoadingBar("收款項目移除套用中...")
            bwExecDelPay.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwExecDelPay_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwExecDelPay.DoWork
        Dim rs = OrderFactory.ExecDelPay
        e.Result = rs
    End Sub

    Private Sub bwExecDelPay_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwExecDelPay.RunWorkerCompleted
        BeginInvoke(Sub()
                        Pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("套用成功" & vbCrLf & "收款項目己被移除")
                        Else
                            MessageBox.Show(rs.message, "套用失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnRestoreAll_Click(sender As Object, e As EventArgs) Handles btnRestoreAll.Click
        If MessageBox.Show("確定還原所有記錄?", "還原確認", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        If Not bwRestoreAll.IsBusy Then
            Pb.ShowLoadingBar("還原項目中...")
            bwRestoreAll.RunWorkerAsync()
        End If

    End Sub

    Private Sub bwRestoreAll_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwRestoreAll.DoWork
        Dim rs As ReturnStatus = OrderFactory.RestoreDelPay(Nothing, False)
        e.Result = rs
    End Sub

    Private Sub bwRestoreAll_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwRestoreAll.RunWorkerCompleted
        BeginInvoke(Sub()
                        Pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            LoadDelPayList()
                            Factory.ShowBalloonTip("還原成功")
                        Else
                            MessageBox.Show(rs.message, "還原失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub


    Private Sub grdDelPay_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdDelPay.InitializeLayout

    End Sub

    Public Property ExceptionList As List(Of ReviewFilterException)
    Private Sub bwLoadException_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadException.DoWork
        ExceptionList = OrderFactory.GetReviewFilterException()
    End Sub

    Private Sub bwLoadException_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadException.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsException.Rows.Clear()
                        dsException.Rows.SetCount(ExceptionList.Count)
                        For i As Integer = 0 To ExceptionList.Count - 1
                            Dim dc As ReviewFilterException = ExceptionList(i)
                            Dim gr = grdException.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = dc
                            dr.Tag = dc

                            dr.SetCellValue("PaymentDate", dc.PaymentDate)
                            dr.SetCellValue("OrderNum", dc.OrderNum)
                            dr.SetCellValue("Amount", dc.Amount)
                            dr.SetCellValue("CustName", dc.CustName)
                            dr.SetCellValue("IsChecked", False)
                            gr.Update()
                        Next

                    End Sub)
    End Sub

    Sub UpdateReApplyButton()
        Dim cnt = grdException.Rows.Where(Function(g) g.Cells("IsChecked").Value).Count
        If cnt > 0 Then
            btnReApply.Visible = True
            btnReApply.Enabled = True

            'btnApplyOnly.Enabled = True
            'btnApplyOnly.Visible = True

            btnDelException.Enabled = True
            btnDelException.Visible = True

            If chkMoveBackList.Checked Then
                btnReApply.Text = String.Format("套用並移回選取項目 ({0})", cnt)
            Else
                btnReApply.Text = String.Format("僅套用選取項目 ({0})", cnt)
            End If

            btnDelException.Text = String.Format("刪除 {0} 選取項目", cnt)
            'btnApplyOnly.Text = String.Format("僅套用 {0} 選取項目", cnt)
        Else
            btnReApply.Text = "尚未選取項目"
            btnReApply.Enabled = False

            btnDelException.Text = "尚未選取刪除項目"
            btnDelException.Enabled = False

        End If
    End Sub
    Private Sub grdException_Paint(sender As Object, e As PaintEventArgs) Handles grdException.Paint
        UpdateReApplyButton()
    End Sub

    Private Sub grdException_CellChange(sender As Object, e As CellEventArgs) Handles grdException.CellChange
        grdException.PerformAction(UltraGridAction.ExitEditMode)
    End Sub

    Private Sub chkMoveBackList_Paint(sender As Object, e As PaintEventArgs) Handles chkMoveBackList.Paint
        UpdateReApplyButton()
    End Sub

    Private Sub frm資料庫工具_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Dim DelExceptionPkeys As New List(Of Guid)
    Private Sub btnDelException_Click(sender As Object, e As EventArgs) Handles btnDelException.Click
        If MessageBox.Show("確定永久刪除選取的項目?", "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        DelExceptionPkeys = grdException.Rows.Where(Function(g) g.Cells("IsChecked").Value).Select(Function(p) CType(p.Tag, ReviewFilterException).Pkey).ToList()

        If Not bwDelException.IsBusy Then
            bwDelException.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwDelException_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDelException.DoWork
        Dim rs = OrderFactory.DeleteReviewFilterException(DelExceptionPkeys)
        e.Result = rs
    End Sub

    Private Sub bwDelException_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDelException.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("刪除成功")
                            LoadExceptionList()
                        Else
                            MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Dim MoveBackFilter As Boolean
    Dim ExceptionSelect As New List(Of zzReviewFilterExceptionSelect)
    Private Sub btnReApply_Click(sender As Object, e As EventArgs) Handles btnReApply.Click
        Dim msg As String = ""
        MoveBackFilter = chkMoveBackList.Checked
        If MoveBackFilter Then
            msg = "確定套用選取的項目, 並移回條件清單?"
        Else
            msg = "確定僅套用選取的項目?"
        End If
        If MessageBox.Show(msg, "套用警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        ExceptionSelect.Clear()
        Dim lst = grdException.Rows.Where(Function(g) g.Cells("IsChecked").Value).Select(Function(p) CType(p.Tag, ReviewFilterException)).ToList()
        For Each item In lst
            Dim sel As New zzReviewFilterExceptionSelect
            sel.Pkey = item.Pkey
            sel.PaymentDate = item.PaymentDate
            sel.OrderNum = item.OrderNum
            sel.Amount = item.Amount
            sel.CustName = item.CustName
            sel.ImportDate = item.ImportDate
            ExceptionSelect.Add(sel)
        Next
        If Not bwDelException.IsBusy Then
            bwDelException.RunWorkerAsync()
        End If
        If Not bwApplyException.IsBusy Then
            bwApplyException.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwApplyException_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwApplyException.DoWork
        Dim rs = OrderFactory.ApplySelectedException(ExceptionSelect, MoveBackFilter)
        e.Result = rs

    End Sub

    Private Sub bwApplyException_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwApplyException.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("執行成功")
                            LoadExceptionList()
                        Else
                            MessageBox.Show(rs.message, "執行失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnRefreshException_Click(sender As Object, e As EventArgs) Handles btnRefreshException.Click
        LoadExceptionList()
    End Sub

    Private Sub UltraButton1_Click_2(sender As Object, e As EventArgs)
        Try
            btnDelete.Visible = False

            If Not Emp.Permission("AudTool", Emp.enuPermissionType.enable_insert) Then
                MessageBox.Show("目前使用者無[新增資料]權限", "權限控管", MessageBoxButtons.OK)
                Exit Sub
            End If

            'MessageBox.Show("TEST")
            If Not bwParsing.IsBusy Then

                Dim dlg As New OpenFileDialog
                dlg.Filter = "Excel(All)|*.xls;*.xlsx|XLS|*.xls|Excel(XLSX)|*.xlsx"
                'MessageBox.Show("TEST 1")

                If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                    btnSave.Enabled = False
                    dsReviewFilter.Rows.Clear()

                    _parsePath = dlg.FileName
                    'GetExcelData(_parsePath)
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.StackTrace)
        End Try

    End Sub

    Sub GetExcelData(FilePath As String)
        Pb.ShowLoadingBar("讀取檔案中...")
        Try
            Dim excel As Application = New Application
            w = excel.Workbooks.Open(_parsePath)

            ' Loop over all sheets.
            If w.Sheets.Count = 0 Then
                Pb.Hide()
                MessageBox.Show("找不到資料表")
                Exit Sub
            End If

            If w.Sheets.Count > 1 Then
                Pb.Hide()
                Dim sheetList As New List(Of LookupString)
                For i As Integer = 1 To w.Sheets.Count
                    sheetList.Add(New LookupString With {.descr = w.Sheets(i).Name, .code = i})
                Next
                Dim frm As New frm選取工作表
                frm.SheetList = sheetList
                If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
                sheet = w.Sheets(frm.ReturnSheet)
                hasColumnHeader = frm.hasColumnHeader
            Else
                sheet = w.Sheets(1)
            End If

            Pb.ShowLoadingBar("讀入資料中")
            bwParsing.RunWorkerAsync()
        Catch ex As Exception
            Pb.Hide()
            MessageBox.Show(ex.Message, "錯誤", MessageBoxButtons.OK)
        End Try

    End Sub

    Private Sub frm資料庫工具_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.Shift AndAlso e.KeyCode = Keys.R Then
            If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                btnRestoreAll.Visible = Not btnRestoreAll.Visible
            End If
        End If

        'Select Case e.KeyCode
        '    Case Keys.T
        '        Factory.SetUcYearMonthPermission(ucYM)
        'End Select
    End Sub
End Class