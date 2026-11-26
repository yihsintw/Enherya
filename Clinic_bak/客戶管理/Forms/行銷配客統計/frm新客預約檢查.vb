Imports System.ComponentModel
Imports System.IO

Public Class frm新客預約檢查
    Public Property SourceList As List(Of CustomerDailyInquerySource)
    Public Property ItemList As List(Of CustomerDailyInqueryItem)
    Public Property OnlineEditorNameList As List(Of AppointmentOnlineEditor)
    Public Property EditorName As String

    Sub InitialGrid()


    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "列印"
                Dim ds As New List(Of v_CustomerDistribution)
                For Each gr In grdInqueryDetail.Rows
                    ds.Add(gr.Tag)
                Next

                Dim frm As New frm行銷配客列印(frm行銷配客列印.enuReportType.新客預約檢查)
                frm.ReportSource = ds
                frm.ReportHeader = lblTitle.Text
                frm.ShowDialog()
        End Select
    End Sub
    Dim pb As New frmLoadingData

    Private Sub grdNewCust_AfterCellUpdate(sender As Object, e As CellEventArgs)

    End Sub

    Private Sub grdNewCust_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub grdNewCust_KeyUp(sender As Object, e As KeyEventArgs)

    End Sub

    Private Sub frm新客預約檢查_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim svrDate = Factory.ServerDateTime
        cboAptStatus.SelectedIndex = 0
        cboCheckoutStatus.SelectedIndex = 0
        ucYM1.Year = svrDate.Year
        ucYM1.Month = svrDate.Month

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub



    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        SourceList = CustInqFactory.Instance.GetInquerySourceList()
        ItemList = CustInqFactory.Instance.GetInqueryItemList()

        SourceList.Insert(0, New CustomerDailyInquerySource() With {.SourceName = "全部"})
        ItemList.Insert(0, New CustomerDailyInqueryItem() With {.ItemName = "全部"})

        OnlineEditorNameList = ScheduleFactory.GetOnlineEditors()
        OnlineEditorNameList = OnlineEditorNameList.Where(Function(p) Not String.IsNullOrEmpty(p.EmpId)).ToList()
        Dim allItem As New AppointmentOnlineEditor() With {
        .EmpId = "",
        .EmpName = "全部",
        .EditorName = "全部"
        }
        OnlineEditorNameList.Insert(0, allItem)
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        cboSource.DataSource = SourceList
                        cboSource.DisplayMember = "SourceName"
                        cboSource.ValueMember = "SourceName"
                        cboSource.SelectedIndex = 0

                        cboItemName.DataSource = ItemList
                        cboItemName.DisplayMember = "ItemName"
                        cboItemName.ValueMember = "ItemName"
                        cboItemName.SelectedIndex = 0

                        cboEmp.DataSource = OnlineEditorNameList
                        cboEmp.DisplayMember = "EditorName"
                        cboEmp.ValueMember = "EditorName"
                        cboEmp.SelectedIndex = 0


                        btnLoad.Enabled = True
                        'btnLoad.PerformClick()

                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub grdNewCust_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)

    End Sub

    Dim DateFrom As Date
    Dim DateEnd As Date
    Dim SourceName As String = ""
    Dim ItemName As String = ""
    Dim AptStatus As String = ""
    Dim CheckoutStatus As String = ""

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If Not bwLoad.IsBusy Then
            Dim intYr = ucYM1.Year
            Dim intMn = ucYM1.Month
            dateFrom = New Date(intYr, intMn, 1)
            dateEnd = dateFrom.AddMonths(1).AddDays(-1)
            sourceName = cboSource.Value
            itemName = cboItemName.Value
            AptStatus = cboAptStatus.Value
            CheckoutStatus = cboCheckoutStatus.Value

            EditorName = cboEmp.Value
            lblTitle.Text = String.Format("新客預約檢視(查詢月份: {0} 年 {1} 月)", intYr, intMn)
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Dim CustomerDistList As New List(Of v_CustomerDistribution)
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        CustomerDistList = CustInqFactory.Instance.GetCustomerDistributions(DateFrom, DateEnd)
        If SourceName <> "全部" Then
            CustomerDistList = CustomerDistList.Where(Function(f) f.SourceName = SourceName).ToList()
        End If
        If ItemName <> "全部" Then
            CustomerDistList = CustomerDistList.Where(Function(f) f.ItemName = ItemName).ToList()
        End If
        If EditorName <> "全部" Then
            CustomerDistList = CustomerDistList.Where(Function(f) f.EditorName = EditorName).ToList()
        End If
        If AptStatus <> "A" Then
            Select Case AptStatus
                Case "Y"
                    CustomerDistList = CustomerDistList.Where(Function(f) f.HasApt = True).ToList()
                Case "N"
                    CustomerDistList = CustomerDistList.Where(Function(f) f.HasApt = False).ToList()
            End Select

        End If
        If CheckoutStatus <> "A" Then
            Select Case CheckoutStatus
                Case "Y"
                    CustomerDistList = CustomerDistList.Where(Function(f) f.Checkout = True).ToList()
                Case "N"
                    CustomerDistList = CustomerDistList.Where(Function(f) f.Checkout = False).ToList()
            End Select
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsDist.Rows.Clear()
                        dsDist.Rows.SetCount(CustomerDistList.Count)
                        For i As Integer = 0 To CustomerDistList.Count - 1
                            Dim dc As v_CustomerDistribution = CustomerDistList(i)
                            Dim gr = grdInqueryDetail.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            Try
                                gr.Tag = dc
                                dr.Tag = dc
                                dr.SetCellValue("InqueryDate", dc.InqueryDate)
                                dr.SetCellValue("SourceName", dc.SourceName)
                                dr.SetCellValue("ItemName", dc.ItemName)
                                dr.SetCellValue("EditorName", dc.EditorName)
                                dr.SetCellValue("CustName", dc.CustName)
                                dr.SetCellValue("CustID", dc.CustID)

                                If dc.Scheduletime.HasValue Then
                                    dr.SetCellValue("ScheduleTime", dc.Scheduletime.Value.ToString("yyyy年MM月dd日HH時"))
                                End If
                                dr.SetCellValue("HasApt", dc.HasApt)
                                dr.SetCellValue("Checkout", dc.Checkout)
                                If dc.AppoitmentStartDateTime.HasValue Then
                                    dr.SetCellValue("AppoitmentStartDateTime", dc.AppoitmentStartDateTime.Value.ToString("yyyy年MM月dd日HH時mm分"))
                                End If
                                dr.SetCellValue("Assignee", dc.Assignee)
                                dr.SetCellValue("Comment", dc.Comment)

                            Catch ex As Exception
                                MessageBox.Show(String.Format("{0}:{1}", dc.CustName, ex.Message))
                                Exit For
                            End Try
                            gr.Update()
                        Next
                        grdInqueryDetail.Update()
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub frm新客預約檢查_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        pb.Hide()
        pb.Dispose()
        pb = Nothing
        bwLoad = Nothing
        bwInitLoad = Nothing
    End Sub

    Private Sub grdInqueryDetail_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdInqueryDetail.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "Comment"
                Dim dc As v_CustomerDistribution = e.Cell.Row.Tag
                Dim distKey = dc.DistKey
                Dim comment = e.Cell.Value
                If Not bwUpdateComment.IsBusy Then
                    Dim args = New Object() {distKey, comment}
                    bwUpdateComment.RunWorkerAsync(args)
                End If
        End Select
    End Sub

    Private Sub bwUpdateComment_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateComment.DoWork
        Dim args = e.Argument
        Dim distKey As Guid = args(0)
        Dim comment As String = Nothing
        If args(1) IsNot DBNull.Value Then
            comment = args(1)
        End If
        Dim rs = CustInqFactory.Instance.UpdateComment(distKey, comment)
        e.Result = rs
    End Sub

    Private Sub bwUpdateComment_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateComment.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("備註更新成功")
                        Else
                            MessageBox.Show(rs.message, "備註更新失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class

