Imports System.ComponentModel
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Web
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinToolbars
Imports Microsoft.ReportingServices.Rendering.WordRenderer.WordOpenXmlRenderer.Parser
Imports Syncfusion.Pdf.Parsing
''' <summary>
''' 療程/表單關連
''' </summary>
Public Class ucTreatDocMaintain
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Dim m_openFileDialog As OpenFileDialog
    Dim filesSelected As String()
    Dim myStream As FileStream = Nothing

    Public Property MasterList As List(Of heal_master)
    Public Property ItemList As List(Of heal_item)
    Public Property DetailList As List(Of heal_detail)
    Public Property PartList As List(Of heal_part)
    Public Property TreatDocLinkList As List(Of TreatDocLink)
    Public Property FormDocList As List(Of FormDoc)




    Private Sub btnUploadFile_Click(sender As Object, e As EventArgs)
        m_openFileDialog = New OpenFileDialog
        'm_openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        m_openFileDialog.FilterIndex = 1
        m_openFileDialog.Multiselect = True
        Try
            If Not bwUploadFile.IsBusy Then
                If m_openFileDialog.ShowDialog() = DialogResult.OK Then
                    filesSelected = m_openFileDialog.FileNames
                    'myStream = m_openFileDialog.OpenFile()
                    bwUploadFile.RunWorkerAsync()
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "", MessageBoxButtons.OK)
        End Try

    End Sub

    Private Sub ucFormMaintain_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Sub InitialLoad()
        If Not bwLoadMaster.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadMaster.RunWorkerAsync()
        End If

        'If Not bwLoad.IsBusy Then
        '    pb.ShowLoadingBar()
        '    bwLoad.RunWorkerAsync()
        'End If
    End Sub

    Public Property ElecDocList As List(Of ElecDoc)
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        'ElecDocList = eDocFactory.instance.GetElecDocs()

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If Me.Parent IsNot Nothing Then
            BeginInvoke(Sub()
                            'LoadGrid()
                        End Sub)
        End If
    End Sub



    Private Sub bwUploadFile_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUploadFile.DoWork
        Dim rs As New ReturnStatus

        Dim uploadedFiles As New List(Of ElecDoc)
        For Each fileFullName As String In filesSelected
            myStream = New FileStream(fileFullName, FileMode.Open)

            Dim fileData As Byte() = New Byte(myStream.Length - 1) {}
            Using streamReader As New StreamReader(myStream)
                For i As Integer = 0 To myStream.Length - 1
                    fileData(i) = CByte(myStream.ReadByte())
                Next
            End Using

            'Dim fileFullName As String = m_openFileDialog.FileName
            Dim fileInfo = My.Computer.FileSystem.GetFileInfo(fileFullName)
            Dim fileName As String = fileInfo.Name
            Dim fileExt As String = fileInfo.Extension
            Dim upFile As New BeautyDAL.ElecDoc

            upFile.FileName = fileName
            upFile.FileDescription = fileName.Replace(fileExt, "")
            upFile.FileSize = fileData.Length
            upFile.RecordState = BaseBeauty.enuRecordState.Inserted
            upFile.DateUpdate = Now
            upFile.UserUpdate = CurrentUser.instance.LoginInfo.emp_name
            Dim ext As String = m_openFileDialog.FileName.Substring(InStrRev(m_openFileDialog.FileName, ".")).ToLower
            upFile.FileType = fileExt.Replace(".", "").ToUpper()
            upFile.Data = fileData

            Dim FileDescription = upFile.FileDescription
            If FileDescription.Contains(" ") Then
                Dim formNum = (FileDescription.Split(" ")(0) & "").Trim().ToUpper()
                upFile.FormNum = formNum
                upFile.FileDescription = (FileDescription.Split(" ")(1) & "").Trim()
            End If
            rs = eDocFactory.instance.InsertElecDoc(upFile)
            If rs.IsSuccess Then
                upFile.RecordState = BaseBeauty.enuRecordState.None
                ElecDocList.Add(upFile)
            End If
        Next
        e.Result = rs
    End Sub

    Private Sub bwUploadFile_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUploadFile.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("表單上傳完成")
                            LoadGrid()
                        Else
                            Throw New Exception(rs.message)
                        End If
                    End Sub)
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs)
        If grdElecDoc.Selected.Rows.Count > 0 Then
            grdElecDoc.DeleteSelectedRows(False)
        End If
    End Sub

    Private Sub ucFormMaintain_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint

    End Sub

    Private Sub grdElecDoc_Paint(sender As Object, e As PaintEventArgs) Handles grdElecDoc.Paint
        Dim docCount = TreatDocViewModelList.ToList().Where(Function(p) p.IsChecked).ToList().Count
        Dim selectedCount = grdElecDoc.Selected.Rows.Count


        If docCount > 0 Then
            btnMultiTreat.Enabled = True
            btnClearCheckedItems.Enabled = True
        Else
            btnMultiTreat.Enabled = False
            btnClearCheckedItems.Enabled = False
        End If

        btnMultiTreat.Text = String.Format("多筆療程相同表單設定 [{0}]", docCount)
    End Sub

    Private Sub grdElecDoc_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdElecDoc.BeforeRowsDeleted
        Dim msg As String = String.Format("確定刪除 {0} 個檔案", e.Rows.Count)
        If MessageBox.Show(msg, "警告", MessageBoxButtons.YesNo) = DialogResult.No Then
            e.Cancel = True
        Else
            Dim lst As New List(Of ElecDoc)
            For Each item In e.Rows
                lst.Add(item.Tag)
            Next
            Dim rs = eDocFactory.instance.DeleteElecDocs(lst)
            If rs.IsSuccess Then
                For Each item In lst
                    ElecDocList.Remove(item)
                Next
            Else
                e.Cancel = True
                MessageBox.Show(rs.message, "刪除失敗", MessageBoxButtons.OK)
            End If
        End If
    End Sub

    Private Sub grdElecDoc_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdElecDoc.AfterRowsDeleted
        Factory.ShowBalloonTip("檔案刪除成功")
    End Sub

    Private Sub grdElecDoc_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdElecDoc.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                Dim dc As TreatDocMaintainViewModel = e.Cell.Row.Tag
                Dim isChecked = e.Cell.Value
                dc.IsChecked = isChecked


                'Dim selectedRows = TreatDocViewModelList.Where(Function(p) p.IsChecked).ToList()

                'For Each item In selectedRows
                '    Dim heal_detail_no As String = item.heal_detail_no
                '    dic.Add(heal_detail_no, item.FullName)
                'Next
                'lblSelectedRowName.Tag = dic
                'If dic.Count = 1 Then
                '    lblSelectedRowName.Text = String.Format("{0} {1}", dic.Keys(0), dic.Values(0))
                'ElseIf dic.Count > 1 Then
                '    lblSelectedRowName.Text = "選取多個療程項目"
                'Else
                '    lblSelectedRowName.Text = ""
                'End If
                lblSelectedRowName.Text = ""
                Dim dic As New Dictionary(Of String, Object)
                lblSelectedRowName.Tag = dic
                dsTreatDocLink.Rows.Clear()
        End Select
    End Sub

    Private Sub bwUpdateDescription_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateDescription.DoWork

    End Sub

    Private Sub bwUpdateDescription_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateDescription.RunWorkerCompleted

    End Sub

    Private Sub grdElecDoc_KeyUp(sender As Object, e As KeyEventArgs) Handles grdElecDoc.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                If grdElecDoc.ActiveCell IsNot Nothing Then
                    If grdElecDoc.ActiveCell.IsInEditMode Then
                        grdElecDoc.PerformAction(UltraGridAction.ExitEditMode)
                    End If
                End If
        End Select
    End Sub

    Private Sub grdElecDoc_BeforeCellDeactivate(sender As Object, e As CancelEventArgs) Handles grdElecDoc.BeforeCellDeactivate

    End Sub

    Private Sub grdElecDoc_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdElecDoc.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "DocCount"
                'Dim dc As ElecDoc = e.Cell.Row.Tag


                'Dim tempPath As String = Path.GetTempPath()
                'Dim filePath As String = String.Format("{0}{1}", tempPath, dc.FileName)

                'Dim ms As New MemoryStream(dc.Data.ToArray())
                'Dim fs As New System.IO.FileStream(filePath, FileMode.Create)
                'ms.WriteTo(fs)
                'fs.Close()
                'ms.Close()

                'Using fstream As Stream = m_saveDlg.OpenFile
                '    ms.WriteTo(fstream)
                'End Using
                ' Factory.OpenFile(filePath)
        End Select
    End Sub

    Public Property TreatDocViewModelList As New List(Of TreatDocMaintainViewModel)
    Private Sub bwLoadMaster_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadMaster.DoWork
        MasterList = Treatment.instance.GetHealMasters
        'MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部"})
        ItemList = Treatment.instance.GetHealItems

        PartList = Treatment.instance.GetHealParts(False)
        For Each item In PartList
            Dim partNo = item.heal_part_no
            item.item_name = String.Format("[{1}]{0}", item.item_name, partNo)
        Next

        TreatDocLinkList = eDocFactory.instance.GetTreatDocLinkList()
        FormDocList = eDocFactory.instance.GetFormDocList()

        DetailList = Treatment.instance.GetHealDetails
        For Each item In DetailList
            Dim healDetailNo As String = item.heal_detail_no
            Dim arr = healDetailNo.Split("-")
            Dim detailNo = arr(arr.Count - 1)
            item.detail_name = String.Format("[{1}]{0}", item.detail_name, detailNo)

            Dim vm As New TreatDocMaintainViewModel
            With vm
                .heal_detail_no = item.heal_detail_no
                .MasterName = item.master_name

                .ItemName = item.item_name
                .DetailName = item.detail_name
                .FullName = item.full_name
                .IsChecked = False

                .MasterNo = item.heal_no
                .ItemNo = item.heal_item_no
                .PartNo = item.heal_part_no
                .DetailNo = item.heal_detail_no
                Dim partItem = PartList.FirstOrDefault(Function(p) p.heal_part_no = item.heal_part_no)
                If partItem IsNot Nothing Then
                    .PartName = partItem.item_name
                End If
                Dim docCount = TreatDocLinkList.Where(Function(p) p.heal_detail_no = healDetailNo).Count
                .DocCount = docCount
            End With
            TreatDocViewModelList.Add(vm)
        Next


    End Sub


    Private Sub bwLoadMaster_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadMaster.RunWorkerCompleted
        BeginInvoke(Sub()
                        MasterList.Insert(0, New heal_master With {.heal_no = "", .item_name = "全部", .full_name = "全部"})
                        cboMaster.DataSource = MasterList
                        cboMaster.DisplayMember = "full_name"
                        cboMaster.ValueMember = "heal_no"
                        cboMaster.SelectedIndex = 0

                        LoadFormDocGrid()

                        LoadGrid()


                    End Sub)
    End Sub

    Sub LoadGrid()
        Dim lst = TreatDocViewModelList.OrderBy(Function(p) p.heal_detail_no).ToList()
        For Each item In lst
            item.IsChecked = False
        Next

        Dim masterNo = cboMaster.Value
        Dim itemNo = cboItem.Value
        Dim partNo = cboPart.Value
        Dim detailNo = cboDetail.Value

        If Not String.IsNullOrEmpty(masterNo) Then
            lst = lst.Where(Function(f) f.MasterNo = masterNo).ToList
        End If
        If Not String.IsNullOrEmpty(itemNo) Then
            lst = lst.Where(Function(f) f.ItemNo = itemNo).ToList
        End If
        If Not String.IsNullOrEmpty(partNo) Then
            lst = lst.Where(Function(f) f.PartNo = partNo).ToList
        End If
        If Not String.IsNullOrEmpty(detailNo) Then
            lst = lst.Where(Function(f) f.DetailNo = detailNo).ToList
        End If

        dsTreatDoc.Rows.Clear()
        dsTreatDoc.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As TreatDocMaintainViewModel = lst(i)
            Dim gr = grdElecDoc.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("IsChecked", dc.IsChecked)
                dr.SetCellValue("heal_detail_no", dc.heal_detail_no)

                dr.SetCellValue("MasterName", dc.MasterName)
                dr.SetCellValue("ItemName", dc.ItemName)
                dr.SetCellValue("PartName", dc.PartName)
                dr.SetCellValue("DetailName", dc.DetailName)
                dr.SetCellValue("FullName", dc.FullName)
                dr.SetCellValue("DocCount", dc.DocCount)

                gr.Update()
            End With
        Next
        'grdElecDoc.DisplayLayout.Bands(0).Columns("heal_detail_no").SortIndicator = SortIndicator.Ascending
        grdElecDoc.Update()
        grdElecDoc.Rows(0).Selected = True
        pb.Hide()
    End Sub

    Sub LoadFormDocGrid()
        Dim lst = FormDocList.ToList()
        Dim strFormNum As String = (txtFormNum.Text & "").Trim().ToUpper()
        Dim strFormName As String = (txtFormName.Text & "").Trim()

        If Not String.IsNullOrEmpty(strFormNum) Then
            lst = lst.Where(Function(f) f.FormNum.Contains(strFormNum)).ToList()
        End If
        If Not String.IsNullOrEmpty(strFormName) Then
            lst = lst.Where(Function(f) f.FormName.Contains(strFormName)).ToList()
        End If

        If grdTreatDocLink.Rows.Count > 0 Then
            Dim pkeyDocs = grdTreatDocLink.Rows.Select(Function(f) f.Cells("PkeyDoc").Value).ToList()

            lst = lst.Where(Function(p) Not pkeyDocs.Contains(p.PkeyDoc)).ToList()
        End If
        dsFormDoc.Rows.Clear()
        dsFormDoc.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As FormDoc = lst(i)
            Dim gr = grdFormDoc.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("FormNum", dc.FormNum)
                dr.SetCellValue("FormName", dc.FormName)
                dr.SetCellValue("PkeyDoc", dc.PkeyDoc)
                dr.SetCellValue("FormType", dc.FormType)
                gr.Update()
            End With
        Next

        grdFormDoc.DisplayLayout.Bands(0).Columns("FormNum").SortIndicator = SortIndicator.Ascending
        grdFormDoc.ActiveRow = Nothing

        grdFormDoc.Update()
    End Sub



    Private Sub cboMaster_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboMaster.SelectionChangeCommitted
        Dim heal_no As String = cboMaster.Value
        If Not String.IsNullOrEmpty(heal_no) Then
            Dim tempItem As New List(Of heal_item)
            tempItem = ItemList.Where(Function(p) p.heal_no = heal_no).ToList
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "full_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempItem As New List(Of heal_item)
            tempItem.Insert(0, New heal_item With {.heal_item_no = "", .item_name = "全部"})
            cboItem.DataSource = tempItem
            cboItem.DisplayMember = "full_name"
            cboItem.ValueMember = "heal_item_no"
            cboItem.SelectedIndex = 0

            Dim tempPart As New List(Of heal_part)
            tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
            cboDetail.DataSource = tempPart
            cboDetail.DisplayMember = "item_name"
            cboDetail.ValueMember = "heal_part_no"
            cboDetail.SelectedIndex = 0

            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If

        LoadGrid()
    End Sub

    Private Sub cboItem_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        Dim tempPart As New List(Of heal_part)
        Dim tempDetail As New List(Of heal_detail)
        tempPart.Insert(0, New heal_part With {.heal_part_no = "", .item_name = "全部"})
        tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})

        If Not String.IsNullOrEmpty(heal_item_no) Then
            Dim healParts = DetailList.Where(Function(p) p.heal_item_no = heal_item_no).Select(Function(p) p.heal_part_no).ToList().Distinct()
            Dim tmpList = PartList.Where(Function(p) healParts.Contains(p.heal_part_no)).ToList()
            tempPart.AddRange(tmpList)
        End If

        cboPart.DataSource = tempPart
        cboPart.DisplayMember = "item_name"
        cboPart.ValueMember = "heal_part_no"
        cboPart.SelectedIndex = 0

        cboDetail.DataSource = tempDetail
        cboDetail.DisplayMember = "detail_name"
        cboDetail.ValueMember = "heal_detail_no"
        cboDetail.SelectedIndex = 0

        LoadGrid()
    End Sub

    Private Sub cboPart_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboPart.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        Dim heal_part_no As String = cboPart.Value
        If Not String.IsNullOrEmpty(heal_part_no) Then
            Dim tempDetail As New List(Of heal_detail)
            tempDetail = DetailList.Where(Function(p) p.heal_item_no = heal_item_no AndAlso p.heal_part_no = heal_part_no).ToList
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        Else
            Dim tempDetail As New List(Of heal_detail)
            tempDetail.Insert(0, New heal_detail With {.heal_detail_no = "", .detail_name = "全部"})
            cboDetail.DataSource = tempDetail
            cboDetail.DisplayMember = "detail_name"
            cboDetail.ValueMember = "heal_detail_no"
            cboDetail.SelectedIndex = 0
        End If

        LoadGrid()
    End Sub



    Private Sub grdElecDoc_CellChange(sender As Object, e As CellEventArgs) Handles grdElecDoc.CellChange
        grdElecDoc.PerformAction(UltraGridAction.ExitEditMode)

    End Sub

    Private Sub cboDetail_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboDetail.SelectionChangeCommitted
        LoadGrid()
    End Sub

    Private Sub grdElecDoc_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdElecDoc.AfterSelectChange
        If grdElecDoc.ActiveRow IsNot Nothing Then
            If grdElecDoc.Rows.Any(Function(p) p.Cells("IsChecked").Value) Then
                Exit Sub
            End If

            Dim dc As TreatDocMaintainViewModel = grdElecDoc.ActiveRow.Tag
            Dim heal_detail_no = dc.heal_detail_no
            Dim fullName = dc.FullName

            Dim dic As New Dictionary(Of String, Object)
            dic.Add(heal_detail_no, fullName)
            lblSelectedRowName.Tag = dic
            lblSelectedRowName.Text = String.Format("{0} {1}", heal_detail_no, fullName)

            'Dim dc As TreatDocMaintainViewModel = grdElecDoc.ActiveRow.Tag
            'Dim heal_detail_no = dc.heal_detail_no
            LoadTreatDocLinkGrid(heal_detail_no)
            LoadFormDocGrid()
        End If

    End Sub

    Private Sub grdElecDoc_ClickCell(sender As Object, e As ClickCellEventArgs) Handles grdElecDoc.ClickCell
        'Dim dc As TreatDocMaintainViewModel = e.Cell.Row.Tag
        'Dim heal_detail_no = dc.heal_detail_no
        'Dim fullName = dc.FullName

        'Dim dic As New Dictionary(Of String, Object)
        'dic.Add(heal_detail_no, fullName)
        'lblSelectedRowName.Tag = dic
        'lblSelectedRowName.Text = String.Format("{0} {1}", heal_detail_no, fullName)

        'LoadTreatDocLinkGrid(heal_detail_no)
    End Sub

    Private Sub btnMultiTreat_Click(sender As Object, e As EventArgs) Handles btnMultiTreat.Click
        Dim selectedRows = TreatDocViewModelList.Where(Function(f) f.IsChecked).ToList()

        Dim dic As New Dictionary(Of String, Object)
        For Each item In selectedRows
            Dim heal_detail_no As String = item.heal_detail_no
            dic.Add(heal_detail_no, item.FullName)

            Dim delLinks = TreatDocLinkList.Where(Function(f) f.heal_detail_no = heal_detail_no).ToList
            For Each link In delLinks
                link.RecordState = BaseBeauty.enuRecordState.Deleted
            Next
        Next

        lblSelectedRowName.Tag = dic
        If dic.Count = 1 Then
            lblSelectedRowName.Text = String.Format("{0} {1}", dic.Keys(0), dic.Values(0))
        Else
            lblSelectedRowName.Text = String.Format("選取{0}個療程項目", dic.Count)
        End If

        lblSelectedRowName.Tag = dic

        dsTreatDocLink.Rows.Clear()

        Dim chkItems = grdElecDoc.Rows.Where(Function(f) f.Cells("IsChecked").Value).ToList()
        For Each gr In chkItems
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As TreatDocMaintainViewModel = dr.Tag
            dr.SetCellValue("IsChecked", False)
            dc.IsChecked = False
        Next
    End Sub

    Private Sub grdFormDoc_DragOver(sender As Object, e As DragEventArgs) Handles grdFormDoc.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(FormDoc) Then
            e.Effect = DragDropEffects.None
        Else
            e.Effect = DragDropEffects.Move
        End If
    End Sub

    Private Sub grdFormDoc_SelectionDrag(sender As Object, e As CancelEventArgs) Handles grdFormDoc.SelectionDrag
        grdFormDoc.DoDragDrop(grdFormDoc.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdTreatDoc_SelectionDrag(sender As Object, e As CancelEventArgs) Handles grdTreatDocLink.SelectionDrag
        grdTreatDocLink.DoDragDrop(grdTreatDocLink.Selected.Rows, DragDropEffects.Move)
    End Sub

    Private Sub grdTreatDoc_DragOver(sender As Object, e As DragEventArgs) Handles grdTreatDocLink.DragOver
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        If SelRows(0).Tag.GetType Is GetType(TreatDocMaintainViewModel) Then
            e.Effect = DragDropEffects.None
        ElseIf lblSelectedRowName.Tag Is Nothing Then
            e.Effect = DragDropEffects.None
        Else
            e.Effect = DragDropEffects.Move

            If SelRows(0).Tag.GetType Is GetType(TreatDocLink) Then

                Dim grid As UltraGrid = TryCast(sender, UltraGrid)
                Dim pointInGridCoords As Point = grid.PointToClient(New Point(e.X, e.Y))
                If pointInGridCoords.Y < 20 Then
                    '向上滖動
                    Me.grdTreatDocLink.ActiveRowScrollRegion.Scroll(RowScrollAction.LineUp)
                ElseIf pointInGridCoords.Y > grid.Height - 20 Then
                    '向下滖動
                    Me.grdTreatDocLink.ActiveRowScrollRegion.Scroll(RowScrollAction.LineDown)
                End If

            End If

        End If
    End Sub

    'Public Property TreatDocLinks As New List(Of TreatDocLink)

    Private Sub grdTreatDoc_DragDrop(sender As Object, e As DragEventArgs) Handles grdTreatDocLink.DragDrop
        Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
        Dim pkey As Guid
        Dim formNum As String = "", formName As String = ""
        If SelRows IsNot Nothing AndAlso SelRows.Count = 0 Then
            Exit Sub
        End If

        If lblSelectedRowName.Tag Is Nothing OrElse
            CType(lblSelectedRowName.Tag, Dictionary(Of String, Object)).Count = 0 Then
            MessageBox.Show("請先指定療程項目", "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        If lblSelectedRowName.Tag IsNot Nothing Then
            If SelRows.Count = 0 Then
                Exit Sub
            End If

            Dim dic As Dictionary(Of String, Object) = lblSelectedRowName.Tag
            Dim heal_detail_no As String = dic.Keys(0)
            If dic.Count > 0 Then

                If dic.Count = 1 Then
                    heal_detail_no = dic.Keys(0)

                    If CType(SelRows(0), UltraGridRow).Tag.GetType() Is GetType(TreatDocLink) Then

                        Dim dropIndex As Integer

                        '獲取行在網格中的放置位置
                        '獲取該行的網格坐標（拖放區域）
                        Dim uieOver As UIElement = grdTreatDocLink.DisplayLayout.UIElement.ElementFromPoint(grdTreatDocLink.PointToClient(New Point(e.X, e.Y)))

                        '獲取拖放區行/位置來拖放被拖行
                        Dim ugrOver As UltraGridRow = TryCast(uieOver.GetContext(GetType(UltraGridRow), True), UltraGridRow)

                        If ugrOver IsNot Nothing Then
                            dropIndex = ugrOver.Index    '拖放區域在網格中的索引/位置  

                            '獲取拖拽的行
                            'Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
                            '獲取選中的行數，放入dropIndex

                            For Each aRow As UltraGridRow In SelRows
                                '將選中的行移動到拖放區
                                grdTreatDocLink.Rows.Move(aRow, dropIndex)
                            Next
                            grdTreatDocLink.Refresh()
                            Dim idx As Integer = 0
                            For Each gr As UltraGridRow In grdTreatDocLink.Rows
                                idx += 1
                                Dim dr As UltraDataRow = gr.ListObject
                                dr.SetCellValue("SortItem", idx)
                                Dim dc As TreatDocLink = dr.Tag
                                dc.SortItem = idx
                                dc.RecordState = BaseBeauty.enuRecordState.Modified
                            Next
                            grdTreatDocLink.Refresh()
                        End If


                    Else
                        Dim intSortItem As Integer = 0
                        If TreatDocLinkList.Count > 0 Then
                            If TreatDocLinkList.Where(Function(f) f.heal_detail_no = heal_detail_no).Select(Function(f) f.SortItem).Max IsNot Nothing Then
                                intSortItem = TreatDocLinkList.Where(Function(f) f.heal_detail_no = heal_detail_no).Select(Function(f) f.SortItem).Max
                            End If
                        End If


                        For Each item As UltraGridRow In SelRows
                            Dim frm As FormDoc = item.Tag
                            intSortItem += 1
                            formNum = item.GetCellValue("FormNum")
                            formName = item.GetCellValue("formName")

                            Dim pkeyDoc As Integer = frm.PkeyDoc

                            Dim qryLink = grdTreatDocLink.Rows.FirstOrDefault(Function(p) p.GetCellValue("PkeyDoc") = pkeyDoc)
                            If qryLink Is Nothing Then
                                grdTreatDocLink.DisplayLayout.Bands(0).Override.AllowAddNew = AllowAddNew.Yes
                                Dim gr = grdTreatDocLink.Rows.Band.AddNew
                                Dim dr As UltraDataRow = gr.ListObject
                                Dim link As New TreatDocLink
                                link.RecordState = BaseBeauty.enuRecordState.Inserted
                                link.Pkey = Guid.NewGuid
                                link.heal_detail_no = heal_detail_no
                                link.FormNum = formNum
                                link.FormName = formName
                                link.SortItem = intSortItem
                                link.PkeyDoc = frm.PkeyDoc
                                link.FormType = frm.FormType
                                TreatDocLinkList.Add(link)

                                With link
                                    gr.Tag = link
                                    dr.Tag = link

                                    gr.Cells("FormNum").Value = .FormNum
                                    gr.Cells("FormName").Value = .FormName
                                    gr.Cells("PkeyDoc").Value = .PkeyDoc
                                    gr.Cells("SortItem").Value = .SortItem
                                    gr.Cells("FormType").Value = .FormType
                                End With
                                gr.Update()

                                grdTreatDocLink.DisplayLayout.Bands(0).Override.AllowAddNew = AllowAddNew.No
                            End If
                        Next

                        UpdateDocCount_TreatDocGrid(dic)
                    End If
                Else
                    '設定多項療程項目

                    'dsTreatDocLink.Rows.Clear()

                    Dim idx_dic As Integer = 0
                    Dim heal_detail_no_init As String = ""
                    For Each aDic In dic
                        idx_dic += 1
                        heal_detail_no = aDic.Key

                        If CType(SelRows(0), UltraGridRow).Tag.GetType() Is GetType(TreatDocLink) Then
                            '移項目

                            Dim dropIndex As Integer

                            '獲取行在網格中的放置位置
                            '獲取該行的網格坐標（拖放區域）
                            Dim uieOver As UIElement = grdTreatDocLink.DisplayLayout.UIElement.ElementFromPoint(grdTreatDocLink.PointToClient(New Point(e.X, e.Y)))

                            '獲取拖放區行/位置來拖放被拖行
                            Dim ugrOver As UltraGridRow = TryCast(uieOver.GetContext(GetType(UltraGridRow), True), UltraGridRow)

                            If ugrOver IsNot Nothing Then
                                dropIndex = ugrOver.Index    '拖放區域在網格中的索引/位置  

                                '獲取拖拽的行
                                'Dim SelRows As SelectedRowsCollection = TryCast(DirectCast(e.Data.GetData(GetType(SelectedRowsCollection)), SelectedRowsCollection), SelectedRowsCollection)
                                '獲取選中的行數，放入dropIndex

                                For Each aRow As UltraGridRow In SelRows
                                    '將選中的行移動到拖放區
                                    grdTreatDocLink.Rows.Move(aRow, dropIndex)
                                Next
                                ' grdTreatDocLink.Refresh()

                                If idx_dic = 1 Then
                                    heal_detail_no_init = heal_detail_no
                                    Dim idx As Integer = 0
                                    For Each gr As UltraGridRow In grdTreatDocLink.Rows
                                        idx += 1
                                        Dim dr As UltraDataRow = gr.ListObject
                                        dr.SetCellValue("SortItem", idx)
                                        Dim dc As TreatDocLink = dr.Tag
                                        dc.SortItem = idx
                                        dc.RecordState = BaseBeauty.enuRecordState.Modified

                                    Next
                                Else
                                    Dim lst_init = TreatDocLinkList.Where(Function(f) f.heal_detail_no = heal_detail_no_init AndAlso f.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList
                                    Dim lst = TreatDocLinkList.Where(Function(f) f.heal_detail_no = heal_detail_no AndAlso f.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList()
                                    For Each link In lst
                                        Dim pkeyDoc = link.PkeyDoc
                                        Dim link_init = lst_init.FirstOrDefault(Function(f) f.PkeyDoc = pkeyDoc AndAlso f.RecordState <> BaseBeauty.enuRecordState.Deleted)
                                        If link_init IsNot Nothing Then
                                            link.SortItem = link_init.SortItem
                                            link.RecordState = BaseBeauty.enuRecordState.Modified
                                        End If
                                    Next
                                End If



                            End If


                        Else
                            '新增項目
                            Dim intSortItem As Integer = 0

                            For Each item As UltraGridRow In SelRows
                                Dim frm As FormDoc = item.Tag
                                intSortItem += 1
                                formNum = item.GetCellValue("FormNum")
                                formName = item.GetCellValue("formName")

                                Dim pkeyDoc As Integer = frm.PkeyDoc
                                Dim link As New TreatDocLink
                                link.RecordState = BaseBeauty.enuRecordState.Inserted
                                link.Pkey = Guid.NewGuid
                                link.heal_detail_no = heal_detail_no
                                link.FormNum = formNum
                                link.FormName = formName
                                link.SortItem = intSortItem
                                link.PkeyDoc = frm.PkeyDoc
                                TreatDocLinkList.Add(link)

                                If idx_dic = 1 Then
                                    grdTreatDocLink.DisplayLayout.Bands(0).Override.AllowAddNew = AllowAddNew.Yes
                                    Dim gr = grdTreatDocLink.Rows.Band.AddNew
                                    Dim dr As UltraDataRow = gr.ListObject

                                    With link
                                        gr.Tag = link
                                        dr.Tag = link

                                        gr.Cells("FormNum").Value = .FormNum
                                        gr.Cells("FormName").Value = .FormName
                                        gr.Cells("PkeyDoc").Value = .PkeyDoc
                                        gr.Cells("SortItem").Value = .SortItem

                                    End With
                                    gr.Update()

                                    grdTreatDocLink.DisplayLayout.Bands(0).Override.AllowAddNew = AllowAddNew.No
                                End If

                            Next
                        End If
                    Next

                    UpdateDocCount_TreatDocGrid(dic)
                End If

            End If
        End If

        UpdateTreatDocLinkData()
        LoadFormDocGrid()
    End Sub

    Sub UpdateDocCount_TreatDocGrid(dic As Dictionary(Of String, Object))
        For Each aDic In dic
            Dim heal_detail_no As String = aDic.Key
            Dim docCount = TreatDocLinkList.Where(Function(p) p.heal_detail_no = heal_detail_no AndAlso p.RecordState <> BaseBeauty.enuRecordState.Deleted).ToList.Count
            Dim aTreat = TreatDocViewModelList.FirstOrDefault(Function(f) f.heal_detail_no = heal_detail_no)
            Dim gr = grdElecDoc.Rows.FirstOrDefault(Function(f) f.Cells("heal_detail_no").Value = heal_detail_no)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As TreatDocMaintainViewModel = gr.Tag
            If gr IsNot Nothing Then
                dr.SetCellValue("DocCount", docCount)
                dc.DocCount = docCount
            End If

        Next
    End Sub

    Sub LoadTreatDocLinkGrid(heal_detail_no As String)
        Dim lst = TreatDocLinkList.Where(Function(f) f.heal_detail_no = heal_detail_no AndAlso
                                             f.RecordState <> BaseBeauty.enuRecordState.Deleted).OrderBy(Function(f) f.SortItem).ToList()

        dsTreatDocLink.Rows.Clear()
        dsTreatDocLink.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr As UltraGridRow = grdTreatDocLink.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As TreatDocLink = lst(i)
            gr.Tag = dc
            dr.Tag = dc

            With dc
                dr.SetCellValue("FormNum", .FormNum)
                dr.SetCellValue("FormName", .FormName)
                dr.SetCellValue("SortItem", .SortItem)
                dr.SetCellValue("PkeyDoc", .PkeyDoc)
                dr.SetCellValue("FormType", .FormType)
            End With
        Next
        grdTreatDocLink.DisplayLayout.Bands(0).Columns("SortItem").SortIndicator = SortIndicator.Ascending
        grdTreatDocLink.Update()
    End Sub

    Sub OpenFile(filePkey As Integer)
        If Not bwOpenFile.IsBusy Then
            pb.ShowLoadingBar("讀取檔案")
            Dim dic As New Dictionary(Of String, Object)
            With dic
                dic.Add("filePkey", filePkey)

            End With
            bwOpenFile.RunWorkerAsync(dic)
        End If
    End Sub
    Private Sub grdTreatDocLink_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdTreatDocLink.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "PkeyDoc"
                Dim dc As TreatDocLink = e.Cell.Row.Tag
                Dim filePkey = dc.PkeyDoc
                OpenFile(filePkey)
        End Select
    End Sub

    Private Sub grdFormDoc_ClickCellButton(sender As Object, e As CellEventArgs) Handles grdFormDoc.ClickCellButton

        Select Case e.Cell.Column.Key
            Case "PkeyDoc"
                Dim dc As FormDoc = e.Cell.Row.Tag
                Dim filePkey = dc.PkeyDoc
                OpenFile(filePkey)
        End Select

    End Sub

    Private Sub bwOpenFile_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwOpenFile.DoWork
        Dim dic As Dictionary(Of String, Object) = e.Argument

        'Dim ms As MemoryStream = eDocFactory.instance.GetElecDocFile(dic("filePkey"))
        Dim rs = eDocFactory.instance.GetElecDocFile(dic("filePkey"))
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
        pb.Hide()

        Dim rs As ReturnStatus = e.Result

        If rs.IsSuccess Then
            Dim filePath As String = rs.Tag
            Dim fileType As String = rs.message
            Select Case fileType
                Case "URL"
                Case Else
                    Dim bytes As Byte() = rs.Tag1
                    Dim ms = New MemoryStream(bytes)

                    Using fs As New System.IO.FileStream(filePath, FileMode.OpenOrCreate)
                        ms.WriteTo(fs)
                        fs.Close()
                        ms.Close()
                    End Using

                    'filePath = "D:\Temp\31.pdf"
                    Dim ldoc As PdfLoadedDocument = New PdfLoadedDocument(filePath)
                    Dim lForm As PdfLoadedForm = ldoc.Form()
                    If lForm IsNot Nothing Then
                        Dim helper As New PdfHelper()
                        helper.AddField("DocName", "Yihsin Lin")
                        helper.AddField("CustName", "林君翰")
                        lForm.ImportDataXFDF(helper.GetXfdfDataFromBytes())

                        ldoc.Save(filePath)
                        ldoc.Close()
                    End If
            End Select

            Factory.OpenFile(filePath)
        Else
            MessageBox.Show(rs.message, "系統警告", MessageBoxButtons.OK)
        End If
    End Sub

    Private Sub grdTreatDocLink_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdTreatDocLink.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        Dim formNum As String = ""
        Dim msg As String = ""
        If e.Rows.Count = 1 Then
            formNum = CType(e.Rows(0).Tag, TreatDocLink).FormNum
            msg = String.Format("確定移除選定的表格[{0}]?", formNum)
        Else
            msg = String.Format("確定移除{0}個選定的表格?", e.Rows.Count)
        End If
        If MessageBox.Show(msg, "刪除警告", MessageBoxButtons.YesNo) = DialogResult.No Then

            e.Cancel = True

            Exit Sub
        End If

        For Each item In e.Rows
            Dim dc As TreatDocLink = item.Tag
            dc.RecordState = BaseBeauty.enuRecordState.Deleted
        Next
    End Sub

    Private Sub btnClearCheckedItems_Click(sender As Object, e As EventArgs) Handles btnClearCheckedItems.Click
        Dim checkedItems = grdElecDoc.Rows.Where(Function(p) p.Cells("IsChecked").Value).ToList()
        For Each gr In checkedItems
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As TreatDocMaintainViewModel = dr.Tag
            dr.SetCellValue("IsChecked", False)
            dc.IsChecked = False
        Next
    End Sub

    Private Sub grdTreatDocLink_Paint(sender As Object, e As PaintEventArgs) Handles grdTreatDocLink.Paint
        If grdTreatDocLink.ActiveRow IsNot Nothing Then
            If grdTreatDocLink.ActiveRow IsNot Nothing Then
                Dim dc As TreatDocLink = grdTreatDocLink.ActiveRow.Tag
                Dim formNum As String = dc.FormNum
                Dim selectedCount = grdTreatDocLink.Selected.Rows.Count
                If grdTreatDocLink.Selected.Rows.Count > 1 Then
                    btnDeleteLink.Text = String.Format("移除{0}個選定表單", selectedCount)
                Else
                    btnDeleteLink.Text = String.Format("移除選定表單[{0}]", formNum)
                End If

            End If

            btnDeleteLink.Enabled = True
        Else
            btnDeleteLink.Enabled = False
        End If
    End Sub

    Private Sub btnDeleteLink_Click(sender As Object, e As EventArgs) Handles btnDeleteLink.Click
        If grdTreatDocLink.ActiveRow IsNot Nothing Then
            grdTreatDocLink.DeleteSelectedRows(False)
            'grdTreatDocLink.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdTreatDocLink_AfterSelectChange(sender As Object, e As AfterSelectChangeEventArgs) Handles grdTreatDocLink.AfterSelectChange
        'If grdTreatDocLink.ActiveRow IsNot Nothing Then
        '    Dim dc As TreatDocLink = grdTreatDocLink.ActiveRow.Tag
        '    Dim formNum As String = dc.FormNum
        '    btnDeleteLink.Text = String.Format("移除選定表單[{0}]", formNum)
        'End If
    End Sub

    Private Sub grdTreatDocLink_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdTreatDocLink.AfterRowsDeleted
        If lblSelectedRowName.Tag IsNot Nothing Then
            UpdateDocCount_TreatDocGrid(lblSelectedRowName.Tag)
        End If
        UpdateTreatDocLinkData()
        LoadFormDocGrid()
    End Sub

    Sub UpdateTreatDocLinkData()
        If Not bwUpdateTreatDocLink.IsBusy Then
            bwUpdateTreatDocLink.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwUpdateTreatDocLink_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateTreatDocLink.DoWork
        Dim rs = eDocFactory.instance.UpdateTreatDocLink(TreatDocLinkList)
        e.Result = rs
    End Sub

    Private Sub bwUpdateTreatDocLink_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateTreatDocLink.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            Factory.ShowBalloonTip(rs.message, "訊息提示")
                        End If
                    End Sub)
    End Sub

    Private Sub txtFormNum_TextChanged(sender As Object, e As EventArgs) Handles txtFormNum.TextChanged
        LoadFormDocGrid()
    End Sub

    Private Sub txtFormName_TextChanged(sender As Object, e As EventArgs) Handles txtFormName.TextChanged
        LoadFormDocGrid()
    End Sub

    Private Sub btnCleanFormFilter_Click(sender As Object, e As EventArgs) Handles btnCleanFormFilter.Click
        txtFormNum.Text = String.Empty
        txtFormName.Text = String.Empty
    End Sub


End Class
