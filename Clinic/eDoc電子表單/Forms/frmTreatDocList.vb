Imports System.ComponentModel

Public Class frmTreatDocList
    Public Property EDoc As ElecDoc
    Public Property LinkItems As New List(Of TreatDocLink)

    'Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "取消"
                Me.DialogResult = DialogResult.Cancel
            Case "更新"
                If Not bwUpdate.IsBusy Then
                    pb.ShowLoadingBar()
                    bwUpdate.RunWorkerAsync()
                End If
        End Select
    End Sub

    Private Sub frmHealDetailLinkList_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
        End Select
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork

        LoadTreatDoc()
    End Sub

    Private Sub frmHealDetailLinkList_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitLoad()
    End Sub
    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        LoadGrid()
                        pb.Hide()
                    End Sub)
    End Sub

    'Sub LoadGrid()
    '    dsLinkItems.Rows.Clear()
    '    dsLinkItems.Rows.SetCount(LinkItems.Count)

    '    For i As Integer = 0 To LinkItems.Count - 1
    '        Dim dc As TreatDocLink = LinkItems(i)
    '        Dim gr As UltraGridRow = grdLinkItems.Rows(i)
    '        Dim dr As UltraDataRow = gr.ListObject
    '        gr.Tag = dc
    '        dr.Tag = dc

    '        dr.SetCellValue("HealDetailNo", dc.heal_detail_no)
    '        dr.SetCellValue("ItemName", dc.full_name)
    '    Next
    '    grdLinkItems.DisplayLayout.Bands(0).Columns("HealDetailNo").SortIndicator = SortIndicator.Ascending
    '    grdLinkItems.Update()


    'End Sub

    Public Property TreatDocViewModelList As New List(Of TreatDocMaintainViewModel)
    Sub LoadTreatDoc()
        'MasterList = Treatment.instance.GetHealMasters
        'ItemList = Treatment.instance.GetHealItems

        'PartList = Treatment.instance.GetHealParts(False)
        'For Each item In PartList
        '    Dim partNo = item.heal_part_no
        '    item.item_name = String.Format("[{1}]{0}", item.item_name, partNo)
        'Next

        'TreatDocLinkList = eDocFactory.instance.GetTreatDocLinkList()
        'FormDocList = eDocFactory.instance.GetFormDocList()

        DetailList = Treatment.instance.GetHealDetails
        For Each item In DetailList
            Dim healDetailNo As String = item.heal_detail_no
            Dim arr = healDetailNo.Split("-")
            Dim detailNo = arr(arr.Count - 1)
            item.detail_name = String.Format("[{1}]{0}", item.detail_name, detailNo)

            Dim vm As New TreatDocMaintainViewModel
            With vm
                .heal_detail_no = item.heal_detail_no
                .MasterName = item.master_name

                .ItemName = item.item_name
                .DetailName = item.detail_name
                .FullName = item.full_name
                .IsChecked = False

                .MasterNo = item.heal_no
                .ItemNo = item.heal_item_no
                .PartNo = item.heal_part_no
                .DetailNo = item.heal_detail_no
                'Dim partItem = PartList.FirstOrDefault(Function(p) p.heal_part_no = item.heal_part_no)
                'If partItem IsNot Nothing Then
                '    .PartName = partItem.item_name
                'End If
                'Dim docCount = TreatDocLinkList.Where(Function(p) p.heal_detail_no = healDetailNo).Count
                '.DocCount = docCount
            End With
            TreatDocViewModelList.Add(vm)
        Next
    End Sub

    Sub LoadGrid()
        Dim lst = TreatDocViewModelList.OrderBy(Function(p) p.heal_detail_no).ToList()
        For Each item In lst
            item.IsChecked = LinkItems.Any(Function(f) f.heal_detail_no = item.heal_detail_no)
            'item.IsChecked = False
        Next

        dsTreatDoc.Rows.Clear()
        dsTreatDoc.Rows.SetCount(lst.Count)
        For i As Integer = 0 To lst.Count - 1
            Dim dc As TreatDocMaintainViewModel = lst(i)
            Dim gr = grdElecDoc.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject

            gr.Tag = dc
            dr.Tag = dc
            With dc
                dr.SetCellValue("IsChecked", dc.IsChecked)
                dr.SetCellValue("heal_detail_no", dc.heal_detail_no)

                dr.SetCellValue("MasterName", dc.MasterName)
                dr.SetCellValue("ItemName", dc.ItemName)
                dr.SetCellValue("PartName", dc.PartName)
                dr.SetCellValue("DetailName", dc.DetailName)
                dr.SetCellValue("FullName", dc.FullName)
                'dr.SetCellValue("DocCount", dc.DocCount)

                gr.Update()
            End With
        Next
        'grdElecDoc.DisplayLayout.Bands(0).Columns("heal_detail_no").SortIndicator = SortIndicator.Ascending
        grdElecDoc.Update()
        grdElecDoc.Rows(0).Selected = True

        Me.Text = String.Format("療程清單(已勾選 {0} 療程)", grdElecDoc.Rows.Where(Function(p) CType(p.Tag, TreatDocMaintainViewModel).IsChecked = True).Count)
        pb.Hide()
    End Sub

    Private Sub grdElecDoc_AfterCellUpdate(sender As Object, e As CellEventArgs) Handles grdElecDoc.AfterCellUpdate
        Dim dc As TreatDocMaintainViewModel = e.Cell.Row.Tag
        Select Case e.Cell.Column.Key
            Case "IsChecked"
                dc.IsChecked = e.Cell.Value
                Me.Text = String.Format("療程清單(已勾選 {0} 療程)", TreatDocViewModelList.Where(Function(p) p.IsChecked = True).Count)
        End Select
    End Sub

    Private Sub grdElecDoc_CellChange(sender As Object, e As CellEventArgs) Handles grdElecDoc.CellChange
        grdElecDoc.PerformAction(UltraGridAction.ExitEditMode)
    End Sub

    Private Sub bwUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwUpdate.DoWork
        Dim lst = TreatDocViewModelList.Where(Function(p) p.IsChecked = True).ToList()
        Dim treatDocLinks As New List(Of TreatDocLink)
        For Each item In lst
            Dim ins As New TreatDocLink
            treatDocLinks.Add(ins)
            With ins
                .Pkey = Guid.NewGuid
                .PkeyDoc = EDoc.PKey
                .heal_detail_no = item.heal_detail_no
                .SortItem = 100
                .FormNum = EDoc.FormNum ' item.FormNum
                .FormName = EDoc.FileDescription '.FormName
                .FormType = EDoc.FileType '.FormType
            End With
        Next

        Dim rs = eDocFactory.instance.UpdateTreatDocLinkByPkeyDoc(EDoc.PKey, treatDocLinks)
        e.Result = rs
    End Sub

    Private Sub bwUpdate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpdate.RunWorkerCompleted
        BeginInvoke(Sub()
                        Dim rs As ReturnStatus = e.Result
                        pb.Hide()

                        If rs.IsSuccess Then

                            Me.DialogResult = DialogResult.OK
                        Else
                            MessageBox.Show(rs.message, "更新錯誤", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class