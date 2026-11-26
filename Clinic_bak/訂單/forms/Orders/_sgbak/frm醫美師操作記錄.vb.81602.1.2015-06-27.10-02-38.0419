Imports Infragistics.Win.UltraWinEditors
Imports System.ComponentModel

Public Class frm醫美師操作記錄
    Private _CheckList As List(Of UltraCheckEditor) = New List(Of UltraCheckEditor)
    Public Property CheckList() As List(Of UltraCheckEditor)
        Get
            Return _CheckList
        End Get
        Set(ByVal value As List(Of UltraCheckEditor))
            _CheckList = value
        End Set
    End Property

    Private _pkey_log As Guid
    Public Property pkey_log() As Guid
        Get
            Return _pkey_log
        End Get
        Set(ByVal value As Guid)
            _pkey_log = value
        End Set
    End Property

    Private _TherapyBodyPartList As List(Of therapy_body_part)
    Public Property TherapyBodyPartList() As List(Of therapy_body_part)
        Get
            Return _TherapyBodyPartList
        End Get
        Set(ByVal value As List(Of therapy_body_part))
            _TherapyBodyPartList = value
        End Set
    End Property

    Private _BodyLog As List(Of therapy_body_log)
    Public Property BodyLogs() As List(Of therapy_body_log)
        Get
            Return _BodyLog
        End Get
        Set(ByVal value As List(Of therapy_body_log))
            _BodyLog = value
        End Set
    End Property

    Private Sub frm醫美師操作記錄_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        TherapyBodyPartList = Treatment.treatObject.Get醫美師操作記錄定義()
        Dim lst As List(Of therapy_body_part)
        For Each item In TherapyBodyPartList
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        Next
        BodyLogs = Treatment.treatObject.Get醫美師操作記錄(pkey_log)
        'BS
        Dim treat_group As String = ""
        treat_group = "BS"
        Dim BSlst = TherapyBodyPartList.Where(Function(p) p.treat_group = treat_group).OrderBy(Function(p) p.order_item)
        Dim rowpnl As New FlowLayoutPanel
        rowpnl.FlowDirection = FlowDirection.LeftToRight
        rowpnl.Dock = DockStyle.Fill
        pnlBS.Controls.Add(rowpnl)
        For i As Integer = 0 To BSlst.Count - 1
            Dim idxI As Integer = i
            Dim item = BSlst(i)
            Dim chk As New UltraCheckEditor
            chk.Appearance.FontData.SizeInPoints = 11
            CheckList.Add(chk)
            chk.DataBindings.Add("Checked", BSlst(i), "IsChecked", True, DataSourceUpdateMode.OnPropertyChanged)
            AddHandler chk.AfterCheckStateChanged, AddressOf Check_AfterCheckStateChanged
            chk.Name = String.Format("{0}-{1}", item.treat_group, item.treat_part)
            chk.Text = String.Format("{0} [{1}]", item.treat_part, item.operate_count)
            chk.Tag = item
            If BodyLogs.Where(Function(p) p.treat_type = "BS" AndAlso p.treat_part = BSlst(idxI).treat_part).Any Then
                BSlst(i).IsChecked = True
            End If
            rowpnl.Controls.Add(chk)
        Next
        'L
        treat_group = "L"
        lst = TherapyBodyPartList.Where(Function(p) p.treat_group = treat_group).OrderBy(Function(p) p.order_item).ToList
        rowpnl = New FlowLayoutPanel
        rowpnl.FlowDirection = FlowDirection.LeftToRight
        rowpnl.Dock = DockStyle.Fill
        pnlL.Controls.Add(rowpnl)
        For i As Integer = 0 To lst.Count - 1
            Dim log = lst(i)
            Dim chk As New UltraCheckEditor
            chk.Appearance.FontData.SizeInPoints = 11
            CheckList.Add(chk)
            chk.DataBindings.Add("Checked", log, "IsChecked", True, DataSourceUpdateMode.OnPropertyChanged)
            AddHandler chk.AfterCheckStateChanged, AddressOf Check_AfterCheckStateChanged
            chk.Name = String.Format("{0}-{1}", log.treat_group, log.treat_part)
            chk.Text = String.Format("{0} [{1}]", log.treat_part, log.operate_count)
            chk.Tag = log
            If BodyLogs.Where(Function(p) p.treat_type = treat_group AndAlso p.treat_part = log.treat_part).Any Then
                log.IsChecked = True
            End If
            rowpnl.Controls.Add(chk)
        Next
        'N
        treat_group = "N"
        lst = TherapyBodyPartList.Where(Function(p) p.treat_group = treat_group).OrderBy(Function(p) p.order_item).ToList
        rowpnl = New FlowLayoutPanel
        rowpnl.FlowDirection = FlowDirection.LeftToRight
        rowpnl.Dock = DockStyle.Fill
        pnlN.Controls.Add(rowpnl)
        For i As Integer = 0 To lst.Count - 1
            Dim log = lst(i)
            Dim chk As New UltraCheckEditor
            chk.Appearance.FontData.SizeInPoints = 11
            CheckList.Add(chk)
            chk.DataBindings.Add("Checked", log, "IsChecked", True, DataSourceUpdateMode.OnPropertyChanged)
            AddHandler chk.AfterCheckStateChanged, AddressOf Check_AfterCheckStateChanged
            chk.Name = String.Format("{0}-{1}", log.treat_group, log.treat_part)
            chk.Text = String.Format("{0} [{1}]", log.treat_part, log.operate_count)
            chk.Tag = log
            If BodyLogs.Where(Function(p) p.treat_type = treat_group AndAlso p.treat_part = log.treat_part).Any Then
                log.IsChecked = True
            End If
            rowpnl.Controls.Add(chk)
        Next
        'I
        treat_group = "I"
        lst = TherapyBodyPartList.Where(Function(p) p.treat_group = treat_group).OrderBy(Function(p) p.order_item).ToList
        rowpnl = New FlowLayoutPanel
        rowpnl.FlowDirection = FlowDirection.LeftToRight
        rowpnl.Dock = DockStyle.Fill
        pnlI.Controls.Add(rowpnl)
        For i As Integer = 0 To lst.Count - 1
            Dim log = lst(i)
            Dim chk As New UltraCheckEditor
            chk.Appearance.FontData.SizeInPoints = 11
            CheckList.Add(chk)
            chk.DataBindings.Add("Checked", log, "IsChecked", True, DataSourceUpdateMode.OnPropertyChanged)
            AddHandler chk.AfterCheckStateChanged, AddressOf Check_AfterCheckStateChanged
            chk.Name = String.Format("{0}-{1}", log.treat_group, log.treat_part)
            chk.Text = String.Format("{0} [{1}]", log.treat_part, log.operate_count)
            chk.Tag = log
            If BodyLogs.Where(Function(p) p.treat_type = treat_group AndAlso p.treat_part = log.treat_part).Any Then
                log.IsChecked = True
            End If
            rowpnl.Controls.Add(chk)
        Next
        'HR
        treat_group = "HR"
        Dim HRlst = TherapyBodyPartList.Where(Function(p) p.treat_group = treat_group).OrderBy(Function(p) p.order_item).ToList
        rowpnl = New FlowLayoutPanel
        rowpnl.FlowDirection = FlowDirection.LeftToRight
        rowpnl.Dock = DockStyle.Fill
        pnlHR.Controls.Add(rowpnl)
        For i As Integer = 0 To HRlst.Count - 1
            Dim log = HRlst(i)
            Dim chk As New UltraCheckEditor
            chk.Appearance.FontData.SizeInPoints = 11
            CheckList.Add(chk)
            chk.DataBindings.Add("Checked", log, "IsChecked", True, DataSourceUpdateMode.OnPropertyChanged)
            AddHandler chk.AfterCheckStateChanged, AddressOf Check_AfterCheckStateChanged
            chk.Name = String.Format("{0}-{1}", log.treat_group, log.treat_part)
            chk.Text = String.Format("{0} [{1}]", log.treat_part, log.operate_count)
            chk.Tag = log
            If BodyLogs.Where(Function(p) p.treat_type = treat_group AndAlso p.treat_part = log.treat_part).Any Then
                log.IsChecked = True
            End If
            rowpnl.Controls.Add(chk)
        Next
    End Sub

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        Select Case e.PropertyName
            Case "IsChecked"

        End Select
    End Sub

    Sub Check_AfterCheckStateChanged(sender As Object, e As EventArgs)
        Me.Update()
        Dim CheckedCount As Integer = CheckList.Where(Function(p) p.Checked = True).ToList.Count
        UltraToolbarsManager1.Tools("itemcount").SharedProps.Caption = String.Format("勾選數量: {0}", CheckedCount)
    End Sub

    Public Sub New(pkey_log As Guid)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.pkey_log = pkey_log
    End Sub

    Private Sub frm醫美師操作記錄_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint

    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
            Case "儲存並關閉"
                Dim lst As List(Of therapy_body_part) = CheckList.Where(Function(p) p.Checked = True).Select(Function(p) CType(p.Tag, therapy_body_part)).ToList
                Dim rs = Treatment.treatObject.Update醫美師操作記錄(pkey_log, lst)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("醫美師操作記錄更新成功")
                    Me.DialogResult = Windows.Forms.DialogResult.OK
                Else
                    Factory.ShowBalloonTip(rs.message, "醫美師操作記錄更新失敗")
                End If

        End Select
    End Sub

    Function GetCheckedItemsCount() As Integer
        Return CheckList.Where(Function(p) p.Checked = True).ToList.Count
    End Function
End Class