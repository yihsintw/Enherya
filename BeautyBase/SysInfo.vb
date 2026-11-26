Public Class SysInfo
    Enum enuStoreLocation
        Taipei
        Tainan
        Kaohsiung
        Localhost
        Timei
        Oversea
    End Enum

    Public Shared EmailFromAddress_sys As String = "enherya.service@enherya.com"
    Public Shared EmailFromName_sys As String = "元和雅問題回報系統"

    Private Shared _commpany_name As String = "元和雅 [Enherya]"
    Public Shared ReadOnly Property company_name() As String
        Get
            Return String.Format("{0} [{1}]", _commpany_name, BranchName)
        End Get
    End Property

    Public Shared Function ProductName() As String
        Return My.Application.Info.ProductName
    End Function

    Private Shared _compInfo As BeautyDAL.company
    Public Shared Property CompanyInfo() As BeautyDAL.company
        Get
            If _compInfo Is Nothing Then
                _compInfo = Factory.GetCompanyProfile()
            End If
            Return _compInfo
        End Get
        Set(ByVal value As BeautyDAL.company)
            _compInfo = value
        End Set
    End Property


    Public Shared ReadOnly Property StoreLocation() As enuStoreLocation
        Get
            Dim connStr As String = RbdmsConfig.Config.GetItems("AppConn").ToString
            Dim storedId As Integer = 0
            If CompanyInfo Is Nothing Then
                CompanyInfo = Factory.GetCompanyProfile
            End If
            If CompanyInfo IsNot Nothing Then
                storedId = CompanyInfo.store_id
                Select Case storedId
                    Case 1
                        Return enuStoreLocation.Taipei
                    Case 2
                        Return enuStoreLocation.Kaohsiung
                    Case 3
                        Return enuStoreLocation.Tainan
                    Case 101
                        Return enuStoreLocation.Timei
                    Case 4
                        Return enuStoreLocation.Oversea
                    Case Else
                        Return enuStoreLocation.Localhost
                End Select
            End If
        End Get
    End Property

    Public Shared ReadOnly Property BranchName() As String
        Get
            If CompanyInfo Is Nothing Then
                Dim ConnStr As String = RbdmsConfig.Config.GetItems("AppConn").ToString
                Using db As New BeautyDAL.BeautyDCDataContext(ConnStr)
                    CompanyInfo = db.companies.FirstOrDefault
                End Using
            End If
            Return CompanyInfo.store_name
        End Get
    End Property

    Public Shared ReadOnly Property BranchFullName() As String
        Get
            If CompanyInfo Is Nothing Then
                Dim ConnStr As String = RbdmsConfig.Config.GetItems("AppConn").ToString
                Using db As New BeautyDAL.BeautyDCDataContext(ConnStr)
                    CompanyInfo = db.companies.FirstOrDefault
                End Using
            End If
            Return CompanyInfo.branch_name
        End Get
    End Property

    Private Shared _ApplicationVersion As String
    Public Shared Property ApplicationVersion() As String
        Get
            Return _ApplicationVersion
        End Get
        Set(ByVal value As String)
            _ApplicationVersion = value
        End Set
    End Property

End Class
