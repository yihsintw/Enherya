Imports BeautyBase
Imports BeautyDAL

Public Class frmProdMemoDetail
    Private _Prod010Memo As BeautyDAL.prod010_memo
    Public Property ProdMemo() As BeautyDAL.prod010_memo
        Get
            Return _Prod010Memo
        End Get
        Set(ByVal value As BeautyDAL.prod010_memo)
            _Prod010Memo = value
        End Set
    End Property

    Private _prod_no As String
    Public Property prod_no() As String
        Get
            Return _prod_no
        End Get
        Set(ByVal value As String)
            _prod_no = value
        End Set
    End Property

    Sub New(ProdNo As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        prod_no = ProdNo
    End Sub
    Private Sub frmProdMemoDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Dim svrDate = Factory.ServerDateTime
        If ProdMemo Is Nothing Then
            ProdMemo = New prod010_memo
            ProdMemo.pkey = Guid.NewGuid
            ProdMemo.prod_no = prod_no
            ProdMemo.create_date = svrDate
            ProdMemo.create_name = CurrentUser.instance.LoginInfo.emp_name
        End If

        lblCreateName.DataBindings.Add("text", ProdMemo, "create_name", True, DataSourceUpdateMode.OnPropertyChanged)
        lblCreateDate.DataBindings.Add("text", ProdMemo, "create_date", True, DataSourceUpdateMode.OnPropertyChanged)
        txtMemo.DataBindings.Add("text", ProdMemo, "memo", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub UltraButton2_Click(sender As Object, e As EventArgs) Handles UltraButton2.Click
        Dim rs = SupFactory.UpdateProdMemo(ProdMemo)
        If rs.IsSuccess Then
            Factory.ShowBalloonTip("新增備忘錄成功")
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Else
            Factory.ShowBalloonTip(rs.message, "新增失敗")
        End If

    End Sub
End Class