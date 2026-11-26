Public Class frmKeepDescription_ov

    Public Property ReportYear As Integer
    Public Property ReportMonth As Integer
    Public Property KeepPkey As Guid
    Public Property PropName As String

    Public Property DescriptionList As List(Of CompanyGroupKeepDescription_ov)

    Public Property IsDirty() As Boolean
        Get
            Return UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled
        End Get
        Set(ByVal value As Boolean)
            UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = value
        End Set
    End Property



    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = DialogResult.Cancel
            Case "mnuSave"
                grdResult.PerformAction(UltraGridAction.ExitEditMode)
                If CheckRequiredFields() Then
                    grdResult.PerformAction(UltraGridAction.ExitEditMode)
                    Me.DialogResult = DialogResult.OK
                End If
            Case "mnuAdd"
                Dim dc As New CompanyGroupKeepDescription_ov
                dc.Pkey = Guid.NewGuid
                dc.KeepPkey = KeepPkey
                dc.ReportYear = ReportYear
                dc.ReportMonth = ReportMonth
                dc.PropName = PropName
                dc.CreateUser = CurrentUser.instance.LoginInfo.emp_name
                dc.CreateDate = DateTime.Now()
                dc.RecordState = BaseBeauty.enuRecordState.Inserted
                dc.Amount = 0
                DescriptionList.Add(dc)

                Dim gr = grdResult.Rows.Band.AddNew()
                gr.Tag = dc
                Dim dr As UltraDataRow = gr.ListObject
                dr.Tag = dc

                dr.SetCellValue("Amount", 0)
                dr.SetCellValue("CreateUser", dc.CreateUser)
                dr.SetCellValue("CreateDate", dc.CreateDate)
                grdResult.ActiveRow = gr
                gr.Update()
                gr.Cells("Description").Activated = True
                grdResult.PerformAction(UltraGridAction.EnterEditMode)

                IsDirty = True
            Case "mnuRemove"
                If grdResult.ActiveRow IsNot Nothing Then
                    If MessageBox.Show("確定移除此項目?", "系統提示", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                        grdResult.ActiveRow.Delete(False)
                    End If

                End If
        End Select
    End Sub

    Private Sub frmKeepDescription_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
        End Select
    End Sub

    Private Sub frmKeepDescription_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        UltraToolbarsManager1.Tools("mnuRemove").SharedProps.Enabled = False
        LoadData()
    End Sub

    Sub LoadData()
        dsKeep.Rows.Clear()
        dsKeep.Rows.SetCount(DescriptionList.Count)
        For i As Integer = 0 To DescriptionList.Count - 1
            Dim dc As CompanyGroupKeepDescription_ov = DescriptionList(i)
            Dim gr = grdResult.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("Description", dc.Description)
            dr.SetCellValue("Amount", dc.Amount)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate)
            gr.Update()
        Next
        grdResult.Update()
        IsDirty = False
    End Sub

    Private Sub grdResult_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdResult.AfterCellUpdate
        Dim dc As CompanyGroupKeepDescription_ov = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "Description"
                If e.Cell.Value Is DBNull.Value Then
                    dc.Description = Nothing
                Else
                    dc.Description = e.Cell.Value
                End If

            Case "Amount"
                If e.Cell.Value Is DBNull.Value Then
                    dc.Amount = Nothing
                Else
                    dc.Amount = e.Cell.Value
                End If

        End Select
        If dc.RecordState <> BaseBeauty.enuRecordState.Inserted Then
            dc.RecordState = BaseBeauty.enuRecordState.Modified
        End If
        IsDirty = True
    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs) Handles grdResult.Paint
        If grdResult.ActiveRow IsNot Nothing Then
            UltraToolbarsManager1.Tools("mnuRemove").SharedProps.Enabled = True
        Else
            UltraToolbarsManager1.Tools("mnuRemove").SharedProps.Enabled = False
        End If
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdResult.BeforeRowsDeleted
        Dim gr = e.Rows(0)
        Dim dc As CompanyGroupKeepDescription = gr.Tag
        dc.RecordState = BaseBeauty.enuRecordState.Deleted
    End Sub

    Private Sub frmKeepDescription_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                grdResult.PerformAction(UltraGridAction.ExitEditMode)
                If IsDirty Then
                    If CheckRequiredFields() Then
                        grdResult.PerformAction(UltraGridAction.ExitEditMode)
                        Me.DialogResult = DialogResult.OK
                    End If
                End If
        End Select
    End Sub

    Function CheckRequiredFields() As Boolean
        Dim retVal As Boolean = True
        Dim selRow As UltraGridRow = Nothing
        Try
            For Each gr In grdResult.Rows
                If String.IsNullOrEmpty(gr.Cells("Description").Value & "") Then
                    selRow = gr
                    gr.Cells("Description").Activated = True
                    Throw New Exception("說明必須填寫")
                End If
                If gr.Cells("Amount").Value Is DBNull.Value OrElse
                    gr.Cells("Amount").Value = 0 Then
                    selRow = gr
                    gr.Cells("Amount").Activated = True
                    Throw New Exception("金額不得為 0")
                End If
            Next
        Catch ex As Exception
            If selRow IsNot Nothing Then
                grdResult.ActiveRow = selRow
                grdResult.PerformAction(UltraGridAction.EnterEditMode)
            End If
            MessageBox.Show(ex.Message, "系統提醒", MessageBoxButtons.OK)
            retVal = False
        End Try
        Return retVal
    End Function

    Private Sub grdResult_AfterEnterEditMode(sender As Object, e As EventArgs) Handles grdResult.AfterEnterEditMode
        Dim gr = grdResult.ActiveRow
        If gr IsNot Nothing Then
            gr.Cells("Description").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
            gr.Cells("Amount").Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)
        End If
    End Sub

    Private Sub grdResult_AfterExitEditMode(sender As Object, e As EventArgs) Handles grdResult.AfterExitEditMode

    End Sub

    Private Sub grdResult_BeforeExitEditMode(sender As Object, e As BeforeExitEditModeEventArgs) Handles grdResult.BeforeExitEditMode
        Dim gr = grdResult.ActiveRow
        If gr IsNot Nothing Then
            gr.Cells("Description").Appearance.BackColor = Drawing.Color.Transparent
            gr.Cells("Amount").Appearance.BackColor = Drawing.Color.Transparent
        End If
    End Sub

    Private Sub grdResult_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdResult.AfterRowsDeleted
        IsDirty = True
    End Sub
End Class