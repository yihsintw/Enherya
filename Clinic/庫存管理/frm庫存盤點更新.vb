Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinToolbars
Imports System.ComponentModel

Public Class frm庫存盤點更新
    Const app_code As String = "InvAudit"

    Private pkey_closed_date As Nullable(Of Guid)

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "電腦月結"
                If Not bwGenPrevCompClose.IsBusy Then
                    pb.ShowLoadingBar(String.Format("重新整理 {0}月電腦月結", PrevMonProperty))
                    bwGenPrevCompClose.RunWorkerAsync()
                End If
            Case "變更盤點庫存"
                Dim YrMon As String = cboYrMon.Value
                Dim intYr As Integer = YrMon.Substring(0, 4)
                Dim intMon As Integer = YrMon.Substring(4, 2)
                grdList.PerformAction(UltraGridAction.ExitEditMode)

                Dim isEditable As Boolean = False
                Dim UpdateInv As Boolean?
                If UltraToolbarsManager1.Tools("變更盤點庫存").Tag Is Nothing _
                    OrElse UltraToolbarsManager1.Tools("變更盤點庫存").Tag = "C" Then
                    UltraToolbarsManager1.Tools("變更盤點庫存").Tag = "S"
                    CType(UltraToolbarsManager1.Tools("變更盤點庫存"), ButtonTool).SharedProps.Caption = "再次確認庫存"
                    CType(UltraToolbarsManager1.Tools("變更盤點庫存"), ButtonTool).SharedProps.AppearancesSmall.Appearance.Image = My.Resources.Save
                    isEditable = True
                Else
                    If MessageBox.Show(String.Format("確定變更 {0}年{1}月 盤點庫存?", intYr, intMon), "更新盤點庫存警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                        UpdateInv = True
                    Else
                        UpdateInv = False
                    End If

                    UltraToolbarsManager1.Tools("變更盤點庫存").Tag = "C"
                    CType(UltraToolbarsManager1.Tools("變更盤點庫存"), ButtonTool).SharedProps.Caption = "修改盤點庫存"
                    CType(UltraToolbarsManager1.Tools("變更盤點庫存"), ButtonTool).SharedProps.AppearancesSmall.Appearance.Image = My.Resources.database_arrow_up_icon
                    isEditable = False
                End If

                If UpdateInv Then
                    Dim rs = InvFactory.instance.update變更盤點庫存(intYr, intMon, InvList)
                    If rs.IsSuccess Then
                        Factory.ShowBalloonTip("變更盤點庫存成功")
                    Else
                        MessageBox.Show(rs.message, "變更失敗", MessageBoxButtons.OK)
                    End If
                Else
                    If UpdateInv.HasValue AndAlso UpdateInv = False Then
                        bwLoad.RunWorkerAsync()
                        Exit Sub
                    End If
                End If

                For Each dr As UltraGridRow In grdList.Rows
                    For Each c In dr.Cells
                        If c.Column.Key = "real_stock" Then
                            If isEditable Then
                                c.TabStop = Infragistics.Win.DefaultableBoolean.True
                                c.Activation = Activation.AllowEdit
                                c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                            Else
                                c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
                                c.Activation = Activation.NoEdit
                                c.TabStop = Infragistics.Win.DefaultableBoolean.False
                            End If
                        Else
                            c.TabStop = Infragistics.Win.DefaultableBoolean.False
                        End If
                    Next
                Next
            Case "暫存盤點資料"
                Dim YrMon As String = cboYrMon.Value
                YrProperty = YrMon.Substring(0, 4)
                MonProperty = YrMon.Substring(4, 2)

                grdList.PerformAction(UltraGridAction.ExitEditMode)
                pb.ShowLoadingBar("更新資料中 ...")
                bwUpdateTempQty.RunWorkerAsync()

            Case "mnuPrint"
                'Dim pkey As Guid = cbxCloseDate.Value
                'Dim frm As New ReportViewer(pkey, ReportViewer.enuFormName.InventoryAudit)
                'frm.ShowDialog()
            Case "mnuClose"
                Me.Close()
            Case "確認庫存"
                grdList.PerformAction(UltraGridAction.ExitEditMode)

                Dim prevYr As Integer, prevMon As Integer
                Dim prevDate As Date = (New Date(YrProperty, MonProperty, 1)).AddMonths(-1)
                prevYr = prevDate.Year
                prevMon = prevDate.Month

                If Not InvFactory.instance.HasInvClosedAudit(prevYr, prevMon) Then
                    Dim prevLastDate As Date = New Date(prevYr, prevMon, 1).AddMonths(1).AddDays(-1)
                    Dim msg As String = String.Format("{0} 年 {1} 月 尚未作盤點確認", prevYr, prevMon) & vbCrLf & vbCrLf & String.Format("系統將會使用 {0}月 的電腦盤點當作 {0}月 的實際盤點" & vbCrLf & "並更新於 {1}", prevMon, prevLastDate.ToString("MM月dd日"))
                    MessageBox.Show(msg, "警告", MessageBoxButtons.OK)
                    If Not bwUpdatePreviousInventory.IsBusy Then
                        pb.ShowLoadingBar(LangTo(String.Format("更新 {0}月 份 盤點更新", prevMon)))
                        bwUpdatePreviousInventory.RunWorkerAsync(New Object() {prevYr, prevMon})
                    End If
                    Exit Sub
                End If

                Dim frm As New frmInvUpdateBeforeConfirm
                frm.InvList = InvList
                frm.Yr = YrProperty
                frm.Mon = MonProperty

                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    InitLoad()
                End If
        End Select
    End Sub

    Private Sub frm庫存盤點更新_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Private Sub frm庫存盤點更新_HelpRequested(sender As Object, hlpevent As HelpEventArgs) Handles Me.HelpRequested

    End Sub

    Private Sub frmInvAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Public YrProperty As Integer, MonProperty As Integer
    Public PrevYrProperty As Integer, PrevMonProperty As Integer

    Public ClosedDateInstance As inv_closed_date = Nothing
    Public PrevClosedDateInstance As inv_closed_date = Nothing


    Sub InitLoad()
        '取得月結日期
        Dim svrdate As Date = Factory.ServerDateTime
        Dim yrMonList As New List(Of LookupString)
        Dim yr As String, mon As String
        yr = svrdate.AddMonths(-1).Year
        mon = svrdate.AddMonths(-1).Month
        yrMonList.Add(New LookupString With {.descr = String.Format("{0} 年 {1} 月", yr, mon), .code = String.Format("{0}{1}", yr, mon.PadLeft(2, "0"))})

        yr = svrdate.Year
        mon = svrdate.Month
        yrMonList.Insert(0, New LookupString With {.descr = String.Format("{0} 年 {1} 月", yr, mon), .code = String.Format("{0}{1}", yr, mon.PadLeft(2, "0"))})

        cboYrMon.DataSource = yrMonList
        cboYrMon.DisplayMember = "descr"
        cboYrMon.ValueMember = "code"

        PrevYrProperty = svrdate.AddMonths(-1).Year
        PrevMonProperty = svrdate.AddMonths(-1).Month

        UltraToolbarsManager1.Tools("電腦月結").SharedProps.Caption = String.Format("重新整理 {0}月電腦盤點", PrevMonProperty)
        lblPrevAuditDateLabel.Text = String.Format("{0}月盤點確認:", PrevMonProperty)
        lblPrevClosedDateLabel.Text = String.Format("{0}月電腦盤點:", PrevMonProperty)

        Dim intStartDate = InvFactory.instance.GetInvUpdStartDate
        If intStartDate.HasValue Then
            Dim strMsg As String = ""
            If svrdate.Day >= intStartDate.Value Then
                cboYrMon.SelectedIndex = 0
                strMsg = ""
            Else
                cboYrMon.SelectedIndex = 1
                strMsg = String.Format(" {0} 月盤點日期開始於 {1} 日", svrdate.Month, intStartDate.Value)
            End If
            cboYrMon.Enabled = False
            UltraToolbarsManager1.Tools("lblUpdateDate").SharedProps.Caption = strMsg
        Else
            cboYrMon.SelectedIndex = 0
        End If
        'cboYrMon_SelectionChanged(cboYrMon, Nothing)

        'ClosedDateInstance = InvFactory.GetClosedDate(yr, mon)
        'If ClosedDateInstance IsNot Nothing Then
        '    pkey_closed_date = ClosedDateInstance.pkey_closed_date
        '    If Not ClosedDateInstance.audit_date.HasValue Then
        '        UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = True
        '        UltraToolbarsManager1.Tools("暫存盤點資料").SharedProps.Enabled = True
        '    Else
        '        UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = False
        '        UltraToolbarsManager1.Tools("暫存盤點資料").SharedProps.Enabled = False
        '    End If
        'Else
        '    UltraToolbarsManager1.Tools("mnuConfirm").SharedProps.Enabled = False
        'End If
        'LoadData()

        UltraToolbarsManager1.Tools("變更盤點庫存").SharedProps.Visible = False
    End Sub

    Sub LoadData(ByVal value As Guid)
        Dim qryProd = InvFactory.GetInvList(value)
        UltraDataSource1.Rows.SetCount(qryProd.Count)
        For i As Integer = 0 To qryProd.Count - 1
            UltraDataSource1.Rows(i).Tag = qryProd(i)
            With UltraDataSource1.Rows(i)
                .SetCellValue("pkey", qryProd(i).pkey)
                .SetCellValue("pkey_closed_date", qryProd(i).pkey_closed_date)
                .SetCellValue("prod_no", qryProd(i).prod_no)
                .SetCellValue("prod_name", qryProd(i).prod_name)
                .SetCellValue("prod_spec", qryProd(i).prod_spec)
                .SetCellValue("prod_unit", qryProd(i).prod_unit)
                .SetCellValue("qty_closed", qryProd(i).qty_closed)
                .SetCellValue("qty_add", qryProd(i).qty_add)
                .SetCellValue("qty_remove", qryProd(i).qty_remove)
                .SetCellValue("bias", qryProd(i).bias)
                .SetCellValue("prod_sub_cat", qryProd(i).prod_sub_cat)
                .SetCellValue("pkey_cat", qryProd(i).pkey_cat)
                .SetCellValue("real_stock", qryProd(i).real_stock)
                '.SetCellValue("qty_shared", qryProd(i).qty_shared)
                .SetCellValue("qty_public", qryProd(i).qty_public)

                .SetCellValue("sale_amount", qryProd(i).sale_amount)
                .SetCellValue("sale_qty", qryProd(i).sale_qty)

                Dim realStock As Integer = .GetCellValue("qty_closed") + .GetCellValue("qty_add") - .GetCellValue("qty_remove")
                .SetCellValue("real_stock", realStock)

                .SetCellValue("avg_price", qryProd(i).avg_price)
            End With
        Next

        Dim intInStock As Integer = 0, intBias As Integer = 0, intRealStock As Int32 = 0
        For Each dr As UltraGridRow In grdList.Rows
            intInStock = dr.GetCellValue("qty_closed") + dr.GetCellValue("qty_add") - dr.GetCellValue("qty_remove")
            If dr.GetCellValue("bias") Is DBNull.Value Then
                intBias = 0
            Else
                intBias = dr.GetCellValue("bias")
            End If
            intRealStock = intInStock + intBias
            For Each c In dr.Cells
                If c.Column.Key = "real_stock" Then
                    If value = Guid.Empty Then
                        c.TabStop = Infragistics.Win.DefaultableBoolean.True
                        c.SetValue(intRealStock, True)
                        c.Activation = Activation.AllowEdit
                        c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                    Else
                        c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
                        c.Activation = Activation.NoEdit
                        c.TabStop = Infragistics.Win.DefaultableBoolean.False
                    End If
                Else
                    c.TabStop = Infragistics.Win.DefaultableBoolean.False
                End If
            Next
        Next
    End Sub

    Private Sub cbxCloseDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    Dim loadingbar As New frmLoadingData

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        pb.ShowLoadingBar()
        bwLoad.RunWorkerAsync()
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        grdList.Rows(2).Selected = True
    End Sub

    Private Sub UltraGrid1_ClickCellButton(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.ClickCellButton
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If


        Select Case e.Cell.Column.Key
            Case "qty_add"
                Dim frm As New frmReceivingDetail
                frm.grow = e.Cell.Row
                frm.ShowDialog(Me)
            Case "qty_remove"
                Dim frm As New frmClaimDetail
                frm.grow = e.Cell.Row
                frm.ShowDialog(Me)
            Case "qty_shared"
                Dim frm As New frmSharedDetail
                frm.grow = e.Cell.Row
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    e.Cell.Row.Cells("qty_shared").Value = frm.newQty
                End If
                frm.Dispose()
        End Select
    End Sub

    Private _InvList As List(Of sp_get_inv_updatelistResult)
    Public Property InvList() As List(Of sp_get_inv_updatelistResult)
        Get
            Return _InvList
        End Get
        Set(ByVal value As List(Of sp_get_inv_updatelistResult))
            _InvList = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        ClosedDateInstance = InvFactory.GetClosedDate(YrProperty, MonProperty)
        PrevClosedDateInstance = InvFactory.GetClosedDate(PrevYrProperty, PrevMonProperty)
        InvList = InvFactory.Get庫存盤點更新清單(YrProperty, MonProperty)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If Me.InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              BacktoMain_Load()
                                          End Sub))
        Else
            BacktoMain_Load()
        End If

    End Sub

    Delegate Sub deleLoadBackToMain(ByVal sender As List(Of sp_get_inv_listResult))

    Sub BacktoMain_Load()
        Dim hasAuditDate As Boolean = False
        If grdList.DataSource Is Nothing Then
            Exit Sub
        End If

        If ClosedDateInstance IsNot Nothing Then
            If ClosedDateInstance.update_date.HasValue Then
                lblUpdateDate.Text = ClosedDateInstance.update_date.Value.ToString("yyyy/MM/dd hh:mm:ss tt")
            End If
            If ClosedDateInstance.tempsave_date.HasValue Then
                lblTempSaveDate.Text = ClosedDateInstance.tempsave_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
            End If
            If ClosedDateInstance.audit_date.HasValue Then
                lblAuditDate.Text = ClosedDateInstance.audit_date.Value.ToString("yyyy/MM/dd")
                hasAuditDate = ClosedDateInstance.audit_date.HasValue
            End If
        End If

        If PrevClosedDateInstance IsNot Nothing Then
            If PrevClosedDateInstance.closed_date.HasValue Then
                lblPrevClosedDate.Text = PrevClosedDateInstance.closed_date.Value.ToString("yyyy/MM/dd")
                UltraToolbarsManager1.Tools("電腦月結").SharedProps.Enabled = False
            Else
                UltraToolbarsManager1.Tools("電腦月結").SharedProps.Enabled = True
            End If
            If PrevClosedDateInstance.audit_date.HasValue Then
                lblPrevAuditDate.Text = PrevClosedDateInstance.audit_date.Value.ToString("yyyy/MM/dd")
            End If
        Else
            UltraToolbarsManager1.Tools("電腦月結").SharedProps.Enabled = True
        End If

        UltraDataSource1.Rows.SetCount(InvList.Count)

        For i As Integer = 0 To InvList.Count - 1
            Dim gr = grdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = InvList(i)
            dr.Tag = InvList(i)

            With dr
                .SetCellValue("pkey", InvList(i).pkey)
                .SetCellValue("pkey_closed_date", InvList(i).pkey_closed_date)
                .SetCellValue("prod_no", InvList(i).prod_no)
                .SetCellValue("prod_name", InvList(i).prod_name)
                .SetCellValue("prod_spec", InvList(i).prod_spec)
                .SetCellValue("prod_unit", InvList(i).prod_unit)
                .SetCellValue("qty_closed", InvList(i).qty_closed)
                .SetCellValue("qty_add", InvList(i).qty_add)
                .SetCellValue("qty_remove", InvList(i).qty_remove)
                .SetCellValue("prod_sub_cat", InvList(i).cat_name)
                .SetCellValue("root_name", InvList(i).root_name)


                .SetCellValue("pkey_cat", InvList(i).pkey_cat)
                .SetCellValue("real_stock", InvList(i).real_stock)
                .SetCellValue("avg_price", InvList(i).avg_price)
                .SetCellValue("qty_instock", InvList(i).qty_instock)

                .SetCellValue("qty_temp", InvList(i).qty_temp)
                .SetCellValue("qty_temp_add", InvList(i).qty_temp_add)
                .SetCellValue("qty_temp_remove", InvList(i).qty_temp_remove)

                .SetCellValue("critical_item", InvList(i).critical_item)
                .SetCellValue("sale_item", InvList(i).sale_item)
            End With

            gr.Update()
        Next

        Dim intInStock As Integer = 0, intBias As Integer = 0, intRealStock As Int32 = 0
        For Each dr As UltraGridRow In grdList.Rows
            Dim dc As sp_get_inv_updatelistResult = dr.Tag
            If Not dc.qty_instock.HasValue Then
                dc.qty_instock = 0
            End If
            intInStock = dc.qty_instock
            If dc.real_stock.HasValue Then
                intRealStock = dc.real_stock
            End If


            For Each c In dr.Cells
                Select Case c.Column.Key
                    Case "real_stock"
                        If ClosedDateInstance IsNot Nothing AndAlso ClosedDateInstance.audit_date.HasValue Then
                            c.Appearance.BackColor = Color.FromArgb(255, 255, 255, 255)
                            c.Activation = Activation.NoEdit
                            c.TabStop = Infragistics.Win.DefaultableBoolean.False

                        Else
                            c.TabStop = Infragistics.Win.DefaultableBoolean.True
                            c.SetValue(intRealStock, True)
                            c.Activation = Activation.AllowEdit
                            c.Appearance.BackColor = Color.FromArgb(255, 192, 255, 192)
                        End If
                    Case Else
                        c.TabStop = Infragistics.Win.DefaultableBoolean.False
                End Select

            Next
        Next

        UltraToolbarsManager1.Tools("變更盤點庫存").SharedProps.Visible = False
        UltraToolbarsManager1.Tools("變更盤點庫存").SharedProps.Caption = "修改盤點庫存"
        UltraToolbarsManager1.Tools("變更盤點庫存").Tag = Nothing
        If ClosedDateInstance IsNot Nothing Then
            pkey_closed_date = ClosedDateInstance.pkey_closed_date
            If Not ClosedDateInstance.audit_date.HasValue Then
                UltraToolbarsManager1.Tools("確認庫存").SharedProps.Visible = True
                UltraToolbarsManager1.Tools("暫存盤點資料").SharedProps.Visible = True
            Else
                UltraToolbarsManager1.Tools("確認庫存").SharedProps.Visible = False
                UltraToolbarsManager1.Tools("暫存盤點資料").SharedProps.Visible = False

                If hasAuditDate AndAlso CurrentUser.instance.LoginInfo.ValidatePermission("ChgInv", False).enable_access Then
                    UltraToolbarsManager1.Tools("變更盤點庫存").SharedProps.Visible = True
                End If
            End If
        Else
            UltraToolbarsManager1.Tools("確認庫存").SharedProps.Visible = True
            UltraToolbarsManager1.Tools("暫存盤點資料").SharedProps.Visible = True
        End If

        pb.Hide()
    End Sub

    Private Sub UcProgressBar1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "real_stock"
                If e.Cell.Value Is DBNull.Value Then
                    CType(e.Cell.Row.Tag, sp_get_inv_updatelistResult).real_stock = Nothing
                Else
                    CType(e.Cell.Row.Tag, sp_get_inv_updatelistResult).real_stock = e.Cell.Value
                End If

        End Select
    End Sub

    Dim pb As New frmLoadingData

    Private Sub cboYrMon_SelectionChanged(sender As Object, e As EventArgs) Handles cboYrMon.SelectionChanged
        UltraToolbarsManager1.Tools("變更盤點庫存").Tag = Nothing
        Dim YrMon As String = cboYrMon.Value
        If YrMon IsNot Nothing Then
            YrProperty = YrMon.Substring(0, 4)
            MonProperty = YrMon.Substring(4, 2)

            'If YrMon = DateTime.Today.ToString("yyyyMM") Then
            '    'UltraToolbarsManager1.Tools("確認庫存").SharedProps.Enabled = False
            '    UltraToolbarsManager1.Tools("暫存盤點資料").SharedProps.Enabled = True
            'End If

            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdateTempQty_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateTempQty.DoWork
        e.Result = InvFactory.Update庫存暫存數量(YrProperty, MonProperty, InvList)
    End Sub

    Private Sub bwUpdateTempQty_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateTempQty.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        pb.Hide()
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("暫存盤點資料成功")
                            If Not bwLoad.IsBusy Then
                                bwLoad.RunWorkerAsync()
                            End If
                        Else
                            Factory.ShowBalloonTip(rs.message, "暫存失敗")
                        End If

                    End Sub)
    End Sub

    Private Sub grdList_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles grdList.InitializeLayout

    End Sub

    Private Sub bwUpdatePreviousInventory_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdatePreviousInventory.DoWork
        Dim arr As Object() = e.Argument
        Dim prevYr As Integer = arr(0)
        Dim prevMon As Integer = arr(1)
        Dim rs = InvFactory.instance.UpdatePreviousInventory(prevYr, prevMon)
        e.Result = rs
    End Sub

    Private Sub bwUpdatePreviousInventory_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdatePreviousInventory.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Dim frm As New frmInvUpdateBeforeConfirm
                            frm.InvList = InvList
                            frm.Yr = YrProperty
                            frm.Mon = MonProperty

                            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                                InitLoad()
                            End If
                        Else
                            MessageBox.Show(LangTo(rs.message))
                        End If
                    End Sub)
    End Sub

    Private Sub bwGenPrevCompClose_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwGenPrevCompClose.DoWork
        Dim rs = InvFactory.instance.GenerateComputerCloseInventory(PrevYrProperty, PrevMonProperty)
        e.Result = rs
    End Sub

    Private Sub bwGenPrevCompClose_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwGenPrevCompClose.RunWorkerCompleted
        Me.BeginInvoke(Sub()
                           pb.Hide()
                           Dim rs As ReturnStatus = e.Result
                           If rs.IsSuccess Then
                               Factory.ShowBalloonTip(LangTo(String.Format("{0}月電腦結算完成", PrevMonProperty)))
                           Else
                               MessageBox.Show(rs.message, LangTo("更新失敗"), MessageBoxButtons.OK)
                           End If

                       End Sub)
    End Sub
End Class