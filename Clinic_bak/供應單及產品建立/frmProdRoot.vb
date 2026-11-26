Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree

Public Class frmProdRoot
    Enum enuSelectType
        HealItem
        ProdItem
    End Enum

    Enum enuFormMode
        SelectMode
        ModifyMode
    End Enum

    Private _selectType As enuSelectType = enuSelectType.HealItem
    Public Property SelectType() As enuSelectType
        Get
            Return _selectType
        End Get
        Set(ByVal value As enuSelectType)
            _selectType = value
        End Set
    End Property

    Private _FormMode As enuFormMode = enuFormMode.SelectMode
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

    Private _currentProd As prod010
    Public Property currentProd() As prod010
        Get
            Return _currentProd
        End Get
        Set(ByVal value As prod010)
            _currentProd = value
        End Set
    End Property

    Private _currentHealMaster As heal_master
    Public Property currentHealMaster() As heal_master
        Get
            Return _currentHealMaster
        End Get
        Set(ByVal value As heal_master)
            _currentHealMaster = value
        End Set
    End Property

    Private _catObj As List(Of item_root)
    Public Property CatObj() As List(Of item_root)
        Get
            Return _catObj
        End Get
        Set(ByVal value As List(Of item_root))
            _catObj = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Dim svrDate = Factory.ServerDateTime
        Select Case e.Tool.Key
            Case "編號最佳化"
                If UltraGrid1.ActiveRow IsNot Nothing Then
                    Dim itemroot = CType(UltraGrid1.ActiveRow.Tag, item_root)
                    Dim next_num = itemroot.next_num
                    Dim pkey_root = itemroot.pkey_root
                    Dim prefix As String = itemroot.prefix
                    Dim new_num As Integer
                    Dim lastProdNo = SupFactory.GetLastProdNoByItemRoot(pkey_root, prefix)
                    If String.IsNullOrEmpty(lastProdNo) Then
                        new_num = 1
                    Else
                        new_num = Convert.ToInt32(lastProdNo.Replace(prefix, "")) + 1
                    End If

                    If next_num = new_num Then
                        If String.IsNullOrEmpty(lastProdNo) Then
                            MessageBox.Show("下個編號與目前產品的最後一個編碼一致" & vbCrLf & "無需調整")
                        Else
                            MessageBox.Show(String.Format("下個編號與目前產品的最後一個編碼[{0}]一致" & vbCrLf & "無需調整", lastProdNo))
                        End If
                    Else
                        If String.IsNullOrEmpty(lastProdNo) Then
                            MessageBox.Show(String.Format("目前最佳的下個編碼值為 [{0}]", new_num))
                        Else
                            MessageBox.Show(String.Format("目前產品的最後一個編碼為[{0}]" & vbCrLf & "下個最佳編碼值為 [{1}]", lastProdNo, new_num))
                        End If
                    End If
                End If
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                UltraGrid1.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

                For Each item As UltraDataRow In UltraDataSource1.Rows
                    If String.IsNullOrEmpty(item.GetCellValue("item_name") & "") Then
                        MessageBox.Show("分類名稱不可空白", "系統警告")
                        Exit Sub
                    End If
                Next
                SupFactory.UpdateProdRoot(CatObj)

                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuAdd"
                Dim cat As New item_root
                cat.pkey_root = Guid.NewGuid
                Select Case SelectType
                    Case enuSelectType.HealItem
                        cat.item_type = "H"
                    Case enuSelectType.ProdItem
                        cat.item_type = "P"
                End Select

                cat.deleted = False
                cat.create_date = svrDate
                cat.next_num = 1
                CatObj.Add(cat)
                Dim gr = UltraGrid1.Rows.Band.AddNew
                Dim dr As UltraDataRow = gr.ListObject
                dr.Tag = cat
                gr.Tag = cat

                dr.SetCellValue("pkey_root", cat.pkey_root)
                dr.SetCellValue("deleted", cat.deleted)
                dr.SetCellValue("next_num", cat.next_num)

                gr.Cells("item_name").Activated = True
                UltraGrid1.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.EnterEditMode)
            Case "mnuDelete"
                If UltraGrid1.Selected.Rows.Count > 0 Then
                    UltraGrid1.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub
    Sub InitLoad()
        Select Case SelectType
            Case enuSelectType.HealItem
                Me.Text = "療程分類設定"
            Case enuSelectType.ProdItem
                Me.Text = "保養/耗材分類設定"
        End Select

        If FormMode = enuFormMode.SelectMode Then
            UltraToolbarsManager1.Tools("mnuSave").SharedProps.Visible = False
            UltraToolbarsManager1.Tools("mnuAdd").SharedProps.Visible = False
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Visible = False
            UltraGrid1.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
            For Each item In UltraGrid1.Rows
                item.Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            Next
        End If
    End Sub

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        Select Case SelectType
            Case enuSelectType.HealItem
                CatObj = Treatment.instance.GetItemRootByType("H")
            Case enuSelectType.ProdItem
                CatObj = Treatment.instance.GetItemRootByType("P")
        End Select

        UltraDataSource1.Rows.SetCount(CatObj.Count)
        For i As Integer = 0 To CatObj.Count - 1
            Dim gr = UltraGrid1.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = CatObj(i)
            dr.Tag = CatObj(i)

            UltraDataSource1.Rows(i).Tag = CatObj(i)
            UltraDataSource1.Rows(i).SetCellValue("pkey_root", CatObj(i).pkey_root)
            UltraDataSource1.Rows(i).SetCellValue("item_name", CatObj(i).item_name)
            UltraDataSource1.Rows(i).SetCellValue("description", CatObj(i).description)
            UltraDataSource1.Rows(i).SetCellValue("deleted", CatObj(i).deleted)
            UltraDataSource1.Rows(i).SetCellValue("prefix", CatObj(i).prefix)
            UltraDataSource1.Rows(i).SetCellValue("next_num", CatObj(i).next_num)

            'gr.Cells("prefix").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            gr.Cells("next_num").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
            gr.Update()
        Next
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles UltraDataSource1.CellDataUpdated
        Select Case e.Column.Key
            Case "item_name"
                CType(e.Row.Tag, item_root).item_name = e.Row.GetCellValue("item_name")
                CType(e.Row.Tag, item_root).DisplayName = e.Row.GetCellValue("item_name")
            Case "prefix"
                CType(e.Row.Tag, item_root).prefix = e.NewValue ' e.Row.GetCellValue("prefix")
            Case "next_num"
                CType(e.Row.Tag, item_root).next_num = e.NewValue
        End Select
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        e.DisplayPromptMsg = False

        Dim hasRecords As Boolean = False
        Dim itemName As String = ""
        Dim pkey_root As Guid = e.Rows(0).Cells("pkey_root").Value
        Select Case SelectType
            Case enuSelectType.HealItem
                Dim qry = Treatment.instance.GetHealMastersByRoot(pkey_root)
                If qry.Count > 0 Then
                    itemName = "[療程項目]"
                    hasRecords = True
                End If
            Case enuSelectType.ProdItem
                Dim prodList = SupFactory.GetProdListByCatRoot(pkey_root)
                If currentProd IsNot Nothing Then
                    prodList = prodList.Where(Function(p) p.prod_no <> currentProd.prod_no).ToList()
                End If
                If prodList.Count > 0 Then
                    If String.IsNullOrEmpty(itemName) Then
                        itemName = "[保養品/耗材]"
                    Else
                        itemName = itemName & " 及 [保養品/耗材]"
                    End If
                    hasRecords = True
                End If
        End Select

        If hasRecords Then
            Factory.ShowBalloonTip(String.Format("這分類已經被 {0} 所使用, 不可刪除. 如要移除此分類, 請先將使用中的項目指定到別的分類", itemName))
            e.Cancel = True
            Exit Sub
        End If

        If e.Rows.Count > 0 Then
            If MessageBox.Show(String.Format("確定刪除此項目[{0}]", e.Rows(0).GetCellValue("item_name")), "刪除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles UltraGrid1.AfterSelectChange
        If UltraGrid1.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles UltraDataSource1.RowDeleted
        e.Row.SetCellValue("deleted", True)
        CType(e.Row.Tag, item_root).deleted = True
    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles UltraGrid1.Paint
        If UltraGrid1.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("編號最佳化").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("編號最佳化").SharedProps.Enabled = False
        End If
    End Sub
End Class