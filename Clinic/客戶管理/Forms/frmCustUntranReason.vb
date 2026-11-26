Public Class frmCustUntranReason
    Private _cust As BeautyDAL.customer
    Public Property cust() As BeautyDAL.customer
        Get
            Return _cust
        End Get
        Set(ByVal value As BeautyDAL.customer)
            _cust = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuUpdate"
                Dim rs = BeautyBase.CustFactory.UpdateCustAbsentReason(cust)
                If rs.IsSuccess Then
                    BeautyBase.Factory.ShowBalloonTip("未成交原因說明 更新成功!")
                    DialogResult = Windows.Forms.DialogResult.OK
                Else
                    BeautyBase.Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
            Case "mnuClose"
                DialogResult = Windows.Forms.DialogResult.Cancel
        End Select
    End Sub

    Private Sub frmCustUntranReason_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If cust Is Nothing Then
            cust = New BeautyDAL.customer
        End If
        BindControl()
    End Sub


    Sub BindControl()
        txtAbsentReason.DataBindings.Add("Value", cust, "reason_absent", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(ByVal custObj As BeautyDAL.customer)
        Me.New()
        cust = custObj
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class