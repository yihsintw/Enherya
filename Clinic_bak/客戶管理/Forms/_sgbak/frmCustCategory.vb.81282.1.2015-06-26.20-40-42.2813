Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid

Public Class frmCustCategory
    Const app_code As String = "CustCat"
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "mnuAdd"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
                    Exit Sub
                End If

                Dim dr = UltraGrid1.Rows.Band.AddNew()
                dr.Cells("cat_code").Activation = Activation.AllowEdit
                dr.Cells("is_num_gen").Value = False
                Dim Items = (From p In UltraGrid1.Rows Where p.GetCellValue("item") IsNot DBNull.Value Select maxNum = p.GetCellValue("item")).ToList
                dr.Cells("item").Value = Items.Max + 1
                dr.Cells("cat_code").Activated = True
                tblNumGen.Visible = False
            Case "mnuSave"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
                    Exit Sub
                End If

                UpdateCategory()
                DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuDelete"
                If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
                    Exit Sub
                End If

                If UltraGrid1.ActiveRow IsNot Nothing Then
                    If (UltraGrid1.ActiveRow.GetCellValue("cat_code") & "") = "CUS" Then
                        MessageBox.Show("此為系統預設客戶代碼,,無法移除", "系統警告")
                        Exit Sub
                    End If
                    UltraGrid1.ActiveRow.Delete()
                End If
        End Select
    End Sub

    Sub UpdateCategory()
        UltraGrid1.Update()
        If UltraGrid1.Rows.Where(Function(p) String.IsNullOrEmpty(p.GetCellValue("cat_code") & "") _
                                            OrElse String.IsNullOrEmpty(p.GetCellValue("cust_cat_name") & "")).FirstOrDefault IsNot Nothing Then
            MessageBox.Show("代碼或名稱不可空白", "系統警告")
            Exit Sub
        End If
        Dim catItems As New List(Of customer_category)
        Dim catObj As customer_category
        For Each item As UltraGridRow In UltraGrid1.Rows
            catObj = New customer_category
            catObj.cat_code = item.GetCellValue("cat_code")
            catObj.cust_cat_name = item.GetCellValue("cust_cat_name")
            catObj.item = item.GetCellValue("item")
            catObj.is_num_gen = item.GetCellValue("is_num_gen")
            catObj.next_num = IIf(item.GetCellValue("next_num") Is DBNull.Value, 1, item.GetCellValue("next_num"))
            catObj.num_length = IIf(item.GetCellValue("num_length") Is DBNull.Value, 0, item.GetCellValue("num_length"))
            If catObj.is_num_gen = True Then
                If catObj.next_num = Nothing OrElse catObj.num_length = Nothing Then
                    MessageBox.Show("自動編號碼或編號長度不可空白", "系統警告")
                    Exit For
                End If
            End If
            
            catObj.prefix = item.GetCellValue("prefix") & ""
            Try
                catObj.num_format = catObj.prefix & "".PadLeft(catObj.num_length - catObj.prefix.Length, "0")
            Catch ex As Exception
                MessageBox.Show(ex.Message, "系統錯誤")
                Exit Sub
            End Try
            catItems.Add(catObj)
        Next
        CustFactory.instance.UpdateCategory(catItems)
    End Sub

    Private Sub frmCustCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim qry = CustFactory.instance.GetCustCategories
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            UltraGrid1.Rows(i).Tag = qry(i)
            With UltraGrid1.Rows(i)
                .Cells("cat_code").Value = qry(i).cat_code
                .Cells("cat_code").Activation = Activation.NoEdit
                .Cells("cust_cat_name").Value = qry(i).cust_cat_name
                .Cells("item").Value = qry(i).item
                .Cells("is_num_gen").Value = qry(i).is_num_gen
                .Cells("next_num").Value = qry(i).next_num
                .Cells("num_format").Value = qry(i).num_format
                .Cells("num_length").Value = qry(i).num_length
                .Cells("prefix").Value = qry(i).prefix
            End With
        Next
    End Sub

    Private Sub UltraGrid1_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraGrid1.AfterRowActivate
        If UltraGrid1.ActiveRow IsNot Nothing Then
            If Not UltraGrid1.ActiveRow.IsAddRow Then
                Dim cat_code As String = UltraGrid1.ActiveRow.GetCellValue("cat_code")
                If UltraGrid1.ActiveRow.GetCellValue("is_num_gen") Then
                    If Not String.IsNullOrEmpty(cat_code) Then
                        txtPrefix.Text = UltraGrid1.ActiveRow.GetCellValue("prefix")
                        txtNextNum.Text = UltraGrid1.ActiveRow.GetCellValue("next_num")
                        txtLength.Text = UltraGrid1.ActiveRow.GetCellValue("num_length")
                    End If
                    tblNumGen.Visible = True
                Else
                    tblNumGen.Visible = False
                End If
            End If
        Else
            tblNumGen.Visible = False
        End If
    End Sub

    Private Sub UltraGrid1_AfterRowInsert(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.RowEventArgs) Handles UltraGrid1.AfterRowInsert
        e.Row.Cells("prefix").Value = String.Empty
        txtPrefix.Text = e.Row.GetCellValue("prefix")
        e.Row.Cells("next_num").Value = 1
        txtNextNum.Text = e.Row.GetCellValue("next_num")
        e.Row.Cells("num_length").Value = 5
        txtLength.Text = e.Row.GetCellValue("num_length")
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            e.Cancel = True
            Exit Sub
        End If
        If MessageBox.Show("確定要移除此筆資料?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub UltraGrid1_BeforeRowUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CancelableRowEventArgs) Handles UltraGrid1.BeforeRowUpdate
        If Trim(e.Row.GetCellValue("cat_code") & "") = "" Then
            e.Cancel = True
        Else
            e.Row.Cells("cat_code").Activation = Activation.NoEdit
        End If
    End Sub

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "btnNumGen"
                If Not e.Cell.Row.IsAddRow AndAlso e.Cell.Row.GetCellValue("cat_code") = "CUS" Then
                    MessageBox.Show("此為系統預設自動編號,無法關閉", "系統警告")
                    Exit Sub
                Else
                    e.Cell.Row.Cells("is_num_gen").Value = Not e.Cell.Row.Cells("is_num_gen").Value
                    If e.Cell.Row.Cells("is_num_gen").Value Then
                        txtPrefix.Text = e.Cell.Row.GetCellValue("prefix")
                        txtNextNum.Text = e.Cell.Row.GetCellValue("next_num")
                        txtLength.Text = e.Cell.Row.GetCellValue("num_length")

                        tblNumGen.Visible = True
                    Else
                        tblNumGen.Visible = False
                    End If
                End If

        End Select
    End Sub

    Private Sub txtPrefix_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPrefix.TextChanged
        If UltraGrid1.ActiveRow IsNot Nothing Then
            UltraGrid1.ActiveRow.Cells("prefix").Value = txtPrefix.Text
            If UltraGrid1.ActiveRow.Tag IsNot Nothing Then
                CType(UltraGrid1.ActiveRow.Tag, customer_category).prefix = txtPrefix.Text
            End If
        End If
    End Sub

    Private Sub txtLength_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLength.TextChanged
        If UltraGrid1.ActiveRow IsNot Nothing Then
            Dim intLength As Integer
            If Not Integer.TryParse(txtLength.Text, intLength) Then
                If String.IsNullOrEmpty(txtLength.Text & "") Then
                    MessageBox.Show("自動編號長度不可空白", "系統警告")
                Else
                    MessageBox.Show("自動編號長度必須為數字", "系統警告")
                End If
                txtLength.SelectAll()
                Exit Sub
            End If
            UltraGrid1.ActiveRow.Cells("num_length").Value = txtLength.Text
            If UltraGrid1.ActiveRow.Tag IsNot Nothing Then
                CType(UltraGrid1.ActiveRow.Tag, customer_category).num_length = txtLength.Text
            End If
        End If
    End Sub

    Private Sub txtNextNum_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNextNum.TextChanged
        If UltraGrid1.ActiveRow IsNot Nothing Then
            Dim intNum As Integer
            If Not Integer.TryParse(txtNextNum.Text, intNum) Then
                If String.IsNullOrEmpty(txtLength.Text & "") Then
                    MessageBox.Show("自動編號不可空白", "系統警告")
                Else
                    MessageBox.Show("自動編號必須為數字", "系統警告")
                End If
                txtLength.SelectAll()
                Exit Sub
            End If
            UltraGrid1.ActiveRow.Cells("next_num").Value = txtNextNum.Text
            If UltraGrid1.ActiveRow.Tag IsNot Nothing Then
                CType(UltraGrid1.ActiveRow.Tag, customer_category).next_num = txtNextNum.Text
            End If
        End If
    End Sub

End Class