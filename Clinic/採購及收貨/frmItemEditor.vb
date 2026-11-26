Public Class frmItemEditor
    Enum enuFormMode
        create
        modfiy
    End Enum

    Private _formMode As enuFormMode = enuFormMode.create
    Public Property formMode() As enuFormMode
        Get
            Return _formMode
        End Get
        Set(ByVal value As enuFormMode)
            _formMode = value
        End Set
    End Property

    Private _itemObj As BeautyDAL.pos010_item
    Public Property itemObj() As BeautyDAL.pos010_item
        Get
            Return _itemObj
        End Get
        Set(ByVal value As BeautyDAL.pos010_item)
            _itemObj = value
        End Set
    End Property

    Private Sub frmItemEditor_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        Select Case formMode
            Case enuFormMode.create
                Me.Text = "新增採購項目"
            Case enuFormMode.modfiy
                Me.Text = "修改採購項目"
        End Select
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class