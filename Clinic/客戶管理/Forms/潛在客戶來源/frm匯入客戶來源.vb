Imports System.IO

Public Class frm匯入客戶來源

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "資料庫工具"
                If Emp.Permission("AudTool", Emp.enuPermissionType.enable_access) Then
                    Dim frm As New frm資料庫工具()
                    frm.ShowDialog(Me)
                Else
                    MessageBox.Show("你無使用此工具權限", "權限警告", MessageBoxButtons.OK)
                    Exit Sub
                End If
            Case "客戶來源清單維護"
                Dim frm As New frm新客來源清單維護
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    If Not bwInitLoad.IsBusy Then
                        bwInitLoad.RunWorkerAsync()
                    End If
                End If
            Case "關閉"
                Me.Close()
            Case "匯入客戶來源"
                Dim frm As New frm客戶來源表格匯入
                frm.Yr = dteInputDate.Year
                frm.Mon = dteInputDate.Month
                frm.SourceFrom = CType(cbxSourceFrom.DataSource, List(Of LookupString)).Where(Function(p) p.code <> "").ToList
                If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    btnLoad.PerformClick()
                End If
            Case "下載Excel格式檔"
                Dim bdata() As Byte = My.Resources.客戶來源表
                Dim fileName As String = "客戶來源匯入表.xlsx"
                Dim dlg As New SaveFileDialog
                dlg.DefaultExt = "xlsx"
                dlg.FileName = fileName
                If dlg.ShowDialog() = Windows.Forms.DialogResult.OK Then
                    Dim fs As New FileStream(dlg.FileName, FileMode.Create, FileAccess.Write)
                    fs.Write(bdata, 0, bdata.Count)
                    fs.Close()
                End If
        End Select
    End Sub
    Dim pb As New frmLoadingData

    Private Sub frm匯入客戶來源_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Dim svrDate = Factory.ServerDateTime
        dteInputDate.Year = svrDate.Year
        dteInputDate.Month = svrDate.Month

        If pb IsNot Nothing Then
            pb.Hide()
            pb.Dispose()
        End If
    End Sub

    Sub InitialLoad()
        Dim svrdate = Factory.ServerDateTime
        dteInputDate.Year = svrdate.Year
        dteInputDate.Month = svrdate.Month
        UltraToolbarsManager1.Tools("資料庫工具").SharedProps.Visible = False

        'If Emp.Permission("AudTool", Emp.enuPermissionType.enable_access, False, "", True) Then
        '    UltraToolbarsManager1.Tools("資料庫工具").SharedProps.Visible = True
        'Else
        '    UltraToolbarsManager1.Tools("資料庫工具").SharedProps.Visible = False
        'End If
    End Sub

    Private Sub frm匯入客戶來源_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialLoad()

        If Not bwInitLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwInitLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwInitLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwInitLoad.DoWork
        e.Result = CustFactory.instance.GetNewCustSourceFrom()
    End Sub

    Private Sub bwInitLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwInitLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            BackToInitLoad(e.Result)
                        End Sub)
        Else
            BackToInitLoad(e.Result)
        End If

    End Sub

    Sub BackToInitLoad(lst As List(Of NewCust_SourceFrom))
        pb.Hide()
        Dim lookupList As New List(Of LookupString)
        For Each item In lst
            lookupList.Add(New LookupString With {.code = item.SourceFrom, .descr = item.SourceFrom})
        Next
        lookupList.Insert(0, New LookupString With {.code = "", .descr = "全部"})
        cbxSourceFrom.DataSource = lookupList
        cbxSourceFrom.DisplayMember = "descr"
        cbxSourceFrom.ValueMember = "code"
        cbxSourceFrom.SelectedIndex = 0

        btnLoad.PerformClick()
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim params() As Object = e.Argument
        e.Result = CustFactory.instance.GetNewCustInput(params(0), params(1), params(2))

    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        If InvokeRequired Then
            BeginInvoke(Sub()
                            BacktoLoad(e.Result)
                        End Sub)
        Else
            BacktoLoad(e.Result)
        End If
    End Sub

    Sub BacktoLoad(lst As List(Of NewCust_SourceInput))
        pb.Hide()
        dsNewCust.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim gr = grdNewCust.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = lst(i)
            dr.Tag = lst(i)

            gr.Cells("InputDate").Value = lst(i).InputDate.Value.ToString("yyyy/MM/dd")
            gr.Cells("CustId").Value = lst(i).CustId
            gr.Cells("CustName").Value = lst(i).CustName
            gr.Cells("ConsultContent").Value = lst(i).ConsultContent
            gr.Cells("PhoneMobile").Value = lst(i).PhoneMobile
            gr.Cells("SourceFrom").Value = lst(i).SourceFrom
            gr.Update()
        Next
        lblTotalCount.Text = String.Format("共 {0} 筆記錄", lst.Count)

    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync(New Object() {dteInputDate.Year, dteInputDate.Month, cbxSourceFrom.Value})
        End If
    End Sub

    ReadOnly HasAudtoolPermission As Boolean = Emp.Permission("AudTool", Emp.enuPermissionType.enable_access, False, Nothing, True)
    Private Sub frm匯入客戶來源_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.T Then
            If HasAudtoolPermission Then
                UltraToolbarsManager1.Tools("資料庫工具").SharedProps.Visible = Not UltraToolbarsManager1.Tools("資料庫工具").SharedProps.Visible
            Else
                UltraToolbarsManager1.Tools("資料庫工具").SharedProps.Visible = False
            End If
        End If
    End Sub
End Class