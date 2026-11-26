Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource
Imports System.ComponentModel

Public Class frmInvRetrieving
    Const app_code As String = "InvClaim"

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuConfirm"
                UltraGrid1.UpdateMode = UpdateMode.OnCellChangeOrLostFocus
                Dim intEmptyRealStock As Integer = 0
                For Each dr As UltraGridRow In UltraGrid1.Rows
                    If dr.GetCellValue("real_stock") Is DBNull.Value Then
                        intEmptyRealStock += 1
                    End If
                Next

                If intEmptyRealStock > 0 Then
                    MessageBox.Show(String.Format("共 {0} 尚未設定實際庫存", intEmptyRealStock.ToString()), "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If


                Dim invList As New List(Of inv_closed)
                Dim invObj As inv_closed
                Dim pkey As Guid = Guid.NewGuid

                Dim rs As ReturnStatus = InvFactory.CreateClosedDate(pkey)
                If rs.IsSuccess Then
                    Dim closed_date As String = rs.message
                    For Each item As UltraGridRow In UltraGrid1.Rows
                        invObj = New inv_closed
                        With invObj
                            .pkey = item.GetCellValue("pkey")
                            .pkey_closed_date = pkey
                            .prod_no = item.GetCellValue("prod_no")
                            .prod_name = item.GetCellValue("prod_name")
                            .prod_spec = item.GetCellValue("prod_spec")
                            .prod_unit = item.GetCellValue("prod_unit")
                            .qty_closed = item.GetCellValue("qty_closed")
                            .qty_add = item.GetCellValue("qty_add")
                            .qty_remove = item.GetCellValue("qty_remove")
                            .pkey_cat = item.GetCellValue("pkey_cat")
                            '.bias = item.GetCellValue("real_stock") - item.GetCellValue("in_stock")
                            .bias = item.GetCellValue("bias")
                            .real_stock = item.GetCellValue("real_stock")
                        End With
                        invList.Add(invObj)
                    Next

                    rs = InvFactory.InsertInv_Closed(invList)
                    If rs.IsSuccess Then
                        Factory.ShowBalloonTip("盤點結算確認")
                        'Dim lst As List(Of LookupString) = cbxCloseDate.DataSource
                        'lst.Add(New LookupString With {.descr = closed_date, .code = pkey})
                        InitLoad()
                    Else
                        InvFactory.DeleteClosedDate(pkey)
                        Factory.ShowBalloonTip("新增盤點明細失敗", "新增失敗")
                    End If
                Else
                    Factory.ShowBalloonTip("新增盤點日期失敗", "新增失敗")
                End If
        End Select
    End Sub

    Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        LoadData()
    End Sub

    Sub InitLoad()
        '取得分類清單
        Dim qryCat = SupFactory.GetProdSubCategories

        Dim lookupObj As New List(Of LookupString)
        For Each item In qryCat
            lookupObj.Add(New LookupString() With {.code = item.pkey_sub_cat, .descr = item.prod_sub_cat})
        Next
        lookupObj.Insert(0, New LookupString() With {.descr = "全部", .code = Guid.Empty})
        cbxCat.DataSource = lookupObj
        cbxCat.DisplayMember = "descr"
        cbxCat.ValueMember = "code"
        cbxCat.SelectedIndex = 0

        'invObj = InvFactory.GetInvRetrieving
        'LoadData()
    End Sub


    'Private _invObj As List(Of sp_get_inv_retrievingResult)
    'Public Property invObj() As List(Of sp_get_inv_retrievingResult)
    '    Get
    '        Return _invObj
    '    End Get
    '    Set(ByVal value As List(Of sp_get_inv_retrievingResult))
    '        _invObj = value
    '    End Set
    'End Property

    Private _invObj As List(Of sp_get_inv_list_v1Result)
    Public Property invObj() As List(Of sp_get_inv_list_v1Result)
        Get
            Return _invObj
        End Get
        Set(ByVal value As List(Of sp_get_inv_list_v1Result))
            _invObj = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub LoadData()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            'If invObj Is Nothing Then
            bwLoad.RunWorkerAsync()

        End If

        'End If
        'Dim intInStock As Integer = 0, intBias As Integer = 0, intRealStock As Int32 = 0
        'For Each dr As UltraGridRow In UltraGrid1.Rows
        'intInStock = dr.GetCellValue("qty_closed") + dr.GetCellValue("qty_add") - dr.GetCellValue("qty_remove")
        'If dr.GetCellValue("bias") Is DBNull.Value Then
        '    intBias = 0
        'Else
        '    intBias = dr.GetCellValue("bias")
        'End If
        'intRealStock = intInStock + intBias

        'For Each c In dr.Cells
        '    If c.Column.Key = "real_stock" Then
        '        If value = Guid.Empty Then
        '            c.TabStop = Infragistics.Win.DefaultableBoolean.True
        '            c.SetValue(DBNull.Value, True)
        '            c.Activation = Activation.AllowEdit
        '            c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
        '        Else
        '            c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
        '            c.Activation = Activation.NoEdit
        '            c.TabStop = Infragistics.Win.DefaultableBoolean.False
        '        End If
        '    Else
        '        c.TabStop = Infragistics.Win.DefaultableBoolean.False
        '    End If
        'Next
        'Next
    End Sub

    Private Sub cbxCat_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCat.ValueChanged

    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        ReloadGrid()
    End Sub

    Private Sub txtProdName_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProdName.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnFind.PerformClick()
        End If
    End Sub

    Private Sub txtProdSpec_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtProdSpec.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnFind.PerformClick()
        End If
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty_add", "qty_remove", "qty_shared"
                If e.Cell.Value <= 0 Then
                    e.Cell.Activation = Activation.Disabled
                Else
                    e.Cell.Activation = Activation.ActivateOnly
                End If
        End Select

    End Sub

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles UltraGrid1.ClickCellButton
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        Dim prod_no As String = e.Cell.Row.GetCellValue("prod_no")
        Select Case e.Cell.Column.Key
            Case "qty_add"
                Dim frm As New frmReceivingDetail
                frm.grow = e.Cell.Row
                frm.closed_year = DateTime.Today.Year
                frm.closed_month = DateTime.Today.Month
                frm.ShowDialog(Me)
            Case "qty_remove"
                Dim frm As New frmClaimDetail
                AddHandler frm.OnRowsDeleted, Sub()
                                                  LoadData()
                                              End Sub
                frm.grow = e.Cell.Row
                frm.closed_year = DateTime.Today.Year
                frm.closed_month = DateTime.Today.Month
                frm.ShowDialog(Me)
            Case "qty_shared"
                Dim frm As New frmSharedDetail
                frm.grow = e.Cell.Row
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    e.Cell.Row.Cells("qty_shared").Value = frm.newQty
                End If
                frm.Dispose()
            Case "btnClaim"
                Dim frm As New frmClaimBox
                frm.gRow = e.Cell.Row
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    Dim inv = InvFactory.GetInvRetrieving(prod_no)
                    If inv.Count > 0 Then
                        'e.Cell.Row.Tag = inv(0)
                        UltraDataSource1.Rows(e.Cell.Row.Index).Tag = inv(0)
                        With e.Cell.Row
                            e.Cell.Row.Cells("qty_remove").Value = inv(0).qty_remove
                            e.Cell.Row.Cells("qty_shared").Value = inv(0).qty_shared
                        End With
                    End If
                End If
                frm.Dispose()
        End Select
    End Sub

    Private Sub UltraCalcManager1_CalculationsCompleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles UltraCalcManager1.CalculationsCompleted
        For Each item As UltraGridRow In UltraGrid1.Rows
            If item.GetCellValue("in_stock") <= 0 Then
                item.Cells("btnClaim").Activation = Activation.Disabled
            Else
                item.Cells("btnClaim").Activation = Activation.AllowEdit
            End If
            If item.GetCellValue("qty_add") <= 0 Then
                item.Cells("qty_add").Activation = Activation.Disabled
            Else
                item.Cells("qty_add").Activation = Activation.AllowEdit
            End If
            If item.GetCellValue("qty_remove") <= 0 Then
                item.Cells("qty_remove").Activation = Activation.Disabled
            Else
                item.Cells("qty_remove").Activation = Activation.AllowEdit
            End If
            If item.GetCellValue("qty_shared") Is DBNull.Value Then
                item.Cells("qty_shared").Value = 0
            End If
            If item.GetCellValue("qty_shared") <= 0 Then
                item.Cells("qty_shared").Activation = Activation.Disabled
            Else
                item.Cells("qty_shared").Activation = Activation.AllowEdit
            End If
        Next
    End Sub


    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        'invObj = InvFactory.GetInvRetrieving
        Dim svrdate = Factory.ServerDateTime
        invObj = InvFactory.GetInvList_v1(svrdate.Year, svrdate.Month)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadDataBackToMain()
                    End Sub)
    End Sub

    Sub ReloadGrid()
        Dim prodName As String = txtProdName.Text
        Dim prodSpec As String = txtProdSpec.Text

        Dim pkey As Guid = cbxCat.Value
        Dim qry = invObj.Where(Function(p) (pkey = Guid.Empty OrElse (p.pkey_sub_cat.HasValue AndAlso p.pkey_sub_cat = pkey)) _
                                   AndAlso (String.IsNullOrEmpty(prodName) OrElse p.prod_name.Contains(prodName)) _
                                   AndAlso (String.IsNullOrEmpty(prodSpec) OrElse p.prod_spec.Contains(prodSpec))).ToList


        UltraDataSource1.Rows.Clear()
        UltraDataSource1.Rows.SetCount(qry.Count)
        For i As Integer = 0 To qry.Count - 1
            Dim gr = UltraGrid1.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = qry(i)
            dr.Tag = qry(i)
            With dr
                .SetCellValue("pkey", qry(i).pkey)
                .SetCellValue("pkey_closed_date", qry(i).pkey_closed_date)
                .SetCellValue("prod_no", qry(i).prod_no)
                .SetCellValue("prod_name", qry(i).prod_name)
                .SetCellValue("prod_spec", qry(i).prod_spec)
                .SetCellValue("prod_unit", qry(i).prod_unit)
                .SetCellValue("qty_closed", qry(i).qty_closed)
                .SetCellValue("qty_add", qry(i).qty_add)
                .SetCellValue("qty_remove", qry(i).qty_remove)
                .SetCellValue("prod_cat", qry(i).prod_cat)
                .SetCellValue("pkey_cat", qry(i).pkey_cat)
                .SetCellValue("qty_shared", qry(i).qty_shared)
                '.SetCellValue("sale_price", qry(i).sale_price)
                '.SetCellValue("img_id", qry(i).img_id)

                '.SetCellValue("price_staff", qry(i).price_staff)
                '.SetCellValue("price_non", qry(i).price_non)
                '.SetCellValue("comment", qry(i).comment)
                '.SetCellValue("Root_Cat", qry(i).Root_Cat)
                .SetCellValue("Sub_Cat", qry(i).prod_sub_cat)
            End With

        Next
    End Sub
    Sub LoadDataBackToMain()
        Try
            If invObj Is Nothing Then
                Exit Sub
            End If

            ReloadGrid()

        Catch ex As Exception
        Finally
            pb.Hide()
        End Try
    End Sub

    Private Sub frmInvRetrieving_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        bwLoad = Nothing
        pb.Hide()
    End Sub
End Class