Imports System.Text
Imports Clinic13
Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass()> Public Class EnheryaTest1

    Sub InitLoad()
        RbdmsConfig.Config.MyConfig = My.Settings
        My.Settings.AppConn = RbdmsConfig.Config.GetItems(My.Settings.StoreLoc)

        Login()
    End Sub

    Sub Login()
        Dim userName As String = "liny", password As String = "Pass12345"
        BeautyBase.CurrentUser.instance.Login(userName, password)
    End Sub

    ''' <summary>
    ''' 測試肖像權查詢
    ''' </summary>
    <TestMethod()> Public Sub Test肖像權查詢()
        InitLoad()

        Dim frm As New frmPortraitRightBrowser()
        frm.ShowDialog()

    End Sub

    '<TestMethod()>
    Sub OpenTestForm()
        Console.WriteLine("Test")
    End Sub

    ''' <summary>
    ''' 測試手術確認單
    ''' </summary>
    '<TestMethod()>
    Public Sub Test手術確認單()
        InitLoad()

        Dim frm As New frm手術確認單建立()
        frm.ShowDialog()

    End Sub

    ''' <summary>
    ''' 測試手術執行查詢報表
    ''' </summary>
    Public Sub Test手術執行查詢報表()
        InitLoad()

        Dim uc As New uc手術執行查詢()
        Dim frm As New frmReportList()
        frm.LoadReport("手術執行查詢", uc)
        frm.ShowDialog()
    End Sub

    <TestMethod()> Public Sub Test照片系統()
        InitLoad()

        Dim frm = New PhotoMain
        frm.ShowDialog()
    End Sub
End Class