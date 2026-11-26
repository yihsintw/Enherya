Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win

Public Class frmBonusMaintain
    Private _comm_calc As List(Of BeautyDAL.comm_calc)
    Public Property calcLst() As List(Of BeautyDAL.comm_calc)
        Get
            Return _comm_calc
        End Get
        Set(ByVal value As List(Of BeautyDAL.comm_calc))
            _comm_calc = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.DialogResult = Windows.Forms.DialogResult.OK
            Case "mnuSave"
                grdCalc.PerformAction(UltraGridAction.ExitEditMode)
                Dim rs = BeautyBase.CommFactory.UpdateComm_Calcs(calcLst)
                If rs.IsSuccess Then
                    BeautyBase.Factory.ShowBalloonTip("儲存成功")
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Else
                    BeautyBase.Factory.ShowBalloonTip(rs.message, "儲存失敗")
                End If
        End Select
    End Sub

    Private Sub frmBonusMaintain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitLoad()
        LoadCalcList()
    End Sub

    Sub LoadCalcList()
        calcLst = BeautyBase.CommFactory.GetComm_Calcs()
    End Sub
    Sub InitLoad()
        calcLst = New List(Of BeautyDAL.comm_calc)

        Dim posLst = BeautyBase.Emp.GetAllPositions()
        dsPosition.Rows.SetCount(posLst.Count)
        For i As Integer = 0 To posLst.Count - 1
            grdPosition.Rows(i).Tag = posLst(i)
            With grdPosition.Rows(i)
                .Cells("position_id").Value = posLst(i).position_id
                .Cells("position").Value = posLst(i).position
                .Update()
            End With
        Next

        Dim lst As New List(Of BeautyDAL.LookupString)
        lst.Add(New BeautyDAL.LookupString() With {.code = 1, .descr = "類型 1(累進)"})
        lst.Add(New BeautyDAL.LookupString() With {.code = 2, .descr = "類型 2(一般)"})
        cbxCType.DataSource = lst
        cbxCType.DisplayMember = "descr"
        cbxCType.ValueMember = "code"
        cbxCType.Value = 1

    End Sub

    Private Sub grdPosition_AfterSelectChange(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterSelectChangeEventArgs) Handles grdPosition.AfterSelectChange
        Dim strPosition As String = ""
        If grdPosition.Selected().Rows.Count > 0 Then
            strPosition = grdPosition.Selected.Rows(0).Cells("position").Value
            lblPosition.Text = String.Format("職等: {0}", strPosition)
            lblPosition.Tag = grdPosition.Selected.Rows(0).Cells("position_id").Value

            Dim lst = calcLst.Where(Function(p) p.position_id = grdPosition.Selected.Rows(0).Cells("position_id").Value).OrderBy(Function(p) p.min_sale)

            dsCalc.Rows.SetCount(lst.Count)
            For i As Integer = 0 To lst.Count - 1
                grdCalc.Rows(i).Tag = lst(i)
                With grdCalc.Rows(i)
                    .Cells("pkey").Value = lst(i).pkey
                    .Cells("position").Value = lst(i).position
                    .Cells("position_id").Value = lst(i).position_id
                    .Cells("ctype").Value = lst(i).ctype
                    .Cells("min_sale").Value = lst(i).min_sale
                    .Cells("pct").Value = lst(i).pct
                    .Update()
                End With
            Next
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If grdPosition.Selected.Rows.Count = 0 Then
            BeautyBase.Factory.ShowBalloonTip("請先選擇職等")
            Exit Sub
        End If
        Dim dr = grdCalc.Rows.Band.AddNew()
        Dim calcObj = New BeautyDAL.comm_calc
        calcLst.Add(calcObj)
        calcObj.pkey = Guid.NewGuid()
        calcObj.position_id = Convert.ToInt32(lblPosition.Tag)
        calcObj.ctype = 1
        calcObj.deleted = False

        dr.Tag = calcObj
        With calcObj
            dr.Cells("pkey").Value = .pkey
            dr.Cells("position_id").Value = .position_id
            dr.Cells("ctype").Value = .ctype
        End With
    End Sub

    Private Sub grdCalc_AfterRowFilterDropDownPopulate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.AfterRowFilterDropDownPopulateEventArgs) Handles grdCalc.AfterRowFilterDropDownPopulate

    End Sub

    Private Sub grdCalc_AfterRowUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.RowEventArgs) Handles grdCalc.AfterRowUpdate
        grdCalc.Rows.OrderBy(Function(p) p.Cells("min_sale"))
    End Sub

    Private Sub grdCalc_InitializeLayout(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdCalc.InitializeLayout
        Dim vl As ValueList

        If (Not e.Layout.ValueLists.Exists("ctype")) Then
            vl = e.Layout.ValueLists.Add("ctype")
            vl.ValueListItems.Add(1, "類型 1(累進)")
            vl.ValueListItems.Add(2, "類型 2(一般)")
        End If

        e.Layout.Bands(0).Columns("ctype").ValueList = e.Layout.ValueLists("ctype")


    End Sub

    Private Sub txtSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSale.Click

    End Sub

    Private Sub txtSale_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSale.AfterEnterEditMode, txtSale.GotFocus
        txtSale.SelectAll()
    End Sub


    Private Sub grdCalc_ClickCell(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles grdCalc.ClickCell
        e.Cell.SelectAll()
    End Sub

    Private Sub UltraButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UltraButton1.Click
        If grdCalc.Rows.Count = 0 Then
            BeautyBase.Factory.ShowBalloonTip("尚未加入試算表")
        End If
        Dim lst As New List(Of BeautyDAL.comm_calc)
        For Each item In grdCalc.Rows
            lst.Add(item.Tag)
        Next

        Dim intType As Integer = cbxCType.Value
        Dim saleValue As Integer = txtSale.Text
        Dim accValue As Integer = 0
        Dim bonus As Integer = 0
        Dim prev_min As Integer = 0
        Dim prev_pct As Integer = 0
        Select Case intType
            Case 1
                '累積
                For Each item In lst.OrderBy(Function(p) p.min_sale)
                    If saleValue > item.min_sale Then
                        bonus += (item.min_sale - prev_min) * item.pct / 100
                        prev_min = item.min_sale
                        prev_pct = item.pct
                    Else
                        bonus += (saleValue - prev_min) * item.pct / 100
                        prev_min = item.min_sale
                        prev_pct = item.pct
                        Exit For
                    End If
                Next
                If saleValue > prev_min Then
                    bonus += (saleValue - prev_min) * prev_pct / 100
                End If
                txtResult.Value = bonus
            Case 2
                '一般
                For Each item In lst.OrderBy(Function(p) p.min_sale)
                    If saleValue <= item.min_sale Then
                        bonus = saleValue * item.pct / 100
                        Exit For
                    End If
                    prev_min = item.min_sale
                    prev_pct = item.pct
                Next
                If lst.Count > 0 AndAlso bonus = 0 Then
                    bonus = saleValue * prev_pct / 100
                End If
                txtResult.Value = bonus
        End Select

    End Sub

    Private Sub grdCalc_AfterCellUpdate(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdCalc.AfterCellUpdate
        Select Case Trim(e.Cell.Column.Key).ToLower()
            Case "min_sale"
                CType(e.Cell.Row.Tag, BeautyDAL.comm_calc).min_sale = e.Cell.Value
            Case "pct"
                CType(e.Cell.Row.Tag, BeautyDAL.comm_calc).pct = e.Cell.Value
        End Select
    End Sub


    Private Sub grdCalc_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles grdCalc.BeforeRowsDeleted
        e.DisplayPromptMsg = False
        If MessageBox.Show("確定移除此試算規則?", "移除警告", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            CType(e.Rows(0).Tag, BeautyDAL.comm_calc).deleted = True
        End If
    End Sub

    Private Sub grdCalc_AfterRowsDeleted(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdCalc.AfterRowsDeleted

    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If grdCalc.ActiveRow IsNot Nothing Then
            grdCalc.ActiveRow.Delete()
        End If
    End Sub
End Class