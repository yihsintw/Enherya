Public Class ucTransfer_v0
    Private _transferList As List(Of BeautyDAL.sp_getComm_TransferBonusResult)
    Public Property transferList() As List(Of BeautyDAL.sp_getComm_TransferBonusResult)
        Get
            Return _transferList
        End Get
        Set(ByVal value As List(Of BeautyDAL.sp_getComm_TransferBonusResult))
            _transferList = value
        End Set
    End Property

    Public Sub LoadData()
        Dim lst = (From t In transferList Select t.order_num, t.payment_date, t.cust_name).Distinct.ToList()
        Dim intTotalCount As Integer = lst.Count
        UltraDataSource1.Rows.Clear()
        UltraDataSource1.Rows.SetCount(intTotalCount)
        Dim strOrderNum As String, dtePaymentDate As Date

        Dim idx As Integer = 0
        For Each item In lst
            strOrderNum = item.order_num
            dtePaymentDate = item.payment_date
            Dim lstSumm = (From t In transferList Where t.order_num = strOrderNum AndAlso t.payment_date = dtePaymentDate Select t).ToList()
            Dim real_receiving As Integer, perc As Double, bonus As Integer
            real_receiving = lstSumm.Select(Function(p) p.real_receiving).ToList().Sum()
            perc = lstSumm.Select(Function(p) p.perc).ToList().Average
            bonus = lstSumm.Select(Function(p) p.ind_shared).ToList().Sum()

            Dim dr = grdResult.Rows(idx)
            dr.Tag = item
            dr.Cells("payment_date").Value = item.payment_date
            dr.Cells("order_num").Value = item.order_num
            dr.Cells("cust_name").Value = item.cust_name
            dr.Cells("real_receiving").Value = real_receiving
            dr.Cells("perc").Value = perc
            dr.Cells("ind_shared").Value = bonus
            dr.Cells("tsf_count").Value = 0 'item.tsf_count

            dr.Update()

            UltraDataSource1.Rows(idx).GetChildRows("detail").SetCount(lstSumm.Count)
            For j As Integer = 0 To lstSumm.Count - 1
                Try
                    dr.ChildBands("detail").Rows(j).Cells("prod_no").Value = lstSumm(j).prod_no
                    dr.ChildBands("detail").Rows(j).Cells("prod_name").Value = lstSumm(j).prod_name
                    dr.ChildBands("detail").Rows(j).Cells("real_receiving").Value = lstSumm(j).real_receiving
                    dr.ChildBands("detail").Rows(j).Cells("perc").Value = lstSumm(j).perc
                    dr.ChildBands("detail").Rows(j).Cells("ind_shared").Value = lstSumm(j).ind_shared

                    dr.ChildBands("detail").Rows(j).Update()
                Catch ex As Exception

                End Try
            Next

            idx += 1
        Next
        grdResult.DisplayLayout.SortedBands(0).Columns(0).SortIndicator = SortIndicator.Ascending

        'For i As Integer = 0 To transferList.Count - 1
        '    Dim dr = grdResult.Rows(i)
        '    dr.Tag = transferList(i)
        '    'dr.Cells("payment_date").Value = transferList(i).payment_date

        'Next
    End Sub

    Private Sub ucCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
