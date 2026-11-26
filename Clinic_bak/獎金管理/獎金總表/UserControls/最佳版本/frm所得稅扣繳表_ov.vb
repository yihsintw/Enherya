Public Class frm所得稅扣繳表_ov
    Public Property IncomeTaxTable As New List(Of Ent_IncomeTaxTable_ov)
    Public Property Income As Integer
    Public Property DependentCount As Integer
    Public Property IncomeTaxWithHeld As Integer

    Private Sub frm所得稅扣繳表_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()
    End Sub

    Sub InitialLoad()
        'DependentCount = 3
        'Income = 110000

        LoadTable()

        HighlightTax()
    End Sub

    Sub HighlightTax()
        Dim keyName As String = String.Format("Dependent{0}", DependentCount)
        grdIncomeTaxTable.DisplayLayout.Bands(0).Columns(keyName).CellAppearance.BackColor = Drawing.Color.FromArgb(255, 204, 255, 204)

        Dim selectedRow As UltraGridRow = Nothing
        For Each gr In grdIncomeTaxTable.Rows
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As Ent_IncomeTaxTable = gr.Tag
            If Income >= dc.IncomeBottom.Value AndAlso
                Income <= dc.IncomeTop.Value Then
                selectedRow = gr
                Exit For
            End If
        Next

        If selectedRow IsNot Nothing Then
            selectedRow.Appearance.BackColor = Drawing.Color.FromArgb(255, 255, 204, 204)
            IncomeTaxWithHeld = selectedRow.Cells(keyName).Value
            selectedRow.Cells(keyName).Appearance.BackColor = Drawing.Color.FromArgb(255, 204, 204, 255)
            grdIncomeTaxTable.ActiveRowScrollRegion().FirstRow = selectedRow
        End If

        lblIncomeTaxWithHeld.Text = IncomeTaxWithHeld.ToString("#,##0")
    End Sub

    Sub LoadTable()
        dsIncomeTaxTable.Rows.Clear()
        dsIncomeTaxTable.Rows.SetCount(IncomeTaxTable.Count)
        For i As Integer = 0 To IncomeTaxTable.Count - 1
            Dim gr = grdIncomeTaxTable.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            Dim dc As Ent_IncomeTaxTable_ov = IncomeTaxTable(i)
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("IncomeBottom", dc.IncomeBottom)
            dr.SetCellValue("IncomeTop", dc.IncomeTop)
            dr.SetCellValue("Dependent0", dc.Dependent0)
            dr.SetCellValue("Dependent1", dc.Dependent1)
            dr.SetCellValue("Dependent2", dc.Dependent2)
            dr.SetCellValue("Dependent3", dc.Dependent3)
            dr.SetCellValue("Dependent4", dc.Dependent4)
            dr.SetCellValue("Dependent5", dc.Dependent5)
            dr.SetCellValue("Dependent6", dc.Dependent6)
            dr.SetCellValue("Dependent7", dc.Dependent7)
            dr.SetCellValue("Dependent8", dc.Dependent8)
            dr.SetCellValue("Dependent9", dc.Dependent9)
            dr.SetCellValue("Dependent10", dc.Dependent10)
            dr.SetCellValue("Dependent11", dc.Dependent11)

            gr.Update()
        Next

        grdIncomeTaxTable.DisplayLayout.Bands(0).Columns(0).SortIndicator = SortIndicator.Ascending

        lblIncome.Text = Income.ToString("#,##0")
        lblDependentCount.Text = DependentCount
    End Sub

    Private Sub frm所得稅扣繳表_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub
End Class