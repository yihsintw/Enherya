Namespace Commission.Base
    Public Class CalcTool
        Public Shared Function LoadEmpComm(ByVal emp_id As String, ByVal yr As Integer, ByVal mn As Integer, bolTrial As Boolean) As PersonalCommission
            Return New PersonalCommission(emp_id, yr, mn, bolTrial)
        End Function
        Public Shared Function LoadComm(ByVal yr As Integer, ByVal mn As Integer, Optional byPass As Boolean = False) As PersonalCommission
            Return New PersonalCommission(yr, mn, byPass)
        End Function
    End Class
End Namespace