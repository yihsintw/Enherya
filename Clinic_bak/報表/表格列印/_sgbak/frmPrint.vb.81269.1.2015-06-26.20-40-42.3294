Imports Infragistics.Win.UltraWinToolbars

Public Class frmPrint
    Enum enuReportType
        調貨單
    End Enum
    Public ReportType As enuReportType = enuReportType.調貨單
    Private Sub frmReportList_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Me.WindowState = FormWindowState.Normal
    End Sub

    Private _permList As List(Of report_permission)
    Public Property PermList() As List(Of report_permission)
        Get
            Return _permList
        End Get
        Set(ByVal value As List(Of report_permission))
            _permList = value
        End Set
    End Property

    Dim pb As New frmLoadingData
    Private Sub frmReportList_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadReport()
    End Sub

    Sub LoadReport(uc As UserControl)
        uc.Name = uc.GetType().Name
        uc.Dock = DockStyle.Fill
        TableLayoutPanel1.Controls.Clear()
        TableLayoutPanel1.Controls.Add(uc, 1, 0)
    End Sub

    Private Sub UltraToolbarsManager1_BeforeToolDropdown(sender As Object, e As BeforeToolDropdownEventArgs) Handles UltraToolbarsManager1.BeforeToolDropdown
        Dim emp_id As String = CurrentUser.instance.LoginInfo.emp_id
        Select Case e.Tool.Key
            Case "管理報表"
                If Not CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
                    For Each t As ButtonTool In GetButtonTools(e.Tool)
                        Dim KeyName = t.Key
                        t.SharedProps.Visible = PermList.Where(Function(p) p.emp_id = emp_id AndAlso p.key_name = KeyName).Any
                    Next
                End If
        End Select
    End Sub

    Public Param1 As Object = Nothing
    Private Sub LoadReport()
        Select Case ReportType
            Case enuReportType.調貨單
                Dim frm As New uc調貨單
                frm.SheetType = Param1
                LoadReport(frm)

        End Select
    End Sub

    Private Sub bwLoadPermission_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadPermission.DoWork
        PermList = RptFactory.instance.Get報表檢視權限
    End Sub

    Private Sub bwLoadPermission_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadPermission.RunWorkerCompleted
        BeginInvoke(Sub()
                        UltraToolbarsManager1.Tools("管理報表").SharedProps.Enabled = True
                        pb.Hide()
                    End Sub)
    End Sub

    Private Sub UltraToolbarsManager1_BeforeToolbarListDropdown(sender As Object, e As Infragistics.Win.UltraWinToolbars.BeforeToolbarListDropdownEventArgs) Handles UltraToolbarsManager1.BeforeToolbarListDropdown

    End Sub

    Function GetButtonTools(t As PopupMenuTool) As List(Of ButtonTool)
        Dim tools As New List(Of ButtonTool)
        For Each item In t.Tools
            If item.GetType() Is GetType(ButtonTool) Then
                tools.Add(item)
            ElseIf item.GetType() Is GetType(PopupMenuTool) Then
                tools.AddRange(GetButtonTools(item))
            End If
        Next
        Return tools
    End Function
End Class