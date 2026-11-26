Imports System.ComponentModel
Imports System.IO

Public Class ucFormFieldNameMapping
    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Dim m_openFileDialog As OpenFileDialog
    Dim filesSelected As String()
    Dim myStream As FileStream = Nothing


    Private Sub ucFormMaintain_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Sub InitialLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Public Property FieldNameMappingList As List(Of AppFormFieldNameMapping)
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        FieldNameMappingList = eDocFactory.instance.GetFieldNameMappingList()

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If Me.Parent IsNot Nothing Then
            BeginInvoke(Sub()
                            LoadGrid()
                        End Sub)
        End If
    End Sub

    Sub LoadGrid()
        Dim lst = FieldNameMappingList.ToList()

        Dim searchAppFieldName As String = (txtAppFieldName.Text & "").Trim().ToLower
        Dim searchFormFieldName As String = (txtFormFieldName.Text & "").Trim().ToLower

        If Not String.IsNullOrEmpty(searchAppFieldName) Then
            lst = lst.Where(Function(p) p.AppFieldName.ToLower.Contains(searchAppFieldName)).ToList()
        End If
        If Not String.IsNullOrEmpty(searchFormFieldName) Then
            lst = lst.Where(Function(p) p.FormFieldName.ToLower.Contains(searchFormFieldName)).ToList()
        End If

        dsFieldNameMapping.Rows.Clear()
        dsFieldNameMapping.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As AppFormFieldNameMapping = lst(i)
            Dim gr = grdNameMapping.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("AppFieldName", dc.AppFieldName)
                dr.SetCellValue("FormFieldName", dc.FormFieldName)
                dr.SetCellValue("IsDisabled", dc.IsDisabled)

                gr.Update()
            End With
        Next
        grdNameMapping.DisplayLayout.Bands(0).Columns("AppFieldName").SortIndicator = SortIndicator.Ascending
        grdNameMapping.ActiveRow = Nothing
        grdNameMapping.Update()
        pb.Hide()
    End Sub

    Private Sub grdElecDoc_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdNameMapping.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        e.Cancel = True
    End Sub

    Private Sub grdElecDoc_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdNameMapping.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "FormFieldName"
                Dim dc As AppFormFieldNameMapping = e.Cell.Row.Tag
                dc.FormFieldName = e.Cell.Value

                If Not bwUpdateDescription.IsBusy Then
                    bwUpdateDescription.RunWorkerAsync(dc)
                End If
            Case "IsDisabled"
                Dim dc As AppFormFieldNameMapping = e.Cell.Row.Tag
                dc.IsDisabled = e.Cell.Value

                If Not bwUpdateDescription.IsBusy Then
                    bwUpdateDescription.RunWorkerAsync(dc)
                End If
        End Select
    End Sub

    Private Sub bwUpdateDescription_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdateDescription.DoWork
        Dim inst As AppFormFieldNameMapping = e.Argument
        Dim rs = eDocFactory.instance.UpdateAppFormFieldNameMapping(inst)
        e.Result = rs
    End Sub

    Private Sub bwUpdateDescription_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdateDescription.RunWorkerCompleted
        If Me.Parent IsNot Nothing Then
            BeginInvoke(Sub()
                            pb.Hide()
                            Dim rs As ReturnStatus = e.Result
                            If rs.IsSuccess Then
                                Factory.ShowBalloonTip("更新成功")
                            End If
                        End Sub)
        End If
    End Sub

    Private Sub grdElecDoc_KeyUp(sender As Object, e As KeyEventArgs) Handles grdNameMapping.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
                If grdNameMapping.ActiveCell IsNot Nothing Then
                    If grdNameMapping.ActiveCell.IsInEditMode Then
                        grdNameMapping.PerformAction(UltraGridAction.ExitEditMode)
                    End If
                End If
        End Select
    End Sub

    Private Sub txtFormNum_TextChanged(sender As Object, e As EventArgs) Handles _
        txtAppFieldName.TextChanged,
        txtFormFieldName.TextChanged
        LoadGrid()
    End Sub

    Private Sub txtFormName_TextChanged(sender As Object, e As EventArgs) Handles txtFormFieldName.TextChanged
        LoadGrid()
    End Sub

    Private Sub grdNameMapping_CellChange(sender As Object, e As CellEventArgs) Handles grdNameMapping.CellChange
        Select Case e.Cell.Column.Key
            Case "IsDisabled"
                If grdNameMapping.ActiveCell IsNot Nothing Then
                    If grdNameMapping.ActiveCell.IsInEditMode Then
                        grdNameMapping.PerformAction(UltraGridAction.ExitEditMode)
                    End If
                End If



        End Select
    End Sub

    Private Sub grdNameMapping_AfterCellActivate(sender As Object, e As EventArgs) Handles grdNameMapping.AfterCellActivate
        If grdNameMapping.ActiveCell IsNot Nothing Then
            Dim dc As AppFormFieldNameMapping = grdNameMapping.ActiveCell.Row.Tag
            Select Case grdNameMapping.ActiveCell.Column.Key
                Case "FormFieldName"
                    Dim fieldName As String = dc.FormFieldName
                    Clipboard.SetText(fieldName)

                    Factory.ShowBalloonTip(String.Format("欄位名稱[{0}]已經儲存至剪貼簿", fieldName))
            End Select
        End If

    End Sub
End Class
