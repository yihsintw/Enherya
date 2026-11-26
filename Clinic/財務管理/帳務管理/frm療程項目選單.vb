Public Class frm療程項目選單
    Private _HealMasters As List(Of heal_master)
    Public Property HealMasters() As List(Of heal_master)
        Get
            Return _HealMasters
        End Get
        Set(ByVal value As List(Of heal_master))
            _HealMasters = value
        End Set
    End Property
    Private _HealItems As List(Of heal_item)
    Public Property HealItems() As List(Of heal_item)
        Get
            Return _HealItems
        End Get
        Set(ByVal value As List(Of heal_item))
            _HealItems = value
        End Set
    End Property

    Public Property HealItem As heal_item = Nothing
    Public Property HealMaster As heal_master = Nothing
    Public Property HasRecordLog As String = ""
    Public Property HealNo As String = ""
    Public Property HealItemNo As String = ""

    Public Property MasterName As String = ""
    Public Property ItemName As String = ""
    Public Property FullName As String = ""
    Private _heal_detail_no As String

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "新增"
                If cbxHealNo.SelectedItem Is Nothing Then
                    MessageBox.Show("必須選取療程類別", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If
                ReturnData()
        End Select
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub frm療程項目選單_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb = Nothing
        End If
        If bwLoad IsNot Nothing Then
            bwLoad.Dispose()
            bwLoad = Nothing
        End If
    End Sub

    Sub InitialLoad()
        cboRecordLog.SelectedIndex = 0
    End Sub
    Private Sub frmEventCombo_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialLoad()

        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbxHealNo_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealNo.SelectionChanged
        If cbxHealNo.SelectedIndex > -1 Then
            Dim heal_no = cbxHealNo.Value
            Dim lst = HealItems.Where(Function(p) p.heal_no = heal_no AndAlso Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList
            lst.Insert(0, New heal_item With {.heal_item_no = ""})
            cbxHealItemNo.SelectedIndex = -1
            cbxHealItemNo.DataSource = lst
            cbxHealItemNo.DisplayMember = "full_name"
            cbxHealItemNo.ValueMember = "heal_item_no"
            cbxHealItemNo.SelectedIndex = 0
        End If
    End Sub

    Private Sub cbxHealItemNo_SelectionChanged(sender As Object, e As EventArgs) Handles cbxHealItemNo.SelectionChanged
        If cbxHealItemNo.SelectedIndex > -1 Then
            Dim heal_item_no = cbxHealItemNo.Value
           
        End If
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        HealMasters = Treatment.instance.GetHealMasters
        HealItems = Treatment.instance.GetHealItems()
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()

                        If HealMasters IsNot Nothing Then
                            '需顯示活動套組項
                            Dim lst = HealMasters.Where(Function(p) Not (p.is_deleted.HasValue AndAlso p.is_deleted.Value)).ToList()
                            cbxHealNo.DataSource = lst
                            cbxHealNo.DisplayMember = "full_name"
                            cbxHealNo.ValueMember = "heal_no"
                            cbxHealNo.SelectedIndex = 0
                        End If
                    End Sub)
    End Sub

    Private Sub frm療程項目選單_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
            Case Keys.Enter
                If cbxHealNo.SelectedItem Is Nothing Then
                    MessageBox.Show("必須選取一個療程類別", "系統提示", MessageBoxButtons.OK)
                    Exit Sub
                End If

                ReturnData()
        End Select
    End Sub

    Sub ReturnData()
        HealMaster = cbxHealNo.SelectedItem.ListObject
        HealNo = HealMaster.heal_no
        MasterName = Trim(HealMaster.item_name & "")
        If cbxHealItemNo.SelectedIndex > 0 Then
            HealItem = cbxHealItemNo.SelectedItem.ListObject
            HealItemNo = HealItem.heal_item_no
            ItemName = Trim(HealItem.item_name & "")
        Else
            HealItem = Nothing
            HealItemNo = ""
            ItemName = ""
        End If
        HasRecordLog = cboRecordLog.Value & ""
        FullName = String.Format("{0}/{1}", MasterName, ItemName)
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class