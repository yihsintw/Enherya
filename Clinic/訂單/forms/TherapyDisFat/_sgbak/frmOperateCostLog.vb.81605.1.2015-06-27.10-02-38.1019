Imports BeautyBase
Imports BeautyDAL
Imports System.ComponentModel

Public Class frmOperateCostLog
    Private _pkey_disfat As Guid
    Public Property pkey_disfat() As Guid
        Get
            Return _pkey_disfat
        End Get
        Set(ByVal value As Guid)
            _pkey_disfat = value
        End Set
    End Property

    Private _operateCostList As List(Of therapy_disfat_cost)
    Public Property operateCostList() As List(Of therapy_disfat_cost)
        Get
            Return _operateCostList
        End Get
        Set(ByVal value As List(Of therapy_disfat_cost))
            _operateCostList = value
        End Set
    End Property

    Private Sub UltraToolbarsManager1_ToolClick(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "mnuClose"
                Me.Close()
            Case "mnuSave"
                grdList.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

                Dim rs = Treatment.instance.Update操作耗材成本數量(pkey_disfat, operateCostList)
                If rs.IsSuccess Then
                    Factory.ShowBalloonTip("更新成功")
                    Me.Close()
                Else
                    Factory.ShowBalloonTip(rs.message, "更新失敗")
                End If
        End Select
    End Sub

    Private Sub frmOperateCostSetting_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()
        operateCostList = Treatment.instance.GetOperateCostProdItems(pkey_disfat)
        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = False

        dsList.Rows.SetCount(operateCostList.Count)
        For i As Integer = 0 To operateCostList.Count - 1
            Dim gr = grdList.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = operateCostList(i)
            dr.Tag = operateCostList(i)

            With operateCostList(i)
                gr.Cells("prod_sub_cat").Value = .prod_sub_cat
                gr.Cells("prod_no").Value = .prod_no
                gr.Cells("prod_name").Value = .prod_name
                gr.Cells("qty").Value = .qty
                gr.Cells("comment").Value = .comment
            End With
            gr.Update()
        Next
        grdList.DisplayLayout.Bands(0).SortedColumns.Add("prod_sub_cat", True, True)

        grdList.Rows.ExpandAll(False)


        For Each item In operateCostList
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnPropertyChanged
        Next

    End Sub

    Sub OnPropertyChanged(ByVal sender As Object, ByVal e As System.ComponentModel.PropertyChangedEventArgs)
        Select Case e.PropertyName
            Case "operate_cost"

        End Select
        CType(sender, therapy_disfat_cost).record_state = enuRecordState.Modified
    End Sub

    Private Sub grdList_AfterCellUpdate(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.AfterCellUpdate
        Select Case e.Cell.Column.Key
            Case "qty"
                CType(e.Cell.Row.Tag, therapy_disfat_cost).qty = e.Cell.Value
            Case "comment"
                CType(e.Cell.Row.Tag, therapy_disfat_cost).comment = e.Cell.Value
        End Select
    End Sub

    Private Sub grdList_CellChange(ByVal sender As Object, ByVal e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles grdList.CellChange
        Select Case e.Cell.Column.Key
            Case "operate_cost"
                ' CType(e.Cell.Row.Tag, prod010).operate_cost = e.Cell.Value
        End Select

        UltraToolbarsManager1.Tools("mnuSave").SharedProps.Enabled = True
    End Sub

    Private Sub grdList_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles grdList.InitializeLayout

    End Sub

    Public Sub New(pkey_disfat As Guid)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.pkey_disfat = pkey_disfat
    End Sub
End Class