Imports System.ComponentModel

Public Class frmFilterNameInput
    Enum enuFormMode
        AddNew
        Modify
    End Enum

    Private _FormMode As enuFormMode
    Public Property FormMode() As enuFormMode
        Get
            Return _FormMode
        End Get
        Set(ByVal value As enuFormMode)
            _FormMode = value
        End Set
    End Property

    Private _FilterName As OrderFilter_Name
    Public Property FilterName() As OrderFilter_Name
        Get
            Return _FilterName
        End Get
        Set(ByVal value As OrderFilter_Name)
            _FilterName = value
        End Set
    End Property

    Sub New(frmMode As enuFormMode, sender As OrderFilter_Name)
        InitializeComponent()
        FormMode = frmMode
        FilterName = sender
        AddHandler FilterName.PropertyChanged, AddressOf OnPropertyChanged
    End Sub


    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "Cancel"
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
            Case "Update"
                If Not bwUpdate.IsBusy Then
                    Select Case FormMode
                        Case enuFormMode.AddNew
                            pb.ShowLoadingBar("儲存中...")
                        Case enuFormMode.Modify
                            pb.ShowLoadingBar("儲存中...")
                    End Select

                    Dim server_date = DateTime.Now
                    FilterName.UpdateDate = server_date
                    FilterName.UpdateUser = CurrentUser.instance.LoginInfo.emp_name

                    bwUpdate.RunWorkerAsync()
                End If
                
        End Select
        
    End Sub

    Dim IsDataDirty As Boolean = False

    Sub OnPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        IsDataDirty = True
        Select Case FormMode
            Case enuFormMode.Modify
                CType(sender, OrderFilter_Name).UpdateDate = DateTime.Now
                CType(sender, OrderFilter_Name).UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                CType(sender, OrderFilter_Name).RecordState = BaseBeauty.enuRecordState.Modified

        End Select
        UltraToolbarsManager1.Tools("Update").SharedProps.Enabled = True
    End Sub

    Private Sub frmFilterNameInput_Load(sender As Object, e As EventArgs) Handles Me.Load
        Select Case FormMode
            Case enuFormMode.AddNew
                If FilterName Is Nothing Then
                    FilterName = New OrderFilter_Name
                    FilterName.RecordState = BaseBeauty.enuRecordState.Inserted
                    FilterName.FilterNameID = Guid.NewGuid
                    Dim server_date = DateTime.Now
                    FilterName.CreateDate = server_date
                    FilterName.CreateUser = CurrentUser.instance.LoginInfo.emp_name
                    FilterName.UpdateDate = server_date
                    FilterName.UpdateUser = CurrentUser.instance.LoginInfo.emp_name
                End If

                UltraToolbarsManager1.Tools("Update").SharedProps.Caption = "新增並關閉"
            Case enuFormMode.Modify
                UltraToolbarsManager1.Tools("Update").SharedProps.Caption = "變更並關閉"
        End Select
        UltraToolbarsManager1.Tools("Update").SharedProps.Enabled = False
        BindingProperties()
    End Sub
    Sub BindingProperties()
        txtFilterName.DataBindings.Add("Text", FilterName, "FilterName", True, DataSourceUpdateMode.OnPropertyChanged)
        txtFilterDescription.DataBindings.Add("Text", FilterName, "FilterDescription", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Private Sub frmFilterNameInput_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = Windows.Forms.DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim rs = OrderFilterFactory.instance.UpdateFilterName(FilterName)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            FilterName.RecordState = BaseBeauty.enuRecordState.None
                            Factory.ShowBalloonTip(LangTo("變更成功"))
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, LangTo("變更失敗"), MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class