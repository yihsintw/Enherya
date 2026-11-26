Public Class frmOperateConfig

    Private _ordHeader As BeautyDAL.ord010
    Public Property ordHeader() As BeautyDAL.ord010
        Get
            Return _ordHeader
        End Get
        Set(ByVal value As BeautyDAL.ord010)
            _ordHeader = value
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

    Private _item_pkey As Guid
    Public Property item_pkey() As Guid
        Get
            Return _item_pkey
        End Get
        Set(ByVal value As Guid)
            _item_pkey = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "mnuSave"
                Me.DialogResult = Windows.Forms.DialogResult.OK
        End Select
    End Sub

    Private Sub frmOperateConfig_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class