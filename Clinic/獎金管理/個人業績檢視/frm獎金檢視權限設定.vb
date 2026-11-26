Imports Infragistics.Win.UltraWinToolbars

Public Class frm獎金檢視權限設定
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
        PermList = CommFactory.Get獎金檢視權限
    End Sub

    Dim AuditList As New List(Of LookupString)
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

                        AuditList.Clear()
                        For Each item In EmpList
                            Dim audit_id As String = item.emp_id
                            Dim audit_name As String = item.emp_name
                            AuditList.Add(New LookupString() With {.descr = audit_name, .code = audit_id})
                        Next

                        dsAudits.Rows.SetCount(AuditList.Count)
                        For i As Integer = 0 To AuditList.Count - 1
                            Dim gr = grdAudit.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = AuditList(i)
                            dr.Tag = AuditList(i)

                            gr.Cells("audit_id").Value = AuditList(i).descr
                            gr.Cells("audit_name").Value = AuditList(i).code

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

    Private Sub grdReport_AfterRowActivate(sender As Object, e As EventArgs) Handles grdAudit.AfterRowActivate

    End Sub

    Private Sub grdReport_SelectionDrag(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles grdAudit.SelectionDrag
        grdAudit.DoDragDrop(grdAudit.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdReport_DragOver(sender As Object, e As DragEventArgs) Handles grdAudit.DragOver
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
        Dim lst = PermList.Where(Function(p) p.emp_id = current_emp_id).Select(Function(p) p.audit_emp_id).ToList
        Dim lst1 = AuditList.Where(Function(p) Not lst.Contains(p.code) AndAlso p.code <> current_emp_id).ToList
        dsAudits.Rows.Clear()
        dsAudits.Rows.SetCount(lst1.Count)
        For i As Integer = 0 To lst1.Count - 1
            Dim gr = grdAudit.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst1(i)
            dr.Tag = lst1(i)
            gr.Cells("audit_name").Value = lst1(i).descr
            gr.Cells("audit_id").Value = lst1(i).code
            gr.Update()
        Next
    End Sub

    Private Sub grdPerm_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdPerm.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        Dim empObj As empp010 = grdEmp.ActiveRow.Tag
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
        If selRows.Count > 0 Then
            For Each item As UltraGridRow In selRows
                Dim obj = CType(item.Tag, LookupString)
                Dim audit_id As String = obj.code
                Dim audit_name As String = obj.descr
                Dim newObj As New comm_permission With {.pkey = Guid.NewGuid, .audit_emp_id = audit_id, .audit_emp_name = audit_name, .emp_id = current_emp_id, .create_id = CurrentUser.instance.LoginInfo.emp_id, .create_date = DateTime.Now}
                PermList.Add(newObj)
                Dim gr = grdPerm.Rows.Band.AddNew()
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = newObj
                dr.Tag = newObj

                gr.Cells("audit_name").Value = audit_name
                gr.Update()
            Next
        End If

        For Each item In grdAudit.Selected.Rows
            item.Selected = False
        Next

        LoadReportGrid()
    End Sub

    Private Sub grdReport_DragDrop(sender As Object, e As DragEventArgs) Handles grdAudit.DragDrop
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

    Private Sub grdReport_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdAudit.AfterSelectChange
        'For Each item In grdPerm.Selected.Rows
        '    item.Selected = False
        'Next
    End Sub

    Private Sub grdReport_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdAudit.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdEmp_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdEmp.AfterRowsDeleted

    End Sub

    Private Sub grdEmp_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdEmp.AfterSelectChange
        If grdEmp.ActiveRow IsNot Nothing Then
            Dim empObj As empp010 = grdEmp.ActiveRow.Tag
            Dim emp_id As String = empObj.emp_id
            current_emp_id = emp_id
            dsPerm.Rows.Clear()
            dsAudits.Rows.Clear()

            Dim lst As New List(Of comm_permission)
            lst = PermList.Where(Function(p) p.emp_id = emp_id).ToList
            Dim qryRpt = AuditList.Where(Function(p) Not lst.Where(Function(pp) pp.audit_emp_id = p.code).Any AndAlso p.code <> emp_id).ToList
            If empObj.HasPermission("系統管理員") Then
                For Each em In qryRpt
                    Dim perm As New comm_permission
                    perm.pkey = Guid.NewGuid
                    perm.emp_id = emp_id
                    perm.audit_emp_id = em.code
                    perm.audit_emp_name = em.descr
                    perm.create_date = DateTime.Now
                    perm.create_id = CurrentUser.instance.LoginInfo.emp_id
                    'lst.Add(perm)
                    PermList.Add(perm)
                Next
            End If
            lst = PermList.Where(Function(p) p.emp_id = emp_id).ToList

            dsPerm.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                Dim gr = grdPerm.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = lst(i)
                dr.Tag = lst(i)
                gr.Cells("audit_name").Value = lst(i).audit_emp_name
                gr.Update()
            Next

            qryRpt = AuditList.Where(Function(p) Not lst.Where(Function(pp) pp.audit_emp_id = p.code).Any AndAlso p.code <> emp_id).ToList
            dsAudits.Rows.Clear()
            dsAudits.Rows.SetCount(qryRpt.Count)
            For i As Integer = 0 To qryRpt.Count - 1
                Dim gr = grdAudit.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = qryRpt(i)
                dr.Tag = qryRpt(i)
                gr.Cells("audit_name").Value = qryRpt(i).descr
                gr.Cells("audit_id").Value = qryRpt(i).code

                gr.Update()
            Next

            'If empObj.HasPermission("系統管理員") Then
            '    Dim qryOld = PermList.Where(Function(p) p.emp_id = emp_id).ToList
            '    For Each item In qryOld
            '        PermList.Remove(item)
            '    Next

            '    Dim permLst As New List(Of comm_permission)
            '    For i As Integer = 0 To AuditList.Count - 1
            '        permLst.Add(New comm_permission With {.pkey = Guid.NewGuid, .audit_emp_id = AuditList(i).code, .audit_emp_name = AuditList(i).descr, .emp_id = emp_id, .create_id = CurrentUser.instance.LoginInfo.emp_id, .create_date = DateTime.Now})
            '    Next
            '    PermList.AddRange(permLst)
            '    dsPerm.Rows.SetCount(permLst.Count)
            '    For i As Integer = 0 To permLst.Count - 1
            '        Dim gr = grdPerm.Rows(i)
            '        Dim dr As UltraDataRow = gr.ListObject
            '        gr.Tag = permLst(i)
            '        dr.Tag = permLst(i)
            '        gr.Cells("audit_name").Value = permLst(i).audit_emp_name
            '        gr.Update()
            '    Next
            'Else
            '    Dim lst = PermList.Where(Function(p) p.emp_id = emp_id AndAlso AuditList.Where(Function(pp) pp.code = p.audit_emp_id).Any).ToList
            '    dsPerm.Rows.SetCount(lst.Count)
            '    For i As Integer = 0 To lst.Count - 1
            '        Dim gr = grdPerm.Rows(i)
            '        Dim dr As UltraDataRow = gr.ListObject
            '        gr.Tag = lst(i)
            '        dr.Tag = lst(i)
            '        gr.Cells("audit_name").Value = lst(i).audit_emp_id
            '        gr.Update()
            '    Next

            '    Dim qryRpt = AuditList.Where(Function(p) Not lst.Where(Function(pp) pp.audit_emp_id = p.code).Any).ToList
            '    dsAudits.Rows.Clear()
            '    dsAudits.Rows.SetCount(qryRpt.Count)
            '    For i As Integer = 0 To qryRpt.Count - 1
            '        Dim gr = grdAudit.Rows(i)
            '        Dim dr As UltraDataRow = gr.ListObject
            '        gr.Tag = qryRpt(i)
            '        dr.Tag = qryRpt(i)
            '        gr.Cells("audit_name").Value = AuditList(i).descr
            '        gr.Cells("audit_id").Value = AuditList(i).code

            '        gr.Update()
            '    Next
            'End If

        End If
    End Sub
End Class