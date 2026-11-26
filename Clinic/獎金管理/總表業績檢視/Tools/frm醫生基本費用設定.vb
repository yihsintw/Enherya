Imports Infragistics.Win.UltraWinToolbars

Public Class frm醫生基本費用設定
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
    Sub New(yr As Integer, mon As Integer)

        ' This call is required by the designer.
        InitializeComponent()

        YearProperty = yr
        MonthProperty = mon
    End Sub

    WithEvents pb As New frmLoadingData
    Private Sub frm報表檢視權限設定_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        lblHeader.Text = String.Format("{0} 年 {1} 月 醫生基本費用", YearProperty.ToString(), MonthProperty.ToString().PadLeft(2, "0"))
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Public Property ActualExpenseList As New List(Of comm_DoctorActualExpense)
    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        ActualExpenseList = CommFactory.GetDoctorActualExpense(YearProperty, MonthProperty)
    End Sub

    Dim AuditList As New List(Of LookupString)
    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadGrid()
        dsActualExpense.Rows.Clear()
        dsActualExpense.Rows.SetCount(ActualExpenseList.Count)
        For i As Integer = 0 To ActualExpenseList.Count - 1
            Dim gr = grdActualExpense.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As comm_DoctorActualExpense = ActualExpenseList(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("EmpName", dc.emp_name)
            dr.SetCellValue("ActualExpense", dc.ActualExpense)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate.ToString("yyyy年MM月dd日 HH:mm"))
            gr.Update()
        Next
        pb.Hide()
    End Sub

    Private Sub grdEmp_AfterRowActivate(sender As Object, e As EventArgs) Handles grdActualExpense.AfterRowActivate
        grdActualExpense.ActiveRow.Selected = True
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
            Case "儲存"
                grdActualExpense.PerformAction(UltraGridAction.ExitEditMode)
                pb.ShowLoadingBar("儲存中 ...")
                bwUpdate.RunWorkerAsync()
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        e.Result = CommFactory.UpdateDoctorActualExpense(ActualExpenseList)
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        pb.Hide()
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(String.Format("{0}年{1}月 醫生基本費用更新成功", YearProperty, MonthProperty))
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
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


    Private Sub grdPerm_AfterRowsDeleted(sender As Object, e As EventArgs)
        LoadReportGrid()
    End Sub

    Sub LoadReportGrid()

    End Sub

    Private Sub grdPerm_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False

        Dim empObj As empp010 = grdActualExpense.ActiveRow.Tag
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

    Private Sub grdEmp_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdActualExpense.AfterRowsDeleted

    End Sub

    Private Sub grdEmp_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdActualExpense.AfterSelectChange

    End Sub

    Private Sub Frm原是舊客的新客清單_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub GrdOrd_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdActualExpense.DoubleClickRow
        Dim dc As sp_getComm_SummSale_REPORTResult = e.Row.Tag
        Dim orderNum = dc.order_num

        'Dim frm As New FrmOrderSearch()
        'frm.orders = New String() {orderNum}.ToList()
        'frm.Show()
    End Sub

    Private Sub grdOrd_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdActualExpense.DoubleClickCell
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

    Private Sub grdActualExpense_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdActualExpense.AfterCellUpdate
        Dim colName As String = e.Cell.Column.Key
        Dim dc As comm_DoctorActualExpense = e.Cell.Row.Tag
        Select Case colName
            Case "ActualExpense"
                If e.Cell.Value Is DBNull.Value Then
                    e.Cell.Value = 0
                End If
                dc.ActualExpense = e.Cell.Value
        End Select
        dc.RecordState = BaseBeauty.enuRecordState.Modified
    End Sub

    Private Sub grdActualExpense_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdActualExpense.AfterEnterEditMode
        If grdActualExpense.ActiveCell IsNot Nothing Then
            Dim colName As String = grdActualExpense.ActiveCell.Column.Key
            Select Case colName
                Case "ActualExpense"
                    grdActualExpense.ActiveCell.SelectAll()
            End Select
        End If
    End Sub
End Class