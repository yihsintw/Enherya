Imports Microsoft.Office.Interop.Excel

Public Class frm選取工作表
    Private _Sheets As List(Of LookupString)
    Public Property SheetList() As List(Of LookupString)
        Get
            Return _Sheets
        End Get
        Set(ByVal value As List(Of LookupString))
            _Sheets = value
        End Set
    End Property

    Private _ReturnSheet As Integer
    Public Property ReturnSheet() As Integer
        Get
            Return _ReturnSheet
        End Get
        Set(ByVal value As Integer)
            _ReturnSheet = value
        End Set
    End Property

    Private _HasColumnHeader As Boolean = True
    Public Property hasColumnHeader() As Boolean
        Get
            Return _HasColumnHeader
        End Get
        Set(ByVal value As Boolean)
            _HasColumnHeader = value
        End Set
    End Property

    Private Sub frm選取工作表_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbxSheets.DataSource = SheetList
        cbxSheets.DisplayMember = "descr"
        cbxSheets.ValueMember = "code"
        cbxSheets.SelectedIndex = 0
        chkHasHeader.Checked = True
    End Sub

    Private Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        ReturnSheet = cbxSheets.Value
        hasColumnHeader = chkHasHeader.Checked
        DialogResult = System.Windows.Forms.DialogResult.OK
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = System.Windows.Forms.DialogResult.Cancel
    End Sub
End Class