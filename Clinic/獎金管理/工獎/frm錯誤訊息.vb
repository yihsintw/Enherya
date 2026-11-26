Imports System.Windows.Forms
Imports Infragistics.Win.UltraWinGrid


Public Class frm錯誤訊息
    Private _errorMessages As List(Of uc工獎檢視總表.ErrorMessage)

    Public Property ErrorMessages As List(Of uc工獎檢視總表.ErrorMessage)
        Get
            Return _errorMessages
        End Get
        Set(value As List(Of uc工獎檢視總表.ErrorMessage))
            _errorMessages = value
            LoadData()
        End Set
    End Property

    Private Sub frm錯誤訊息_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitGrid()
    End Sub

    Private Sub InitGrid()
        With grdErrors.DisplayLayout
            .Override.HeaderClickAction = HeaderClickAction.SortMulti
            .Override.CellClickAction = CellClickAction.RowSelect

            'With .Bands(0)
            '    .Columns.Add("UserName", "員工姓名")
            '    .Columns("UserName").Width = 120

            '    .Columns.Add("Topic", "錯誤位置")
            '    .Columns("Topic").Width = 120

            '    .Columns.Add("Message", "說明")
            '    .Columns("Message").Width = 300
            'End With
        End With
    End Sub

    Private Sub LoadData()
        If _errorMessages Is Nothing Then Return

        dsError.Rows.Clear()
        dsError.Rows.SetCount(_errorMessages.Count)
        For i As Integer = 0 To _errorMessages.Count - 1
            Dim gr As UltraGridRow = grdErrors.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As uc工獎檢視總表.ErrorMessage = _errorMessages(i)

            gr.Tag = dc
            dr.Tag = dc
            dr.SetCellValue("UserName", dc.UserName)
            dr.SetCellValue("Topic", dc.Topic)
            dr.SetCellValue("Message", dc.Message)
            gr.Update()
        Next
        grdErrors.Update() '.DataSource = _errorMessages

        If _errorMessages.Count > 0 Then
            grdErrors.Rows(0).Selected = True
            grdErrors.Rows(0).Activate()
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Public Event OnSelectedError(ByRef errorMsg As uc工獎檢視總表.ErrorMessage)
    Private Sub grdErrors_DoubleClickRow(sender As Object, e As DoubleClickRowEventArgs) Handles grdErrors.DoubleClickRow
        Dim dr As UltraDataRow = e.Row.ListObject
        Dim errorMsg As uc工獎檢視總表.ErrorMessage = dr.Tag
        If errorMsg IsNot Nothing Then
            ShowErrorOnExpandedRow(errorMsg)
        End If
    End Sub

    Sub ShowErrorOnExpandedRow(row As uc工獎檢視總表.ErrorMessage)
        If row.ParentRow IsNot Nothing Then
            RaiseEvent OnSelectedError(row)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub
    Private Sub frm錯誤訊息_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
            Case Keys.Enter
                If grdErrors.ActiveRow IsNot Nothing Then
                    Dim gr As UltraGridRow = grdErrors.ActiveRow
                    Dim dr As UltraDataRow = gr.ListObject
                    Dim errorMsg As uc工獎檢視總表.ErrorMessage = dr.Tag
                    If errorMsg IsNot Nothing Then
                        ShowErrorOnExpandedRow(errorMsg)
                    End If
                End If
        End Select
    End Sub
End Class
