Imports BeautyBase
Imports BeautyDAL
Public Class frmConsultSheet

    Private _ordObj As ord010
    Public Property ordObj() As ord010
        Get
            Return _ordObj
        End Get
        Set(ByVal value As ord010)
            _ordObj = value
        End Set
    End Property


    Private _sheet As ord010_consult
    Public Property sheet() As ord010_consult
        Get
            Return _sheet
        End Get
        Set(ByVal value As ord010_consult)
            _sheet = value
        End Set
    End Property

    Sub New(ByVal ordno As String)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        Dim svrDate = Factory.ServerDateTime
        ' Add any initialization after the InitializeComponent() call.
        ordObj = OrderFactory.GetOrderByOrderNum(ordno)
        If ordObj IsNot Nothing Then
            sheet = New ord010_consult
            sheet.pkey = Guid.NewGuid
            sheet.cust_id = ordObj.cust_id
            sheet.cust_name = ordObj.cust_name
            sheet.order_num = ordObj.order_num
            sheet.create_id = CurrentUser.instance.LoginInfo.emp_id
            sheet.create_name = CurrentUser.instance.LoginInfo.emp_name
            sheet.create_date = svrDate
            Me.Text = String.Format("新增懇談紀錄表 - {0}", ordObj.order_num)
        Else
            Throw New Exception("無此訂單編號")
        End If
    End Sub


    Sub New(ByVal ord As ord010)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        Dim svrDate = Factory.ServerDateTime
        ordObj = ord
        ' Add any initialization after the InitializeComponent() call.
        If ordObj IsNot Nothing Then
            sheet = New ord010_consult
            sheet.pkey = Guid.NewGuid
            sheet.cust_id = ordObj.cust_id
            sheet.cust_name = ordObj.cust_name
            sheet.order_num = ordObj.order_num
            sheet.create_id = CurrentUser.instance.LoginInfo.emp_id
            sheet.create_name = CurrentUser.instance.LoginInfo.emp_name
            sheet.create_date = svrDate
            Me.Text = String.Format("新增懇談紀錄表 - {0}", ordObj.order_num)
        End If
    End Sub

    Function ShowExistingSheet(ByVal pkey As Guid) As DialogResult
        LoadInit()
        sheet = New ord010_consult
        Dim obj As ord010_consult = OrderFactory.GetConsultSheet(pkey)
        If obj IsNot Nothing Then
            If ordObj Is Nothing Then
                ordObj = OrderFactory.GetOrderByOrderNum(obj.order_num)
                If ordObj Is Nothing Then
                    Throw New Exception(String.Format("無此訂單編號 [{0}]", obj.order_num))
                End If
            End If

            Me.Text = String.Format("修改懇談紀錄表 - {0}", ordObj.order_num)
            sheet.pkey = obj.pkey
            sheet.cust_id = obj.cust_id
            sheet.cust_name = obj.cust_name
            sheet.order_num = obj.order_num
            sheet.create_id = obj.create_id
            sheet.create_name = obj.create_name
            sheet.consult_content = obj.consult_content
            sheet.create_date = obj.create_date
            sheet.heal_detail_no = obj.heal_detail_no
            cbxItems.Value = sheet.heal_detail_no
            txtCreateName.Value = sheet.create_name
            Return Me.ShowDialog()
        End If
    End Function

    Private Sub frmConsultSheet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        
    End Sub

    Private Sub frmConsultSheet_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadInit()
        BindingSheet()
    End Sub

    Sub BindingSheet()
        'cbxItems.DataBindings.Add("value", sheet, "heal_detail_no")
        txtConsultContent.DataBindings.Add("value", sheet, "consult_content")
    End Sub

    Sub LoadInit()
        If cbxItems.DataSource Is Nothing Then
            Dim qry = OrderFactory.GetOrderItemsByOrderPkey(ordObj.pkey)
            Dim itemLst As New List(Of LookupString)
            For Each item In (From itm In qry Select itm.heal_detail_no, itm.master_name, itm.item_name, itm.detail_name).Distinct
                Dim detailName As String = String.Format("{0} [{1}/{2}/{3}]", item.heal_detail_no, item.master_name, item.item_name, item.detail_name)
                itemLst.Add(New LookupString() With {.code = item.heal_detail_no, .descr = detailName})
            Next
            cbxItems.DataSource = itemLst
            cbxItems.DisplayMember = "descr"
            cbxItems.ValueMember = "code"
            If itemLst.Count > 0 Then
                cbxItems.SelectedIndex = 0
            End If
        End If
        
        If String.IsNullOrEmpty(txtCreateName.Value) Then
            txtCreateName.Value = CurrentUser.instance.LoginInfo.emp_name
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Dim svrDate = Factory.ServerDateTime
        Select Case e.Tool.Key
            Case "mnuSave"
                sheet.create_date = svrDate
                Dim rs As ReturnStatus = OrderFactory.UpdateConsultSeet(sheet)
                If rs.IsSuccess Then
                    If Me.Text.Contains("修改") Then
                        Factory.ShowBalloonTip("修改懇談紀錄成功")
                    Else
                        Factory.ShowBalloonTip("新增懇談紀錄成功")
                    End If

                    'Dim frm As New FrmOrderConsult()
                    'frm.ShowConsultList(ordObj.order_num)
                    'Me.Close()
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip(rs.message, "新增失敗")
                End If
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub cbxItems_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxItems.ValueChanged
        sheet.heal_detail_no = cbxItems.Value

    End Sub

    Private Sub txtConsultContent_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtConsultContent.ValueChanged
        sheet.consult_content = txtConsultContent.Value
    End Sub
End Class