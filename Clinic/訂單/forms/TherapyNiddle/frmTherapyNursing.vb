Imports BeautyBase
Imports BeautyDAL

Public Class frmTherapyNursing
    Private _pkey As Guid
    Public Property pkey() As Guid
        Get
            Return _pkey
        End Get
        Set(ByVal value As Guid)
            _pkey = value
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

    Private _nursingHeader As BeautyDAL.therapy_nursing
    Public Property nursingHeader() As BeautyDAL.therapy_nursing
        Get
            Return _nursingHeader
        End Get
        Set(ByVal value As therapy_nursing)
            _nursingHeader = value
        End Set
    End Property


    Private _nursingIteas As List(Of therapy_nursing_item)
    Public Property nursingItems() As List(Of therapy_nursing_item)
        Get
            Return _nursingIteas
        End Get
        Set(ByVal value As List(Of therapy_nursing_item))
            _nursingIteas = value
        End Set
    End Property

    Private _nursingItem As therapy_nursing_item
    Public Property nursingItem() As therapy_nursing_item
        Get
            Return _nursingItem
        End Get
        Set(ByVal value As therapy_nursing_item)
            _nursingItem = value
        End Set
    End Property

    Private Sub _frmTherapyLaser_Toolbars_Dock_Area_Right_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _frmTherapyLaser_Toolbars_Dock_Area_Right.Click

    End Sub

    Private Sub _frmTherapyLaser_Toolbars_Dock_Area_Left_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _frmTherapyLaser_Toolbars_Dock_Area_Left.Click

    End Sub

    Private Sub _frmTherapyLaser_Toolbars_Dock_Area_Bottom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _frmTherapyLaser_Toolbars_Dock_Area_Bottom.Click

    End Sub

    Private Sub _frmTherapyLaser_Toolbars_Dock_Area_Top_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _frmTherapyLaser_Toolbars_Dock_Area_Top.Click

    End Sub

    Private Sub frmTherapyNursing_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
        BindingControls()
        RefreshGrid()

        InitComment()
    End Sub

    Sub InitComment()
        If String.IsNullOrEmpty(txtComment.Text) Then
            If nursingHeader IsNot Nothing Then
                Dim heal_detail_no As String = nursingHeader.heal_detail_no
                Dim obj = Treatment.instance.GetHealDetail(heal_detail_no)
                If obj IsNot Nothing Then
                    txtComment.Text = obj.instruction
                End If
            End If
        End If
    End Sub

    Sub LoadInit()
        Me.Text = String.Format("理療記錄單 - 訂單號碼 [{0}]", order_num)
        AddSplitter.Collapsed = True

        BindEmpCombo()

        nursingHeader = Treatment.instance.GetNursingHeader(pkey)
        If nursingHeader Is Nothing Then
            nursingHeader = Treatment.instance.CreateNursingHeader(pkey)
            Treatment.instance.UpdateNursing(nursingHeader)
        End If
        order_num = nursingHeader.order_num
        heal_detail_no = nursingHeader.heal_detail_no
        lblOrderNum.Text = nursingHeader.order_num

        lblDetailFullName.Text = Treatment.instance.GetHealDetail(heal_detail_no).full_name
        lblCustName.Text = OrderFactory.GetOrderByOrderNum(order_num).cust_name

        'nursingItems = Treatment.instance.GetNursingItems(pkey)
    End Sub

    Sub BindingControls()
        txtComment.DataBindings.Add("value", nursingHeader, "comment")
    End Sub

    Sub RefreshGrid()
        nursingItems = Treatment.instance.GetNursingItems(pkey)
        UltraDataSource1.Rows.SetCount(nursingItems.Count)
        For i As Integer = 0 To nursingItems.Count - 1
            UltraDataSource1.Rows(i).SetCellValue("pkey", nursingItems(i).pkey)
            UltraDataSource1.Rows(i).SetCellValue("nursing_pkey", nursingItems(i).nursing_pkey)
            UltraDataSource1.Rows(i).SetCellValue("heal_detail_no", nursingItems(i).heal_detail_no)
            UltraDataSource1.Rows(i).SetCellValue("comment", nursingItems(i).comment)
            UltraDataSource1.Rows(i).SetCellValue("therapy_proc", nursingItems(i).therapy_proc)
            UltraDataSource1.Rows(i).SetCellValue("doctor", nursingItems(i).doctor)
            UltraDataSource1.Rows(i).SetCellValue("operator", nursingItems(i).operator)
            UltraDataSource1.Rows(i).SetCellValue("doctor_name", nursingItems(i).doctor_name)
            UltraDataSource1.Rows(i).SetCellValue("operator_name", nursingItems(i).operator_name)
            UltraDataSource1.Rows(i).SetCellValue("create_id", nursingItems(i).create_id)
            UltraDataSource1.Rows(i).SetCellValue("create_date", nursingItems(i).create_date)

            UltraDataSource1.Rows(i).SetCellValue("response", nursingItems(i).response)
            UltraDataSource1.Rows(i).SetCellValue("response_name", nursingItems(i).response_name)
        Next
        lblClasses.Text = String.Format("{0} / ({1}) 堂", nursingHeader.classes, nursingItems.Count)
    End Sub

    Sub BindEmpCombo()
        Dim lst = LookupFactory.GetEmpList
        cbxDoctor.DataSource = lst
        cbxDoctor.DisplayMember = "descr"
        cbxDoctor.ValueMember = "code"
        cbxOperator.DataSource = lst
        cbxOperator.DisplayMember = "descr"
        cbxOperator.ValueMember = "code"

        Dim nursingLst = LookupFactory.GetNursingProc
        cbxResponse.DataSource = nursingLst
        cbxResponse.DisplayMember = "descr"
        cbxResponse.ValueMember = "code"

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuProdOrder"
                Dim frm As New frmProdOrderDetail
                frm.ShowDialog(Me)
            Case "mnuSave"
                Dim rs As ReturnStatus = Treatment.instance.UpdateNursing(nursingHeader)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("更新成功")
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        btnUpdate.Text = "加入"
        btnAdd.Enabled = False
        btnRemove.Enabled = False
        AddSplitter.Collapsed = False
        nursingItem = New therapy_nursing_item
        nursingItem.pkey = Guid.NewGuid
        nursingItem.nursing_pkey = pkey
        nursingItem.heal_detail_no = heal_detail_no
        nursingItem.create_date = DateTime.Now
        nursingItem.create_id = CurrentUser.instance.LoginInfo.emp_id
        nursingItem.doctor = CurrentUser.instance.LoginInfo.emp_id
        nursingItem.operator = CurrentUser.instance.LoginInfo.emp_id
        cbxResponse.SelectedIndex = 0
        BindingDetail()
        dtpCreateDate.SelectAll()
    End Sub

    Sub BindingDetail()
        dtpCreateDate.DataBindings.Clear()
        txtTherapyProc.DataBindings.Clear()
        cbxDoctor.DataBindings.Clear()
        cbxOperator.DataBindings.Clear()
        txtCommentAdd.DataBindings.Clear()
        cbxResponse.DataBindings.Clear()

        dtpCreateDate.DataBindings.Add("value", nursingItem, "create_date")
        txtTherapyProc.DataBindings.Add("value", nursingItem, "therapy_proc")
        cbxDoctor.DataBindings.Add("value", nursingItem, "doctor")
        cbxOperator.DataBindings.Add("value", nursingItem, "operator")
        txtCommentAdd.DataBindings.Add("value", nursingItem, "comment")
        cbxResponse.DataBindings.Add("value", nursingItem, "response")
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim rs As ReturnStatus = Treatment.instance.UpdateNursingItem(nursingItem)
        If rs.IsSuccess Then
            RefreshGrid()
            If UltraGrid1.ActiveRow IsNot Nothing Then
                btnAdd.Enabled = True
            End If
            btnRemove.Enabled = True
            AddSplitter.Collapsed = True
            Factory.ShowBalloonTip(String.Format("{0}成功", btnUpdate.Text))
        Else
            Factory.ShowBalloonTip(rs.message, String.Format("{0}失敗", btnUpdate.Text))
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        btnAdd.Enabled = True
        If UltraGrid1.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = True
        End If
        AddSplitter.Collapsed = True
    End Sub

    Private Sub UltraGrid1_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles UltraGrid1.BeforeRowsDeleted
        If MessageBox.Show("你確定移除這筆記錄?", "移除警告", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            Dim pkey As Guid = e.Rows(0).Cells("pkey").Value
            Dim rs As ReturnStatus = Treatment.instance.DeleteTherapyItem(pkey, Treatment.enuTherapyType.Nursing)
            If rs.IsSuccess Then
                nursingItems.Remove(nursingItems.Where(Function(p) p.pkey = pkey).FirstOrDefault)
                RefreshGrid()
                Factory.ShowBalloonTip("移除成功")
            Else
                Factory.ShowBalloonTip(rs.message, "移除失敗")
            End If
        End If
        e.Cancel = True
    End Sub

    Private Sub UltraGrid1_DoubleClickRow(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.DoubleClickRowEventArgs) Handles UltraGrid1.DoubleClickRow
        btnUpdate.Text = "更新"
        btnAdd.Enabled = False
        btnRemove.Enabled = False
        Dim pkey As Guid = e.Row.Cells("pkey").Value
        nursingItem = nursingItems.Where(Function(p) p.pkey = pkey).FirstOrDefault
        BindingDetail()
        AddSplitter.Collapsed = False
        dtpCreateDate.SelectAll()
    End Sub

    Private Sub txtComment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComment.ValueChanged
        nursingHeader.comment = txtComment.Value
    End Sub

    Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpCreateDate.ValueChanged
        If nursingItem IsNot Nothing Then
            nursingItem.create_date = dtpCreateDate.Value
        End If
    End Sub

    Private Sub cbxResponse_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxResponse.ValueChanged
        If nursingItem IsNot Nothing Then

            nursingItem.response = cbxResponse.Value
        End If
    End Sub

    Private Sub txtCommentAdd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommentAdd.ValueChanged
        If nursingItem IsNot Nothing Then
            nursingItem.comment = txtCommentAdd.Text
        End If
    End Sub

    Private Sub txtTherapyProc_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTherapyProc.ValueChanged
        If nursingItem IsNot Nothing Then
            nursingItem.therapy_proc = txtTherapyProc.Text
        End If
    End Sub

    Private Sub UltraGrid1_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraGrid1.AfterRowActivate
        If AddSplitter.Collapsed = True Then
            btnRemove.Enabled = True
        Else
            btnRemove.Enabled = False
        End If
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If UltraGrid1.ActiveRow IsNot Nothing Then
            UltraGrid1.ActiveRow.Delete()
        End If
    End Sub

    Private Sub UltraGrid1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UltraGrid1.Paint
        If UltraGrid1.ActiveRow IsNot Nothing Then
            btnRemove.Enabled = AddSplitter.Collapsed
        Else
            btnRemove.Enabled = False
        End If
    End Sub
End Class