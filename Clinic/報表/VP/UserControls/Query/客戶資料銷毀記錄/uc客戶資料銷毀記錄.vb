Imports System.ComponentModel

Public Class uc客戶資料銷毀記錄
    Dim pb As New frmLoadingData

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        cboBirthMonth.Value = 1
    End Sub

    Public Property CustInfoRetention() As List(Of sp_CustInfoRetQryResult)


    Public Sub LoadData(sender As List(Of sp_CustInfoRetQryResult))
        CustInfoRetention = sender


        BeginInvoke(Sub()
                        LoadReport()
                    End Sub)
    End Sub

    Sub LoadReport()
        Dim lst = CustInfoRetention
        Dim custName As String = txtCustName.Text
        If Not String.IsNullOrEmpty(custName) Then
            lst = lst.Where(Function(f) f.cust_name.Contains(custName)).ToList()
        End If


        If Not String.IsNullOrEmpty(cboBirthMonth.Value) Then
            Dim birthMonth As Integer = cboBirthMonth.Value
            lst = lst.Where(Function(f) f.birth_month = birthMonth).ToList()
        End If

        lblTotalCount.Text = String.Format(" {0}筆", lst.Count)

        dsCustInfoRetention.Rows.Clear()
        dsCustInfoRetention.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr As UltraGridRow = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            Dim dc As sp_CustInfoRetQryResult = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            With dc
                dr.SetCellValue("cust_id", .cust_id)
                dr.SetCellValue("cust_name", .cust_name)
                dr.SetCellValue("birth_month", .birth_month)
                dr.SetCellValue("phone", .phone)
                dr.SetCellValue("last_date", .last_date)
                dr.SetCellValue("retention_period", .retention_period)

                dr.SetCellValue("doc_disposed", .doc_disposed)
                dr.SetCellValue("doc_retained", .doc_retained)
                dr.SetCellValue("doc_retained_reason", .doc_retained_reason)
                If .doc_retained Then
                    gr.Cells("doc_retained_reason").Activation = Activation.AllowEdit
                Else
                    gr.Cells("doc_retained_reason").Activation = Activation.NoEdit
                End If

                dr.SetCellValue("doc_retained_user", .doc_retained_user)
                dr.SetCellValue("doc_retained_date", .doc_retained_date)
                dr.SetCellValue("LineNum", .LineNum)
            End With

            gr.Update()
        Next

        grdResult.DisplayLayout.Bands(0).Columns("birth_month").SortIndicator = SortIndicator.Ascending
        grdResult.DisplayLayout.Bands(0).Columns("retention_period").SortIndicator = SortIndicator.Ascending
        grdResult.Update()

    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadReport()
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Dim dc As sp_CustInfoRetQryResult = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "doc_disposed"
                dc.doc_disposed = e.Cell.Value
                If dc.doc_disposed Then
                    dc.doc_retained = False
                    e.Cell.Row.Cells("doc_retained").Value = False
                End If
            Case "doc_retained"
                dc.doc_retained = e.Cell.Value
                If dc.doc_retained Then
                    dc.doc_disposed = False
                    e.Cell.Row.Cells("doc_disposed").Value = False

                    e.Cell.Row.Cells("doc_retained_reason").Activation = Activation.AllowEdit

                    dc.doc_retained_user = CurrentUser.instance.LoginInfo.emp_name
                    dc.doc_retained_date = DateTime.Now
                    e.Cell.Row.Cells("doc_retained_user").Value = dc.doc_retained_user
                    e.Cell.Row.Cells("doc_retained_date").Value = dc.doc_retained_date

                Else
                    dc.doc_retained_reason = Nothing
                    e.Cell.Row.Cells("doc_retained_reason").Value = dc.doc_retained_reason

                    dc.doc_retained_user = Nothing
                    dc.doc_retained_date = Nothing
                    e.Cell.Row.Cells("doc_retained_user").Value = dc.doc_retained_user
                    e.Cell.Row.Cells("doc_retained_date").Value = DBNull.Value

                    e.Cell.Row.Cells("doc_retained_reason").Activation = Activation.NoEdit
                End If
            Case "doc_retained_reason"
                dc.doc_retained_reason = e.Cell.Value

        End Select
        dc.IsModified = True
    End Sub

    Private Sub grdResult_CellChange(sender As Object, e As CellEventArgs) Handles grdResult.CellChange
        Select Case e.Cell.Column.Key
            Case "doc_disposed", "doc_retained"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)
        End Select

    End Sub

    Private Sub grdResult_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdResult.ClickCell
        'Console.WriteLine(e.Cell.Text)
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        Dim selectedCount As Integer = 0
        Dim retainedSelectedCount As Integer = 0
        For Each dr As UltraDataRow In dsCustInfoRetention.Rows
            Dim dc As sp_CustInfoRetQryResult = dr.Tag
            If dc.doc_disposed Then
                selectedCount += 1
            End If
            If dc.doc_retained Then
                retainedSelectedCount += 1
            End If
        Next
        lblDisposedSelectedCount.Text = selectedCount
        lblRetainedSelectedCount.Text = retainedSelectedCount

        If selectedCount > 0 OrElse retainedSelectedCount > 0 Then
            btnUpdateCust.Enabled = True
        Else
            btnUpdateCust.Enabled = False
        End If
    End Sub


    Private Sub btnDisposedSelectAll_Click(sender As Object, e As EventArgs) Handles btnDisposedSelectAll.Click
        pb.ShowLoadingBar()
        For Each gr In grdResult.Rows
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sp_CustInfoRetQryResult = dr.Tag
            dc.doc_disposed = True
            dr.SetCellValue("doc_disposed", dc.doc_disposed)

            dc.doc_retained = False
            dr.SetCellValue("doc_retained", dc.doc_retained)

            dc.doc_retained_reason = Nothing
            gr.Cells("doc_retained_reason").Value = dc.doc_retained_reason

            dc.doc_retained_user = Nothing
            dc.doc_retained_date = Nothing
            gr.Cells("doc_retained_user").Value = dc.doc_retained_user
            gr.Cells("doc_retained_date").Value = DBNull.Value

            gr.Cells("doc_retained_reason").Activation = Activation.NoEdit
        Next
        grdResult.Update()
        pb.Hide()
    End Sub

    Private Sub btnDisposedCancelAll_Click(sender As Object, e As EventArgs) Handles btnDisposedCancelAll.Click
        pb.ShowLoadingBar()
        For Each gr In grdResult.Rows
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As sp_CustInfoRetQryResult = dr.Tag
            dc.doc_disposed = False
            dr.SetCellValue("doc_disposed", dc.doc_disposed)

        Next
        grdResult.Update()
        pb.Hide()
    End Sub

    Private Sub btnUpdateCust_Click(sender As Object, e As EventArgs) Handles btnUpdateCust.Click
        If MessageBox.Show("重要提醒" & vbCrLf & vbCrLf &
                           "選取的項目被標示為[銷毀]" & vbCrLf &
                           "將不會再顯示在清單內" & vbCrLf & vbCrLf &
                           "確定繼續?", "資訊", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        If Not bwUpdate.IsBusy Then
            pb.ShowLoadingBar("資料更新中...")

            bwUpdate.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = BeautyBase.CustFactory.instance.Update客戶銷毀(CustInfoRetention)
        e.Result = rs
    End Sub

    Public Event OnUpdateSuccess(sender As List(Of sp_CustInfoRetQryResult))
    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result

                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("更新回資料庫成功")

                            Me.CustInfoRetention = Me.CustInfoRetention.Where(Function(p) Not p.doc_disposed).ToList()

                            LoadData(Me.CustInfoRetention)
                            RaiseEvent OnUpdateSuccess(CustInfoRetention)
                        Else
                            MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class
