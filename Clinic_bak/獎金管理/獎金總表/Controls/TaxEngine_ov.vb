Public Class TaxEngine_ov
    Public Property ReportYear As Integer
    Public Property ReportMonth As Integer
    Public Property emp As CompanyGroupEmployee_ov
    Public Property IncomeTaxType As String
    Public Property IncomeTaxTypeDescription As String
    Public Property PremiumType As String = ""
    Public Property PremiumTypeDescription As String = ""
    Public Property CompanyID As Integer
    Public Property Salary As Integer
    Public Property Bonus As Integer
    Public Property IncomeTaxWithheldRatio As Double? = Nothing
    Public Property PremiumRatio As Double? = Nothing
    Public Property IncomeTax As Integer
    Public Property PremiumAmendment As Integer
    Public Property 所得稅計算說明 As String
    Public Property 所得稅公式說明 As String
    Public Property 補充保費計算說明 As String
    Public Property 補充保費公式說明 As String
    Public Property InsuranceAmount As Integer
    Public Property GroupAccumulation As New List(Of CompanyGroupAccumulation_ov)
    Public Property IncomeTaxTable As New List(Of Ent_IncomeTaxTable_ov)

    Enum enu所得稅類型
        FivePerc
        查表
        自設
        TenPerc
        不扣
    End Enum

    Public Property 所得稅類型 As enu所得稅類型

    Enum enu補充保費類型
        獎金4倍保額
        兼職薪資
        執行業務
        不扣
    End Enum

    Public Property 補充保費類型 As enu補充保費類型

    Sub New(yr As Integer, mon As Integer, em As CompanyGroupEmployee_ov)
        ReportYear = yr
        ReportMonth = mon
        emp = em
        CompanyID = emp.CompanyID
        IncomeTaxType = emp.IncomeTaxType & ""
        PremiumType = emp.PremiumType & ""

        IncomeTaxWithheldRatio = emp.IncomeTaxWithheldRatio
        PremiumRatio = emp.HealthInsuranceWithheldRatio

        Select Case IncomeTaxType
            Case "Type1"
                IncomeTaxTypeDescription = "第一類 (5%)"
                所得稅類型 = enu所得稅類型.FivePerc
            Case "Type2"
                IncomeTaxTypeDescription = "第二類 (查表)"
                所得稅類型 = enu所得稅類型.查表
            Case "Type3"
                IncomeTaxTypeDescription = "第三類 (自設)"
                所得稅類型 = enu所得稅類型.自設
            Case "Type4"
                IncomeTaxTypeDescription = "第四類 (10%)"
                所得稅類型 = enu所得稅類型.TenPerc
            Case Else
                IncomeTaxTypeDescription = "不扣 (未設定)"
                所得稅類型 = enu所得稅類型.不扣
        End Select
        Select Case PremiumType
            Case "Type1"
                PremiumTypeDescription = "第一類 (獎金>4倍保額)"
                補充保費類型 = enu補充保費類型.獎金4倍保額
            Case "Type2"
                PremiumTypeDescription = "第二類 (兼職薪資)"
                補充保費類型 = enu補充保費類型.兼職薪資
            Case "Type3"
                PremiumTypeDescription = "第三類 (執行業務)"
                補充保費類型 = enu補充保費類型.執行業務
            Case Else
                PremiumTypeDescription = "不扣 (未設定)"
                補充保費類型 = enu補充保費類型.不扣
        End Select
        If Not emp.Salary.HasValue Then
            emp.Salary = 0
        End If
        Salary = emp.Salary
        If Not emp.HealthcarePremium.HasValue Then
            emp.HealthcarePremium = 0
        End If
        InsuranceAmount = emp.HealthcarePremium
        Select Case 所得稅類型
            Case enu所得稅類型.FivePerc
                IncomeTaxWithheldRatio = 0.05
            Case enu所得稅類型.TenPerc
                IncomeTaxWithheldRatio = 0.1
        End Select
    End Sub

    Public Shared Function GetPremiumTypeDescription(PremiumType As String) As String
        Dim retVal As String = ""
        Select Case PremiumType
            Case "Type1"
                retVal = "第一類 (獎金>4倍保額)"
            Case "Type2"
                retVal = "第二類 (兼職薪資)"
            Case "Type3"
                retVal = "第三類 (執行業務)"
            Case Else
                retVal = "不扣 (未設定)"
        End Select
        Return retVal
    End Function

    ''' <summary>
    ''' 所得稅扣繳(5%)
    ''' </summary>
    Sub 所得稅_5Perc()
        IncomeTaxWithheldRatio = 0.05
        IncomeTax = (Bonus + Salary) * IncomeTaxWithheldRatio
        所得稅計算說明 = String.Format("({0} + {1}) x {2}", Bonus.ToString("#,##0"), Salary.ToString("#,##0"), IIf(IncomeTaxWithheldRatio.HasValue, IncomeTaxWithheldRatio.Value.ToString("0.#%"), ""))
        所得稅公式說明 = String.Format("[所有獎金 + 底薪] x 所得稅扣繳率", IIf(IncomeTaxWithheldRatio.HasValue, IncomeTaxWithheldRatio.Value.ToString("0.#%"), ""))
    End Sub

    ''' <summary>
    ''' 所得稅扣繳(10%)
    ''' </summary>
    Sub 所得稅_10Perc()
        IncomeTaxWithheldRatio = 0.1
        Dim minimumIncomeBax As Integer = 2000

        IncomeTax = Bonus * IncomeTaxWithheldRatio
        所得稅計算說明 = String.Format("{0} x {1}", Bonus.ToString("#,##0"), IIf(IncomeTaxWithheldRatio.HasValue, IncomeTaxWithheldRatio.Value.ToString("0.#%"), ""))
        所得稅公式說明 = "所有獎金 x 所得稅扣繳率"

        If IncomeTax < minimumIncomeBax Then
            IncomeTax = 0
            所得稅計算說明 &= String.Format(" (< {0})", minimumIncomeBax)
            '所得稅公式說明 &= String.Format(" (< {0})", minimumIncomeBax)
        End If
    End Sub

    Public Property DependentNumber As Integer = 0
    Sub 所得稅_查表()
        Dim salary As Integer = 0
        If emp IsNot Nothing Then
            If Not Not emp.Salary.HasValue Then
                emp.Salary = 0
            End If
            salary = emp.Salary
        End If
        Dim monthlyIncome As Integer = Bonus + salary
        Dim tax = IncomeTaxTable.Where(Function(p) monthlyIncome >= p.IncomeBottom AndAlso monthlyIncome <= p.IncomeTop).FirstOrDefault
        If tax IsNot Nothing Then
            Select Case DependentNumber
                Case 0
                    IncomeTax = tax.Dependent0
                Case 1
                    IncomeTax = tax.Dependent1
                Case 2
                    IncomeTax = tax.Dependent2
                Case 3
                    IncomeTax = tax.Dependent3
                Case 4
                    IncomeTax = tax.Dependent4
                Case 5
                    IncomeTax = tax.Dependent5
                Case 6
                    IncomeTax = tax.Dependent6
                Case 7
                    IncomeTax = tax.Dependent7
                Case 8
                    IncomeTax = tax.Dependent8
                Case 9
                    IncomeTax = tax.Dependent9
                Case 10
                    IncomeTax = tax.Dependent10
                Case 11
                    IncomeTax = tax.Dependent11
            End Select

            所得稅計算說明 = String.Format("薪資所得({2}) 介於({0} ~ {1})", tax.IncomeBottom, tax.IncomeTop, monthlyIncome)
        Else
            所得稅計算說明 = "薪資所得未落在在所得稅扣繳額表內"
        End If
        所得稅公式說明 = "所得稅(查表)"
        IncomeTaxWithheldRatio = Nothing
    End Sub

    ''' <summary>
    ''' 所有獎金 x 設定扣綟稅率
    ''' </summary>
    Sub 所得稅_自設()
        If Not IncomeTaxWithheldRatio.HasValue Then
            IncomeTaxWithheldRatio = 0
        End If
        IncomeTax = Bonus * IncomeTaxWithheldRatio
        所得稅計算說明 = String.Format("{0} x {1}", Bonus.ToString("#,##0"), IIf(IncomeTaxWithheldRatio.HasValue, IncomeTaxWithheldRatio.Value.ToString("0.#%"), ""))
        所得稅公式說明 = "所有獎金 x 設定扣繳稅率"
    End Sub

    Sub 所得稅_不扣()
        IncomeTax = 0
        所得稅計算說明 = "所得稅(不扣)"
        所得稅公式說明 = "所得稅(不扣)"
    End Sub


    Public Property EmpAccumulation As New List(Of CompanyGroupAccumulation_ov)
    Public Property CompName As String

    Sub 補充保費_獎金4倍保額()
        Dim insuranceX4 As Integer = InsuranceAmount * 4
        Dim accumulatedAmount As Integer = 0
        Dim currentMonth As New Date(ReportYear, ReportMonth, 1)
        Dim lst = GroupAccumulation.Where(Function(p) p.EmpID = emp.EmpID AndAlso New Date(p.ReportYear, p.ReportMonth, 1) < currentMonth).ToList
        EmpAccumulation = New List(Of CompanyGroupAccumulation_ov)
        For Each item In lst
            If Not item.Balance.HasValue Then
                item.Balance = 0
            End If
            If Not item.Salary.HasValue Then
                item.Salary = 0
            End If
            If Not item.InsuranceAmount.HasValue Then
                item.InsuranceAmount = 0
            End If
        Next
        Dim previousAccumulation As Integer = lst.Where(Function(p) p.PremiumType = PremiumType).Sum(Function(p) IIf(p.Balance + p.Salary - p.InsuranceAmount > 0, p.Balance + p.Salary - p.InsuranceAmount, 0))
        Dim currentAmount As Integer = IIf(Bonus + Salary - InsuranceAmount > 0, Bonus + Salary - InsuranceAmount, 0)
        If currentAmount < 0 Then
            currentAmount = 0
        End If
        For Each item In lst.OrderBy(Function(p) New Date(p.ReportYear, p.ReportMonth, 1))
            EmpAccumulation.Add(item)
        Next
        EmpAccumulation.Add(New CompanyGroupAccumulation_ov With {.ReportYear = ReportYear,
                            .ReportMonth = ReportMonth,
                            .EmpID = emp.EmpID,
                            .CompanyName = CompName,
                            .Balance = Bonus,
                            .Salary = Salary,
                            .InsuranceAmount = InsuranceAmount,
                            .PremiumType = PremiumType})

        accumulatedAmount = previousAccumulation + currentAmount

        If previousAccumulation >= insuranceX4 Then
            PremiumAmendment = currentAmount * PremiumRatio
            補充保費計算說明 = String.Format("補充保費 = {0:#,##0}, 薪獎:{1:#,##0} x {2:0%}",
                                     PremiumAmendment,
                                     currentAmount,
                                     PremiumRatio.Value)
        Else
            If accumulatedAmount > insuranceX4 Then
                PremiumAmendment = (accumulatedAmount - insuranceX4) * PremiumRatio
                補充保費計算說明 = String.Format("補充保費 = {0:#,##0}, (累積金額:{1:#,##0} - 4倍保費:{2:#,##0}) x {3:0%}",
                                         PremiumAmendment,
                                         accumulatedAmount,
                                         insuranceX4,
                                         PremiumRatio.Value)
            Else
                PremiumAmendment = 0
                補充保費計算說明 = String.Format("補充保費 = 0, 累計金額:{0:#,##0} < 4倍投保金額:{1:#,##0}",
                                         accumulatedAmount,
                                         insuranceX4)
            End If
        End If

        補充保費公式說明 = "(獎金 + 底薪 - 投保金額)累計 > 4倍投保金額 x 補充保費扣繳率"
    End Sub

    Sub 補充保費_兼職薪資()
        Dim minimumBonus As Integer = 23000

        If Bonus >= minimumBonus Then
            PremiumAmendment = Bonus * PremiumRatio

            補充保費計算說明 = String.Format("{0} x {1}", Bonus.ToString("#,##0"), PremiumRatio.Value.ToString("0.##%"))
            補充保費公式說明 = "獎金 x 補充保費扣繳率"
        Else
            PremiumAmendment = 0

            補充保費計算說明 = String.Format("{0} < {1}", Bonus.ToString("#,##0"), minimumBonus.ToString("#,##0"))
            補充保費公式說明 = String.Format("獎金 < {0}", minimumBonus.ToString("#,##0"))
        End If
    End Sub

    Sub 補充保費_執行業務()
        Dim minimumBonus As Integer = 20000
        If Bonus >= minimumBonus Then
            PremiumAmendment = Bonus * PremiumRatio

            補充保費計算說明 = String.Format("{0} x {1}", Bonus.ToString("#,##0"), PremiumRatio.Value.ToString("0.##%"))
            補充保費公式說明 = "獎金 x 補充保費扣繳率"
        Else
            PremiumAmendment = 0

            補充保費計算說明 = String.Format("{0} < {1}", Bonus.ToString("#,##0"), minimumBonus.ToString("#,##0"))
            補充保費公式說明 = String.Format("獎金 < {0}", minimumBonus.ToString("#,##0"))
        End If
    End Sub

    Sub 補充保費_不扣()
        PremiumAmendment = 0
        補充保費計算說明 = "補充保費(不扣)"
        補充保費公式說明 = "補充保費(不扣)"
    End Sub

    Public Sub CalculateTax(balance As Integer)
        Bonus = balance
        '計算所得稅
        Select Case 所得稅類型
            Case enu所得稅類型.FivePerc
                所得稅_5Perc()
            Case enu所得稅類型.查表
                '查表
                所得稅_查表()
            Case enu所得稅類型.自設
                所得稅_自設()
            Case enu所得稅類型.TenPerc
                所得稅_10Perc()
            Case enu所得稅類型.不扣
                所得稅_不扣()
            Case Else
                If Not IncomeTaxWithheldRatio.HasValue Then
                    IncomeTaxWithheldRatio = 0
                End If
        End Select


        '計算補充保費
        Dim retVal As Integer = 0
        Select Case 補充保費類型
            Case enu補充保費類型.獎金4倍保額
                補充保費_獎金4倍保額()
            Case enu補充保費類型.兼職薪資
                補充保費_兼職薪資()
            Case enu補充保費類型.執行業務
                補充保費_執行業務()
            Case enu補充保費類型.不扣
                補充保費_不扣()
            Case Else
                If Not PremiumRatio.HasValue Then
                    PremiumRatio = 0
                End If
        End Select

    End Sub

End Class
