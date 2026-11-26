Imports Infragistics.Win.UltraWinToolbars

Public Class frm報表檢視權限設定
    Private _PermList As List(Of report_permission)
    Public Property PermList() As List(Of report_permission)
        Get
            Return _PermList
        End Get
        Set(ByVal value As List(Of report_permission))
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

    WithEvents pb As New frmLoadingData
    Private Sub frm報表檢視權限設定_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        EmpList = Emp.GetAllEmployees()
        PermList = RptFactory.instance.Get報表檢視權限
    End Sub

    Dim RptList As New List(Of LookupString)
    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        dsEmp.Rows.SetCount(EmpList.Count)
                        For i As Integer = 0 To EmpList.Count - 1
                            Dim gr = grdEmp.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = EmpList(i)
                            dr.Tag = EmpList(i)
                            gr.Cells("emp_id").Value = EmpList(i).emp_id
                            gr.Cells("emp_name").Value = String.Format("{0} [{1}]", EmpList(i).emp_name, EmpList(i).positionList)
                            gr.Update()
                        Next

                        Dim frm As New frmReportList
                        Dim popupMenu As PopupMenuTool = frm.UltraToolbarsManager1.Tools("管理報表")
                        Dim toolList As List(Of ButtonTool) = frm.GetButtonTools(popupMenu)

                        RptList.Clear()
                        For Each item In toolList
                            Dim KeyName As String = item.Key
                            Dim ReportName As String = item.SharedProps.Caption
                            RptList.Add(New LookupString() With {.descr = ReportName, .code = KeyName})
                        Next

                        dsReports.Rows.SetCount(RptList.Count)
                        For i As Integer = 0 To RptList.Count - 1
                            Dim gr = grdReport.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = RptList(i)
                            dr.Tag = RptList(i)

                            gr.Cells("report_name").Value = RptList(i).descr

                            gr.Update()
                        Next
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub grdEmp_AfterRowActivate(sender As Object, e As EventArgs) Handles grdEmp.AfterRowActivate
        grdEmp.ActiveRow.Selected = True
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
        e.Result = RptFactory.instance.Update報表檢試權限設定(PermList)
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

    Private Sub grdReport_SelectionDrag(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdReport.SelectionDrag
        grdReport.DoDragDrop(grdReport.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdReport_DragOver(sender As Object, e As DragEventArgs) Handles grdReport.DragOver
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

    Private Sub grdPerm_AfterRowActivate(sender As Object, e As EventArgs) Handles grdPerm.AfterRowActivate
       
    End Sub

    Private Sub grdPerm_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdPerm.AfterRowsDeleted
        LoadReportGrid()
    End Sub

    Sub LoadReportGrid()
        Dim lst = PermList.Where(Function(p) p.emp_id = current_emp_id).Select(Function(p) p.key_name).ToList
        Dim lst1 = RptList.Where(Function(p) Not lst.Contains(p.code)).ToList
        dsReports.Rows.Clear()
        dsReports.Rows.SetCount(lst1.Count)
        For i As Integer = 0 To lst1.Count - 1
            Dim gr = grdReport.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst1(i)
            dr.Tag = lst1(i)
            gr.Cells("report_name").Value = lst1(i).descr
            gr.Update()
        Next
    End Sub

    Private Sub grdPerm_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdPerm.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If grdEmp.ActiveRow IsNot Nothing Then
            If CType(grdEmp.ActiveRow.Tag, empp010).HasPermission("系統管理員") Then
                Dim Msg As String = ""
                Msg = "此帳號擁有[系統管理員]權限" _
                    & vbCrLf & "可以檢視所有報表" _
                    & vbCrLf & "(無法移除指定的報表)"
                MessageBox.Show(Msg, "系統提示", MessageBoxButtons.OK)
                e.Cancel = True
            Else
                For Each item In e.Rows
                    PermList.Remove(CType(item.Tag, report_permission))
                Next
            End If
        Else
            e.Cancel = True
        End If
        
    End Sub

    Private Sub grdPerm_DragOver(sender As Object, e As DragEventArgs) Handles grdPerm.DragOver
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

    Private Sub grdPerm_SelectionDrag(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdPerm.SelectionDrag
        If grdEmp.ActiveRow IsNot Nothing Then
            If Not CType(grdEmp.ActiveRow.Tag, empp010).HasPermission("系統管理員") Then
                grdPerm.DoDragDrop(grdPerm.Selected.Rows, DragDropEffects.Move)
            End If
        End If

    End Sub

    Private current_emp_id As String = ""
    Private Sub grdPerm_DragDrop(sender As Object, e As DragEventArgs) Handles grdPerm.DragDrop
        Dim selRows As SelectedRowsCollection = e.Data.GetData(GetType(SelectedRowsCollection))
        Dim svrDate = Factory.ServerDateTime
        If selRows.Count > 0 Then
            For Each item As UltraGridRow In selRows
                Dim obj = CType(item.Tag, LookupString)
                Dim report_name As String = obj.code
                Dim newObj As New report_permission With {.pkey = Guid.NewGuid, .key_name = report_name, .emp_id = current_emp_id, .create_id = CurrentUser.instance.LoginInfo.emp_id, .create_date = svrDate}
                PermList.Add(newObj)
                Dim gr = grdPerm.Rows.Band.AddNew()
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = newObj
                dr.Tag = newObj

                gr.Cells("report_name").Value = report_name
                gr.Update()
                'Dim selectedRow = grdReport.Rows.Where(Function(p) p Is item).FirstOrDefault
                'If selectedRow IsNot Nothing Then
                '    selectedRow.Delete(False)
                'End If
            Next
        End If

        For Each item In grdReport.Selected.Rows
            item.Selected = False
        Next

        LoadReportGrid()
    End Sub

    Private Sub grdReport_DragDrop(sender As Object, e As DragEventArgs) Handles grdReport.DragDrop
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

    Private Sub grdPerm_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdPerm.AfterSelectChange
        'For Each item In grdReport.Selected.Rows
        '    item.Selected = False
        'Next
    End Sub

    Private Sub grdReport_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdReport.AfterSelectChange
        'For Each item In grdPerm.Selected.Rows
        '    item.Selected = False
        'Next
    End Sub

    Private Sub grdReport_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdReport.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdEmp_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdEmp.AfterSelectChange
        Dim svrDate = Factory.ServerDateTime
        If grdEmp.ActiveRow IsNot Nothing Then
            Dim empObj As empp010 = grdEmp.ActiveRow.Tag
            Dim emp_id As String = empObj.emp_id
            current_emp_id = emp_id
            dsPerm.Rows.Clear()
            dsReports.Rows.Clear()
            If empObj.HasPermission("系統管理員") Then
                Dim qryOld = PermList.Where(Function(p) p.emp_id = emp_id).ToList
                For Each item In qryOld
                    PermList.Remove(item)
                Next

                Dim permLst As New List(Of report_permission)
                For i As Integer = 0 To RptList.Count - 1
                    permLst.Add(New report_permission With {.pkey = Guid.NewGuid, .key_name = RptList(i).code, .emp_id = emp_id, .create_id = CurrentUser.instance.LoginInfo.emp_id, .create_date = svrDate})
                Next
                PermList.AddRange(permLst)
                dsPerm.Rows.SetCount(permLst.Count)
                For i As Integer = 0 To permLst.Count - 1
                    Dim gr = grdPerm.Rows(i)
                    Dim dr As UltraDataRow = gr.ListObject
                    gr.Tag = permLst(i)
                    dr.Tag = permLst(i)
                    gr.Cells("report_name").Value = permLst(i).key_name
                    gr.Update()
                Next
            Else
                Dim lst = PermList.Where(Function(p) p.emp_id = emp_id AndAlso RptList.Where(Function(pp) pp.code = p.key_name).Any).ToList
                dsPerm.Rows.SetCount(lst.Count)
                For i As Integer = 0 To lst.Count - 1
                    Dim gr = grdPerm.Rows(i)
                    Dim dr As UltraDataRow = gr.ListObject
                    gr.Tag = lst(i)
                    dr.Tag = lst(i)
                    gr.Cells("report_name").Value = lst(i).key_name
                    gr.Update()
                Next

                Dim qryRpt = RptList.Where(Function(p) Not lst.Where(Function(pp) pp.key_name = p.code).Any).ToList
                dsReports.Rows.Clear()
                dsReports.Rows.SetCount(qryRpt.Count)
                For i As Integer = 0 To qryRpt.Count - 1
                    Dim gr = grdReport.Rows(i)
                    Dim dr As UltraDataRow = gr.ListObject
                    gr.Tag = qryRpt(i)
                    dr.Tag = qryRpt(i)
                    gr.Cells("report_name").Value = qryRpt(i).descr

                    gr.Update()
                Next
            End If
            'Dim permList As List(Of report_permission) = RptFactory.instance.Get報表檢視權限(emp_id)

        End If
    End Sub
End Class