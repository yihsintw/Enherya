Public Class frm收款分配明細

    Private _pkey_shared As guid
    Public Property pkey_shared() As Guid
        Get
            Return _pkey_shared
        End Get
        Set(ByVal value As Guid)
            _pkey_shared = value
        End Set
    End Property

    Sub New(pkey_shared As Guid)
        InitializeComponent()
        Me.pkey_shared = pkey_shared
    End Sub

    Private Sub frm收款分配明細_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If pb IsNot Nothing Then
            pb.Hide()
            pb = Nothing
        End If
        bwLoad = Nothing
    End Sub
    Private Sub frm收款分配明細_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitLoad()
    End Sub

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Sub InitLoad()
        If Not bwLoad.IsBusy Then
            pb.ShowLoadingBar()
            bwLoad.RunWorkerAsync()
        End If
    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub bwLoad_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoad.DoWork
        e.Result = OrderFactory.GetOrdSharedPaymentLogs(pkey_shared)
    End Sub

    Private Sub bwLoad_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoad.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim lst As List(Of ord_SharedPayment_Log) = e.Result
                        dsLog.Rows.Clear()
                        dsLog.Rows.SetCount(lst.Count)
                        For i As Integer = 0 To lst.Count - 1
                            Dim gr = grdResult.Rows(i)
                            Dim dr As UltraDataRow = gr.ListObject
                            gr.Tag = lst(i)
                            dr.Tag = lst(i)
                            With dr
                                Dim item_type As String = ""
                                Select Case lst(i).item_type
                                    Case "H"
                                        item_type = "療程"
                                    Case "P"
                                        item_type = "保耗"
                                End Select
                                .SetCellValue("item_type", item_type)
                                .SetCellValue("prod_no", lst(i).prod_no)
                                .SetCellValue("prod_name", lst(i).prod_name)
                                .SetCellValue("sharing_payment", lst(i).sharing_payment)
                                .SetCellValue("create_name", lst(i).create_name)
                                .SetCellValue("create_date", lst(i).create_date.ToString("yyyy/MM/dd"))

                            End With
                            gr.Update()

                        Next
                    End Sub)
    End Sub
End Class