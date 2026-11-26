Imports BeautyBase
Imports BeautyDAL

Namespace Commission.Base
    Public Class BaseCalcFactory

        Public Overridable Function GetTest() As String
            Return "Localhost"
        End Function

        ''' <summary>
        ''' 取得現金獎金清單
        ''' </summary>
        ''' <param name="emp_id"></param>
        ''' <param name="yr"></param>
        ''' <param name="mn"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Overridable Function GetCashList(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_getComm_CashBonusResult)
            Return BeautyBase.CommFactory.GetCommCash(emp_id, yr, mn)
        End Function

        Overridable Function GetSummCashList(ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_getComm_SummCashResult)
            Return BeautyBase.CommFactory.GetCommSummCash(yr, mn)
        End Function

        ''' <summary>
        ''' 取得操作獎金清單
        ''' </summary>
        ''' <param name="emp_id"></param>
        ''' <param name="yr"></param>
        ''' <param name="mn"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Overridable Function GetOperateList(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer) As OperateBonusFactory
            Dim retVal As New OperateBonusFactory
            retVal = BeautyBase.CommFactory.GetCommOperate(emp_id, yr, mn)
            Return retVal
        End Function

        Overridable Function GetCriticalItemList(item_no As Integer, ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_getComm_CriticalItemsResult)
            Dim retVal As List(Of sp_getComm_CriticalItemsResult)
            retVal = BeautyBase.CommFactory.GetCommCriticalItems(item_no, emp_id, yr, mn)
            Return retVal
        End Function

        Overridable Function GetSummCriticalItemList(item_no As Integer, ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_getComm_SummCriticalItemsResult)
            Dim retVal As List(Of sp_getComm_SummCriticalItemsResult)
            retVal = BeautyBase.CommFactory.GetCommSummCriticalItems(item_no, yr, mn)
            Return retVal
        End Function

        Overridable Function GetSummSaleList(ByVal yr As Integer, ByVal mn As Integer, Optional byPass As Boolean = False) As List(Of sp_getComm_SummSaleResult)
            Dim retVal As List(Of sp_getComm_SummSaleResult)
            retVal = BeautyBase.CommFactory.GetCommSummSaleList(yr, mn, byPass)
            Return retVal
        End Function

        Overridable Function GetSummSaleWeightsList(ByVal yr As Integer, ByVal mn As Integer, Optional byPass As Boolean = False) As List(Of sp_getComm_SummSaleWResult)
            Dim retVal As List(Of sp_getComm_SummSaleWResult)
            retVal = BeautyBase.CommFactory.GetCommSummSaleWeightsList(yr, mn, byPass)
            Return retVal
        End Function

        Overridable Function GetClinicMembers() As List(Of comm_group_special_member)
            Dim retVal As List(Of comm_group_special_member)
            retVal = BeautyBase.CommFactory.GetClinicMembers
            Return retVal
        End Function

        Overridable Function GetTransferList(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_getComm_TransferBonus_v1Result)
            Return BeautyBase.CommFactory.GetCommTransfer(emp_id, yr, mn)
        End Function

        Overridable Function GetSummTransferAmountList(ByVal yr As Integer, ByVal mn As Integer) As List(Of comm_transfer_amount)
            Dim retVal As List(Of comm_transfer_amount)
            retVal = BeautyBase.CommFactory.GetCommSummTransferAmountList(yr, mn)
            Return retVal
        End Function

        Overridable Function GetSummTransferOrderList(ByVal yr As Integer, ByVal mn As Integer) As List(Of comm_transfer_order)
            Dim retVal As List(Of comm_transfer_order)
            retVal = BeautyBase.CommFactory.GetCommSummTransferOrderList(yr, mn)
            Return retVal
        End Function

        Overridable Function GetSummTransferMonth(ByVal yr As Integer, ByVal mn As Integer) As comm_transfer_month
            Dim retVal As comm_transfer_month
            retVal = BeautyBase.CommFactory.GetCommSummTransferMonth(yr, mn)
            Return retVal
        End Function


        Overridable Function GetSummTransferList(ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_getComm_SummTransferResult)
            Return BeautyBase.CommFactory.GetCommSummTransfer(yr, mn)
        End Function

        Overridable Function GetSaleList(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer, Optional bolTrial As Boolean = False) As List(Of sp_getComm_SaleBonus_v1Result)
            Return BeautyBase.CommFactory.GetCommSale_v1(emp_id, yr, mn, bolTrial)
        End Function

        Overridable Function GetSaleList_v2(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer, Optional bolTrial As Boolean = False) As List(Of sp_getComm_SaleBonus_v2Result)
            Return BeautyBase.CommFactory.GetCommSale_v2(emp_id, yr, mn, bolTrial)
        End Function

        Overridable Function GetOperationAdjustAmounts(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer) As List(Of comm_operation_adjust_amount)
            Return BeautyBase.CommFactory.GetOperationAdjustAmounts(emp_id, yr, mn)
        End Function

        Overridable Function GetAnesthesiaCost(ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_GetCommAnesthesiaCostResult)
            Return BeautyBase.CommFactory.GetAnesthesiaCost(yr, mn)
        End Function

        Overridable Function GetPractitionerServices(ByVal yr As Integer, ByVal mn As Integer) As List(Of sp_Stat_PractitionerServiceResult)
            Return BeautyBase.CommFactory.GetPractitionerServices(yr, mn)
        End Function
    End Class
End Namespace

