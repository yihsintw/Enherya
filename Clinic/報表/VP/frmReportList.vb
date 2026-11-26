Imports Infragistics.Win.UltraWinToolbars
Imports Microsoft.Reporting.WinForms

Public Class frmReportList

    Private Sub frmReportList_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
            pb = Nothing
        End If
    End Sub

    Private _permList As List(Of report_permission)
    Public Property PermList() As List(Of report_permission)
        Get
            Return _permList
        End Get
        Set(ByVal value As List(Of report_permission))
            _permList = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub frmReportList_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        pb.ShowLoadingBar("載入報表權限 ...")
        UltraToolbarsManager1.Tools("管理報表").SharedProps.Enabled = False
        UltraToolbarsManager1.Tools("年報表").SharedProps.Visible = False
        bwLoadPermission.RunWorkerAsync()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Public Sub LoadReport(key As String, ByRef uc As UserControl)
        uc.Name = key
        TableLayoutPanel1.Controls.Clear()

        TableLayoutPanel1.Controls.Add(uc, 1, 0)
        uc.Dock = DockStyle.Fill
    End Sub

    Private Sub UltraToolbarsManager1_BeforeToolDropdown(sender As Object, e As BeforeToolDropdownEventArgs) Handles UltraToolbarsManager1.BeforeToolDropdown
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        Select Case e.Tool.Key
            Case "管理報表"
                If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                    For Each t As ButtonTool In GetButtonTools(e.Tool)
                        Dim KeyName = t.Key
                        t.SharedProps.Visible = PermList.Where(Function(p) p.emp_id = emp_id AndAlso p.key_name = KeyName).Any
                    Next
                End If
        End Select
    End Sub

    

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Dim reportName As String = e.Tool.SharedProps.Caption
        Try
            Select Case reportName 
                Case "關閉"

                Case Else
                        factory.LogReportAccess(reportName)
            End Select
        Catch ex As Exception

        End Try
        
        Dim rptViewer As  Microsoft.Reporting.WinForms.ReportViewer = Nothing
        Select Case e.Tool.Key
            Case "手術執行查詢"
                Dim uc = New uc手術執行查詢
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "手術療程查詢"
                Dim uc = New uc手術療程查詢_依耗材
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客諮詢成交率"
                Dim uc = New uc新客諮詢成交率
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客諮詢成交率(療程項目)"
                Dim uc = New uc新客諮詢成交率_諮詢項目
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新進客戶統計"
                Dim uc = New uc新進客戶統計("新進客戶統計")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "低於底價訂單查詢"
                Dim uc = New uc低於底價訂單查詢()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "客戶資料保留期限查詢"
                Dim uc = New uc客戶資料銷毀單()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月認列(新舊客)"
                Dim uc = New uc當月認列新舊客()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月新增訂單明細(來自小編)"
                Dim uc = New uc當月新增訂單明細_來自小編()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月實收明細(來自小編)"
                Dim uc = New uc當月實收明細_來自小編()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客資料查詢"
                Dim uc = New uc新客資料查詢
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客資料查詢(小編)"
                Dim uc = New uc新客資料查詢_小編
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客再下單統計"
                Dim uc = New uc新客再下單統計
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "年新客諮詢成交分析"
                Dim uc = New uc年新客諮詢成交分析
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月實收(新舊客)"
                Dim uc = New uc當月實收新舊客()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月訂單療程消耗統計"
                Dim uc = New uc當月訂單療程消耗統計("當月訂單療程消耗統計")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "美容師新客成交統計表"
                Dim uc = New uc美容師新客成交統計表()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "美容師新客成交分析"
                Dim uc = New uc美容師新客成交分析()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "訂單完成分佈統計"
                Dim uc = New uc訂單完成分佈統計()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "訂單完成狀況"
                Dim uc = New uc訂單完成狀況("訂單完成狀況")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "每週手術統計"
                Dim uc = New uc每週手術統計
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "美容師工作週報"
                Dim uc = New uc美容師工作週報表
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程餘額查詢"
                Dim uc = New uc療程餘額查詢("療程餘額查詢")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程消耗查詢"
                Dim uc = New uc療程消耗查詢("療程消耗查詢")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程餘額查詢_1"
                Dim uc = New uc療程餘額查詢_1("療程餘額查詢")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程消耗查詢_1"
                Dim uc = New uc療程消耗查詢_1("療程消耗查詢")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)

            Case "療程餘額明細"
                Dim uc = New uc療程餘額明細("療程餘額明細")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程執行統計分析"
                Dim uc = New uc療程執行統計分析("療程執行統計分析")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "轉介查詢"
                Dim uc = New uc轉介查詢("轉介查詢")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "月實收業績/認列業績(業務)"
                Dim uc = New uc月實收業績認列業績("月實收/業績認列業績(業務)")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "年實收業績/認列業績(業務)"
                Dim uc = New Uc年實收業績認列業績("年實收/業績認列業績(業務)")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月轉介明細"
                Dim uc = New uc當月轉介明細("當月轉介明細")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月轉介明細(轉介人員)"
                Dim uc = New uc當月轉介明細_轉介人員("當月轉介明細(轉介人員)")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "重要銷售項目統計表"
                Dim uc = New uc重要銷售項目統計表("重要銷售項目統計表")
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "採購單價維護"
                If Not Emp.Permission("POSUNIT", Emp.enuPermissionType.enable_access, False) Then
                    MessageBox.Show("目前使用者無權限登入此作業", "安全警告", MessageBoxButtons.OK)
                    Exit Sub
                End If
                Dim frm As New frm採購單價維護
                frm.ShowDialog(Me)
            Case "報表檢視權限設定"
                If CurrentUser.instance.LoginInfo.Positions.Where(Function(p) p.position = "系統管理員").Any Then
                    Dim frm As New frm報表檢視權限設定
                    frm.ShowDialog(Me)
                Else
                    MessageBox.Show("你無權進入報表檢視設定" & vbCrLf & "只有[系統管理員]權限人員可進入設定", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
            Case "年銷售統計(依分類)"
                Dim uc = New uc年銷售統計(uc年銷售統計.enuReportTitle.依分類)
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "年銷售統計(依療程)"
                Dim uc = New uc年銷售統計_療程項目(uc年銷售統計.enuReportTitle.依療程)
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "月銷售統計(依分類)"
                Dim uc = New uc月銷售統計(uc月銷售統計.enuReportTitle.依分類)
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "月銷售統計(依療程)"
                Dim uc = New uc月銷售統計(uc月銷售統計.enuReportTitle.依療程)
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "年新增訂單實收明細"
                Dim uc = New uc年新增訂單實收明細()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當日實收明細"
                Dim uc = New uc當日實收明細
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月實收明細"
                Dim uc = New uc當月實收明細()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月實收明細(私密花園)"
                Dim uc = New uc當月實收明細_私密花園()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月實收明細(收款形態展開)"
                Dim uc = New uc當月實收明細_收款形態展開()
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月收款入帳明細"
                Dim uc = New uc當月收款入帳明細
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "當月新增訂單明細"
                Dim uc = New uc當月新增訂單明細
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程銷售清單"
                Dim uc = New uc療程銷售清單
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "保養品銷售清單"
                Dim uc = New uc保養品銷售清單
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程銷售清單(實收)"
                Dim uc = New uc療程銷售清單_實收
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "保養品銷售清單(實收)"
                Dim uc = New uc保養品銷售清單_實收
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "保養品銷售價格分析"
                Dim uc = New uc保養品銷售價格分析
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "贈品統計"
                Dim uc = New uc贈品統計
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "公關統計"
                Dim uc = New uc公關統計
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "手術記錄"
                Dim uc = New uc手術記錄
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客諮詢成交分析"
                Dim uc = New uc新客諮詢成交分析
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客諮詢統計表"
                Dim uc = New uc新客諮詢統計表
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "新客諮詢來源分析表"
                Dim uc = New uc新客諮詢來源分析表
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "潛在客戶到店分析表"
                Dim uc = New uc潛在客戶到店分析表
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "潛在客戶諮詢統計表"
                Dim uc = New uc潛在客戶諮詢統計表
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "未付清訂單明細"
                Dim uc = New uc未付清訂單明細
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "療程銷售價格分析"
                Dim uc = New uc療程銷售價格分析
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "保養品/耗材領貨明細"
                Dim uc = New uc保養品耗材領貨明細
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "保養品/耗材庫存明細"
                Dim uc = New uc保養品耗材庫存明細
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "手刷單報表"
                Dim uc = New uc手刷單報表
                rptViewer = uc.ReportViewer1
                LoadReport(e.Tool.Key, uc)
            Case "mnuClose"
                Me.Close()
            Case "mnuDoctorContract"
                'PrintWord(enuWordName.doctor_contract)
            Case "mnuEmployeeBonus"
                'PrintWord(enuWordName.employee_bonus)
            Case "mnuNewCustSource"
                Dim ucNewCust As New ucNewCustomerStat(ucNewCustomerStat.enuFormName.NewCustState)
                rptViewer = ucNewCust.ReportViewer1
                LoadReport(e.Tool.Key, ucNewCust)

            Case "mnuBalanceDailyReport"
                Dim ucBalanceDailiyReport As New ucBalanceDailyReport(ucBalanceDailyReport.enuFormName.BalanceDailyReport)
                rptViewer = ucBalanceDailiyReport.ReportViewer1
                LoadReport(e.Tool.Key, ucBalanceDailiyReport)
            Case "mnuCashBonusList"
                Dim ucObj As New ucCashBonus(ucNewCustomerStat.enuFormName.NewCustState)
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)

            Case "mnuMonthlyStat"
                Dim ucObj As New ucRevenue_StatePeriod
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)

            Case "mnuRevenueStatYr"
                Dim ucObj As New ucRevenue_Stat_YrPeriod
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)
            Case "mnuProdSale"
                Dim ucObj As New ucProd_Sale_Monthly
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)
            Case "mnuClassSale"
                Dim ucObj As New ucClassSaleDetailMonthly
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)
            Case "mnuInvoiceList"
                Dim ucObj As New ucInvoiceList
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)
            Case "mnuSelfProdCost"
                '自用產品成本明細表
                Dim ucObj As New ucSelfProdCost_Monthly
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)
            Case "mnuConsumeItemCost"
                '月秏材成本明細表
                Dim ucObj As New ucConsumeItemCost_Monthly
                rptViewer = ucObj.ReportViewer1
                LoadReport(e.Tool.Key, ucObj)
        End Select
        If rptViewer IsNot Nothing Then
            AddHandler rptViewer.Print, Sub(sender1 As Object, e1 As ReportPrintEventArgs)
                                            Factory.LogReportAccess(reportName, "列印", "報表")
                                        End Sub

            AddHandler rptViewer.ReportExport, Sub(sender1 As Object, e1 As ReportExportEventArgs)
                                                   Factory.LogReportAccess(reportName, "匯出", e1.Extension.Name)
                                               End Sub
        End If

    End Sub

    Private Sub bwLoadPermission_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPermission.DoWork
        PermList = RptFactory.instance.Get報表檢視權限
    End Sub

    Private Sub bwLoadPermission_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPermission.RunWorkerCompleted
        BeginInvoke(Sub()
                        UltraToolbarsManager1.Tools("管理報表").SharedProps.Enabled = True
                        pb.Hide()
                    End Sub)
    End Sub

   Function GetButtonTools(t As PopupMenuTool) As List(Of ButtonTool)
        Dim tools As New List(Of ButtonTool)
        For Each item In t.Tools
            If item.GetType() Is GetType(ButtonTool) Then
                tools.Add(item)
            ElseIf item.GetType() Is GetType(PopupMenuTool) Then
                tools.AddRange(GetButtonTools(item))
            End If
        Next
        Return tools
    End Function

    Private Sub frmReportList_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Modifiers = Keys.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    UltraToolbarsManager1.Tools("年報表").SharedProps.Visible = Not UltraToolbarsManager1.Tools("年報表").SharedProps.Visible

                    If Factory.HasFullPermission Then

                        If TableLayoutPanel1.Controls.Count > 0 Then
                            Dim uc As BaseUserControl = TableLayoutPanel1.Controls(0)
                            Dim ucYM = uc.GetDatePicker()

                            ucYM.OpenFullPermission = Not ucYM.OpenFullPermission
                            If ucYM.OpenFullPermission Then
                                ucYM.SetPermissionType(ucYearMonth.enuPermissionType.Full)
                            Else
                                ucYM.SetPermissionType(ucYearMonth.enuPermissionType.Limited)
                            End If
                        End If



                    End If
            End Select
        End If

        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class