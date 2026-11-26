Imports System.ComponentModel

Public Class ucServicePlan

    Public Property HealMasters As List(Of heal_master)
    Public Property HealItems As List(Of heal_item)

    Public Property MinCustomerCount As Integer = 8
    Public Property WksAfterToday As Integer = 1
    Public Property MonsBeforeToday As Integer = 1

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs)
        Select Case e.Tool.Key
            Case "ViewPlan"

            Case "AddPlan"

            Case "CheckIn"

        End Select
    End Sub

    Private Sub ucServicePlan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'ucMenu.Anchor = AnchorStyles.Left AndAlso AnchorStyles.Right AndAlso AnchorStyles.Top AndAlso AnchorStyles.Bottom


        pnlTool.Visible = False
        InitialLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitialLoad()
        If Not bwLoadTreatment.IsBusy Then
            bwLoadTreatment.RunWorkerAsync()
        End If
    End Sub


    'Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Public Property EmpObj As empp010
    Public Sub btnEmpSelect_Click(sender As Object, e As EventArgs) Handles btnEmpSelect.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition(Selectors.EmployeeSelectWithPosition.enuSelectMode.SingleSelect)
        frm.positionList = New String() {"諮詢師", "醫美師"}.ToList()
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim lst = frm.returnRows
            EmpObj = lst(0)
            txtEmpName.Text = EmpObj.emp_name
            txtEmpName.Tag = EmpObj
            pnlTool.Visible = True

            pnlContent.Controls.Clear()
            If Not bwLoadServicePlans.IsBusy Then
                pb.ShowLoadingBar()
                bwLoadServicePlans.RunWorkerAsync()
            End If
        End If
    End Sub

    Private Sub btnViewPlan_Click(sender As Object, e As EventArgs) Handles btnViewPlan.Click
        Dim ucView As New ucViewServicePlan With {.Dock = DockStyle.Fill, .EmpObj = EmpObj, .MinCustomerCount = MinCustomerCount, .MonsBeforeToday = MonsBeforeToday, .WksAfterToday = WksAfterToday}
        ucView.ServicePlanList = ServicePlanList
        ucView.EmpObj = EmpObj

        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ucView)
    End Sub

    Private Sub btnAddPlan_Click(sender As Object, e As EventArgs) Handles btnAddPlan.Click
        Dim ucAdd As New ucAddServicePlan With {.Dock = DockStyle.Fill, .EmpObj = EmpObj, .MinCustomerCount = MinCustomerCount, .MonsBeforeToday = MonsBeforeToday, .WksAfterToday = WksAfterToday}
        ucAdd.HealMasters = HealMasters
        ucAdd.HealItems = HealItems
        ucAdd.ServicePlanList = ServicePlanList
        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ucAdd)
    End Sub

    Private Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
        Dim ucCheckIn As New ucCheckInServicePlan With {.Dock = DockStyle.Fill, .EmpObj = EmpObj, .MinCustomerCount = MinCustomerCount, .MonsBeforeToday = MonsBeforeToday, .WksAfterToday = WksAfterToday}
        ucCheckIn.ServicePlanList = ServicePlanList
        ucCheckIn.EmpObj = EmpObj

        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ucCheckIn)
    End Sub


    Private Sub bwLoadTreatment_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadTreatment.DoWork
        HealMasters = Treatment.instance.GetHealMasters()
        HealItems = Treatment.instance.GetHealItems()
        Dim config = Factory.GetSysConfig("MIN_CUST_COUNT")
        If config IsNot Nothing Then
            MinCustomerCount = config.intVal
        Else
            MinCustomerCount = 8
        End If

        config = Factory.GetSysConfig("MON_BEF_TODAY")
        If config IsNot Nothing Then
            MonsBeforeToday = config.intVal
        Else
            MonsBeforeToday = 1
        End If

        config = Factory.GetSysConfig("WK_AFT_TODAY")
        If config IsNot Nothing Then
            WksAfterToday = config.intVal
        Else
            WksAfterToday = 1
        End If
    End Sub

    Private Sub bwLoadTreatment_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadTreatment.RunWorkerCompleted

    End Sub



    Public Property ServicePlanList As List(Of CustomerServicePlan)
    Private Sub bwLoadServicePlans_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadServicePlans.DoWork
        Dim empID = EmpObj.emp_id
        ServicePlanList = CustFactory.instance.GetCustomerServicePlans(empID, Nothing, Nothing)
    End Sub

    Private Sub bwLoadServicePlans_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadServicePlans.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                    End Sub)
    End Sub
End Class
