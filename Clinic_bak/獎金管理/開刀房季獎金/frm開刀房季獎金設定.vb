Imports System.ComponentModel

Public Class frm開刀房季獎金設定
    Private Sub frm一致性檢查例外清單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "儲存變更"
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar("儲存變更中....")
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Dim healMasters As New List(Of heal_master)
    Dim healItems As New List(Of heal_item)
    Dim healParts As New List(Of heal_part)
    Dim healDetails As New List(Of heal_detail)

    Public Property NurseBoardList As New List(Of comm_NurseBoard)
    Public Property NurseBoardWeighList As New List(Of comm_NurseBoardWeigh)

    Public Property NurseList As New List(Of empp010)

    Private Sub frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        svrDate = Factory.ServerDateTime
        dtpBoardYrMon.Year = svrDate.Year
        dtpBoardYrMon.Month = svrDate.Month

        dtpBoardYrMon.SetPermissionType(BaseUserControl.enuPermissionType.Full)

        cboWeighOperator.SelectedIndex = 0
        txtBoardYear.Text = 1
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = False
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar("資料載入中...")
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Dim svrDate As DateTime
    Private Sub bwLoad_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoad.DoWork
        NurseBoardList = CommFactory.GetNurseBoardList
        NurseBoardWeighList = CommFactory.GetNurseBoardWeighList
        NurseList = Emp.GetEmpByPosition("護士")
        svrDate = Factory.ServerDateTime

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadNurses
                        LoadNurseBoards()
                        LoadBoardWeighs()
                        pb.Hide()
                    End Sub)
    End Sub
    Sub LoadNurses()
        cboNurse.DataSource = NurseList
        cboNurse.DisplayMember = "emp_name"
        cboNurse.ValueMember = "emp_id"
        cboNurse.SelectedIndex = 0
    End Sub

    Sub LoadNurseBoards()
        Dim lst = NurseBoardList.OrderByDescending(Function(p) p.CreateDate).ToList()
        dsNurse.Rows.Clear()
        dsNurse.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As comm_NurseBoard = lst(i)
            Dim gr = grdNurse.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            Dim boardDate As New Date(dc.BoardYear, dc.BoardMonth, 1)
            dr.SetCellValue("EmpName", dc.EmpName)
            dr.SetCellValue("BoardYear", dc.BoardYear)
            dr.SetCellValue("BoardMonth", dc.BoardMonth)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate.Value.ToString("yyyy年MM月dd日"))

            Dim totalMonths As Integer = GetBoardTotalMonths(svrDate, dc.BoardYear, dc.BoardMonth)
            dr.SetCellValue("BoardMonths", totalMonths)
            gr.Update()
        Next
        grdNurse.Update()
    End Sub

    Sub LoadBoardWeighs()
        Dim lst = NurseBoardWeighList.OrderBy(Function(p) p.WeighOperator).OrderBy(Function(p) p.BoardYear).ToList()
        dsBoardWeigh.Rows.Clear()
        dsBoardWeigh.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As comm_NurseBoardWeigh = lst(i)
            Dim gr = grdBoardWeigh.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("BoardYear", dc.BoardYear)
            dr.SetCellValue("WeighOperator", dc.WeighOperator)
            dr.SetCellValue("WeighRate", dc.WeighRate)
            dr.SetCellValue("CreateUser", dc.CreateUser)
            dr.SetCellValue("CreateDate", dc.CreateDate.Value.ToString("yyyy年MM月dd日"))

            gr.Update()
        Next
        grdBoardWeigh.Update()
    End Sub

    Function GetBoardTotalMonths(svrDate As DateTime, boardYear As Integer, boardMonth As Integer) As Integer
        Dim totalMonths As Integer = 0

        If boardYear = svrDate.Year Then
            totalMonths = svrDate.Month - boardMonth
        Else
            totalMonths = svrDate.Month - 1
            totalMonths = totalMonths + (svrDate.Year - boardYear - 1) * 12 + (12 - boardMonth + 1)

        End If
        Return totalMonths
    End Function

    Private Sub cbxHealMaster_SelectionChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub cbxHealItem_SelectionChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub cbxHealPart_SelectionChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs)

    End Sub

    Dim IsDataDirty As Boolean = False
    Sub ChangeSaveChangeStatus(IsEnabled As Boolean)

    End Sub

    Private Sub cbxExceptionName_SelectionChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub grdResult_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs)
        If grdNurse.Selected.Rows.Count > 0 Then
            grdNurse.Selected.Rows(0).Delete(False)
        End If
    End Sub

    Private Sub grdResult_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdNurse.AfterRowsDeleted
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub grdResult_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdNurse.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            If MessageBox.Show("確定移除選定的項目?", "移除警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Dim dc As comm_NurseBoard = e.Rows(0).Tag
                NurseBoardList.Remove(dc)
            Else
                e.Cancel = True
            End If
        End If
    End Sub

        Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = CommFactory.UpdateNurseBoard(NurseBoardList)
        If rs.IsSuccess Then
            rs = CommFactory.UpdateNurseBoardWeigh(NurseBoardWeighList)
        End If
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("儲存變更成功")
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "儲存變更失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub grdNurse_Paint(sender As Object, e As PaintEventArgs) Handles grdNurse.Paint
        If grdNurse.ActiveRow IsNot Nothing Then
            btnRemoveNurse.Enabled = True
        Else
            btnRemoveNurse.Enabled = False
        End If
    End Sub

    Private Sub grdBoardWeigh_Paint(sender As Object, e As PaintEventArgs) Handles grdBoardWeigh.Paint
        If grdBoardWeigh.ActiveRow IsNot Nothing Then
            btnRemoveWeigh.Enabled = True
        Else
            btnRemoveWeigh.Enabled = false
        End If
    End Sub

    Private Sub btnAddNurse_Click(sender As Object, e As EventArgs) Handles btnAddNurse.Click
        Dim empID = cboNurse.Value
        Dim empName = cboNurse.Text
        If NurseBoardList.Where(Function(p) p.EmpID = empID).Any Then
            MessageBox.Show("人員己存在", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim boardYear As Integer = dtpBoardYrMon.Year
        Dim boardMonth As Integer = dtpBoardYrMon.Month

        Dim newIns As New comm_NurseBoard()
        svrDate = DateTime.Now
        NurseBoardList.Add(newIns)
        With newIns
            newIns.EmpID = empID
            newIns.EmpName = empName
            .BoardYear = boardYear
            .BoardMonth = boardMonth
            .CreateDate = svrDate
            .CreateUser = CurrentUser.instance.LoginInfo.emp_name
        End With

        LoadNurseBoards()

        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub btnRemoveNurse_Click(sender As Object, e As EventArgs) Handles btnRemoveNurse.Click
        If grdNurse.ActiveRow IsNot Nothing Then
            grdNurse.ActiveRow.Delete(False)
        End If
    End Sub

    Private Sub grdBoardWeigh_AfterRowsDeleted(sender As Object, e As EventArgs) Handles grdBoardWeigh.AfterRowsDeleted
        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub grdBoardWeigh_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles grdBoardWeigh.BeforeRowsDeleted
        If e.Rows.Count > 0 Then
            If MessageBox.Show("確定移除選定的項目?", "移除警告", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Dim dc As comm_NurseBoardWeigh = e.Rows(0).Tag
                NurseBoardWeighList.Remove(dc)
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub btnAddWeigh_Click(sender As Object, e As EventArgs) Handles btnAddWeigh.Click
        Dim weighOperator As String = cboWeighOperator.Value


        If String.IsNullOrEmpty(txtBoardYear.Value) Then
            MessageBox.Show("年資(月)必項填寫", "系統警告", MessageBoxButtons.OK)
            txtBoardYear.Focus()
            Exit Sub
        ElseIf Not Integer.TryParse(txtBoardYear.Value, intVal) Then
            MessageBox.Show("年資(月)必須為整數", "系統警告", MessageBoxButtons.OK)
            txtBoardYear.Focus()
            txtBoardYear.SelectAll()
            Exit Sub
        ElseIf String.IsNullOrEmpty(txtWeighRate.Value) Then
            MessageBox.Show("權重必項填寫", "系統警告", MessageBoxButtons.OK)
            txtWeighRate.Focus()
            Exit Sub
        ElseIf Not Double.TryParse(txtWeighRate.Value, dblVal) Then
            MessageBox.Show("權重必須為數值", "系統警告", MessageBoxButtons.OK)
            txtWeighRate.Focus()
            txtWeighRate.SelectAll()
            Exit Sub
        End If

        Dim weighRate As Double = Double.Parse(txtWeighRate.Value)
        Dim boardYear As Integer = Integer.Parse(txtBoardYear.Value)
        Dim empName = cboNurse.Text
        If NurseBoardWeighList.Where(Function(p) p.WeighOperator = weighOperator AndAlso p.BoardYear = boardYear).Any Then
            MessageBox.Show("年資權重己存在", "系統警告", MessageBoxButtons.OK)
            Exit Sub
        End If

        Dim newIns As New comm_NurseBoardWeigh()
        svrDate = DateTime.Now
        NurseBoardWeighList.Add(newIns)
        With newIns
            .WeighOperator = weighOperator
            .BoardYear = boardYear
            .WeighRate = weighRate
            .CreateDate = svrDate
            .CreateUser = CurrentUser.instance.LoginInfo.emp_name
        End With

        LoadBoardWeighs()

        UltraToolbarsManager1.Tools("儲存變更").SharedProps.Enabled = True
    End Sub

    Private Sub btnRemoveWeigh_Click(sender As Object, e As EventArgs) Handles btnRemoveWeigh.Click
        If grdBoardWeigh.ActiveRow IsNot Nothing Then
            grdBoardWeigh.ActiveRow.Delete(False)
        End If
    End Sub
End Class