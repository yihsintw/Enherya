Imports BeautyBase.Factory
Imports BeautyDAL
Imports System.ComponentModel

Public Class LogFactory
    Enum enuAction
        INSERT
        UPDATE
        DELETE
    End Enum

    Shared WithEvents bwOrderUpdate As New BackgroundWorker

    Public Shared Sub LogOrderShadowTableAsync(order_num As String, action As enuAction, app_name As String)
        If Not bwOrderUpdate.IsBusy Then
            bwOrderUpdate.RunWorkerAsync(New Object() {order_num, action, app_name})
        End If
    End Sub

    Public Shared Sub LogPaymentShadowTable(order_num As String)
        Try
            Dim svrdate = Factory.ServerDateTime
            Dim dcs As DataColumnCollection = Nothing
            Using db As New BeautyDCDataContext(ConnStr)
                'ord010_payments
                Dim payments = db.ord010_payments.Where(Function(p) p.order_num = order_num).ToList
                dcs = GetDataColumns(ConnStr, "ord010_payment")
                For Each item In payments
                    Dim shaItem = CloneProperties(Of sha_ord010_payment)(dcs, item)
                    If shaItem IsNot Nothing Then
                        shaItem.action = enuAction.UPDATE.ToString
                        shaItem.action_date = svrdate
                        shaItem.action_id = CurrentUser.instance.LoginInfo.emp_id
                        shaItem.akey = Guid.NewGuid
                        shaItem.app_name = "訂單收款"

                        db.sha_ord010_payments.InsertOnSubmit(shaItem)
                        db.SubmitChanges()
                    End If
                Next
            End Using
        Catch ex As Exception

        End Try
    End Sub

    ''' <summary>
    ''' 記錄訂單審核前狀態
    ''' </summary>
    ''' <param name="order_num"></param>
    ''' <remarks></remarks>
    Public Shared Sub LogOrderAuditShadowTable(order_num As String)
        Try
            Dim svrdate = Factory.ServerDateTime
            Dim dcs As DataColumnCollection = Nothing
            Using db As New BeautyDCDataContext(ConnStr)
                Dim ordObj = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault
                dcs = GetDataColumns(ConnStr, "ord010")
                If ordObj IsNot Nothing Then
                    Dim shaItem = CloneProperties(Of sha_ord010)(dcs, ordObj)
                    If shaItem IsNot Nothing Then
                        shaItem.action = enuAction.UPDATE.ToString
                        shaItem.action_date = svrdate
                        shaItem.action_id = CurrentUser.instance.LoginInfo.emp_id
                        shaItem.akey = Guid.NewGuid
                        shaItem.app_name = "訂單審核"

                        db.sha_ord010s.InsertOnSubmit(shaItem)
                        db.SubmitChanges()
                    End If
                End If
            End Using
        Catch ex As Exception

        End Try
    End Sub

    Public Shared Sub LogOrderShadowTable(order_num As String, action As enuAction, app_name As String)
        Try
            Dim svrDate = ServerDateTime()
            Dim dcs As DataColumnCollection = Nothing
            Using db As New BeautyDCDataContext(ConnStr)
                'Ord010
                Dim ord010Instance = db.ord010s.Where(Function(p) p.order_num = order_num).FirstOrDefault()
                If ord010Instance IsNot Nothing Then
                    dcs = GetDataColumns(ConnStr, "ord010")
                    Dim shaOrd010 = CloneProperties(Of sha_ord010)(dcs, ord010Instance)
                    If shaOrd010 IsNot Nothing Then
                        shaOrd010.action = action.ToString()
                        shaOrd010.action_date = svrDate
                        shaOrd010.action_id = CurrentUser.instance.LoginInfo.emp_id
                        shaOrd010.akey = Guid.NewGuid
                        shaOrd010.app_name = app_name

                        db.sha_ord010s.InsertOnSubmit(shaOrd010)
                        db.SubmitChanges()
                    End If
                End If

                Dim ord_pkey = ord010Instance.pkey
                'ord010_items
                Dim item010s = db.ord010_items.Where(Function(p) p.ord_pkey = ord_pkey).ToList
                dcs = GetDataColumns(ConnStr, "ord010_items")
                For Each item In item010s
                    Dim shaItem = CloneProperties(Of sha_ord010_item)(dcs, item)
                    If shaItem IsNot Nothing Then
                        shaItem.action = action.ToString()
                        shaItem.action_date = svrDate
                        shaItem.action_id = CurrentUser.instance.LoginInfo.emp_id
                        shaItem.akey = Guid.NewGuid
                        shaItem.app_name = app_name

                        db.sha_ord010_items.InsertOnSubmit(shaItem)
                        db.SubmitChanges()
                    End If
                Next

                'ord020_items
                Dim item020s = db.ord020_items.Where(Function(p) p.orderP_num = order_num).ToList
                dcs = GetDataColumns(ConnStr, "ord020_items")
                For Each item In item020s
                    Dim shaItem = CloneProperties(Of sha_ord020_item)(dcs, item)
                    If shaItem IsNot Nothing Then
                        shaItem.action = action.ToString()
                        shaItem.action_date = svrDate
                        shaItem.action_id = CurrentUser.instance.LoginInfo.emp_id
                        shaItem.akey = Guid.NewGuid
                        shaItem.app_name = app_name

                        db.sha_ord020_items.InsertOnSubmit(shaItem)
                        db.SubmitChanges()
                    End If
                Next

                'ord010_payments
                Dim payments = db.ord010_payments.Where(Function(p) p.order_num = order_num).ToList
                dcs = GetDataColumns(ConnStr, "ord010_payment")
                For Each item In payments
                    Dim shaItem = CloneProperties(Of sha_ord010_payment)(dcs, item)
                    If shaItem IsNot Nothing Then
                        shaItem.action = action.ToString()
                        shaItem.action_date = svrDate
                        shaItem.action_id = CurrentUser.instance.LoginInfo.emp_id
                        shaItem.akey = Guid.NewGuid
                        shaItem.app_name = app_name

                        db.sha_ord010_payments.InsertOnSubmit(shaItem)
                        db.SubmitChanges()
                    End If
                Next
            End Using
        Catch ex As Exception

        End Try
    End Sub

    Private Shared Sub bwOrderUpdate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwOrderUpdate.DoWork
        Dim order_num As String = e.Argument(0)
        Dim action As enuAction = e.Argument(1)
        Dim app_name As String = e.Argument(2)
        LogOrderShadowTable(order_num, action, app_name)
    End Sub
End Class
