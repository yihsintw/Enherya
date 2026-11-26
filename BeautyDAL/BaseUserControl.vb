Imports System.Windows.Forms

Public Class BaseUserControl
    Inherits UserControl

    Public Enum enuPermissionType
        Full
        Limited
    End Enum

    Public Overridable Function GetDatePicker() As BaseUserControl
        Return New BaseUserControl ' Object
    End Function
    Public Property OpenFullPermission As Boolean = False
    Public Overridable Sub SetPermissionType(permType As enuPermissionType, Optional allowNull As Boolean = False)

    End Sub
End Class
