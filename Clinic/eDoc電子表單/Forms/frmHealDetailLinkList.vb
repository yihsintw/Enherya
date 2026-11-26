Imports System.ComponentModel

Public Class frmHealDetailLinkList
    Public Property EDoc As ElecDoc
    Public Property LinkItems As New List(Of TreatDocLink)

    Public Event OnUpdateCompleted()

    Dim pb As frmLoadingData = My.Forms.frmLoadingData

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
            Case "修改"
                Dim frm As New frmTreatDocList
                frm.LinkItems = LinkItems
                frm.EDoc = EDoc
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    RaiseEvent OnUpdateCompleted()
                    InitLoad()
                End If
        End Select
    End Sub

    Private Sub frmHealDetailLinkList_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Escape
                Me.Close()
        End Select
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        Dim pkeyDoc = EDoc.PKey
        LinkItems = eDocFactory.instance.GetLinkedItemsByPkeyDoc(pkeyDoc)
    End Sub

    Private Sub frmHealDetailLinkList_Load(sender As Object, e As EventArgs) Handles Me.Load
        lblFormNum.Text = EDoc.FormNum
        lblFormName.Text = EDoc.FileDescription

        InitLoad()
    End Sub
    'Dim pb As frmLoadingData = My.Forms.frmLoadingData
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

    Sub LoadGrid()
        dsLinkItems.Rows.Clear()
        dsLinkItems.Rows.SetCount(LinkItems.Count)

        For i As Integer = 0 To LinkItems.Count - 1
            Dim dc As TreatDocLink = LinkItems(i)
            Dim gr As UltraGridRow = grdLinkItems.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = dc
            dr.Tag = dc

            dr.SetCellValue("HealDetailNo", dc.heal_detail_no)
            dr.SetCellValue("ItemName", dc.full_name)
        Next
        grdLinkItems.DisplayLayout.Bands(0).Columns("HealDetailNo").SortIndicator = SortIndicator.Ascending

        grdLinkItems.ActiveRow = Nothing

        grdLinkItems.Update()
    End Sub
End Class