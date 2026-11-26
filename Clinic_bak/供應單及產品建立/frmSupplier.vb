Imports BeautyBase
Public Class frmSupplier
    Const app_code As String = "Sup"
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuAdd"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                    Exit Sub
                End If

                Dim frm As New frmSup_Detail
                AddHandler frm.FormClosed, AddressOf OnSupDetailClosed

                frm.formMode = frmSup_Detail.enuFormMode.create
                frm.Show(My.Forms.main)
            Case "mnuModify"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                If UltraGrid1.Selected.Rows.Count > 0 AndAlso UltraGrid1.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    Dim sup_no As String = UltraGrid1.Selected.Rows(0).Cells("sup_no").Value
                    Dim supObj As BeautyDAL.sup010 = UltraDataSource1.Rows(UltraGrid1.Selected.Rows(0).Index).Tag
                    'Dim supObj As BeautyDAL.sup010 = BeautyBase.SupFactory.GetSupplier(sup_no)
                    If supObj IsNot Nothing Then
                        Dim frm As New frmSup_Detail(supObj)
                        AddHandler frm.FormClosed, AddressOf OnSupDetailClosed

                        frm.formMode = frmSup_Detail.enuFormMode.modfiy
                        frm.Show(My.Forms.main)
                    End If
                End If
            Case "mnuDelete"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
                    Exit Sub
                End If

                If UltraGrid1.Selected.Rows.Count > 0 AndAlso UltraGrid1.Selected.Rows(0).Band.ParentBand Is Nothing Then
                    If MessageBox.Show(String.Format("確定刪除此筆廠商 [{0}] 資料 ??", UltraGrid1.Selected.Rows(0).Cells("company_name").Value), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                        Dim sup_no As String = UltraGrid1.Selected.Rows(0).Cells("sup_no").Value
                        Dim rs As BeautyBase.ReturnStatus = BeautyBase.SupFactory.DeleteSupplier(sup_no)
                        If rs.IsSuccess Then
                            'UltraGrid1.Selected.Rows(0).Delete()
                            btnFilter.PerformClick()
                            BeautyBase.Factory.ShowBalloonTip("刪除成功")
                        Else
                            BeautyBase.Factory.ShowBalloonTip(rs.message, "刪除失敗")
                        End If
                    End If
                End If
            Case "mnuClose"
                Me.Close()

        End Select
    End Sub

    Sub OnSupDetailClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        Dim frm As frmSup_Detail = sender
        Select Case frm.formMode
            Case frmSup_Detail.enuFormMode.create
                btnFilter.PerformClick()
            Case frmSup_Detail.enuFormMode.modfiy
                If frm.supObj IsNot Nothing Then
                    Dim supObj As BeautyDAL.sup010 = frm.supObj
                    For i As Integer = 0 To UltraDataSource1.Rows.Count - 1
                        If UltraDataSource1.Rows(i).GetCellValue("sup_no") = frm.supObj.sup_no Then
                            UltraDataSource1.Rows(i).Tag = supObj
                            UltraDataSource1.Rows(i).SetCellValue("sup_no", supObj.sup_no)
                            UltraDataSource1.Rows(i).SetCellValue("company_name", supObj.company_name)
                            UltraDataSource1.Rows(i).SetCellValue("company_type", supObj.company_type)
                            UltraDataSource1.Rows(i).SetCellValue("zip_code", supObj.zip_code)
                            UltraDataSource1.Rows(i).SetCellValue("address", supObj.address)

                            supObj.phone1Full = (supObj.phone1 & "") & IIf(Trim(supObj.phone1_ext & "") = "", "", " x" & Trim(supObj.phone1_ext & ""))
                            supObj.phone2Full = (supObj.phone2 & "") & IIf(Trim(supObj.phone2_ext & "") = "", "", " x" & Trim(supObj.phone2_ext & ""))
                            supObj.contactPhoneWorkFull = (supObj.contact_phone_work & "") & IIf(Trim(supObj.contact_phone_work_ext & "") = "", "", " x" & Trim(supObj.contact_phone_work_ext & ""))

                            UltraDataSource1.Rows(i).SetCellValue("phone1", supObj.phone1Full)
                            UltraDataSource1.Rows(i).SetCellValue("phone2", supObj.phone2Full)
                            UltraDataSource1.Rows(i).SetCellValue("phone_fax", supObj.phone_fax)
                            UltraDataSource1.Rows(i).SetCellValue("comment", supObj.comment)

                            With UltraDataSource1.Rows(i).GetChildRows("detail")(0)
                                .SetCellValue("contact", supObj.contact)
                                .SetCellValue("contact_email", supObj.contact_email)
                                .SetCellValue("contact_phone_mobile", supObj.contact_phone_mobile)
                                .SetCellValue("contact_phone_work", supObj.contactPhoneWorkFull)
                            End With
                            Exit For
                        End If
                    Next
                End If

        End Select
    End Sub

    Private Sub btnFilter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim strName As String = Trim(txtSupName.Value & "")
        Dim qry = BeautyBase.SupFactory.GetSuppliers(strName)
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            UltraDataSource1.Rows(i).Tag = qry(i)
            UltraDataSource1.Rows(i).SetCellValue("sup_no", qry(i).sup_no)
            UltraDataSource1.Rows(i).SetCellValue("company_name", qry(i).company_name)
            UltraDataSource1.Rows(i).SetCellValue("company_type", qry(i).company_type)
            UltraDataSource1.Rows(i).SetCellValue("zip_code", qry(i).zip_code)
            UltraDataSource1.Rows(i).SetCellValue("address", qry(i).address)
            UltraDataSource1.Rows(i).SetCellValue("phone1", qry(i).phone1Full)
            UltraDataSource1.Rows(i).SetCellValue("phone2", qry(i).phone2Full)
            UltraDataSource1.Rows(i).SetCellValue("phone_fax", qry(i).phone_fax)
            UltraDataSource1.Rows(i).SetCellValue("comment", qry(i).comment)


            UltraDataSource1.Rows(i).GetChildRows("detail").SetCount(1)
            With UltraDataSource1.Rows(i).GetChildRows("detail")(0)
                .SetCellValue("contact", qry(i).contact)
                .SetCellValue("contact_email", qry(i).contact_email)
                .SetCellValue("contact_phone_mobile", qry(i).contact_phone_mobile)
                .SetCellValue("contact_phone_work", qry(i).contactPhoneWorkFull)
            End With
        Next

        If qry.Count > 0 Then
            UltraGrid1.Rows(0).Cells(0).Selected = True
        End If
    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
        If e.Row.Band.ParentBand Is Nothing Then
            If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                Exit Sub
            End If

            Dim sup_no As String = e.Row.Cells("sup_no").Value
            Dim supObj As BeautyDAL.sup010 = BeautyBase.SupFactory.GetSupplier(sup_no)
            If supObj IsNot Nothing Then
                Dim frm As New frmSup_Detail(supObj)
                AddHandler frm.FormClosed, AddressOf OnSupDetailClosed

                frm.formMode = frmSup_Detail.enuFormMode.modfiy
                frm.Show(My.Forms.main)
            End If
        End If
    End Sub

    Private Sub frmSupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnFilter.PerformClick()
    End Sub

    Private Sub UltraGrid1_BeforeRowExpanded(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowExpanded
        Dim obj As BeautyDAL.sup010 = UltraDataSource1.Rows(e.Row.Index).Tag

        Dim sup_no As String = e.Row.Cells("sup_no").Value
        UltraDataSource1.Rows(e.Row.Index).GetChildRows("detail").SetCount(1)
        With UltraDataSource1.Rows(e.Row.Index).GetChildRows("detail")(0)
            .SetCellValue("contact", obj.contact)
            .SetCellValue("contact_email", obj.contact_email)
            .SetCellValue("contact_phone_mobile", obj.contact_phone_mobile)
            .SetCellValue("contact_phone_work", obj.contact_phone_work)
        End With

    End Sub

    Private Sub UltraGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraGrid1.Click

    End Sub

    Private Sub UltraGrid1_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles UltraGrid1.ClickCell
        If e.Cell.Row.Band.ParentBand Is Nothing Then
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Enabled = True
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuModify").SharedProps.Enabled = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            Exit Sub
        End If
        e.Cancel = True
    End Sub
End Class