Imports Infragistics.Win.UltraWinListView
Imports System.IO
Imports System.ComponentModel
Imports Infragistics.Win.UltraWinEditors
Imports BeautyDAL
Imports Infragistics.Win.Misc

Public Class frmMultiImagePropertyEditor
    Private _PersonWithMultiPhoto As Boolean = False
    Public Property PersonWithMutiPhoto() As Boolean
        Get
            Return _PersonWithMultiPhoto
        End Get
        Set(ByVal value As Boolean)
            _PersonWithMultiPhoto = value
        End Set
    End Property

    Private _selectedListViewItem As UltraListViewItem
    Public Property selectedListViewItem() As UltraListViewItem
        Get
            Return _selectedListViewItem
        End Get
        Set(ByVal value As UltraListViewItem)
            _selectedListViewItem = value
        End Set
    End Property

    Private _lv As UltraListView
    Public Property lvFileList() As UltraListView
        Get
            Return _lv
        End Get
        Set(ByVal value As UltraListView)
            _lv = value
        End Set
    End Property

    Dim checkedTocList As New List(Of v_img_toc)

    Function GetCheckBoxes(c As Control) As List(Of UltraCheckEditor)
        Dim lst As New List(Of UltraCheckEditor)
        If c.HasChildren Then
            For Each cc As Control In c.Controls
                If cc.GetType() Is (GetType(Panel)) Then
                    If CType(cc, Panel).HasChildren Then
                        lst.AddRange(GetCheckBoxes(cc))
                    End If
                ElseIf cc.GetType() Is (GetType(UltraPanel)) Then
                    If CType(cc, UltraPanel).HasChildren Then
                        lst.AddRange(GetCheckBoxes(cc))
                    End If
                ElseIf cc.GetType().Name = "UltraPanelClientAreaUnsafe" Then
                    lst.AddRange(GetCheckBoxes(cc))
                Else
                    If cc.GetType() Is GetType(UltraCheckEditor) Then
                        lst.Add(cc)
                    End If
                End If
            Next
        Else
            If c.GetType() Is GetType(UltraCheckEditor) Then
                lst.Add(c)
            End If
        End If
        Return lst
    End Function

    Dim ChangedData As New Dictionary(Of String, Object)
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Sub SaveChanges()
        Dim IsChecked As Boolean = False
        Dim checks As List(Of UltraCheckEditor) = GetCheckBoxes(pnlDefaultProperties)
        'If Not checks.Where(Function(p) p.Checked = True).Any Then
        '    MessageBox.Show("必須至少選取一項要變更的屬性", "系統提示", MessageBoxButtons.OK)
        '    Exit Sub
        'End If

        Me.Focus()


        ' 取得所有被勾選的屬性，並將欄位值存入ChangedData
        Dim checkedList As List(Of UltraCheckEditor) = checks.Where(Function(p) p.Checked = True).ToList
        ChangedData.Clear()
        For Each chk As UltraCheckEditor In checkedList
            Dim str_val As String = Nothing
            Select Case chk.Tag
                Case FilePropertyNames.關鍵字
                    str_val = ""
                    If Not String.IsNullOrEmpty(txtDescription.Text) Then
                        str_val = txtDescription.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case FilePropertyNames.肖像權合約
                    Dim bit_val As Boolean? = Nothing
                    If chkPR_Agreement.Checked Then
                        bit_val = chkPR_Agreement.Checked
                        ChangedData.Add(chk.Tag, bit_val)
                    Else
                        ChangedData.Add(chk.Tag, Nothing)
                    End If
                Case FilePropertyNames.肖像權編碼
                    str_val = ""
                    If Not String.IsNullOrEmpty(txtPR_Num.Text) Then
                        str_val = txtPR_Num.Text
                    End If

                    ChangedData.Add(chk.Tag, str_val)
                Case FilePropertyNames.訂單編號
                    str_val = ""
                    If Not String.IsNullOrEmpty(txtOrderNum.Text) Then
                        str_val = txtOrderNum.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case FilePropertyNames.文件名稱
                    str_val = ""
                    If Not String.IsNullOrEmpty(txtDocName.Text) Then
                        str_val = txtDocName.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case FilePropertyNames.文件說明
                    str_val = ""
                    If Not String.IsNullOrEmpty(txtDescription.Text) Then
                        str_val = txtDescription.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case "客戶編號"
                    str_val = ""
                    If Not String.IsNullOrEmpty(txtCustID.Text) Then
                        str_val = txtCustID.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case "客戶姓名"
                    If Not String.IsNullOrEmpty(txtCustName.Text) Then
                        str_val = txtCustName.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case "客戶生日"
                                'Dim date_val As Date? = Nothing
                                'If dtpBirthday.Value IsNot Nothing Then
                                '    date_val = dtpBirthday.Value
                                '    ChangedData.Add(chk.Tag, date_val)
                                'Else
                                '    ChangedData.Add(chk.Tag, Nothing)
                                'End If
                Case "醫生姓名"
                    If Not String.IsNullOrEmpty(txtDoctor.Text) Then
                        str_val = txtDoctor.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                    str_val = ""
                    If txtDoctor.Tag Is DBNull.Value Then
                        str_val = ""
                    Else
                        If Not String.IsNullOrEmpty(txtDoctor.Tag) Then
                            str_val = txtDoctor.Tag
                        End If
                    End If

                    ChangedData.Add("醫生ID", str_val)
                Case "區間"
                    If Not String.IsNullOrEmpty(cboPeriod.Text) Then
                        str_val = cboPeriod.Text
                    End If
                    ChangedData.Add(chk.Tag, str_val)
                Case "建立日期"
                    Dim date_val As Date? = Nothing
                    If dtpPhotoTime.Value IsNot Nothing Then
                        date_val = dtpPhotoTime.Value
                        ChangedData.Add(chk.Tag, date_val)
                    Else
                        ChangedData.Add(chk.Tag, Nothing)
                    End If
                Case "療程項目"
                    If Not String.IsNullOrEmpty(txtHealDetailNo.Tag) Then
                        str_val = txtHealDetailNo.Tag
                    End If
                    ChangedData.Add(chk.Tag, str_val)

                    If Not String.IsNullOrEmpty(txtHealDetailNo.Tag) Then
                        str_val = txtHealDetailNo.Text
                    End If
                    ChangedData.Add("療程名稱", str_val)
                Case "簡介照"
                    Dim bit_val As Boolean? = Nothing
                    If chkProfile.Checked Then
                        If PersonWithMutiPhoto Then
                            MessageBox.Show("如果同一位客戶包含一張以上的照片" & vbCrLf & "不允許指定[病歷照]" & vbCrLf & vbCrLf & "p.s.一位客戶只能允許設定一張[病歷照]", "系統提示", MessageBoxButtons.OK)
                            chkProfileUpdate.Checked = False
                            pb.Hide()
                            Exit Sub
                        End If
                        bit_val = chkProfile.Checked
                        ChangedData.Add(chk.Tag, bit_val)
                    Else
                        ChangedData.Add(chk.Tag, Nothing)
                    End If
                Case "展示"
                    Dim bit_val As Boolean? = Nothing
                    If chkDisplay.Checked Then
                        bit_val = chkDisplay.Checked
                        ChangedData.Add(chk.Tag, bit_val)
                    Else
                        ChangedData.Add(chk.Tag, Nothing)
                    End If
            End Select
        Next

        ' 檢核輸入欄位
        Dim rs As ReturnStatus = ValidateInputFields()
        If Not rs.IsSuccess Then
            MessageBox.Show(rs.message, "系統提示", MessageBoxButtons.OK)
            Exit Sub
        End If

        ' 更新已選取的 TOC 列表
        checkedTocList.Clear()
        For Each item In lvFileList.CheckedItems
            checkedTocList.Add(item.SubItems(0).Tag)
        Next

        If Not bwValidateFields.IsBusy Then
            pb.ShowLoadingBar("驗證欄位 ...")
            bwValidateFields.RunWorkerAsync()
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "儲存變更"
                SaveChanges()

            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Function ValidateInputFields() As ReturnStatus
        Dim rs As New ReturnStatus() With {.IsSuccess = True, .message = ""}
        Dim errorMessages As New List(Of String)

        If ChangedData.Count = 0 Then
            errorMessages.Add("- 必須至少選取一項要變更的屬性")
        End If
        Dim hasAgreement = toc.portraitright_agreement
        Dim portraitRightNum As String = toc.portraitright_num
        Dim orderNum As String = toc.order_num

        If hasAgreement AndAlso String.IsNullOrWhiteSpace(toc.order_num) Then
            errorMessages.Add("- [肖像權合約]必須提供[訂單編號]")
        End If

        If hasAgreement AndAlso Not String.IsNullOrWhiteSpace(toc.order_num) Then
            toc.portraitright_num = toc.order_num
        End If

        'If hasAgreement AndAlso String.IsNullOrWhiteSpace(portraitRightNum) Then
        '    errorMessages.Add("- [肖像權合約]必須提供[肖像權編碼]")
        'End If

        If errorMessages.Count > 0 Then
            rs.IsSuccess = False
            rs.message = String.Join(Environment.NewLine, errorMessages)
        End If
        Return rs
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Friend WithEvents toc As v_img_toc


    Sub LoadProperties()
        txtDocName.DataBindings.Clear()
        txtDescription.DataBindings.Clear()
        txtCustID.DataBindings.Clear()
        txtCustName.DataBindings.Clear()
        'dtpBirthday.DataBindings.Clear()
        txtDoctor.DataBindings.Clear()
        cboPeriod.DataBindings.Clear()
        dtpPhotoTime.DataBindings.Clear()

        txtHealDetailNo.DataBindings.Clear()
        chkProfile.DataBindings.Clear()
        chkDisplay.DataBindings.Clear()
        chkPR_Agreement.DataBindings.Clear()
        txtOrderNum.DataBindings.Clear()
        txtPR_Num.DataBindings.Clear()


        If selectedListViewItem IsNot Nothing Then
            Dim f As FileInfo = selectedListViewItem.Tag
            pbxSelected.Image = Image.FromFile(f.FullName).GetThumbnailImage(320, 240, Nothing, Nothing)
            pbxSelected.Tag = selectedListViewItem

            Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "v_img_toc")
            toc = Factory.CloneProperties(Of v_img_toc)(dcs, selectedListViewItem.SubItems(0).Tag)
        Else
            toc = New v_img_toc
        End If

        toc.doctor_id = toc.doctor_id & ""
        toc.doctor = toc.doctor & ""

        txtDocName.DataBindings.Add("text", toc, "doc_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDescription.DataBindings.Add("text", toc, "doc_descr", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustID.DataBindings.Add("text", toc, "cust_id", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustName.DataBindings.Add("text", toc, "cust_name", True, DataSourceUpdateMode.OnPropertyChanged)
        'dtpBirthday.DataBindings.Add("Value", toc, "cust_birthday", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctor.DataBindings.Add("text", toc, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctor.DataBindings.Add("tag", toc, "doctor_id", True, DataSourceUpdateMode.OnPropertyChanged)
        cboPeriod.DataBindings.Add("value", toc, "period", True, DataSourceUpdateMode.OnPropertyChanged)
        dtpPhotoTime.DataBindings.Add("value", toc, "photo_time", True, DataSourceUpdateMode.OnPropertyChanged)

        txtHealDetailNo.DataBindings.Add("Text", toc, "heal_name", True, DataSourceUpdateMode.OnPropertyChanged)
        chkProfile.DataBindings.Add("Checked", toc, "profile", True, DataSourceUpdateMode.OnPropertyChanged)
        chkDisplay.DataBindings.Add("Checked", toc, "display", True, DataSourceUpdateMode.OnPropertyChanged)

        chkPR_Agreement.DataBindings.Add("Checked", toc, "portraitright_agreement", True, DataSourceUpdateMode.OnPropertyChanged)
        txtOrderNum.DataBindings.Add("Text", toc, "order_num", True, DataSourceUpdateMode.OnPropertyChanged)
        txtPR_Num.DataBindings.Add("Text", toc, "portraitright_num", True, DataSourceUpdateMode.OnPropertyChanged)


        'AddHandler CType(toc, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged

        chkDocNameUpdate.Tag = FilePropertyNames.文件名稱
        chkDocDescr.Tag = FilePropertyNames.文件說明
        chkDoctor.Tag = "醫生姓名"
        chkPeriod.Tag = "區間"
        chkPhotoTime.Tag = "建立日期"

        chkHealItemUpdate.Tag = "療程項目"
        chkProfileUpdate.Tag = FilePropertyNames.簡介照
        chkDisplayUpdate.Tag = FilePropertyNames.展示

        chkPR_AgreementUpdate.Tag = FilePropertyNames.肖像權合約
        chkOrderNumUpdate.Tag = FilePropertyNames.訂單編號
        chkPR_NumUpdate.Tag = FilePropertyNames.肖像權編碼

    End Sub
    Dim IsLoaded As Boolean = False
    Private Sub frmImgPropertyEditor_Load(sender As Object, e As EventArgs) Handles Me.Load
        If lvFileList.CheckedItems.Count = 1 Then
            pnlImage.Visible = True
            selectedListViewItem = lvFileList.CheckedItems(0)
            pnlCustomer.Visible = True
        Else
            pnlImage.Visible = False
            pnlCustomer.Visible = False
            'pnlPR.Visible = False
        End If
        Me.Text = String.Format("圖片屬性修改 - {0}個檔案已選取", lvFileList.CheckedItems.Count)
        LoadProperties()
        IsLoaded = True

        Dim lst = lvFileList.CheckedItems.Where(Function(p) p.SubItems(0).Tag IsNot Nothing).Select(Function(p) p.SubItems(0).Tag).ToList()
        Dim coll As New List(Of String)
        For Each item As v_img_toc In lst
            If Not coll.Contains(item.cust_id) Then
                coll.Add(item.cust_id)
            Else
                PersonWithMutiPhoto = True
                Exit For
            End If
        Next

        '肖像權編碼欄位移除
        Me.Height -= 30

        If lvFileList.CheckedItems.Count > 1 Then
            Me.Height -= (350 - 68)
        End If
    End Sub

    Private Sub btnFindCustomer_Click(sender As Object, e As EventArgs)
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                Dim cust As customer = frm.returnCustomer
                cust_id = cust.cust_id
                Dim cust_name As String = cust.cust_name
                Dim dob = cust.birthday
                txtCustID.Text = cust_id
                txtCustName.Text = cust_name
            End If
        Else
            txtCustID.Text = String.Empty
            txtCustName.Text = String.Empty
        End If

    End Sub

    Private Sub btnDoctor_Click(sender As Object, e As EventArgs) Handles btnDoctor.Click
        Dim frm As New frm員工清單
        frm.position = "醫生"
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emp = frm.ReturnItem
            txtDoctor.Text = emp.emp_name
            txtDoctor.Tag = emp.emp_id
        Else
            txtDoctor.Text = String.Empty
            txtDoctor.Tag = String.Empty
        End If

    End Sub

    Private Sub bwUpdateProperties_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateProperties.DoWork
        Dim tocs As List(Of Integer) = e.Argument
        Dim rs As ReturnStatus = ImageController.instance.UpdateToc(tocs, ChangedData)
        e.Result = rs
    End Sub

    Private Sub bwUpdateProperties_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateProperties.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then

                            If ChangedData.Where(Function(p) p.Key = "簡介照").Any Then
                                If ChangedData.Where(Function(p) p.Key = "簡介照").FirstOrDefault().Value Then
                                    For Each selected In lvFileList.CheckedItems
                                        Dim dc As v_img_toc = CType(selected.SubItems(0).Tag, v_img_toc)
                                        Dim custid = dc.cust_id
                                        For Each lvItm In lvFileList.Items
                                            If CType(lvItm.SubItems(0).Tag, v_img_toc).cust_id = custid Then
                                                lvItm.SubItems("profile").Value = ""
                                                CType(lvItm.SubItems(0).Tag, v_img_toc).profile = False
                                            End If
                                        Next
                                    Next
                                End If
                            End If

                            For Each selected In lvFileList.CheckedItems
                                Dim toc1 As v_img_toc = selected.SubItems(0).Tag
                                For Each changedTOC In ChangedData
                                    Dim prop_name As String = changedTOC.Key
                                    Dim prop_val As Object = changedTOC.Value
                                    Select Case prop_name
                                        Case "文件名稱"
                                            selected.SubItems("doc_name").Value = prop_val
                                            toc1.doc_name = prop_val
                                        Case "文件說明"
                                            selected.SubItems("doc_descr").Value = prop_val
                                            toc1.doc_descr = prop_val
                                        Case "客戶編號"
                                            'txtCustID.Text = prop_val
                                            'toc1.cust_id = prop_val
                                        Case "客戶姓名"
                                            'selected.SubItems("cust_name").Value = prop_val
                                            'toc1.cust_name = prop_val
                                        Case "客戶生日"
                                            'If prop_val IsNot Nothing Then
                                            '    dtpBirthday.Value = prop_val
                                            'Else
                                            '    dtpBirthday.Value = Nothing
                                            'End If
                                            'toc1.cust_birthday = prop_val
                                        Case "醫生姓名"
                                            selected.SubItems("doctor").Value = prop_val
                                            toc1.doctor = prop_val
                                        Case "醫生ID"

                                            toc1.doctor_id = prop_val
                                        Case "區間"
                                            selected.SubItems("period").Value = prop_val
                                            toc1.period = prop_val
                                        Case "建立日期"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("photo_time").Value = CType(prop_val, Date).ToString("yyyy年MM月dd日")
                                                toc1.photo_time = prop_val
                                            Else
                                                selected.SubItems("photo_time").Value = Nothing
                                                toc1.photo_time = Nothing
                                            End If
                                        Case "療程項目"
                                            If prop_val IsNot Nothing Then
                                                'selected.SubItems("heal_detail_no").Value = prop_val
                                                toc1.heal_detail_no = prop_val
                                            Else
                                                'selected.SubItems("photo_time").Value = Nothing
                                                toc1.photo_time = Nothing
                                            End If
                                        Case "療程名稱"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("heal_name").Value = prop_val
                                                toc1.heal_name = prop_val
                                            Else
                                                selected.SubItems("heal_name").Value = Nothing
                                                toc1.heal_name = Nothing
                                            End If
                                        Case "簡介照"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("profile").Value = IIf(prop_val = True, "有", "")
                                                toc1.profile = prop_val
                                            Else
                                                selected.SubItems("profile").Value = Nothing
                                                toc1.profile = False
                                            End If
                                        Case "展示"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("display").Value = IIf(prop_val, "有", "")
                                                toc1.display = prop_val
                                            Else
                                                selected.SubItems("display").Value = Nothing
                                                toc1.display = False
                                            End If
                                        Case "肖像權合約"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("portraitright_agreement").Value = IIf(prop_val, "有", "")
                                                toc1.portraitright_agreement = prop_val
                                            Else
                                                selected.SubItems("portraitright_agreement").Value = Nothing
                                                toc1.portraitright_agreement = False
                                            End If
                                        Case "肖像權編碼"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("portraitright_num").Value = prop_val
                                                toc1.portraitright_num = prop_val
                                            Else
                                                selected.SubItems("portraitright_num").Value = Nothing
                                                toc1.portraitright_num = Nothing
                                            End If
                                        Case "訂單編號"
                                            If prop_val IsNot Nothing Then
                                                selected.SubItems("order_num").Value = prop_val
                                                toc1.order_num = prop_val
                                            Else
                                                selected.SubItems("order_num").Value = Nothing
                                                toc1.order_num = Nothing
                                            End If
                                    End Select
                                Next
                            Next
                            lvFileList.Refresh()
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub



    Private Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtPR_Num.TextChanged

    End Sub

    Private Sub txtPR_Num_ValueChanged(sender As Object, e As EventArgs) Handles txtPR_Num.ValueChanged
        If IsLoaded Then
            chkPR_NumUpdate.Checked = True
        End If
    End Sub

    Private Sub txtDocName_ValueChanged(sender As Object, e As EventArgs) Handles txtDocName.ValueChanged
        If IsLoaded Then
            chkDocNameUpdate.Checked = True
        End If
    End Sub

    Private Sub txtDescription_ValueChanged(sender As Object, e As EventArgs) Handles txtDescription.ValueChanged
        If IsLoaded Then
            chkDocDescr.Checked = True
        End If
    End Sub

    Private Sub txtDoctor_ValueChanged(sender As Object, e As EventArgs) Handles txtDoctor.ValueChanged
        If IsLoaded Then
            chkDoctor.Checked = True
        End If

    End Sub

    Private Sub cboPeriod_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboPeriod.SelectionChangeCommitted
        If IsLoaded Then
            chkPeriod.Checked = True
        End If
    End Sub

    Private Sub dtpPhotoTime_ValueChanged(sender As Object, e As EventArgs) Handles dtpPhotoTime.ValueChanged
        If IsLoaded Then
            chkPhotoTime.Checked = True
        End If
    End Sub

    Private Sub dtpPhotoTime_AfterExitEditMode(sender As Object, e As EventArgs) Handles dtpPhotoTime.AfterExitEditMode

    End Sub

    Private Sub UltraButton5_Click(sender As Object, e As EventArgs) Handles UltraButton5.Click
        Dim frm As New Selectors.frmSelectTreatment
        Dim heal_detail_no As String = ""
        Dim heal_part_no As String = ""
        Dim heal_name As String = ""
        If frm.ShowDialog(Me) = DialogResult.OK Then
            If frm.detail_no IsNot Nothing Then
                heal_detail_no = frm.detail_no.heal_detail_no
                heal_name = String.Format("{0}/{1}/{2}", frm.master_no.item_name, frm.item_no.item_name, frm.detail_no.detail_name)
            ElseIf frm.part_no IsNot Nothing Then
                heal_detail_no = frm.part_no.heal_part_no
                heal_name = String.Format("{0}/{1}/{2}", frm.master_no.item_name, frm.item_no.item_name, frm.part_no.item_name)
            ElseIf frm.item_no IsNot Nothing Then
                heal_detail_no = frm.item_no.heal_item_no
                heal_name = String.Format("{0}/{1}", frm.master_no.item_name, frm.item_no.item_name)
            ElseIf frm.master_no IsNot Nothing Then
                heal_detail_no = frm.master_no.heal_no
                heal_name = String.Format("{0}", frm.master_no.item_name)
            End If
            chkHealItemUpdate.Checked = True
        End If
        txtHealDetailNo.Text = heal_name
        If Not String.IsNullOrEmpty(heal_detail_no) Then
            txtHealDetailNo.Tag = heal_detail_no
        Else
            txtHealDetailNo.Tag = Nothing
        End If
    End Sub

    Private Sub chkProfile_CheckedChanged(sender As Object, e As EventArgs) Handles chkProfile.CheckedChanged
        If IsLoaded Then
            chkProfileUpdate.Checked = True
        End If
    End Sub

    Private Sub chkDisplay_CheckedChanged(sender As Object, e As EventArgs) Handles chkDisplay.CheckedChanged
        If IsLoaded Then
            chkDisplayUpdate.Checked = True
        End If
    End Sub

    Private Sub txtOrderNum_ValueChanged(sender As Object, e As EventArgs) Handles txtOrderNum.ValueChanged
        If IsLoaded Then
            chkOrderNumUpdate.Checked = True
        End If
    End Sub

    Private Sub chkPR_Agreement_CheckedChanged(sender As Object, e As EventArgs) Handles chkPR_Agreement.CheckedChanged
        If IsLoaded Then
            chkPR_AgreementUpdate.Checked = True
        End If
    End Sub

    Private Sub toc_PropertyChanged(sender As Object, e As PropertyChangedEventArgs) Handles toc.PropertyChanged
        Select Case e.PropertyName
            Case "portraitright_num"
                chkPR_NumUpdate.Checked = True
            Case "doc_descr"
                chkDocDescr.Checked = True
            Case "order_num"
                chkOrderNumUpdate.Checked = True
        End Select
    End Sub

    Private Sub bwValidateFields_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwValidateFields.DoWork
        Dim rs As New ReturnStatus
        Dim errorMessages As New List(Of String)

        Dim custId As String = toc.cust_id
        Dim custName As String = toc.cust_name
        Dim orderNum As String = toc.order_num
        Dim hasPR As Boolean = toc.portraitright_agreement
        Dim hasMultiIndexedUsers As Boolean = (checkedTocList.Select(Function(t) t.cust_id).Distinct().ToList().Count > 1)
        If hasPR Then
            If hasMultiIndexedUsers Then
                ' 如果有肖像權合約，則不允許同時修改屬於不同客戶的檔案
                errorMessages.Add($"- [肖像權合約]不允許指定給被索引的不同客戶檔案")
            End If

            If String.IsNullOrEmpty(orderNum) Then
                errorMessages.Add($"- 肖像權合約必須提供[訂單編號]")
            End If
        End If

        If errorMessages.Count = 0 Then
            'toc = checkedTocList(0)
            '屬於同一客戶
            custId = checkedTocList(0).cust_id
            custName = checkedTocList(0).cust_name

            For Each item In ChangedData
                Try
                    Select Case item.Key
                        Case "肖像權合約"
                            If hasPR Then

                            End If
                        Case "訂單編號"
                            orderNum = item.Value
                            rs = OrderFactory.ValidateOrderNumber(orderNum)
                            If Not rs.IsSuccess Then
                                errorMessages.Add(rs.message)
                                Exit For
                            Else
                                Dim ord As ord010 = rs.Tag
                                Dim checkedToc As v_img_toc = checkedTocList(0)

                                If custId <> ord.cust_id Then
                                    errorMessages.Add($"- [訂單編號:{orderNum}>客戶:{ord.cust_name}]與被索引的檔案客戶[{custName}]不符")
                                    Exit For
                                End If

                                '判斷訂單的客戶是否與目前索引的客戶相同
                                If custId <> ord.cust_id Then
                                    errorMessages.Add($"- 訂單編號[{orderNum}]的客戶[{ord.cust_name}]與目前檔案索引的客戶[{custName}]不符，請確認訂單資料是否正確")
                                    Exit For
                                End If

                                If hasPR Then
                                    '判斷訂單是否已經有肖像權合約
                                    Dim rs1 = eDocFactory.instance.ValidatePortraitRightOrderNum(orderNum, custId, custName)
                                    If Not rs1.IsSuccess Then
                                        errorMessages.Add(rs1.message)
                                    End If
                                End If
                            End If
                    End Select
                Catch ex As Exception
                    errorMessages.Add(ex.Message)
                End Try
            Next
        End If

        If errorMessages.Count > 0 Then
            rs.IsSuccess = False
            rs.message = String.Join(Environment.NewLine, errorMessages)
        Else
            rs.IsSuccess = True
        End If

        If rs.IsSuccess Then
            If ChangedData.ContainsKey(FilePropertyNames.肖像權合約) Then
                Dim hasAgreement As Boolean = ChangedData(FilePropertyNames.肖像權合約)
                orderNum = toc.order_num
                If hasAgreement And Not String.IsNullOrWhiteSpace(orderNum) Then
                    rs = UpdatePortraitRightOrder()
                End If

            End If
        End If
        e.Result = rs
    End Sub

    Function UpdatePortraitRightOrder() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim orderNum As String = toc.order_num
            Dim portraitRightNumber As String = toc.portraitright_num
            rs = eDocFactory.instance.UpdatePortraitRightFileDataByOrderNum(orderNum, portraitRightNumber, checkedTocList)

        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Private Sub bwValidateFields_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwValidateFields.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If Not rs.IsSuccess Then
                            MessageBox.Show(rs.message, "欄位驗證失敗", MessageBoxButtons.OK)
                            Exit Sub
                        End If

                        If Not bwUpdateProperties.IsBusy Then
                            pb.ShowLoadingBar("儲存變更...")

                            Dim tocs As New List(Of Integer)
                            For Each item In lvFileList.CheckedItems
                                tocs.Add(CType(item.SubItems(0).Tag, v_img_toc).toc_id)
                            Next
                            bwUpdateProperties.RunWorkerAsync(tocs)
                        End If

                    End Sub)
    End Sub

    Private Sub frmMultiImagePropertyEditor_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
            Case Keys.Enter
                SaveChanges()
        End Select
    End Sub
End Class