Imports BeautyDAL
Imports BeautyBase.Factory
Imports System.Runtime.CompilerServices

Public Class AppPermissions
    Dim isLogin As Boolean = False
    Shared _instance As AppPermissions = Nothing

    Private _permissions As List(Of sys_app_permission)
    Public Property permissions() As List(Of sys_app_permission)
        Get
            Return _permissions
        End Get
        Set(ByVal value As List(Of sys_app_permission))
            _permissions = value
        End Set
    End Property


    Sub New()
        Dim db As New BeautyDAL.BeautyDCDataContext(ConnStr)
        Dim qry = From app In db.sys_app_permissions Select app
        permissions = qry.ToList()
    End Sub
    ''' <summary>
    ''' 取得目前使用者物件
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function instance() As AppPermissions
        If _instance Is Nothing Then
            _instance = New AppPermissions
        End If
        Return _instance
    End Function

    Function GetApp_Permission(ByVal app_id As String) As sys_app_permission
        Dim retVal As sys_app_permission
        retVal = permissions.Where(Function(p) p.app_id = app_id).FirstOrDefault
        Return retVal
    End Function

    ''' <summary>
    ''' 儲存目前修改狀況
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function SaveCurrentStats() As Boolean
        Dim db As New BeautyDAL.BeautyDCDataContext(ConnStr)
        Dim retVal As Boolean = False
        Dim app As sys_app_permission

        Dim app_id As String
        For Each item In permissions.Where(Function(p) p.RecordState = BaseBeauty.enuRecordState.Modified)
            'Dim qry = From p In db.sys_app_permissions Where p.app_id = item.app_id Select p
            app_id = item.app_id

            app = db.sys_app_permissions.Where(Function(p) p.app_id = app_id).FirstOrDefault

            If app IsNot Nothing Then
                app.priority_id = item.priority_id
                app.is_enabled = item.is_enabled
                item.RecordState = BaseBeauty.enuRecordState.None
            End If
        Next
        db.SubmitChanges()
    End Function

    ''' <summary>
    ''' 是否擁有使用該程式的權限
    ''' </summary>
    ''' <param name="app_id"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function HasPermission(ByVal app_id As String) As Boolean
        Dim app As sys_app_permission = GetApp_Permission(app_id)
        If Not app.is_enabled Then
            Return False
        ElseIf CurrentUser.instance.LoginInfo.priority_id <= app.priority_id Then
            Return True
        Else
            Return False
        End If
    End Function

    Function GetApplicationList() As List(Of sec_app)
        Using db As New BeautyDCDataContext(ConnStr)
            Return db.sec_apps.ToList()
        End Using
    End Function

    Function GetAppList() As List(Of software)
        Using db As New AppClassesDataContext(ConnStr)
            Return db.softwares.ToList()
        End Using
    End Function

    Function GetLayoutList() As List(Of menu_layout)
        Using db As New AppClassesDataContext(ConnStr)
            Return db.menu_layouts.ToListWithNoLock
        End Using
    End Function
End Class
