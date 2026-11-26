Imports BeautyBase
Imports BeautyDAL

Public Class frmSingleImageViewer

    Private _cust_img As customer_image
    Public Property cust_img() As customer_image
        Get
            Return _cust_img
        End Get
        Set(ByVal value As customer_image)
            _cust_img = value
        End Set
    End Property

    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Sub New(ByVal imgObj As customer_image)
        Me.New()
        cust_img = imgObj
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
        End Select
    End Sub

    Private Sub frmSingleImageViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        picBox.Image = cust_img.content_image
        txtRemarks.Text = cust_img.remarks
        lblCustName.Text = cust_img.cust_name
        lblOrderNum.Text = cust_img.order_num
        Dim detailObj = Treatment.instance.GetHealDetail(cust_img.heal_detail_no)
        If detailObj IsNot Nothing Then
            lblDetailName.Text = detailObj.qualified_full_name
        End If
    End Sub
End Class