Imports BeautyBase
Imports BeautyDAL
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinDataSource

Public Class frmCommentAfterOperate

    Private _pkey_item As Guid
    Public Property pkey_item() As Guid
        Get
            Return _pkey_item
        End Get
        Set(ByVal value As Guid)
            _pkey_item = value
        End Set
    End Property

    Private _operateHeader As BeautyDAL.therapy_operate
    Public Property operateHeader() As BeautyDAL.therapy_operate
        Get
            Return _operateHeader
        End Get
        Set(ByVal value As BeautyDAL.therapy_operate)
            _operateHeader = value
        End Set
    End Property

    Private _heal_detail_no As String
    Public Property heal_detail_no() As String
        Get
            Return _heal_detail_no
        End Get
        Set(ByVal value As String)
            _heal_detail_no = value
        End Set
    End Property

    Private _order_num As String
    Public Property order_num() As String
        Get
            Return _order_num
        End Get
        Set(ByVal value As String)
            _order_num = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuProdOrder"
                main.OpenApp("CustTran")
            Case "mnuSave"
                Dim updateList As New List(Of therapy_after_comment)
                For Each item In grdComment.Rows
                    Dim newObj As New therapy_after_comment
                    updateList.Add(newObj)
                    newObj.pkey = item.Cells("pkey").Value
                    newObj.pkey_item = item.Cells("pkey_item").Value
                    newObj.comment = item.Cells("comment").Value
                    newObj.create_id = item.Cells("create_id").Value
                    newObj.create_name = item.Cells("create_name").Value
                    newObj.create_date = item.Cells("create_date").Value
                Next
                Dim rs As ReturnStatus = Treatment.instance.UpdateCommentsAfterOperate(pkey_item, updateList)
                If rs.IsSuccess Then
                    DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub
    Public Function GetCommentCount() As Integer
        Return grdComment.Rows.Count
    End Function

    Private Sub frmTherapyLaser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        RefreshGrid()
    End Sub

    Public orderItem As ord010_item = Nothing
    Public healDetail As heal_detail = Nothing
    Public orderObj As ord010 = Nothing
    Sub LoadInit()
        If orderItem Is Nothing Then
            orderItem = OrderFactory.GetOrderItemByItemPkey(pkey_item)
        End If
        If orderItem IsNot Nothing Then
            order_num = orderItem.order_num
            Me.Text = String.Format("手術記錄表 - 訂單號碼 [{0}]", order_num)
        Else
            Me.Text = String.Format("手術記錄表")
        End If
        lblOrderNum.Text = order_num
        If healDetail Is Nothing Then
            healDetail = Treatment.instance.GetHealDetail(heal_detail_no)
        End If
        If healDetail IsNot Nothing Then
            lblDetailFullName.Text = healDetail.qualified_full_name
        End If

        If orderObj Is Nothing Then
            orderObj = OrderFactory.GetOrderByOrderNum(order_num)
        End If
        If orderObj IsNot Nothing Then
            lblCustName.Text = orderObj.cust_name
        End If
        splitterComment.Collapsed = True
    End Sub

    ''' <summary>
    ''' 取得雷射儀器
    ''' </summary>
    ''' <remarks></remarks>
    Sub BindResponse()

    End Sub

    Private _LaserItem As therapy_laser_item
    Public Property laserItem() As therapy_laser_item
        Get
            Return _LaserItem
        End Get
        Set(ByVal value As therapy_laser_item)
            _LaserItem = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub RefreshGrid()
        If Not bwLoadItem.IsBusy Then
            pb.ShowLoadingBar()
            bwLoadItem.RunWorkerAsync()
        End If
        

    End Sub

    Private Sub grdResult_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs)
        If MessageBox.Show("你確定移除這筆記錄?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
            'Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
            'Dim rs As ReturnStatus = Treatment.instance.DeleteTherapyItem(pkey, Treatment.enuTherapyType.Laser)
            'If rs.IsSuccess Then
            '    operateItems.Remove(operateItems.Where(Function(p) p.pkey = pkey).FirstOrDefault)
            '    RefreshGrid()
            '    Factory.ShowBalloonTip("移除成功")
            'Else
            '    Factory.ShowBalloonTip(rs.message, "移除失敗")
            'End If
            e.Cancel = True
        End If
    End Sub

    Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.create_date = dtpCreateDate.Value
        'End If
    End Sub

    Private Sub txtEnergy_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.energy = txtEnergy.Value
        'End If
    End Sub

    Private Sub cbxResponse_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.response = cbxResponse.Value
        'End If
    End Sub

    Private Sub txtCommentAdd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If laserItem IsNot Nothing Then
        '    laserItem.comment = txtCommentAdd.Value
        'End If
    End Sub

    Private Sub btnAddComment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddComment.Click
        btnUpdateComment.Text = "新增"
        Dim cmtItem As New therapy_after_comment
        cmtItem.pkey = Guid.NewGuid
        cmtItem.pkey_item = pkey_item
        cmtItem.create_id = CurrentUser.instance.LoginInfo.emp_id
        cmtItem.create_date = DateTime.Now()
        cmtItem.create_name = CurrentUser.instance.LoginInfo.emp_name
        txtComment.DataBindings.Clear()
        txtComment.DataBindings.Add("value", cmtItem, "comment", True, DataSourceUpdateMode.OnPropertyChanged, "")
        txtComment.Tag = cmtItem
        btnAddComment.Enabled = False
        splitterComment.Collapsed = False
        UltraToolbarsManager1.Enabled = False
    End Sub

    Private Sub grdComment_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdComment.BeforeRowsDeleted
        If MessageBox.Show("確定移除此備註?", "刪除備註警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub grdResult_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'btnRemove.Enabled = True
    End Sub

    Private Sub UltraButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelComment.Click
        btnAddComment.Enabled = True
        splitterComment.Collapsed = True
        UltraToolbarsManager1.Enabled = True
    End Sub

    Private Sub btnUpdateComment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdateComment.Click
        Dim obj As therapy_after_comment = txtComment.Tag
        If btnUpdateComment.Text = "新增" Then
            Dim dr = grdComment.Rows.Band.AddNew()
            dr.Tag = obj
            dr.Cells("pkey").Value = obj.pkey
            dr.Cells("pkey_item").Value = obj.pkey_item
            dr.Cells("comment").Value = obj.comment
            dr.Cells("create_id").Value = CurrentUser.instance.LoginInfo.emp_id
            dr.Cells("create_name").Value = CurrentUser.instance.LoginInfo.emp_name
            dr.Cells("create_date").Value = DateTime.Now
        Else
            obj.create_id = CurrentUser.instance.LoginInfo.emp_id
            obj.create_name = CurrentUser.instance.LoginInfo.emp_name
            obj.create_date = DateTime.Now
            obj.comment = txtComment.Value
            Dim dr = btnUpdateComment.Tag
            dr.Tag = obj
            dr.Cells("comment").Value = obj.comment
            dr.Cells("create_id").Value = obj.create_id
            dr.Cells("create_date").Value = obj.create_date
            dr.Cells("create_name").Value = obj.create_name
        End If

        btnAddComment.Enabled = True
        splitterComment.Collapsed = True
        UltraToolbarsManager1.Enabled = True
    End Sub

    Private Sub grdComment_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdComment.AfterSelectChange
        If grdComment.ActiveRow IsNot Nothing Then
            btnRemoveComment.Enabled = True
        Else
            btnRemoveComment.Enabled = False
        End If
    End Sub

    Private Sub grdComment_DoubleClickRow(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles grdComment.DoubleClickRow
        btnUpdateComment.Text = "更新"
        Dim cmtItem As therapy_after_comment = e.Row.Tag
        txtComment.DataBindings.Clear()
        txtComment.DataBindings.Add("value", e.Row.Tag, "comment", True, DataSourceUpdateMode.OnPropertyChanged, "")
        btnAddComment.Enabled = False
        btnUpdateComment.Tag = e.Row
        txtComment.Tag = e.Row.Tag
        splitterComment.Collapsed = False
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        CType(txtComment.Tag, therapy_after_comment).comment = txtComment.Value
    End Sub

    Private Sub btnRemoveComment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveComment.Click
        If grdComment.ActiveRow IsNot Nothing Then
            grdComment.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub bwLoadItem_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadItem.DoWork
        e.Result = Treatment.instance.getCommentsAfterOperate(pkey_item)
        
    End Sub

    Private Sub bwLoadItem_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadItem.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim comments As List(Of therapy_after_comment) = e.Result
                        dsComments.Rows.SetCount(comments.Count)
                        For i As Integer = 0 To comments.Count - 1
                            Dim dr = grdComment.Rows(i)
                            With dr
                                .Tag = comments(i)
                                .Cells("pkey").Value = comments(i).pkey
                                .Cells("pkey_item").Value = comments(i).pkey_item
                                .Cells("comment").Value = comments(i).comment
                                .Cells("create_id").Value = comments(i).create_id
                                If comments(i).create_date.HasValue Then
                                    .Cells("create_date").Value = comments(i).create_date
                                End If
                                .Cells("create_name").Value = comments(i).create_name
                                .Update()
                            End With
                        Next
                        pb.Hide()
                    End Sub)
    End Sub
End Class