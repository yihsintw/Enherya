Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinDataSource
Imports Infragistics.Win.UltraWinTree
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinToolTip
Imports System.Text

Public Class frmFilterNameList
    Enum enuFormMode
        Display
        Modify
    End Enum
    Private _FormMode As enuFormMode = enuFormMode.Modify
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

    Private _SelectedName As OrderFilter_Name
    Public Property SelectedName() As OrderFilter_Name
        Get
            Return _SelectedName
        End Get
        Set(ByVal value As OrderFilter_Name)
            _SelectedName = value
        End Set
    End Property


    Private _FilterNameList As List(Of OrderFilter_Name)
    Public Property FilterNameList() As List(Of OrderFilter_Name)
        Get
            Return _FilterNameList
        End Get
        Set(ByVal value As List(Of OrderFilter_Name))
            _FilterNameList = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
            Case "Select"
                If grdNameList.ActiveRow IsNot Nothing Then
                    SelectedName = grdNameList.ActiveRow.Tag
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                End If
            Case "mnuAdd"
                Dim newName As New OrderFilter_Name
                newName.FilterNameID = Guid.NewGuid
                newName.RecordState = BaseBeauty.enuRecordState.Inserted
                Dim create_date = DateTime.Now()
                newName.CreateUser = CurrentUser.instance.LoginInfo.emp_name
                newName.CreateDate = create_date
                newName.UpdateDate = create_date
                newName.UpdateUser = CurrentUser.instance.LoginInfo.emp_name

                Dim frm As New frmFilterNameInput(frmFilterNameInput.enuFormMode.AddNew, newName)
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    FilterNameList.Insert(0, newName)
                    LoadItems()
                End If
            Case "mnuDelete"
                If grdNameList.Selected.Rows.Count > 0 Then
                    grdNameList.Selected.Rows(0).Delete()
                End If
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frmProdCategory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub


    Private Sub UltraDataSource1_CellDataUpdated(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.CellDataUpdatedEventArgs) Handles dsNames.CellDataUpdated
        Select Case e.Column.Key
            Case "item_name"
                CType(e.Row.Tag, item_root).item_name = e.Row.GetCellValue("item_name")
                CType(e.Row.Tag, item_root).displayName = e.Row.GetCellValue("item_name")
            Case "prefix"
                CType(e.Row.Tag, item_root).prefix = e.NewValue ' e.Row.GetCellValue("prefix")
            Case "next_num"
                CType(e.Row.Tag, item_root).next_num = e.NewValue
        End Select
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdNameList.BeforeRowsDeleted

    End Sub

    Private Sub UltraGrid1_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdNameList.AfterSelectChange
        If grdNameList.Selected.Rows.Count > 0 Then
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuDelete").SharedProps.Enabled = False
        End If

    End Sub

    Private Sub UltraDataSource1_RowDeleted(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinDataSource.RowDeletedEventArgs) Handles dsNames.RowDeleted
        e.Row.SetCellValue("deleted", True)
        CType(e.Row.Tag, item_root).deleted = True
    End Sub

    Private Sub UltraGrid1_Paint(sender As Object, e As PaintEventArgs) Handles grdNameList.Paint
        If grdNameList.ActiveRow IsNot Nothing Then
            Dim dc As OrderFilter_Name = grdNameList.ActiveRow.Tag
            UltraToolbarsManager1.Tools("Select").SharedProps.Enabled = True
            Me.Text = String.Format("篩選條件名稱清單 [選取:{0}]", dc.FilterName)
        Else
            UltraToolbarsManager1.Tools("Select").SharedProps.Enabled = False
            Me.Text = "篩選條件名稱清單"
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        FilterNameList = OrderFilterFactory.instance.GetFilterNameList()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        LoadItems()
                    End Sub)
    End Sub

    Sub LoadItems()

        Dim lst = FilterNameList.OrderByDescending(Function(p) p.UpdateDate)
        dsNames.Rows.Clear()
        dsNames.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdNameList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            dr.SetCellValue("FilterName", lst(i).FilterName)
            gr.Cells("preview").Value = "預覽設定"
            gr.Update()
        Next
    End Sub

    Private Sub grdNameList_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdNameList.ClickCellButton
        Select Case e.Cell.Column.Key
            Case "edit"
                Dim dc As OrderFilter_Name = e.Cell.Row.Tag
                Dim frm As New frmFilterNameInput(frmFilterNameInput.enuFormMode.Modify, dc)
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    dc.RecordState = BaseBeauty.enuRecordState.None
                    LoadItems()
                End If
            Case "preview"

                Dim dc As OrderFilter_Name = e.Cell.Row.Tag
                If Not bwLoadFilterName.IsBusy Then
                    pb.ShowLoadingBar(LangTo("載入篩選條件中"))
                    bwLoadFilterName.RunWorkerAsync(dc)
                End If


        End Select
    End Sub

    Private Sub grdNameList_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdNameList.DoubleClickRow

    End Sub

    Private Sub grdNameList_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles grdNameList.DoubleClickCell
        If grdNameList.ActiveCell IsNot Nothing Then
            SelectedName = e.Cell.Row.Tag
            Me.DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

    Private Sub frmFilterNameList_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Dim fn As OrderFilter_Name = Nothing
    Private Sub bwLoadFilterName_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadFilterName.DoWork
        fn = e.Argument
        Dim sb As New List(Of String)
        Dim rec = OrderFilterFactory.instance.GetReceipts(fn.FilterNameID)
        Dim recList = rec.Where(Function(p) p.IsChecked).ToList()
        'sb.Add(String.Format("篩選條件: {0}", fn.FilterName))
        'sb.Add("")

        If recList.Count > 0 Then
            sb.Add("領取白單/收據/特殊耗材:")
            'sb.Add(String.Format("- [{0}]", String.Join("/", recList.Select(Function(p) p.Description.Trim()).ToList().ToArray)))
            For Each item In recList
                sb.Add(String.Format("- [{0}]", item.Description.Trim()))
            Next
        End If

        Dim OrderNumberList = OrderFilterFactory.instance.getOrderNumbers(fn.FilterNameID)
        If OrderNumberList.Count > 0 Then
            If sb.Count > 0 Then
                sb.Add("")
            End If

            sb.Add("訂單編號:")
            'sb.Add(String.Format("- [{0}]", String.Join(",", OrderNumberList.Select(Function(p) p.order_num).ToList().ToArray)))
            For Each item In OrderNumberList
                sb.Add(String.Format("- [{0}]", item.order_num))
            Next
        End If

        Dim HealItemList = OrderFilterFactory.instance.getHealItems(fn.FilterNameID)
        If HealItemList.Count > 0 Then
            If sb.Count > 0 Then
                sb.Add("")
            End If
            sb.Add("療程項目:")

            'sb.Add(String.Format("- [{0}]", String.Join(",", HealItemList.Select(Function(p) p.full_name).ToList().ToArray)))
            For Each item In HealItemList
                sb.Add(String.Format("- [{0}]", item.full_name))
            Next
        End If

        Dim PaymentTypeList = OrderFilterFactory.instance.GetPaymentTypes(fn.FilterNameID).Where(Function(p) p.IsChecked).ToList()
        If PaymentTypeList.Count > 0 Then
            If sb.Count > 0 Then
                sb.Add("")
            End If
            sb.Add("收款方式:")
            'sb.Add(String.Format("- [{0}]", String.Join("/", PaymentTypeList.Select(Function(p) p.description.Trim()).ToList().ToArray))
            For Each item In PaymentTypeList
                sb.Add(String.Format("- [{0}]", item.description.Trim()))
            Next
        End If

        
        Dim CustIDList = OrderFilterFactory.instance.getCust_CustIDs(fn.FilterNameID)
        Dim Cust_HealItemList = OrderFilterFactory.instance.getCustHealItems(fn.FilterNameID)
        Dim Cust_PaymentTypeList = OrderFilterFactory.instance.GetCust_PaymentTypes(fn.FilterNameID).Where(Function(p) p.IsChecked).ToList()
        Dim Cust_ReceiptList = OrderFilterFactory.instance.GetCustReceipts(fn.FilterNameID).Where(Function(p) p.IsChecked).ToList()

        If CustIDList.Count > 0 _
            OrElse Cust_HealItemList.Count > 0 _
            OrElse Cust_PaymentTypeList.Count > 0 _
            OrElse Cust_ReceiptList.Count > 0 Then
            If sb.Count > 0 Then
                sb.Add("")
            End If

            sb.Add("客戶條件:")
            If CustIDList.Count > 0 Then
                sb.Add(">特定客戶")
                For Each item In CustIDList
                    sb.Add(String.Format("-- [{0}]", item.cust_name))
                Next
            End If

            If Cust_PaymentTypeList.Count > 0 Then
                sb.Add(">收款方式")
                For Each item In Cust_PaymentTypeList
                    sb.Add(String.Format("-- [{0}]", item.Description.Trim()))
                Next
            End If

            If Cust_HealItemList.Count > 0 Then
                sb.Add(">療程項目")
                For Each item In Cust_HealItemList
                    sb.Add(String.Format("-- [{0}]", item.full_name))
                Next
            End If

            If Cust_ReceiptList.Count > 0 Then
                sb.Add(">領取白單/收據/特殊耗材")
                For Each item In Cust_ReceiptList
                    sb.Add(String.Format("-- [{0}]", item.Description.Trim()))
                Next
            End If
        End If
        

        Dim msg As String = String.Join(vbCrLf, sb.ToArray)
        e.Result = msg
    End Sub

    Private Sub bwLoadFilterName_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadFilterName.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        uTooltip.ToolTipTitle = String.Format("篩選條件: {0}", fn.FilterName)

                        Dim msg As String = e.Result
                        Dim uinfo As New UltraToolTipInfo
                        uinfo.ToolTipText = msg
                        uTooltip.SetUltraToolTip(grdNameList, uinfo)
                        uTooltip.ShowToolTip(grdNameList)


                    End Sub)
    End Sub
End Class