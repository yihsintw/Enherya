Imports BeautyBase
Imports BeautyDAL
Public Class frmCustConsultSheet

    Private _sheet As customer_consult
    Public Property sheet() As customer_consult
        Get
            Return _sheet
        End Get
        Set(ByVal value As customer_consult)
            _sheet = value
        End Set
    End Property


    Private _custObj As customer
    Public Property custObj() As customer
        Get
            Return _custObj
        End Get
        Set(ByVal value As customer)
            _custObj = value
        End Set
    End Property

    Sub New(ByVal cust_obj As customer)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        custObj = cust_obj
        sheet = New customer_consult
        sheet.pkey = Guid.NewGuid
        sheet.cust_id = custObj.cust_id
        sheet.cust_name = custObj.cust_name
        sheet.create_date = DateTime.Now()
        Me.Text = "新增懇談紀錄表"
    End Sub

    Function ShowExistingSheet(ByVal obj As customer_consult) As DialogResult
        LoadInit()
        sheet = obj
        Me.Text = "修改懇談紀錄表"
        Return Me.ShowDialog()
    End Function

    Private Sub frmConsultSheet_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadInit()
        BindingSheet()
    End Sub

    Sub BindingSheet()
        'cbxItems.DataBindings.Add("value", sheet, "heal_detail_no")
        txtConsultContent.DataBindings.Add("Text", sheet, "comment")
        txtSubject.DataBindings.Add("Text", sheet, "subject")
        dtpCreateDate.DataBindings.Add("value", sheet, "create_date")
    End Sub

    Sub LoadInit()
        If String.IsNullOrEmpty(txtCreateName.Value) Then
            txtCreateName.Value = CurrentUser.instance.LoginInfo.emp_name
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuSave"
                sheet.create_date = dtpCreateDate.Value
                sheet.subject = txtSubject.Text
                sheet.comment = txtConsultContent.Text

                Dim rs As ReturnStatus = CustFactory.instance.UpdateCustomerConsult(sheet)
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

    'Private Sub txtSubject_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSubject.ValueChanged
    '    If sheet IsNot Nothing Then
    '        sheet.subject = txtSubject.Text
    '    End If
    'End Sub

    'Private Sub txtConsultContent_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtConsultContent.ValueChanged
    '    If sheet IsNot Nothing Then
    '        sheet.comment = txtConsultContent.Text
    '    End If
    'End Sub

    'Private Sub dtpCreateDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpCreateDate.ValueChanged

    'End Sub

    'Private Sub dtpCreateDate_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpCreateDate.TextChanged
    '    If sheet IsNot Nothing Then
    '        sheet.create_date = dtpCreateDate.Value
    '    End If
    'End Sub
End Class