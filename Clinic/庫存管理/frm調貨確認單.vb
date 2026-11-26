Imports Clinic13.My.Resources

Public Class frm調貨確認單
    Enum enuFormMode
        SHIP
        REC
    End Enum

    Private _FormMode As enuFormMode
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

   

    Public Sub New(FrmMode As enuFormMode)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormMode = FrmMode
    End Sub

    Private Sub frm調貨確認單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb = Nothing
        End If
        bwLoad = Nothing
        bwConfirm = Nothing
        bwValidateBeforeCancel = Nothing
    End Sub

    Private Sub frm調貨確認單_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Select Case FormMode
            Case enuFormMode.SHIP
                Me.Text = "調貨出貨單"
                grdData.DisplayLayout.Bands(0).Columns("DeliveryDate").Hidden = True
            Case enuFormMode.REC
                Me.Text = "調貨收貨單"
                grdData.DisplayLayout.Bands(0).Columns("ShippingDate").Hidden = True
        End Select

        cbxStatus.Value = ""

        cbxStatus.Value = "U"
        btnFind.PerformClick()

        If Emp.Permission("CRDCNL", Emp.enuPermissionType.enable_access, False) Then
            grdData.DisplayLayout.Bands(0).Columns("btnCancel").Hidden = False
        Else
            grdData.DisplayLayout.Bands(0).Columns("btnCancel").Hidden = True
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()

            Case "列印"
                Dim frm As New frmPrint
                frm.ReportType = frmPrint.enuReportType.調貨單
                frm.Param1 = FormMode.ToString()
                frm.ShowDialog(Me)

        End Select
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        Dim status As String = cbxStatus.Value
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(status)
        End If
    End Sub

    Private _Sheets As List(Of inv_coord_sheet)
    Public Property Sheets() As List(Of inv_coord_sheet)
        Get
            Return _Sheets
        End Get
        Set(ByVal value As List(Of inv_coord_sheet))
            _Sheets = value
        End Set
    End Property

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim status = e.Argument
        Sheets = InvFactory.Get調貨確認單(FormMode.ToString(), status)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                    End Sub)
    End Sub

    Dim pb As New frmLoadingData
    Sub LoadGrid()
        Try
            dsData.Rows.Clear()
            dsData.Rows.SetCount(Sheets.Count)
            For i As Integer = 0 To Sheets.Count - 1
                Dim gr = grdData.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = Sheets(i)
                dr.Tag = Sheets(i)
                gr.Cells("CreateDate").Value = Sheets(i).create_date.ToString("yyyy/MM/dd HH:mm:ss")
                gr.Cells("CreateUser").Value = Sheets(i).create_name
                gr.Cells("FromCompany").Value = Sheets(i).FromCompanyName
                gr.Cells("ToCompany").Value = Sheets(i).ToCompanyName
                If Sheets(i).shipping_date.HasValue Then
                    gr.Cells("ShippingDate").Value = Sheets(i).shipping_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                End If
                If Sheets(i).delivery_date.HasValue Then
                    gr.Cells("DeliveryDate").Value = Sheets(i).delivery_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                End If

                gr.Cells("IsCompleted").Value = Sheets(i).is_completed
                If Sheets(i).completed_date.HasValue Then
                    gr.Cells("CompletedDate").Value = Sheets(i).completed_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                End If
                gr.Cells("UpdateUser").Value = Sheets(i).update_name
                If Sheets(i).update_date.HasValue Then
                    gr.Cells("UpdateDate").Value = Sheets(i).update_date.Value.ToString("yyyy/MM/dd HH:mm:ss")
                End If
                gr.Cells("pkey").Value = Sheets(i).timei_pkey_coord


                Select Case FormMode
                    Case enuFormMode.SHIP
                        gr.Cells("btnCancel").Value = "取消出貨"
                        If Sheets(i).is_completed Then
                            gr.Cells("Action").Value = "確認完成"
                            gr.Cells("Action").Activation = Activation.Disabled
                            gr.Cells("Action").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 224, 224, 224)
                            gr.Cells("btnCancel").Hidden = False
                        Else
                            gr.Cells("Action").Value = "出貨確認"
                            gr.Cells("Action").Activation = Activation.NoEdit
                            gr.Cells("Action").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                            gr.Cells("btnCancel").Hidden = True
                        End If
                    Case enuFormMode.REC
                        gr.Cells("btnCancel").Value = "取消收貨貨"
                        If Sheets(i).is_completed Then
                            gr.Cells("Action").Value = "確認完成"
                            gr.Cells("Action").Activation = Activation.Disabled
                            gr.Cells("Action").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 224, 224, 224)
                            gr.Cells("btnCancel").Hidden = False
                        Else
                            gr.Cells("Action").Value = "收貨確認"
                            gr.Cells("Action").Activation = Activation.NoEdit
                            gr.Cells("Action").ButtonAppearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
                            gr.Cells("btnCancel").Hidden = True
                        End If
                End Select

                gr.Update()
            Next
            grdData.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Descending
        Catch ex As Exception
        Finally
            pb.Hide()
        End Try
    End Sub

    Private Sub grdData_BeforeRowExpanded(sender As Object, e As CancelableRowEventArgs) Handles grdData.BeforeRowExpanded
        Select Case e.Row.Band.Key
            Case "Sheet"
                Dim dc As inv_coord_sheet = e.Row.Tag
                Dim pkey_coord As Integer = dc.pkey
                Dim lst = InvFactory.Get調貨明細(pkey_coord)
                Dim ExpiredList = InvFactory.instance.GetExpiredList_Coord(pkey_coord)

                Dim gr = e.Row
                Dim dr As UltraDataRow = gr.ListObject
                dr.GetChildRows("items").SetCount(lst.Count)

                Select Case dc.sheet_type
                    Case "SHIP"
                        gr.ChildBands("items").Band.Columns("expired_count").Hidden = True
                    Case "REC"
                        gr.ChildBands("items").Band.Columns("expired_count").Hidden = False
                End Select
                For i As Integer = 0 To lst.Count - 1
                    Dim cgr = gr.ChildBands("items").Rows(i)
                    Dim cdr As UltraDataRow = cgr.ListObject

                    cgr.Tag = lst(i)
                    cdr.Tag = lst(i)
                    Dim pkey_item = lst(i).pkey

                    cgr.Cells("ProdNo").Value = lst(i).prod_no
                    cgr.Cells("ProdName").Value = lst(i).ProdName
                    cgr.Cells("ProdSpec").Value = lst(i).ProdSpec
                    cgr.Cells("ProdUnit").Value = lst(i).ProdUnit
                    cgr.Cells("qty").Value = lst(i).qty

                    Select Case dc.sheet_type
                        Case "REC"
                            Dim expireds = ExpiredList.Where(Function(p) p.pkey_item = pkey_item).ToList
                            Dim expired_count As Integer = expireds.Count
                            cgr.Cells("expired_count").Value = expired_count
                            cgr.Cells("expired_count").Tag = expireds

                            If dc.is_completed Then
                                cgr.Cells("expired_count").Activation = Activation.Disabled
                                cgr.Cells("expired_count").ButtonAppearance.BackColor = Color.Transparent
                            End If
                    End Select
                    
                    cgr.Update()
                Next
            Case "items"
                If e.Row.ParentRow.Tag.GetType() Is GetType(inv_coord_sheet) Then
                    Dim dc As inv_coord_sheet = e.Row.ParentRow.Tag
                    Select Case dc.sheet_type
                        Case "REC"
                            LoadExpiredGrid(e.Row)
                    End Select
                End If
        End Select
        
    End Sub

    Sub LoadExpiredGrid(gr As UltraGridRow)
        Dim lst As List(Of inv_coord_expired) = gr.Cells("expired_count").Tag
        lst = lst.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
        Dim dr As UltraDataRow = gr.ListObject
        dr.GetChildRows("expired").Clear()
        dr.GetChildRows("expired").SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim grr = gr.ChildBands("expired").Rows(i)
            Dim drr As UltraDataRow = grr.ListObject
            grr.Tag = lst(i)
            drr.Tag = lst(i)
            drr.SetCellValue("yr", lst(i).yr)
            drr.SetCellValue("mon", lst(i).mon)
            drr.SetCellValue("qty", lst(i).qty)
            grr.Update()
        Next
    End Sub


    Private Sub grdData_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdData.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "expired_count"
                Dim frm As New frm調貨單有效日期
                Dim dc As inv_coord_sheet_item = e.Cell.Row.Tag
                Dim ExpiredList As List(Of inv_coord_expired) = e.Cell.Tag
                frm.coord_item = dc
                Dim pkey_item As Integer = dc.pkey
                frm.ExpiredList = ExpiredList
                If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
                    Factory.ShowBalloonTip("有效期設定完成")
                    Dim expired_list = frm.ExpiredList
                    Dim expired_count = expired_list.Where(Function(p) p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList.Count
                    e.Cell.Value = expired_count
                    e.Cell.Tag = expired_list
                    If Not e.Cell.Row.Expanded Then
                        e.Cell.Row.Expanded = True
                    Else
                        LoadExpiredGrid(e.Cell.Row)
                    End If
                End If
            Case "btnCancel"
                Dim sheet As inv_coord_sheet = CType(e.Cell.Row.Tag, inv_coord_sheet)
                If Not bwValidateBeforeCancel.IsBusy Then
                    Select Case sheet.sheet_type
                        Case "SHIP"
                            Dim ToCompanyName As String = sheet.ToCompanyName
                            pb.ShowLoadingBar(LangTo(String.Format("檢查[{0}]是否已收貨", ToCompanyName)))
                            bwValidateBeforeCancel.RunWorkerAsync(sheet)
                        Case "REC"
                    End Select

                End If

                Select Case sheet.sheet_type
                    Case "SHIP"
                    Case "REC"
                End Select
            Case "Action"
                Dim sheet As inv_coord_sheet = CType(e.Cell.Row.Tag, inv_coord_sheet)
                Dim msg As String = ""
                Select Case sheet.sheet_type
                    Case "SHIP"
                        msg = "確認已出貨指定的調貨數量?"
                    Case "REC"
                        msg = "確認已收到指定的調貨數量?"
                End Select
                If MessageBox.Show(msg, "系統提示", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If

                Select Case sheet.sheet_type
                    Case "SHIP"
                        Dim rs = SupFactory.instance.Validate調貨單出貨數量已足夠(sheet.pkey)
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                            Exit Sub
                        End If
                    Case "REC"
                        Dim rs = SupFactory.instance.Check調貨單是否已出貨(sheet)
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, Language.SystemWarning, MessageBoxButtons.OK)
                            Exit Sub
                        End If

                        Dim pkey_coord As Integer = sheet.pkey
                        If Not SupFactory.Check是否已設定有效期(pkey_coord) Then
                            MessageBox.Show("尚有未設定有效期的項目" & vbCrLf & "** 所有收貨項目都必須設定有效期 **", "警告", MessageBoxButtons.OK)
                            e.Cell.Row.Expanded = True
                            Exit Sub
                        End If
                End Select



                If Not bwConfirm.IsBusy Then
                    pb.ShowLoadingBar("資料處理中...")
                    bwConfirm.RunWorkerAsync(sheet)
                End If
        End Select
    End Sub

    Private Sub bwConfirm_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwConfirm.DoWork
        Dim sheet As inv_coord_sheet = e.Argument
        e.Result = InvFactory.instance.確認調貨數量(sheet)
    End Sub

    Private Sub bwConfirm_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwConfirm.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          pb.Hide()
                                          Dim rs As ReturnStatus = e.Result
                                          If rs.IsSuccess Then
                                              Factory.ShowBalloonTip("調貨已確認")
                                              If Not bwLoad.IsBusy Then
                                                  bwLoad.RunWorkerAsync()
                                              End If
                                          Else
                                              MessageBox.Show(rs.message, "系統錯誤", MessageBoxButtons.OK)
                                          End If
                                      End Sub))
    End Sub

    Private Sub grdData_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdData.DoubleClickRow
        e.Row.Expanded = Not e.Row.Expanded
    End Sub


    Private Sub bwValidateBeforeCancel_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwValidateBeforeCancel.DoWork
        Dim sheet As inv_coord_sheet = e.Argument
        Select Case sheet.sheet_type
            Case "SHIP"
                Dim rs = SupFactory.instance.Check調貨單是否已收貨(sheet)
                rs.tag = sheet
                e.Result = rs
            Case "REC"
                Dim rs As New ReturnStatus
                e.Result = rs
        End Select
    End Sub

    Private Sub bwValidateBeforeCancel_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwValidateBeforeCancel.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If e.Error Is Nothing Then
                            Dim sheet As inv_coord_sheet = rs.tag
                            If sheet IsNot Nothing Then
                                Select Case sheet.sheet_type
                                    Case "SHIP"
                                        Dim ToCompanyName As String = sheet.ToCompanyName
                                        If rs.IsSuccess Then
                                            Dim msg As String = String.Format(LangTo("[{0}]已經收貨" & vbCrLf & "需先取消該分店的收貨確認" & vbCrLf & "才可取消出貨確認"), ToCompanyName)
                                            MessageBox.Show(msg, "系統警告", MessageBoxButtons.OK)
                                            Exit Sub
                                        Else
                                            Dim msg As String = String.Format(LangTo("[{0}]尚未收貨"), ToCompanyName)
                                            MessageBox.Show(msg, "系統警告", MessageBoxButtons.OK)
                                        End If
                                    Case "REC"

                                End Select
                            End If
                        Else
                            MessageBox.Show(e.Error.Message, LangTo("系統錯誤"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class


