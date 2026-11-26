Imports BeautyBase
Imports BeautyDAL
Public Class ucImageDemo
    Private _DetailImagesList As List(Of customer_image)
    Public Property detailImagesList() As List(Of customer_image)
        Get
            Return _DetailImagesList
        End Get
        Set(ByVal value As List(Of customer_image))
            _DetailImagesList = value
        End Set
    End Property

    Private Sub UltraLabel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraLabel1.Click

    End Sub

    Private Sub ucImageSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim lst = Treatment.instance.GetHealMasters()
        Dim lup = LookupFactory.GetHealMasterImageCount
        Dim heal_no As String = ""
        For Each item In lst
            heal_no = item.heal_no
            Dim mstCnt = lup.Where(Function(p) p.descr = heal_no).FirstOrDefault
            If mstCnt IsNot Nothing Then
                item.item_name = String.Format("{0} [{1}]", item.item_name, mstCnt.code)
            Else
                item.item_name = String.Format("{0} [0]", item.item_name)
            End If

        Next
        cboMaster.DataSource = lst
        cboMaster.DisplayMember = "item_name"
        cboMaster.Value = "heal_no"
    End Sub

    Private Sub cboMaster_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboMaster.SelectionChangeCommitted
        Dim heal_no As String = cboMaster.Value
        Dim lst = Treatment.instance.GetHealItems(heal_no)

        Dim lup = LookupFactory.GetHealItemImageCount
        Dim heal_item_no As String = ""
        For Each item In lst
            heal_item_no = item.heal_item_no
            Dim itemCnt = lup.Where(Function(p) p.descr = heal_item_no).FirstOrDefault
            If itemCnt IsNot Nothing Then
                item.item_name = String.Format("{0} [{1}]", item.item_name, itemCnt.code)
            Else
                item.item_name = String.Format("{0} [0]", item.item_name)
            End If

        Next

        cboItem.DataSource = lst
        cboItem.DisplayMember = "item_name"
        cboItem.ValueMember = "heal_item_no"
        cboItem.Enabled = True

        cboDetail.DataSource = Nothing
        cboDetail.Enabled = False

        lblMasterNo.Text = String.Format(" [{0}]", heal_no)
        lblItemNo.Text = String.Empty
        lblDetailNo.Text = String.Empty
        dsCustomer.Rows.Clear()
        dsOrderNums.Rows.Clear()
        pnlPhoto.Controls.Clear()
    End Sub

    Private Sub cboItem_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboItem.SelectionChangeCommitted
        Dim heal_item_no As String = cboItem.Value
        Dim lst = Treatment.instance.GetHealDetails(heal_item_no)

        Dim lup = LookupFactory.GetHealDetailImageCount
        Dim heal_detail_no As String = ""
        For Each item In lst
            heal_detail_no = item.heal_detail_no
            Dim detailCnt = lup.Where(Function(p) p.descr = heal_detail_no).FirstOrDefault
            If detailCnt IsNot Nothing Then
                item.detail_name = String.Format("{0} [{1}]", item.detail_name, detailCnt.code)
            Else
                item.detail_name = String.Format("{0} [0]", item.detail_name)
            End If
        Next

        cboDetail.DataSource = lst
        cboDetail.DisplayMember = "detail_name"
        cboDetail.ValueMember = "heal_detail_no"
        cboDetail.Enabled = True

        lblItemNo.Text = String.Format(" [{0}]", heal_item_no)
        lblDetailNo.Text = String.Empty
        pnlPhoto.Controls.Clear()
    End Sub

    Private Sub cboDetail_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboDetail.SelectionChangeCommitted
        Dim heal_detail_no As String = cboDetail.Value
        lblDetailNo.Text = String.Format(" [{0}]", heal_detail_no)

        detailImagesList = ImageFactory.LoadCustomer_ImagesByHealDetailNo(heal_detail_no, True)
        Dim custList = (From p In detailImagesList Select p.cust_id, p.cust_name).ToList().Distinct()
        dsCustomer.Rows.SetCount(custList.Count)
        If grdCust.DataSource IsNot Nothing Then
            For i As Integer = 0 To custList.Count - 1
                Dim dr = grdCust.Rows(i)
                dr.Tag = custList(i)
                dr.Cells("cust_name").Value = custList(i).cust_name
                dr.Cells("cust_id").Value = custList(i).cust_id
                dr.Update()
            Next
        End If
        dsOrderNums.Rows.Clear()
        pnlPhoto.Controls.Clear()
    End Sub

    Private Sub grdCust_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdCust.AfterSelectChange
        If grdCust.ActiveRow IsNot Nothing AndAlso grdCust.DataSource IsNot Nothing Then
            Dim cust_id As String = grdCust.ActiveRow.Cells("cust_id").Value
            Dim orderNums = detailImagesList.Where(Function(p) p.cust_id = cust_id AndAlso (p.order_num & "") <> "").Select(Function(p) p.order_num).ToList().Distinct()
            dsOrderNums.Rows.SetCount(orderNums.Count)
            If grdOrders.DataSource IsNot Nothing Then
                For i As Integer = 0 To orderNums.Count - 1
                    Dim dr = grdOrders.Rows(i)
                    dr.Tag = cust_id
                    dr.Cells("order_num").Value = orderNums(i)
                    dr.Update()
                Next
            End If
        End If


    End Sub

    Private Sub grdOrders_AfterSelectChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdOrders.AfterSelectChange
        If grdOrders.ActiveRow IsNot Nothing AndAlso grdOrders.DataSource IsNot Nothing Then
            Dim order_num As String = grdOrders.ActiveRow.Cells("order_num").Value
            Dim cust_id As String = grdOrders.ActiveRow.Tag
            Dim heal_detail_no As String = cboDetail.Value

            Dim ucPViewer As New ucDemoOnlyPhotoViewer
            ucPViewer.Name = "ucDemoOnlyPhotoViewer"
            ucPViewer.Dock = DockStyle.Fill
            pnlPhoto.Controls.Clear()
            pnlPhoto.Controls.Add(ucPViewer)
            ucPViewer.LoadCustomerPhoto(cust_id, order_num, heal_detail_no)
        End If
    End Sub

    Private Sub cboDetail_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDetail.ValueChanged

    End Sub
End Class
