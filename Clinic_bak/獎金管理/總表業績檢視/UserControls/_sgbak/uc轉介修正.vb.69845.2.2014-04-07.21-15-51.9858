Public Class uc轉介修正
    Private _Yr As Integer
    Public Property Yr() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property Mon() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property

    Private _TransferAmountList As List(Of comm_transfer_amount)
    Public Property TransferAmountList() As List(Of comm_transfer_amount)
        Get
            Return _TransferAmountList
        End Get
        Set(ByVal value As List(Of comm_transfer_amount))
            _TransferAmountList = value
        End Set
    End Property


    Public Sub LoadData()
        Dim totalObj = TransferAmountList.Where(Function(p) p.comm_type = "總獎金").FirstOrDefault
        If totalObj Is Nothing Then
            totalObj = New comm_transfer_amount
        End If

        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("amount", GetType(Integer)))
        ReportFactory.業績獎金總表.dt轉介修正 = dt

        Dim dtDetail As New DataTable
        dtDetail.Columns.Add(New DataColumn("emp_name", GetType(String)))
        dtDetail.Columns.Add(New DataColumn("amount", GetType(Integer)))
        ReportFactory.業績獎金總表.dt轉介修正個人 = dtDetail

        txtSummTotalTransfer.DataBindings.Clear()
        txtSummTotalTransfer.DataBindings.Add("Text", totalObj, "amount", True, DataSourceUpdateMode.OnPropertyChanged, 0)

        Dim dtr As DataRow = dt.Rows.Add
        dtr("amount") = totalObj.amount

        Dim Transfers = TransferAmountList.Where(Function(p) p.comm_type = "個人獎金").ToList
        dsSummTransfer.Rows.Clear()
        dsSummTransfer.Rows.SetCount(Transfers.Count)
        For i As Integer = 0 To Transfers.Count - 1
            Dim gr = grdSummTransfer.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = Transfers(i)
            dr.Tag = Transfers(i)
            dr.SetCellValue("emp_name", Transfers(i).emp_name)
            dr.SetCellValue("amount", Transfers(i).amount)
            gr.Update()

            dtr = dtDetail.Rows.Add
            dtr("emp_name") = Transfers(i).emp_name
            dtr("amount") = Transfers(i).amount
        Next
        grdSummTransfer.DisplayLayout.Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
    End Sub
End Class
