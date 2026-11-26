Imports Infragistics.Win.UltraWinToolbars

Public Class frm原是舊客的新客清單
    Private _PermList As List(Of comm_permission)
    Public Property PermList() As List(Of comm_permission)
        Get
            Return _PermList
        End Get
        Set(ByVal value As List(Of comm_permission))
            _PermList = value
        End Set
    End Property
    Private _EmpList As List(Of empp010)
    Public Property EmpList() As List(Of empp010)
        Get
            Return _EmpList
        End Get
        Set(ByVal value As List(Of empp010))
            _EmpList = value
        End Set
    End Property

    Public Property YearProperty As Integer
    Public Property MonthProperty As Integer
    Public Property BypassProperty As Boolean
    Sub New(yr As Integer, mon As Integer, byPass As Integer)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        YearProperty = yr
        MonthProperty = mon
        BypassProperty = byPass
    End Sub

    WithEvents pb As New frmLoadingData
    Private Sub frm報表檢視權限設定_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Dim AdjustList As New List(Of sp_getComm_SummSale_REPORTResult)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        AdjustList = CommFactory.GetCommSummarySaleReport(YearProperty, MonthProperty, BypassProperty)
    End Sub

    Dim AuditList As New List(Of LookupString)
    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()

                        LoadGrid
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        dsOrd.Rows.Clear()
        dsOrd.Rows.SetCount(AdjustList.Count)
        For i As Integer = 0 To AdjustList.Count - 1
            Dim gr = grdOrd.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sp_getComm_SummSale_REPORTResult = AdjustList(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("order_num", dc.order_num)
            dr.SetCellValue("OrdDate", dc.OrdDate.ToString("yyyy年MM月dd日"))
            If dc.FrequenterDate.HasValue Then
                dr.SetCellValue("FrequenterDate", dc.FrequenterDate.Value.ToString("yyyy年MM月dd日"))
            End If
            dr.SetCellValue("OrdSale", dc.OrdSale)
            dr.SetCellValue("NewCustSale", dc.NewCustSale)
            dr.SetCellValue("NewCustSaleRec", dc.NewCustSaleRec)
            dr.SetCellValue("Comment", dc.comment)
            dr.SetCellValue("CustID", dc.CustID)
            dr.SetCellValue("CustName", dc.CustName)

            gr.Update()
        Next

        pb.Hide()
    End Sub

    Private Sub grdEmp_AfterRowActivate(sender As Object, e As EventArgs) Handles grdOrd.AfterRowActivate
        grdOrd.ActiveRow.Selected = True
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "儲存並關閉"
                pb.ShowLoadingBar("儲存中 ...")
                bwUpdate.RunWorkerAsync()
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = CommFactory.Update獎金檢視權限(PermList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()

                        Dim rs = e.Result
                        pb.Hide()
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("報表權限設定更新成功")
                            Me.Close()
                        Else
                            Factory.ShowBalloonTip(rs.message, "更新失敗")
                        End If
                    End Sub)
    End Sub

    Private Sub grdReport_AfterRowActivate(sender As Object, e As EventArgs)

    End Sub

    Private Sub grdReport_SelectionDrag(sender As Object, e As System.ComponentModel.CancelEventArgs)

    End Sub

    Private Sub grdReport_DragOver(sender As Object, e As DragEventArgs)
        Dim SelRows As SelectedRowsCollection = e.Data.GetData(GetType(SelectedRowsCollection))
        If SelRows.Count > 0 Then
            If SelRows(0).Tag.GetType Is GetType(LookupString) Then
                e.Effect = DragDropEffects.None
            Else
                e.Effect = DragDropEffects.Move
            End If
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub grdPerm_AfterRowActivate(sender As Object, e As EventArgs)

    End Sub

    Private Sub grdPerm_AfterRowsDeleted(sender As Object, e As EventArgs)
        LoadReportGrid()
    End Sub

    Sub LoadReportGrid()

    End Sub

    Private Sub grdPerm_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False

        Dim empObj As empp010 = grdOrd.ActiveRow.Tag
        If empObj.HasPermission("系統管理員") Then
            MessageBox.Show("目前檢視人員擁有[系統管理員]權限" _
                            & vbCrLf & "具有檢視他人的業績" _
                            & vbCrLf & "無法移除被檢視的人員" _
                            & vbCrLf & vbCrLf & "若要限制檢視人員的檢視權限" _
                            & vbCrLf & "請先移除該人員的[系統管理員]權限", "系統提示", MessageBoxButtons.OK)
            e.Cancel = True
        Else
            If e.Rows.Count > 0 Then
                For Each item In e.Rows
                    PermList.Remove(CType(item.Tag, comm_permission))
                Next
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub grdPerm_DragOver(sender As Object, e As DragEventArgs)
        Dim SelRows As SelectedRowsCollection = e.Data.GetData(GetType(SelectedRowsCollection))
        If SelRows.Count > 0 Then
            If SelRows(0).Tag.GetType Is GetType(report_permission) Then
                e.Effect = DragDropEffects.None
            Else
                e.Effect = DragDropEffects.Move
            End If
        Else
            e.Effect = DragDropEffects.None
        End If

    End Sub

    Private Sub grdPerm_SelectionDrag(sender As Object, e As System.ComponentModel.CancelEventArgs)


    End Sub

    Private current_emp_id As String = ""
    Private Sub grdPerm_DragDrop(sender As Object, e As DragEventArgs)

    End Sub

    Private Sub grdReport_DragDrop(sender As Object, e As DragEventArgs)
        Dim selRows As SelectedRowsCollection = e.Data.GetData(GetType(SelectedRowsCollection))
        If selRows.Count > 0 Then
            For Each item As UltraGridRow In selRows
                'Dim obj = CType(item.Tag, report_permission)

                'Dim report_name As String = obj.key_name
                'If RptList.Where(Function(p) p.code = report_name).Any Then
                '    Dim newObj As New LookupString With {.code = report_name, .descr = report_name}
                '    Dim gr = grdReport.Rows.Band.AddNew()
                '    Dim dr As UltraDataRow = gr.ListObject
                '    gr.Tag = newObj
                '    dr.Tag = newObj
                '    gr.Cells("report_name").Value = report_name
                '    gr.Update()
                'End If

            Next

            For i As Integer = selRows.Count - 1 To 0 Step -1
                selRows(i).Delete(False)
            Next
        End If
    End Sub

    Private Sub grdPerm_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs)
        'For Each item In grdReport.Selected.Rows
        '    item.Selected = False
        'Next
    End Sub

    Private Sub grdReport_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs)
        'For Each item In grdPerm.Selected.Rows
        '    item.Selected = False
        'Next
    End Sub

    Private Sub grdReport_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdEmp_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdOrd.AfterRowsDeleted

    End Sub

    Private Sub grdEmp_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdOrd.AfterSelectChange

    End Sub

    Private Sub Frm原是舊客的新客清單_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub GrdOrd_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdOrd.DoubleClickRow
        Dim dc As sp_getComm_SummSale_REPORTResult = e.Row.Tag
        Dim orderNum = dc.order_num

        'Dim frm As New FrmOrderSearch()
        'frm.orders = New String() {orderNum}.ToList()
        'frm.Show()
    End Sub

    Private Sub grdOrd_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdOrd.DoubleClickCell
        Dim dc As sp_getComm_SummSale_REPORTResult = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "order_num"
                Dim orderNum = dc.order_num
                Dim frm As New FrmOrderSearch()
                frm.orders = New String() {orderNum}.ToList()
                frm.Show()
            Case "CustID", "CustName"
                Dim custID = dc.CustID
                Dim custName = dc.CustName
                Dim frm As New FrmOrderSearch()
                frm.txtCustName.Value = custName
                frm.CustID = custID
                frm.Show()
        End Select
    End Sub
End Class