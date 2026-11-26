Imports System.ComponentModel
Imports System.IO
Imports System.Reflection
Imports System.Text
Imports Clinic13.clinicDataSetTableAdapters
Imports Clinic13.Selectors
Imports Infragistics.Win
Imports Syncfusion.Pdf.Graphics

Public Class frmMedEducation

#Region "Properties"

    Public ReadOnly Property FontStream_Kaiu As Stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Clinic13.kaiu.ttf")
    Public Shared Property FontTtf_Kaiu As PdfTrueTypeFont

    Public Property SearchDateFrom As Date
    Public Property SearchDateEnd As Date
    Public Property MedEduList As New List(Of MedEdu)

    Public Property AppFormFieldNameMappingList As List(Of AppFormFieldNameMapping)
#End Region

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuExit"
                Me.Close()

                'Case "mnuOrdPRec"
                '    If Not Emp.Permission("OrdPRec", Emp.enuPermissionType.enable_access, True) Then
                '        Exit Sub
                '    End If

                '    If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim order_num As String = grdResult.ActiveRow.Cells("order_num").Value
                '        Dim ord As ord010 = grdResult.ActiveRow.Tag
                '        Dim frm As New frmOrdPRec(ord)
                '        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                '            btnSearch.PerformClick()
                '            'Dim paid = frm.GetPayment
                '            'Dim balance = frm.GetBalance()
                '            'CType(grdResult.ActiveRow.Tag, ord010).balance = balance
                '            'CType(grdResult.ActiveRow.Tag, ord010).payment = paid
                '            'grdResult.ActiveRow.Cells("Balance").Value = frm.GetBalance()
                '            'grdResult.ActiveRow.Cells("Payment").Value = paid
                '        End If
                '    End If
                'Case "mnuConsult"
                '    If Not Emp.Permission("CustCst", Emp.enuPermissionType.enable_access, True) Then
                '        Exit Sub
                '    End If

                '    If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value
                '        Dim frm As New FrmCustomerConsult
                '        frm.cust_id = cust_id
                '        frm.ShowDialog(Me)
                '    End If
                'Case "mnuModifyOrder"
                '    If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                '        OrderFactory.CurrentFormMode = Factory.enuFormMode.Display
                '        Dim frm As New frmOrderViewer
                '        frm.currentTreatMode = frmOrderSheet.enuTreatMode.Confirm
                '        frm.ShowOrderInfo(ord_no)
                '        frm.ShowDialog(Me)
                '    End If
                'Case "mnuPrint"
                '    If grdResult.ActiveRow IsNot Nothing AndAlso grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim ord_no As String = grdResult.ActiveRow.Cells("order_num").Value
                '        Dim frm As New ReportViewer(ord_no, ReportViewer.enuFormName.OrderAgreement)
                '        frm.ShowDialog(My.Forms.main)
                '    End If
                'Case "mnuCustInfo"
                '    If Not Emp.Permission("Cust", Emp.enuPermissionType.enable_access) Then
                '        Factory.AccessDeny()
                '        Exit Sub
                '    End If

                '    If grdResult.ActiveRow.Band.ParentBand Is Nothing Then
                '        Dim cust_id As String = grdResult.ActiveRow.Cells("cust_id").Value

                '        Dim frm As New frmCustProfile(cust_id)
                '        frm.Show()
                '    End If
                'Case "DeletedOrders"
                '    If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                '        Factory.AccessDeny()
                '        Exit Sub
                '    End If

                '    Dim frm As New FrmDeletedOrder
                '    frm.Show()
        End Select
    End Sub

    Private Sub frmMedEducation_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub frmMedEducation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        main.ApplyAppStyle(1)

        InitLoad()
    End Sub



    Sub InitLoad()
        Dim svrDate As DateTime = DateTime.Today
        dtpExecDate.Value = svrDate
        dtpDateFrom.Value = svrDate
        dtpDateEnd.Value = svrDate

        SearchDateFrom = svrDate
        SearchDateEnd = svrDate


        If Not bwInitLoad.IsBusy Then
            bwInitLoad.RunWorkerAsync()
        End If


        If FontStream_Kaiu IsNot Nothing Then

            FontTtf_Kaiu = New PdfTrueTypeFont(FontStream_Kaiu, 12)


        End If
    End Sub

    Public Property MedEduForms As List(Of MedEdu_Form) = New List(Of MedEdu_Form)
    Private Sub bwLoadData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadData.DoWork
        MedEduList = eDocFactory.instance.GetMedEduList(SearchDateFrom, SearchDateEnd)
        Dim medEduIds = MedEduList.Select(Function(f) f.Id).ToList()
        MedEduForms = eDocFactory.instance.GetMedEduFormList(medEduIds)

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        BeginInvoke(Sub()
                        Try
                            LoadMedEduGrid()
                        Catch ex As Exception
                            MessageBox.Show(ex.Message, "系統警告", MessageBoxButtons.OK)
                        Finally
                            pb.Hide()
                        End Try



                    End Sub)
    End Sub

    Sub LoadMedEduGrid()
        Dim lst = MedEduList.OrderBy(Function(f) f.Id).OrderBy(Function(f) f.ExecDate).ToList()
        dsMedEdu.Rows.Clear()
        dsMedEdu.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdMedEdu.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As MedEdu = lst(i)
            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("ExecDate", .ExecDate)
                dr.SetCellValue("CustName", .CustName)
                dr.SetCellValue("heal_detail_no", .heal_detail_no)
                dr.SetCellValue("ItemName", .ItemName)
                dr.SetCellValue("DocName", .DocName)
                dr.SetCellValue("CreateUser", .CreateUser)
                dr.SetCellValue("CreateDate", .CreateDate)

            End With

            Dim medEduId = dc.Id
            'dr.Band.ChildBands("MedEduForm").
            Dim formList = MedEduForms.Where(Function(f) f.MedEduId = medEduId).OrderBy(Function(f) f.SortItem).ToList()

            If formList.Count = 0 Then
                dr.SetCellValue("Status", "無表單")

            Else
                If Not formList.Any(Function(f) f.IsRead) Then
                    dr.SetCellValue("Status", "尚未開始")
                ElseIf formList.Any(Function(f) Not f.IsRead) AndAlso
                    formList.Any(Function(f) f.IsRead) Then
                    dr.SetCellValue("Status", "進行中")
                ElseIf Not formList.Any(Function(f) Not f.IsRead) Then
                    dr.SetCellValue("Status", "已完成")
                End If
            End If
            dr.GetChildRows("MedEduForm").Clear()
            dr.GetChildRows("MedEduForm").SetCount(formList.Count)
            For j As Integer = 0 To formList.Count - 1
                Dim cgr = gr.ChildBands("MedEduForm").Rows(j)
                Dim cdr As UltraDataRow = cgr.ListObject
                Dim cdc As MedEdu_Form = formList(j)
                cgr.Tag = cdc
                cdr.Tag = cdc


                With cdr
                    .SetCellValue("FormNum", cdc.FormNum)
                    .SetCellValue("FormName", cdc.FormName)
                    .SetCellValue("IsRead", cdc.IsRead)
                    .SetCellValue("ReadTime", cdc.ReadTime)
                    .SetCellValue("Id", cdc.Id)

                    Dim formType As String = cdc.FormType & ""
                    Select Case formType
                        Case "URL"
                            formType = "影片"
                        Case Else
                            formType = "表單"
                    End Select
                    .SetCellValue("FormType", formType)
                End With

                cgr.Update()
            Next

            gr.Update()
        Next

        'grdMedEdu.DisplayLayout.Bands("MedEduForm").Columns("SortItem").SortIndicator = SortIndicator.Ascending
        grdMedEdu.Update()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        SearchDateFrom = dtpDateFrom.Value
        SearchDateEnd = dtpDateEnd.Value

        If Not bwLoadData.IsBusy Then
            pb.ShowLoadingBar()

            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub btnCust_Click(sender As Object, e As EventArgs) Handles btnCust.Click
        Dim frm As New Selectors.frmSimpleCustomerList()
        If frm.ShowDialog() = DialogResult.OK Then
            Dim cust = frm.ReturnRow
            txtCustName.Tag = cust
            txtCustName.Text = cust.cust_name
        Else
            txtCustName.Text = String.Empty
            txtCustName.Tag = Nothing
        End If

        btnAddTrain_UpdateControl()
    End Sub

    Private Sub btnHealitem_Click(sender As Object, e As EventArgs) Handles btnHealitem.Click
        Dim frm As New Selectors.frmSelectEdocTreatment()
        AddHandler frm.OnConfirmed, Sub(obj As frmSelectEdocTreatment)
                                        Dim detail = frm.detail_no
                                        Dim part = frm.part_no
                                        Dim item = frm.item_no
                                        Dim master = frm.master_no
                                        Dim fullName As String = detail.full_name ' String.Format("", master.item_no, item.item_name, part.item_name, detail.full_name)
                                        txtHealDetailNo.Tag = detail
                                        txtHealDetailNo.Text = detail.heal_detail_no

                                        btnAddTrain_UpdateControl()
                                    End Sub

        AddHandler frm.OnCanceled, Sub()
                                       txtHealDetailNo.Tag = Nothing
                                       txtHealDetailNo.Text = Nothing

                                       btnAddTrain_UpdateControl()
                                   End Sub
        frm.Show(Me)

    End Sub

    Private Sub btnAddTrain_Click(sender As Object, e As EventArgs) Handles btnAddTrain.Click
        Dim cust As customer = txtCustName.Tag
        Dim healDetail As heal_detail = txtHealDetailNo.Tag
        Dim doc1 As empp010 = txtDoctorName1.Tag
        Dim doc2 As empp010 = txtDoctorName2.Tag
        Dim execDate As Date = dtpExecDate.Value
        If dtpExecDate.Value Is Nothing Then
            MessageBox.Show("執行日期不可空白", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If
        If Not (cust IsNot Nothing AndAlso
            healDetail IsNot Nothing AndAlso
            doc1 IsNot Nothing) Then
            Dim sb As New StringBuilder()
            If cust Is Nothing Then
                sb.Append("．客戶必須設定")
            End If
            If healDetail Is Nothing Then
                sb.Append(IIf(sb.Length > 0, vbCrLf, "") & "．療程項目必須設定")
            End If
            If doc1 Is Nothing Then
                sb.Append(IIf(sb.Length > 0, vbCrLf, "") & "．醫生1必須設定")
            End If

            MessageBox.Show(sb.ToString(), "系統提醒", MessageBoxButtons.OK)
            Exit Sub
        End If
        Dim custId As String = cust.cust_id
        Dim custName As String = cust.cust_name
        Dim heal_detail_no As String = healDetail.heal_detail_no
        Dim itemName As String = healDetail.full_name
        Dim docId1 As String = doc1.emp_id
        Dim docName1 As String = doc1.emp_name
        Dim docId2 As String = String.Empty
        Dim docName2 As String = String.Empty


        If MedEduList.Any(Function(f) f.CustId = custId AndAlso
                           f.heal_detail_no = heal_detail_no AndAlso
                           f.ExecDate = execDate) Then

            MessageBox.Show(String.Format("客戶:{0}" & vbCrLf & "療程項目:{1}" & vbCrLf & "醫生:{2}己經存在", custName, heal_detail_no, docName1) & vbCrLf & vbCrLf & "不可重覆", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        If doc2 IsNot Nothing Then
            docId2 = doc2.emp_id
            docName2 = doc2.emp_name
        End If
        Dim createUser As String = CurrentUser.instance.LoginInfo.emp_name
        Dim createDate As DateTime = DateTime.Now

        Dim newTrain As MedEdu = New MedEdu() With {.CustId = custId,
            .CustName = custName,
            .heal_detail_no = heal_detail_no,
            .ItemName = itemName,
            .DocId = docId1,
            .DocName = docName1,
            .DocId2 = docId2,
            .DocName2 = docName2,
            .CreateUser = createUser,
            .CreateDate = createDate,
            .ExecDate = execDate}

        newTrain.RecordState = BaseBeauty.enuRecordState.Inserted
        MedEduList.Add(newTrain)

        If Not bwUpdateMedEdu.IsBusy Then
            pb.ShowLoadingBar("新增一筆")
            bwUpdateMedEdu.RunWorkerAsync("Add")
        End If

    End Sub

    Private Sub btnDoc1_Click(sender As Object, e As EventArgs) Handles btnDoc1.Click
        Dim lst As New List(Of String)
        lst.Add("醫生")
        Dim frm As New Selectors.EmployeeSelectWithPosition(EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        frm.positionList = lst
        If frm.ShowDialog() = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            txtDoctorName1.Tag = emp
            txtDoctorName1.Text = emp.emp_name
        End If

        btnAddTrain_UpdateControl()
    End Sub

    Private Sub btnDoc2_Click(sender As Object, e As EventArgs) Handles btnDoc2.Click
        Dim lst As New List(Of String)
        lst.Add("醫生")
        Dim frm As New Selectors.EmployeeSelectWithPosition(EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        frm.positionList = lst
        If frm.ShowDialog() = DialogResult.OK Then
            Dim emp = frm.returnRows(0)
            txtDoctorName2.Tag = emp
            txtDoctorName2.Text = emp.emp_name
        End If

        btnAddTrain_UpdateControl()
    End Sub

    Sub btnAddTrain_UpdateControl()
        Dim cust As customer = txtCustName.Tag
        Dim healDetail As heal_detail = txtHealDetailNo.Tag
        Dim doc1 As empp010 = txtDoctorName1.Tag
        If (cust IsNot Nothing AndAlso
           healDetail IsNot Nothing AndAlso
           doc1 IsNot Nothing) Then
            btnAddTrain.Enabled = True
        Else
            btnAddTrain.Enabled = False
        End If
    End Sub

    Private Sub frmMedEducation_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint

    End Sub

    Private Sub grdMedEdu_Paint(sender As Object, e As PaintEventArgs) Handles grdMedEdu.Paint
        If grdMedEdu.ActiveRow IsNot Nothing Then
            btnRemoveTrain.Enabled = True
        Else
            btnRemoveTrain.Enabled = False
        End If
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateMedEdu.DoWork
        Dim act As String = e.Argument
        Dim insertedME = MedEduList.FirstOrDefault(Function(f) f.RecordState = BaseBeauty.enuRecordState.Inserted)
        Dim rs = eDocFactory.instance.UpdateMedEduList(MedEduList)
        If rs.IsSuccess Then
            If insertedME IsNot Nothing Then
                Dim id = insertedME.Id
                Dim lst = eDocFactory.instance.GetMedEduFormList(id)
                MedEduForms.AddRange(lst)
            End If
        End If

        rs.Tag = act
        e.Result = rs

    End Sub

    Private Sub bwUpdateMedEdu_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateMedEdu.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        Dim act = rs.Tag
                        pb.Hide()
                        If rs.IsSuccess Then
                            Select Case act
                                Case "Add"
                                    If dtpExecDate.Value <> dtpDateFrom.Value Then
                                        dtpDateFrom.Value = dtpExecDate.Value
                                    End If

                                    dtpDateEnd.Value = Today
                                    LoadMedEduGrid()
                                    Factory.ShowBalloonTip("新增成功")
                                Case "Delete"
                                    If grdMedEdu.ActiveRow IsNot Nothing Then
                                        grdMedEdu.ActiveRow.Delete(False)
                                    End If

                                    Factory.ShowBalloonTip("移除成功")
                            End Select
                        Else
                            MessageBox.Show(rs.message, "系統錯誤")
                        End If
                    End Sub)
    End Sub

    Private Sub btnRemoveTrain_Click(sender As Object, e As EventArgs) Handles btnRemoveTrain.Click
        If grdMedEdu.ActiveRow IsNot Nothing Then
            Dim dc As MedEdu = grdMedEdu.ActiveRow.Tag
            If Not bwUpdateMedEdu.IsBusy Then
                If MessageBox.Show("確定移除指定的項目嗎?", "系統警告", MessageBoxButtons.YesNo) = DialogResult.No Then
                    Exit Sub
                End If

                dc.RecordState = BaseBeauty.enuRecordState.Deleted
                pb.ShowLoadingBar()
                bwUpdateMedEdu.RunWorkerAsync("Delete")
            End If
        End If
    End Sub

    Private Sub grdMedEdu_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdMedEdu.BeforeRowsDeleted
        e.DisplayPromptMsg = False

    End Sub

    Private Sub grdMedEdu_AfterRowActivate(sender As Object, e As EventArgs) Handles grdMedEdu.AfterRowActivate
        If grdMedEdu.ActiveRow IsNot Nothing Then
            If grdMedEdu.ActiveRow.ParentRow Is Nothing Then
                grdMedEdu.Rows.CollapseAll(True)
            End If

            Dim gr = grdMedEdu.ActiveRow
            gr.Expanded = True
        End If

    End Sub

    Dim selectedMedEdu As MedEdu = Nothing
    Private Sub grdMedEdu_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdMedEdu.ClickCellButton
        Select Case e.Cell.Row.Band.Key
            Case "MedEduForm"
                Select Case e.Cell.Column.Key
                    Case "Id"
                        Dim id = e.Cell.Value

                        If Not bwOpenFile.IsBusy Then
                            Dim dc As MedEdu_Form = e.Cell.Row.Tag
                            selectedMedEdu = e.Cell.Row.ParentRow.Tag


                            pb.ShowLoadingBar("讀取檔案")

                            bwOpenFile.RunWorkerAsync(id)


                        End If

                End Select
        End Select
    End Sub

    Dim selectedCust As customer = Nothing
    Dim selectedDoc1 As empp010 = Nothing
    Dim selectedDoc2 As empp010 = Nothing
    Dim mappingFieldValueList As List(Of sp_GetFieldNameMappingResult)
    Private Sub bwOpenFile_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwOpenFile.DoWork
        Dim id As Integer = e.Argument

        mappingFieldValueList = New List(Of sp_GetFieldNameMappingResult)
        Dim rs = eDocFactory.instance.GetMedEduFormFile(id)
        If selectedMedEdu IsNot Nothing Then
            Dim custId = selectedMedEdu.CustId
            Dim docId1 = selectedMedEdu.DocId
            Dim docId2 = selectedMedEdu.DocId2
            Dim healDetailNo = selectedMedEdu.heal_detail_no

            mappingFieldValueList = eDocFactory.instance.GetAppFormNameValueMapping(custId, healDetailNo, docId1, docId2)

            'If Not String.IsNullOrEmpty(custId) Then
            '    selectedCust = CustFactory.instance.GetCustomer(custId)
            'End If
            'If Not String.IsNullOrEmpty(docId1) Then
            '    doc1 = Emp.GetEmpByEmpID(docId1)
            'End If
            'If Not String.IsNullOrEmpty(docId2) Then
            '    doc2 = Emp.GetEmpByEmpID(docId2)
            'End If
        End If
        If rs.IsSuccess Then
            Dim fileType As String = rs.message
            Select Case fileType
                Case "URL"
                Case Else
                    Dim tempPath As String = Path.GetTempPath()
                    Dim filePath As String = String.Format("{0}{1}", tempPath, rs.Tag)
                    rs.Tag = filePath
            End Select

        Else
            rs.message = "找不到檔案"
        End If
        e.Result = rs
    End Sub

    Private Sub bwOpenFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwOpenFile.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result

                        If rs.IsSuccess Then
                            Dim fileType As String = rs.message
                            Dim filePath As String = rs.Tag
                            Select Case fileType
                                Case "URL"
                                Case Else
                                    Dim ms = rs.Tag1

                                    Dim helper As New PdfLoadedFormFillingHelper(
                                    ms,
                                    mappingFieldValueList,
                                    selectedMedEdu)

                                    'helper.CustObj = selectedCust
                                    'helper.Doc1Obj = selectedDoc1
                                    'helper.Doc2Obj = selectedDoc2

                                    Dim ms1 = helper.LoadFormFieldsData()
                                    Dim frm = My.Forms.frmPdfViewer()
                                    frm.PdfStream = ms1
                                    frm.Show(Me)
                                    Exit Sub

                                    'Using fs As New System.IO.FileStream(filePath, FileMode.OpenOrCreate)
                                    '    ms.WriteTo(fs)
                                    '    fs.Close()
                                    '    ms.Close()
                                    'End Using
                            End Select
                            Factory.OpenFile(filePath)
                        Else
                            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdMedEdu_SelectionDrag(sender As Object, e As CancelEventArgs) Handles grdMedEdu.SelectionDrag
        grdMedEdu.DoDragDrop(grdMedEdu.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdMedEdu_DragOver(sender As Object, e As DragEventArgs) Handles grdMedEdu.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim uieOver As UIElement = grdMedEdu.DisplayLayout.UIElement.ElementFromPoint(grdMedEdu.PointToClient(New Point(e.X, e.Y)))
        Dim ugrOver As UltraGridRow = TryCast(uieOver.GetContext(GetType(UltraGridRow), True), UltraGridRow)

        If ugrOver IsNot Nothing AndAlso ugrOver.Band.Key = "MedEduForm" Then
            e.Effect = DragDropEffects.Move

            Dim grid As UltraGrid = TryCast(sender, UltraGrid)
            Dim pointInGridCoords As Point = grid.PointToClient(New Point(e.X, e.Y))
            If pointInGridCoords.Y < 20 Then
                '向上滖動
                Me.grdMedEdu.ActiveRowScrollRegion.Scroll(RowScrollAction.LineUp)
            ElseIf pointInGridCoords.Y > grid.Height - 20 Then
                '向下滖動
                Me.grdMedEdu.ActiveRowScrollRegion.Scroll(RowScrollAction.LineDown)
            End If
        Else
            e.Effect = DragDropEffects.None

        End If
    End Sub

    Private Sub grdMedEdu_DragDrop(sender As Object, e As DragEventArgs) Handles grdMedEdu.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim pkey As Guid
        Dim formNum As String = "", formName As String = ""
        If SelRows IsNot Nothing AndAlso SelRows.Count = 0 Then
            Exit Sub
        End If


        If SelRows.Count = 0 Then
            Exit Sub
        End If


        Dim dropIndex As Integer

        '獲取行在網格中的放置位置
        '獲取該行的網格坐標（拖放區域）
        Dim uieOver As UIElement = grdMedEdu.DisplayLayout.UIElement.ElementFromPoint(grdMedEdu.PointToClient(New Point(e.X, e.Y)))

        '獲取拖放區行/位置來拖放被拖行
        Dim ugrOver As UltraGridRow = TryCast(uieOver.GetContext(GetType(UltraGridRow), True), UltraGridRow)

        If ugrOver IsNot Nothing Then
            If ugrOver.Tag.GetType() Is GetType(MedEdu_Form) Then
                dropIndex = ugrOver.Index    '拖放區域在網格中的索引/位置  

                '獲取拖拽的行
                'Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
                '獲取選中的行數，放入dropIndex

                For Each aRow As UltraGridRow In SelRows
                    '將選中的行移動到拖放區
                    ugrOver.ParentRow.ChildBands("MedEduForm").Rows.Move(aRow, dropIndex)
                Next
                'grdMedEdu.Refresh()
                Dim idx As Integer = 0
                For Each gr As UltraGridRow In ugrOver.ParentRow.ChildBands("MedEduForm").Rows
                    idx += 1
                    Dim dr As UltraDataRow = gr.ListObject
                    'dr.SetCellValue("SortItem", idx)
                    Dim dc As MedEdu_Form = dr.Tag
                    dc.SortItem = idx
                    dc.RecordState = BaseBeauty.enuRecordState.Modified
                Next
                'grdMedEdu.Refresh()

                UpdateMedEduFormData()
            End If

        End If
    End Sub

    Sub UpdateMedEduFormData()
        If Not bwUpdateMedEduForm.IsBusy Then
            bwUpdateMedEduForm.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdateMedEduForm_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateMedEduForm.DoWork
        Dim rs = eDocFactory.instance.UpdateMedEduForms(MedEduForms)
        e.Result = rs
    End Sub

    Private Sub bwUpdateMedEduForm_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateMedEduForm.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            Factory.ShowBalloonTip(rs.message, "訊息提示")
                        End If
                    End Sub)
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwInitLoad.DoWork
        AppFormFieldNameMappingList = eDocFactory.instance.GetAppFormNameMapping()
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        btnSearch.PerformClick()
                    End Sub)
    End Sub

    Private Sub frmMedEducation_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        main.ApplyAppStyle(0)
    End Sub
End Class