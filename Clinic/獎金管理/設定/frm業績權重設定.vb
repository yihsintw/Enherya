Public Class frm業績權重設定
    Dim RatioWeightsEditable As Boolean = False

    Enum enuFormMode
        ViewMode
        EditMode
    End Enum

    Public FormMode As enuFormMode = enuFormMode.EditMode

    Private _record_id As Integer
    Public Property record_id() As Integer
        Get
            Return _record_id
        End Get
        Set(ByVal value As Integer)
            _record_id = value
        End Set
    End Property

    Dim pb As New frmLoadingData ' = My.Forms.frmLoadingData()
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "新增服務項目"
                Dim newItem As New comm_ratio_weight
                CommRatioWeights.Add(newItem)
                newItem.pkey = Guid.NewGuid
                newItem.RecordState = BaseBeauty.enuRecordState.Inserted

                Dim gr = grdItems.Rows.Band.AddNew
                gr.Tag = newItem
                Dim dr As UltraDataRow = gr.ListObject
                dr.Tag = newItem
                gr.Activated = True
                gr.Cells(0).Activated = True
                grdItems.PerformAction(UltraGridAction.EnterEditMode)

            Case "移除服務項目"
                If grdItems.ActiveRow IsNot Nothing Then
                    grdItems.ActiveRow.Delete(False)
                End If
            Case "關閉"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "儲存變更"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)

                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar(LangTo("儲存變更中"))
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub frm新增療程組合_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Public Property CommRatioWeights() As List(Of comm_ratio_weight)

    Sub InitLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub



    Private Sub grdItems_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdItems.AfterCellUpdate
        Dim dc As comm_ratio_weight = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "ratio_sale"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.ratio_sale = e.Cell.Value & ""
                Else
                    dc.ratio_sale = Nothing
                End If

            Case "ratio_execute"
                If e.Cell.Value IsNot DBNull.Value Then
                    dc.ratio_execute = e.Cell.Value
                Else
                    dc.ratio_execute = Nothing
                End If


        End Select
        Dim updateUser As String = CurrentUser.instance.LoginInfo.emp_name
        Dim updateDate = Factory.ServerDateTime
        dc.update_user = updateUser
        dc.update_date = updateDate

        If dc.RecordState <> BaseBeauty.enuRecordState.Inserted Then
            dc.RecordState = BaseBeauty.enuRecordState.Modified
        End If
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub grdItems_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdItems.AfterEnterEditMode
        If grdItems.ActiveCell IsNot Nothing Then
            Select Case grdItems.ActiveCell.Column.Key
                Case "prod_name", "prod_unit", "unit_price"
                    grdItems.ActiveCell.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                Case Else
                    grdItems.ActiveCell.Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
            End Select

        End If

    End Sub

    Private Sub grdItems_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdItems.AfterRowsDeleted
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub grdItems_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles grdItems.BeforeExitEditMode
        grdItems.ActiveCell.Appearance.BackColor = Drawing.Color.White
    End Sub

    Private Sub grdItems_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdItems.BeforeRowsDeleted
        Dim dc As comm_ratio_weight = e.Rows(0).Tag
        Dim msg As String = String.Format("確定移除此年月[{0}]項目[{1}]?", dc.comm_year, dc.comm_month)
        If MessageBox.Show(LangTo(msg), LangTo("移除警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
            Exit Sub
        End If
        Dim pkey = dc.pkey
        Dim qry = CommRatioWeights.Where(Function(p) p.pkey = pkey).FirstOrDefault
        If qry IsNot Nothing Then
            qry.RecordState = BaseBeauty.enuRecordState.Deleted
        End If
    End Sub

    Private Sub grdItems_CellChange(sender As Object, e As CellEventArgs) Handles grdItems.CellChange
        Select Case e.Cell.Column.Key
            Case "is_checked"
                grdItems.PerformAction(UltraGridAction.ExitEditMode)
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = CommFactory.UpdateCommRatioWeights(CommRatioWeights)
        If rs.IsSuccess Then
            Dim deletedItems = CommRatioWeights.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Deleted).ToList()
            For Each item In deletedItems
                CommRatioWeights.Remove(item)
            Next
            For Each item In CommRatioWeights
                item.RecordState = BaseBeauty.enuRecordState.None
            Next

        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip(LangTo("儲存成功"))
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(LangTo(rs.message), LangTo("儲存失敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub frm修改療程組合_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Me.Close()
                Exit Sub
        End Select

        If e.Modifiers = Keys.Control Then
            Select Case e.KeyCode
                Case Keys.T
                    RatioWeightsEditable = Not RatioWeightsEditable
            End Select
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        CommRatioWeights = CommFactory.GetCommRatioWeights()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadItems()
                        pb.Hide()
                    End Sub)
    End Sub

    Sub LoadItems()
        Dim lst = CommRatioWeights.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        dsItems.Rows.Clear()
        dsItems.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdItems.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As comm_ratio_weight = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("comm_year", .comm_year)
                dr.SetCellValue("comm_month", .comm_month)
                dr.SetCellValue("ratio_sale", .ratio_sale)
                dr.SetCellValue("ratio_execute", .ratio_execute)

                dr.SetCellValue("update_user", .update_user)
                dr.SetCellValue("update_date", .update_date)
            End With
            gr.Update()
        Next
        grdItems.DisplayLayout.Bands(0).Columns("comm_year").SortIndicator = SortIndicator.Descending
        grdItems.DisplayLayout.Bands(0).Columns("comm_month").SortIndicator = SortIndicator.Descending
        grdItems.Update()

        Dim svrDate = Factory.ServerDateTime()
        Dim currentYear As Integer = svrDate.Year
        Dim currentMonth As Integer = svrDate.Month

        If Not CommRatioWeights.Where(Function(p) p.comm_year = currentYear AndAlso p.comm_month = currentMonth).Any Then
            txtYear.Text = currentYear
            txtMonth.Text = currentMonth
        Else
            txtYear.Text = Date.Today.AddMonths(1).Year
            txtMonth.Text = Date.Today.AddMonths(1).Month
        End If
    End Sub

    Private Sub grdItems_KeyDown(sender As Object, e As KeyEventArgs) Handles grdItems.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If grdItems.ActiveCell IsNot Nothing Then
                    grdItems.PerformAction(UltraGridAction.ExitEditMode)
                End If
            Case Keys.Tab
                If grdItems.ActiveCell IsNot Nothing Then
                    Select Case grdItems.ActiveCell.Column.Key
                        Case "unit_price"
                            If grdItems.ActiveRow.Index = grdItems.Rows.Count - 1 Then
                                grdItems.PerformAction(UltraGridAction.ExitEditMode)
                            End If
                    End Select
                End If
        End Select
    End Sub

    Private Sub grdItems_Paint(sender As Object, e As PaintEventArgs) Handles grdItems.Paint
        If grdItems.ActiveCell IsNot Nothing Then

            Dim gr = grdItems.ActiveCell.Row
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As comm_ratio_weight = gr.Tag
            Dim commYear = dc.comm_year
            Dim commMonth = dc.comm_month
            If New Date(commYear, commMonth, 1) >= New Date(Date.Today.Year, Date.Today.Month, 1) OrElse
                dc.RecordState = BaseBeauty.enuRecordState.Inserted Then
                UltraToolbarsManager1.Tools("移除服務項目").SharedProps.Enabled = True
            Else
                UltraToolbarsManager1.Tools("移除服務項目").SharedProps.Enabled = False
            End If

        Else
            UltraToolbarsManager1.Tools("移除服務項目").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim intYear As Integer, intMonth As Integer
        Dim intRatioSale As Double, intRatioExecute As Double
        Dim warningControlName As String = ""
        Try
            warningControlName = txtYear.Name
            If Not Integer.TryParse(txtYear.Text, intYear) Then
                MessageBox.Show("非正確年份數值", "訊息")
                txtYear.Focus()
                txtYear.SelectAll()
                Exit Sub
            ElseIf intYear.ToString().Length <> 4 Then
                MessageBox.Show("非正確年份格式", "訊息")
                txtYear.Focus()
                txtYear.SelectAll()
                Exit Sub
            ElseIf Not intYear.ToString().StartsWith("1") AndAlso Not intYear.ToString().StartsWith("2") Then
                MessageBox.Show("非正確年份", "訊息")
                txtYear.Focus()
                txtYear.SelectAll()
                Exit Sub
            End If

            If Not Integer.TryParse(txtMonth.Text, intMonth) Then
                MessageBox.Show("非正確月份數值", "訊息")
                txtMonth.Focus()
                txtMonth.SelectAll()
                Exit Sub
            ElseIf intMonth < 1 OrElse intMonth > 12 Then
                MessageBox.Show("非正確月份(1-12)", "訊息")
                txtMonth.Focus()
                txtMonth.SelectAll()
                Exit Sub
            End If

            If String.IsNullOrEmpty(txtRatioSale.Text) Then
                MessageBox.Show("銷售業績權重數值必須填寫", "訊息")
                txtRatioSale.Focus()
                txtRatioSale.SelectAll()
                Exit Sub
            ElseIf Not Double.TryParse(txtRatioSale.Text, intRatioSale) Then
                MessageBox.Show("非正確銷售業績權重數值", "訊息")
                txtRatioSale.Focus()
                txtRatioSale.SelectAll()
                Exit Sub
            ElseIf intRatioSale < 0 OrElse intRatioSale > 1 Then
                MessageBox.Show("非正確銷售業績權重數值, 需介於 0 至 1", "訊息")
                txtRatioSale.Focus()
                txtRatioSale.SelectAll()
                Exit Sub
            End If

            If String.IsNullOrEmpty(txtRatioExecute.Text) Then
                MessageBox.Show("執行業績權重數值必須填寫", "訊息")
                txtRatioExecute.Focus()
                txtRatioExecute.SelectAll()
                Exit Sub
            ElseIf Not Double.TryParse(txtRatioExecute.Text, intRatioExecute) Then
                MessageBox.Show("非正確執行業績權重月份數值", "訊息")
                txtRatioExecute.Focus()
                txtRatioExecute.SelectAll()
                Exit Sub
            ElseIf intRatioExecute < 0 OrElse intRatioExecute > 1 Then
                MessageBox.Show("非正確執行業績權重數值, 需介於 0 至 1", "訊息")
                txtRatioExecute.Focus()
                txtRatioExecute.SelectAll()
                Exit Sub
            End If

            Dim newObj = CommRatioWeights.Where(Function(p) p.comm_year = intYear AndAlso p.comm_month = intMonth).FirstOrDefault
            If newObj IsNot Nothing Then
                If newObj.RecordState <> BaseBeauty.enuRecordState.Deleted Then
                    MessageBox.Show("該月份已經存在", "警告", MessageBoxButtons.OK)
                    txtMonth.Focus()
                    txtMonth.SelectAll()
                    Exit Sub
                Else
                    newObj.RecordState = BaseBeauty.enuRecordState.Inserted
                End If
            Else
                newObj = New comm_ratio_weight
                CommRatioWeights.Add(newObj)
                newObj.pkey = Guid.NewGuid
                newObj.comm_year = intYear
                newObj.comm_month = intMonth
                newObj.RecordState = BaseBeauty.enuRecordState.Inserted
            End If
            newObj.ratio_sale = intRatioSale
            newObj.ratio_execute = intRatioExecute
            newObj.update_user = CurrentUser.instance.LoginInfo.emp_name
            newObj.update_date = DateTime.Now

            Dim dr As UltraDataRow = dsItems.Rows.Add()
            dr.Tag = newObj
            Dim gr = grdItems.Rows.FirstOrDefault(Function(p) p.ListObject Is dr)
            If gr IsNot Nothing Then
                gr.Tag = newObj
            End If

            With newObj
                dr.SetCellValue("comm_year", .comm_year)
                dr.SetCellValue("comm_month", .comm_month)
                dr.SetCellValue("ratio_sale", .ratio_sale)
                dr.SetCellValue("ratio_execute", .ratio_execute)
                dr.SetCellValue("update_user", .update_user)
                dr.SetCellValue("update_date", .update_date)
            End With
            'Dim gr = grdItems.Rows.Where(Function(r) r.Tag Is dr).FirstOrDefault
            'If gr IsNot Nothing Then
            '    gr.Tag = newObj
            'End If
            UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "警告", MessageBoxButtons.OK)
        End Try

    End Sub

    Private Sub grdItems_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles grdItems.BeforeCellUpdate
        Dim dblValue As Double
        Select Case e.Cell.Column.Key
            Case "ratio_sale"
                If String.IsNullOrEmpty(e.Cell.Text) Then
                    Factory.ShowBalloonTip("銷售業績權重必須填寫")
                    e.Cancel = True
                ElseIf Not Double.TryParse(e.Cell.Text, dblValue) Then
                    Factory.ShowBalloonTip("銷售業績權重必須介於 0 至 1")
                    e.Cancel = True
                ElseIf dblValue < 0 OrElse dblValue > 1 Then
                    Factory.ShowBalloonTip("銷售業績權重必須介於 0 至 1")
                    e.Cancel = True
                End If
            Case "ratio_execute"
                If String.IsNullOrEmpty(e.Cell.Text) Then
                    Factory.ShowBalloonTip("執行業績權重必須填寫")
                    e.Cancel = True
                ElseIf Not Double.TryParse(e.Cell.Text, dblValue) Then
                    Factory.ShowBalloonTip("執行業績權重必須介於 0 至 1")
                    e.Cancel = True
                ElseIf dblValue < 0 OrElse dblValue > 1 Then
                    Factory.ShowBalloonTip("執行業績權重必須介於 0 至 1")
                    e.Cancel = True
                End If
        End Select
    End Sub

    Private Sub txtYear_KeyDown(sender As Object, e As KeyEventArgs) Handles txtYear.KeyDown, txtMonth.KeyDown, txtRatioSale.KeyDown, txtRatioExecute.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                btnAdd.PerformClick()
        End Select
    End Sub

    Private Sub grdItems_BeforeEnterEditMode(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdItems.BeforeEnterEditMode
        Dim gr = grdItems.ActiveCell.Row
        Dim dr As UltraDataRow = gr.ListObject
        Dim dc As comm_ratio_weight = gr.Tag
        Dim commYear = dc.comm_year
        Dim commMonth = dc.comm_month
        If New Date(commYear, commMonth, 1) < New Date(Date.Today.Year, Date.Today.Month, 1) AndAlso
            dc.RecordState <> BaseBeauty.enuRecordState.Inserted AndAlso Not RatioWeightsEditable Then
            e.Cancel = True
        End If
    End Sub
End Class