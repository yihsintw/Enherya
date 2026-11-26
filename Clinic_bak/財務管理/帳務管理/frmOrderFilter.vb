Imports BeautyBase.OrderFilterFactory

Public Class frmOrderFilter
    Private _FilterName As OrderFilter_Name
    Public Property FilterName() As OrderFilter_Name
        Get
            Return _FilterName
        End Get
        Set(ByVal value As OrderFilter_Name)
            _FilterName = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Function CheckIfDataDirty() As Boolean
        Dim retVal As Boolean = False
        If pnlBody.Controls.Count > 0 Then
            retVal = CType(pnlBody.Controls(0), ucOrderFilter).IsDataDirty
        End If
        Return retVal
    End Function

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        'If CheckIfDataDirty() Then
        '    If MessageBox.Show(LanguageTo("目前篩選條件設定有變更" & vbCrLf & "確定放棄目前變更?"), LanguageTo("系統提示"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
        '        Exit Sub
        '    End If
        '    pnlBody.Controls.Clear()
        'End If

        Select Case e.Tool.Key
            Case "DeleteName"
                If FilterName Is Nothing Then
                    MessageBox.Show(LangTo("必須先選取 篩選條件名稱"), LangTo("系統提示"), MessageBoxButtons.OK)
                    Exit Sub
                End If
                If MessageBox.Show(LangTo("確定刪除刪目前的 篩選條件名稱?" & vbCrLf & vbCrLf & "警告:刪除後, 之前所有的設定會一併移除!!"), LangTo("系統警告"), MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If

                If Not bwDelete.IsBusy Then
                    pb.ShowLoadingBar(LangTo("刪除條件中..."))
                    bwDelete.RunWorkerAsync()
                End If
            Case "AddNewFilter"
                Dim newName As New OrderFilter_Name
                newName.FilterNameID = Guid.NewGuid
                newName.RecordState = BaseBeauty.enuRecordState.Inserted
                newName.CreateUser = CurrentUser.instance.LoginInfo.emp_name
                Dim server_date = DateTime.Now()
                newName.CreateDate = server_date
                newName.UpdateDate = server_date
                newName.UpdateUser = newName.CreateUser

                Dim frm As New frmFilterNameInput(frmFilterNameInput.enuFormMode.AddNew, newName)
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    FilterName = newName
                    txtFilterName.Text = newName.FilterName
                    txtFilterName.Tag = newName

                    pnlBody.Controls.Clear()
                    ucContent = New ucOrderFilter(FilterName)
                    ucContent.btnSaveSetting = btnSaveSetting
                    ucContent.PreViewYM = PreViewYM
                    Dim DateType As enuDateType
                    If rbnOrderDate.Checked Then
                        DateType = enuDateType.OrderDate
                    ElseIf rbnPaymentDate.Checked Then
                        DateType = enuDateType.PaymentDate
                    End If
                    ucContent.DateType = DateType
                    ucContent.Dock = DockStyle.Top
                    pnlBody.Controls.Add(ucContent)

                    UltraToolbarsManager1.Tools("DeleteName").SharedProps.Enabled = True
                    pnlContentBar.Visible = True
                End If
            Case "close"
                Me.Close()
        End Select
    End Sub

    Private Sub btnCustSelect_Click(sender As Object, e As EventArgs) Handles btnCustSelect.Click
        If CheckIfDataDirty() Then
            If MessageBox.Show(LangTo("目前篩選條件設定有變更" & vbCrLf & "確定放棄目前變更?"), LangTo("系統提示"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If
            pnlBody.Controls.Clear()
        End If

        Dim frm As New frmFilterNameList
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            FilterName = frm.SelectedName
            LoadFilterSetting(FilterName)

        End If
    End Sub

    Public Sub LoadFilterSetting(fn As OrderFilter_Name)
        FilterName = fn
        UltraToolbarsManager1.Tools("DeleteName").SharedProps.Enabled = True
        txtFilterName.Text = FilterName.FilterName

        txtFilterName.Tag = FilterName

        pnlBody.Controls.Clear()
        ucContent = New ucOrderFilter(FilterName)
        ucContent.btnSaveSetting = btnSaveSetting
        ucContent.PreViewYM = PreViewYM
        Dim DateType As enuDateType
        If rbnOrderDate.Checked Then
            DateType = enuDateType.OrderDate
        ElseIf rbnPaymentDate.Checked Then
            DateType = enuDateType.PaymentDate
        End If
        ucContent.DateType = DateType

        ucContent.Dock = DockStyle.Top
        pnlBody.Controls.Add(ucContent)
        UltraToolbarsManager1.Tools("DeleteName").SharedProps.Enabled = True

        pnlContentBar.Visible = True
        'Factory.SetUcYearMonthPermission(PreViewYM, True)
    End Sub

    Private Sub frmOrderFilter_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If CheckIfDataDirty() Then
            If MessageBox.Show(LangTo("目前篩選條件設定有變更" & vbCrLf & "是否儲存變更?"), LangTo("系統提示"), MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                e.Cancel = True
                ucContent.SaveSettings(True)
                Exit Sub
            End If
        End If
        If ucContent IsNot Nothing Then
            ucContent.FormClosingClearingComponents()
        End If
    End Sub

    Private Sub frmOrderFilter_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()
    End Sub

    Sub InitialLoad()
        UltraToolbarsManager1.Tools("DeleteName").SharedProps.Enabled = False
        Dim svrDate = Factory.ServerDateTime
        PreViewYM.Year = svrDate.Year
        PreViewYM.Month = svrDate.Month

        Factory.SetUcYearMonthPermission(PreViewYM, True)
    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwDelete.DoWork
        FilterName.RecordState = BaseBeauty.enuRecordState.Deleted
        Dim rs As ReturnStatus = OrderFilterFactory.instance.UpdateFilterName(FilterName)
        e.Result = rs
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            FilterName = Nothing
                            pnlBody.Controls.Clear()
                            txtFilterName.Text = String.Empty
                            txtFilterName.Tag = Nothing
                            UltraToolbarsManager1.Tools("DeleteName").SharedProps.Enabled = False
                            pnlContentBar.Visible = False

                            Factory.ShowBalloonTip(LangTo("篩選條件刪除成功"))
                        Else
                            MessageBox.Show(rs.message, LangTo("刪除失敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub

    Private Sub btnSaveSetting_Click(sender As Object, e As EventArgs) Handles btnSaveSetting.Click
        If ucContent IsNot Nothing Then
            ucContent.SaveSettings(False)
        End If

    End Sub

    Dim ucContent As ucOrderFilter = Nothing

    Private Sub PreViewYM_MonthSelectChangeCommented(sender As Object, e As EventArgs) Handles PreViewYM.MonthSelectChangeCommitted
        If ucContent IsNot Nothing Then
            ucContent.UpdatePreviewInfo()
        End If
    End Sub

    Private Sub PreViewYM_YearValueChanged(sender As Object, e As EventArgs) Handles PreViewYM.YearValueChanged
        If ucContent IsNot Nothing Then
            ucContent.UpdatePreviewInfo()
        End If
    End Sub

    Private Sub btnPreviewData_Click(sender As Object, e As EventArgs) Handles btnPreviewData.Click
        If ucContent IsNot Nothing Then
            ucContent.PreviewAllData()
        End If
    End Sub

    Private Sub rbnPaymentDate_CheckedChanged(sender As Object, e As EventArgs) Handles rbnPaymentDate.CheckedChanged
        If rbnPaymentDate.Checked Then
            If ucContent IsNot Nothing Then
                ucContent.DateType = enuDateType.PaymentDate
                'ucContent.UpdateGridLabelByDateType()
            End If
        End If
    End Sub

    Private Sub rbnOrderDate_CheckedChanged(sender As Object, e As EventArgs) Handles rbnOrderDate.CheckedChanged
        If rbnOrderDate.Checked Then
            If ucContent IsNot Nothing Then
                ucContent.DateType = enuDateType.OrderDate
                'ucContent.UpdateGridLabelByDateType()
            End If
        End If
    End Sub
End Class