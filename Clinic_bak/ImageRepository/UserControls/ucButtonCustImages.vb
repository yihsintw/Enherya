Imports BeautyBase
Imports BeautyDAL
Public Class ucButtonCustImages

    Private _custObj As customer
    Public Property custObj() As customer
        Get
            Return _custObj
        End Get
        Set(ByVal value As customer)
            _custObj = value
        End Set
    End Property

    Private _ordHeader As ord010
    Public Property ordHeader() As ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As ord010)
            _ordHeader = value
        End Set
    End Property

    Private _detailObj As ord010_item

    Public Property detailObj() As ord010_item
        Get
            Return _detailObj
        End Get
        Set(ByVal value As ord010_item)
            _detailObj = value
        End Set
    End Property

    Public Sub LoadInitData(ByVal cusObj As customer, ByVal oHeader As ord010, ByVal dItem As ord010_item)
        custObj = cusObj
        ordHeader = oHeader
        detailObj = dItem
        ucBtnCustImage.Text = String.Format("術前/後 [{0}]", ImageFactory.GetPhotoTrackCount(detailObj.pkey))
    End Sub

    Private Sub ucBtnCustImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ucBtnCustImage.Click
        Dim frm As New frmCustPhotoLibrary
        frm.custObj = custObj
        frm.orderHeader = ordHeader
        frm.detailItem = detailObj
        If frm.ShowDialog() = DialogResult.OK Then
            ucBtnCustImage.Text = String.Format("術前/後 [{0}]", frm.GetPhotoTrackCount)
        End If
    End Sub

    Private Sub ucButtonCustImages_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    End Sub
End Class
