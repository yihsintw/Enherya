Imports Infragistics.Win.UltraWinDataSource
Imports BeautyBase
Imports System.ComponentModel

Public Class frmProdDetail
    Enum enuFormMode
        create
        modfiy
    End Enum

    Dim WithEvents imgViewer As New ucImageViewer

    Sub OnImageChanged(ByVal img_id As String) Handles imgViewer.OnImageChanged
        prodObj.img_id = img_id
    End Sub

    Private _formMode As enuFormMode = enuFormMode.create
    Public Property formMode() As enuFormMode
        Get
            Return _formMode
        End Get
        Set(ByVal value As enuFormMode)
            _formMode = value
        End Set
    End Property
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmProdDetail_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        grdMemo.PerformAction(UltraGridAction.ExitEditMode)
        grdSup.PerformAction(UltraGridAction.ExitEditMode)

        If IsDataDirty Then
            If MessageBox.Show(LangTo("資料已經變更" & vbCrLf & "需要儲存變更後再離開嗎?"), LangTo("系統警告"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                e.Cancel = True
                SaveChangedData()
                Exit Sub
            End If
        End If

        bwInitLoad = Nothing
        bwLoadProd = Nothing
        pb.Hide()

    End Sub

    Private Sub frmProdDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Dim IsDataDirty As Boolean = False
    Private Sub frmSup_Detail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Private _prodmemos As List(Of BeautyDAL.prod010_memo)
    Public Property ProdMemos() As List(Of BeautyDAL.prod010_memo)
        Get
            Return _prodmemos
        End Get
        Set(ByVal value As List(Of BeautyDAL.prod010_memo))
            _prodmemos = value
        End Set
    End Property

    Sub LoadMemo()
        If ProdMemos Is Nothing Then
            ProdMemos = New List(Of BeautyDAL.prod010_memo)
        End If
        Dim prod_no As String = prodObj.prod_no
        If Not String.IsNullOrEmpty(prod_no) Then
            ProdMemos = SupFactory.GetProdMemos(prod_no)
            dsMemo.Rows.SetCount(ProdMemos.Count)
            For i As Integer = 0 To ProdMemos.Count - 1
                Dim gr = grdMemo.Rows(i)
                Dim dr As UltraDataRow = gr.ListObject
                gr.Tag = ProdMemos(i)
                dr.Tag = ProdMemos(i)
                gr.Cells("memo").Value = ProdMemos(i).memo
                gr.Cells("create_name").Value = ProdMemos(i).create_name
                gr.Cells("create_date").Value = ProdMemos(i).create_date
                gr.Update()
            Next
        End If
    End Sub
    Sub InitLoad()

    End Sub

    Sub LoadProdSup()
        Select Case formMode
            Case enuFormMode.create
            Case enuFormMode.modfiy
                If prodObj IsNot Nothing Then
                    Dim prod_no As String = prodObj.prod_no
                    Dim qry = BeautyBase.SupFactory.GetProdSupByProdNo(prod_no)
                    UltraDataSource1.Rows.SetCount(qry.Count)
                    For i As Integer = 0 To qry.Count - 1
                        UltraDataSource1.Rows(i).Tag = qry(i)
                        With UltraDataSource1.Rows(i)
                            .SetCellValue("pkey", qry(i).pkey)
                            .SetCellValue("prod_no", qry(i).prod_no)
                            .SetCellValue("sup_no", qry(i).sup_no)
                            .SetCellValue("sup_name", qry(i).sup_name)
                            .SetCellValue("sup_prod_no", qry(i).sup_prod_no)
                            .SetCellValue("sup_price", qry(i).sup_price)
                            .SetCellValue("comment", qry(i).comment)
                        End With
                    Next

                    If qry.Count > 0 Then
                        grdSup.Rows(0).Selected = True
                    End If
                End If
        End Select
    End Sub

    Sub BindData()
        txtProdNo.DataBindings.Add("value", prodObj, "prod_no")
        txtProdName.DataBindings.Add("value", prodObj, "prod_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSpec.DataBindings.Add("value", prodObj, "prod_spec", True, DataSourceUpdateMode.OnPropertyChanged)
        txtComment.DataBindings.Add("value", prodObj, "comment", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSalePrice.DataBindings.Add("value", prodObj, "sale_price", True, DataSourceUpdateMode.OnPropertyChanged)
        txtSafeStock.DataBindings.Add("value", prodObj, "safe_stock", True, DataSourceUpdateMode.OnPropertyChanged)

        imgViewer.DataBindings.Add(New Binding("img_id", prodObj, "img_id"))

        cbxUnit.DataBindings.Add("value", prodObj, "prod_unit", True, DataSourceUpdateMode.OnPropertyChanged)

        cbxCat.DataBindings.Add("value", prodObj, "pkey_root", True, DataSourceUpdateMode.OnPropertyChanged)
        cbxProdType.DataBindings.Add("value", prodObj, "pkey_cat", True, DataSourceUpdateMode.OnPropertyChanged)

        LoadCbxSubCat_OnCatChanged()

        cbxProdSubCat.DataBindings.Add("value", prodObj, "pkey_sub_cat", True, DataSourceUpdateMode.OnPropertyChanged)

        txtBasePrice.DataBindings.Add("text", prodObj, "base_sale_price", True, DataSourceUpdateMode.OnPropertyChanged)
        chkSaleItem.DataBindings.Add("Checked", prodObj, "sale_item", True, DataSourceUpdateMode.OnPropertyChanged)
        chkCriticalItem.DataBindings.Add("Checked", prodObj, "critical_item", True, DataSourceUpdateMode.OnPropertyChanged)
        chkNeedUnify.DataBindings.Add("Checked", prodObj, "need_unify", True, DataSourceUpdateMode.OnPropertyChanged)
        chkSpecialItem.DataBindings.Add("Checked", prodObj, "special_item", True, DataSourceUpdateMode.OnPropertyChanged)

        AddHandler prodObj.PropertyChanged, AddressOf OnPropertyChanged

    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        IsDataDirty = True
    End Sub

    Private _prodObj As BeautyDAL.prod010
    Public Property prodObj() As BeautyDAL.prod010
        Get
            Return _prodObj
        End Get
        Set(ByVal value As BeautyDAL.prod010)
            _prodObj = value
        End Set
    End Property
    Sub SaveChangedData()
        Try
            If String.IsNullOrEmpty(prodObj.prod_name & "") Then
                MessageBox.Show("產品名稱必須填寫", "", MessageBoxButtons.OK)
                txtProdName.Focus()
                Exit Sub
            ElseIf cbxCat.SelectedIndex < 0 Then
                MessageBox.Show("分類必須指定", "系統提示", MessageBoxButtons.OK)
                cbxCat.Focus()
                Exit Sub
            ElseIf cbxProdSubCat.SelectedIndex < 0 Then
                MessageBox.Show("[子]分類必須指定", "系統提示", MessageBoxButtons.OK)
                cbxProdSubCat.Focus()
                Exit Sub
            End If

            grdSup.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)
            '一個科號至少含有一家以上廠商
            If UltraDataSource1.Rows.Count = 0 Then
                BeautyBase.Factory.ShowBalloonTip("一個保養品必須含有一個以上的廠商")
                Exit Sub
            End If

            '檢查供應價格是否空白
            For Each item As UltraDataRow In UltraDataSource1.Rows
                If String.IsNullOrEmpty(item.GetCellValue("sup_price") & "") Then
                    BeautyBase.Factory.ShowBalloonTip("供應價格不可空白")
                    Exit Sub
                End If
            Next

            If Not bwSaveChangedData.IsBusy Then
                pb.ShowLoadingBar(LangTo("儲存變更中"))
                bwSaveChangedData.RunWorkerAsync()
            End If
        Catch ex As Exception
            Select Case formMode
                Case enuFormMode.create
                    BeautyBase.Factory.ShowBalloonTip(ex.Message, "新增失敗")
                Case enuFormMode.modfiy
                    BeautyBase.Factory.ShowBalloonTip(ex.Message, "修改失敗")
            End Select
        End Try
    End Sub
    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                SaveChangedData()
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub UltraMaskedEdit2_MaskChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinMaskedEdit.MaskChangedEventArgs)

    End Sub

    Private Sub cbxType_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If prodObj IsNot Nothing Then
            prodObj.prod_unit = cbxUnit.Value
        End If
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        If prodObj IsNot Nothing Then
            prodObj.comment = txtComment.Text
        End If
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(ByVal obj As BeautyDAL.prod010)
        InitializeComponent()
        prodObj = obj
    End Sub

    Dim prod_no As String = ""
    Public Sub New(ByVal prodno As String)
        InitializeComponent()
        Me.prod_no = prodno
        prodObj = Nothing
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim frm As New frmSupplierSearch
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim prodSup As New BeautyDAL.prod_sup
            prodSup.pkey = Guid.NewGuid
            prodSup.prod_no = prodObj.prod_no
            prodSup.sup_no = frm.sup_no
            prodSup.sup_name = frm.sup_name
            prodSup.sup_price = 0
            frm.Dispose()
            Dim isExist As Boolean = False
            For Each item As UltraDataRow In UltraDataSource1.Rows
                If item.GetCellValue("sup_no") = prodSup.sup_no Then
                    isExist = True
                    Exit For
                End If
            Next
            If isExist Then
                BeautyBase.Factory.ShowBalloonTip(String.Format("此保養品的廠商 [{0}] 已存在", prodSup.sup_name), "新增警告")
                Exit Sub
            Else
                Dim gr = grdSup.Rows.Band.AddNew
                Dim dr = gr.ListObject
                dr.Tag = prodSup
                dr.SetCellValue("pkey", prodSup.pkey)
                dr.SetCellValue("prod_no", prodSup.prod_no)
                dr.SetCellValue("sup_no", prodSup.sup_no)
                dr.SetCellValue("sup_name", prodSup.sup_name)
                gr.Cells("sup_price").Value = 0
                gr.Cells("sup_price").Activated = True
                grdSup.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.EnterEditMode)
                gr.Cells("sup_price").SelectAll()
            End If
        End If
    End Sub

    Private Sub UltraGrid1_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdSup.AfterCellUpdate
        Dim cellKeys() As String = {"pkey", "prod_no", "sup_no", "sup_name"}
        If Not cellKeys.Contains(e.Cell.Column.Key) Then
            Dim prodObj As BeautyDAL.prod_sup = UltraDataSource1.Rows(e.Cell.Row.Index).Tag
            Select Case e.Cell.Column.Key
                Case "sup_prod_no"
                    If e.Cell.Value IsNot DBNull.Value Then
                        prodObj.sup_prod_no = e.Cell.Value
                    Else
                        prodObj.sup_prod_no = Nothing
                    End If
                Case "sup_price"
                    If e.Cell.Value IsNot DBNull.Value Then
                        prodObj.sup_price = e.Cell.Value
                    Else
                        prodObj.sup_price = Nothing
                    End If
                Case "comment"
                    If e.Cell.Value IsNot DBNull.Value Then
                        prodObj.comment = e.Cell.Value
                    Else
                        prodObj.comment = Nothing
                    End If
            End Select

        End If

        IsDataDirty = True
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdSup.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show(String.Format("確定移除此廠商 [{0}]", e.Rows(0).GetCellValue("sup_name")), "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            e.Cancel = True
        End If
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If grdSup.Selected().Rows.Count > 0 Then
            grdSup.Selected.Rows(0).Delete()
        End If
    End Sub

    Private Sub txtSalePrice_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSalePrice.ValueChanged
        Dim dblSalePrice As Double
        If Double.TryParse(txtSalePrice.Text, dblSalePrice) Then
            prodObj.sale_price = dblSalePrice
        Else
            prodObj.sale_price = 0
        End If
    End Sub

    Private Sub cbxUnit_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxUnit.ValueChanged
        If prodObj IsNot Nothing Then
            prodObj.prod_unit = cbxUnit.Value
        End If
    End Sub

    Private Sub btnProdCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProdCat.Click
        Dim frm As New frmProdRoot
        frm.currentProd = prodObj
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            cbxCat.DataSource = frm.CatObj.Where(Function(p) p.deleted = False).ToList
            cbxCat.DisplayMember = "item_name"
            cbxCat.ValueMember = "pkey_root"
        End If
    End Sub

    Private Sub btnProdUnit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProdUnit.Click
        Dim frm As New frmProdUnit
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            cbxUnit.DataSource = frm.UnitObj.Where(Function(p) p.deleted = False).ToList
            cbxUnit.DisplayMember = "unit"
            cbxUnit.ValueMember = "unit"
        End If
    End Sub

    'Private Sub txtPriceStaff_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim dblPriceStaff As Double
    '    If Double.TryParse(txtPriceStaff.Text, dblPriceStaff) Then
    '        prodObj.price_staff = dblPriceStaff
    '    Else
    '        prodObj.price_staff = 0
    '    End If
    'End Sub


    Private Sub btnProdSubCat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProdSubCat.Click
        Dim frm As New frmProdSubCategory
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Dim qry = frm.CatObj.Where(Function(p) p.deleted = False).ToList
            'qry.Insert(0, New BeautyDAL.prod_sub_category With {.prod_sub_cat = "無", .pkey_sub_cat = Nothing})
            cbxProdSubCat.DataSource = qry
            cbxProdSubCat.DisplayMember = "prod_sub_cat"
            cbxProdSubCat.ValueMember = "pkey_sub_cat"
        End If
    End Sub

    Private Sub UltraComboEditor1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxProdSubCat.ValueChanged

    End Sub

    Private Sub btnAutogen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAutogen.Click
        Dim appCode As String = "NumGen"
        If Not Emp.Permission(appCode, Emp.enuPermissionType.enable_access, True) Then
            Exit Sub 
        End If
        Dim frmNumGen As New NumGenSys
        frmNumGen.num_type = "PROD"
        frmNumGen.ShowDialog(Me)
    End Sub

    Private Sub btnProdType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProdType.Click
        Dim frm As New frmProdCategory
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            cbxProdType.DataSource = frm.CatObj.Where(Function(p) p.deleted = False).ToList
            cbxProdType.DisplayMember = "prod_cat"
            cbxProdType.ValueMember = "pkey_cat"
        End If
    End Sub

    Private Sub cbxProdType_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxProdType.SelectionChangeCommitted
        If prodObj IsNot Nothing Then
            prodObj.pkey_cat = cbxProdType.Value
            prodObj.prod_cat = cbxProdType.Text
        End If

    End Sub

    Private Sub cbxProdSubCat_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxProdSubCat.SelectionChangeCommitted
        If prodObj IsNot Nothing Then
            prodObj.prod_sub_cat = cbxProdSubCat.Text
            prodObj.pkey_sub_cat = cbxProdSubCat.Value
        End If
    End Sub

    Private Sub cbxCat_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxCat.SelectionChangeCommitted
        LoadCbxSubCat_OnCatChanged()

        'Dim obj As BeautyDAL.item_root = cbxCat.SelectedItem.ListObject
        'Dim NextNum As String = String.Format("{0}{1}", obj.prefix, obj.next_num.ToString().PadLeft(10 - obj.prefix.Length, "0"))
        'prodObj.prod_no = NextNum
    End Sub

    Sub LoadCbxSubCat_OnCatChanged()
        If prodObj IsNot Nothing Then
            prodObj.pkey_root = cbxCat.Value
            prodObj.root_name = cbxCat.Text
        End If
        Dim pkey_root As Guid = cbxCat.Value
        Dim qrySubCat = BeautyBase.LookupFactory.GetProdSubCategory(pkey_root)
        'qrySubCat.Insert(0, New BeautyDAL.LookupString With {.descr = "無", .code = Nothing})
        cbxProdSubCat.DataSource = qrySubCat
        cbxProdSubCat.DisplayMember = "descr"
        cbxProdSubCat.ValueMember = "code"
    End Sub

    Private Sub UltraLabel11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel11.Click

    End Sub

    Private Sub UltraLabel7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel7.Click

    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnAddMemo.Click
        Dim ProdNo As String = prodObj.prod_no
        If Not String.IsNullOrEmpty(ProdNo) Then
            Dim frm As New frmProdMemoDetail(ProdNo)
            If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                LoadMemo()
            End If
        End If

    End Sub

    Private Sub grdMemo_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdMemo.AfterCellUpdate
        IsDataDirty = True
    End Sub

    Private Sub grdMemo_Paint(sender As Object, e As PaintEventArgs) Handles grdMemo.Paint
        If grdMemo.ActiveRow IsNot Nothing Then
            btnRemoveMemo.Enabled = True
        Else
            btnRemoveMemo.Enabled = False
        End If
    End Sub

    Private Sub btnRemoveMemo_Click(sender As Object, e As EventArgs) Handles btnRemoveMemo.Click
        If grdMemo.ActiveRow IsNot Nothing Then
            Dim memoObj = CType(grdMemo.ActiveRow.Tag, BeautyDAL.prod010_memo)
            Dim pkey As Guid = memoObj.pkey
            Dim rs = SupFactory.DeleteProdMemo(pkey)

            If rs.IsSuccess Then
                Factory.ShowBalloonTip("移除成功")
                LoadMemo()
            Else
                Factory.ShowBalloonTip(rs.message, "移除失敗")
            End If
        End If
    End Sub

    Private Sub bwLoadProd_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadProd.DoWork
        Dim lst = BeautyBase.SupFactory.GetProdList(prod_no, "", "")
        e.Result = lst
    End Sub

    Private Sub bwLoadProd_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadProd.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst As List(Of prod010) = e.Result
                        If lst.Count > 0 Then
                            prodObj = lst(0)
                            InitLoad()
                        End If
                    End Sub)
    End Sub

    Dim UnitList As New List(Of LookupString)
    Dim ItemRootList As New List(Of item_root)
    Dim ProdTypeList As New List(Of LookupString)

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        Dim svrDate = Factory.ServerDateTime
        UnitList = BeautyBase.LookupFactory.GetProdUnit
        ItemRootList = BeautyBase.Treatment.instance.GetItemRoot().Where(Function(p) p.item_type = "P").ToList()
        ProdTypeList = BeautyBase.LookupFactory.GetProdType

        Select Case formMode
            Case enuFormMode.create
                prod_no = SupFactory.GetNextProdNo()

                prodObj = New BeautyDAL.prod010
                prodObj.prod_no = prod_no
                prodObj.prod_cat = "未分類"
                prodObj.create_date = svrDate
                prodObj.create_id = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
                'prodObj.need_unify = True
            Case enuFormMode.modfiy
                If Not String.IsNullOrEmpty(prod_no) Then
                    Dim lst = BeautyBase.SupFactory.GetProdList(prod_no, "", "")
                    If lst.Count > 0 Then
                        prodObj = lst(0)
                    End If
                Else
                    If prodObj IsNot Nothing Then
                        prod_no = prodObj.prod_no
                    End If
                End If
        End Select
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        cbxUnit.DataSource = UnitList
                        cbxUnit.DisplayMember = "descr"
                        cbxUnit.ValueMember = "code"

                        pnlPhoto.Controls.Clear()
                        imgViewer.Width = pnlPhoto.Width
                        imgViewer.Dock = DockStyle.Fill
                        pnlPhoto.Controls.Add(imgViewer)

                        cbxCat.DataSource = ItemRootList
                        cbxCat.DisplayMember = "DisplayName"
                        cbxCat.ValueMember = "pkey_root"

                        cbxProdType.DataSource = ProdTypeList
                        cbxProdType.DisplayMember = "descr"
                        cbxProdType.ValueMember = "code"

                        Select Case formMode
                            Case enuFormMode.create
                                Me.Text = "新增保養品資訊"
                                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "新增及關閉"
                                btnAddMemo.Enabled = False
                                cbxCat.Enabled = True
                                IsDataDirty = True
                            Case enuFormMode.modfiy
                                Me.Text = "修改保養品資訊"
                                UltraToolbarsManager1.Tools("mnuSave").SharedProps.Caption = "修改及關閉"
                                btnAddMemo.Enabled = True
                                cbxCat.Enabled = False
                                If prodObj.need_unify = True Then
                                    Panel13.Enabled = False
                                    Panel1.Enabled = False
                                    Panel5.Enabled = False
                                    Panel2.Enabled = False
                                    Panel4.Enabled = False
                                End If
                        End Select

                        BindData()
                        LoadProdSup()
                        LoadMemo()
                    End Sub)
    End Sub

    Private Sub frmProdDetail_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress

    End Sub

    Private Sub bwSaveChangedData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwSaveChangedData.DoWork
        Dim rs As New BeautyBase.ReturnStatus
        Dim db As New BeautyClassesDataContext(Factory.ConnStr)
        Try
            If formMode = enuFormMode.create Then
                prodObj.prod_no = SupFactory.GetNextProdNo(True)
            End If

            If prodObj.pkey_sub_cat Is Nothing Then
                prodObj.pkey_sub_cat = Nothing
                prodObj.prod_sub_cat = Nothing
            End If

            db.Connection.Open()
            db.Transaction = db.Connection.BeginTransaction

            rs = BeautyBase.SupFactory.UpdateProduct(prodObj, db)
            If rs.IsSuccess Then
                Dim sup_nos As New List(Of Guid)
                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(CType(item.Tag, BeautyDAL.prod_sup).prod_no) Then
                        CType(item.Tag, BeautyDAL.prod_sup).prod_no = prodObj.prod_no
                    End If
                    rs = BeautyBase.SupFactory.UpdateProdSup(item.Tag, db)
                    If Not rs.IsSuccess Then
                        Throw New Exception(rs.message)
                        Exit Sub
                    End If
                    sup_nos.Add(CType(item.Tag, BeautyDAL.prod_sup).pkey)
                Next

                Select Case formMode
                    Case enuFormMode.create
                        rs.IsSuccess = True
                    Case enuFormMode.modfiy
                        Dim qry1 = BeautyBase.SupFactory.GetProdSupByProdNo(prodObj.prod_no, db)
                        For Each item In qry1
                            If Not sup_nos.Contains(item.pkey) Then
                                rs = BeautyBase.SupFactory.DeleteProdSup(item.pkey, db)
                                If Not rs.IsSuccess Then
                                    Throw New Exception(rs.message)
                                    Exit Sub
                                End If
                            End If
                        Next
                        rs.IsSuccess = True
                End Select
            End If
            If rs.IsSuccess Then
                db.Transaction.Commit()
            Else
                db.Transaction.Rollback()
            End If
        Catch ex As Exception
            db.Transaction.Rollback()
            rs.IsSuccess = False
            rs.message = ex.Message
        Finally
            If db.Connection.State = ConnectionState.Open Then
                db.Connection.Close()
            End If
            db.Dispose()
        End Try
        
        e.Result = rs
    End Sub

    Private Sub bwSaveChangedData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSaveChangedData.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result

                        If rs.IsSuccess Then

                            Select Case formMode
                                Case enuFormMode.create
                                    BeautyBase.Factory.ShowBalloonTip("新增完成")
                                Case enuFormMode.modfiy
                                    BeautyBase.Factory.ShowBalloonTip("更新完成")
                            End Select
                            IsDataDirty = False
                            DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            Select Case formMode
                                Case enuFormMode.create
                                    BeautyBase.Factory.ShowBalloonTip(rs.message, "新增失敗")
                                Case enuFormMode.modfiy
                                    BeautyBase.Factory.ShowBalloonTip(rs.message, "更新失敗")
                            End Select
                        End If
                    End Sub)
    End Sub
End Class