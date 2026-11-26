Imports BeautyDAL

Public Class MenuFactory
    Shared Function instance() As MenuFactory
        Dim obj As New MenuFactory
        Return obj
    End Function

    Public Function GetCategories(Optional ByVal ID As Integer = Nothing) As List(Of MenuCategory)
        Dim retVal As List(Of MenuCategory) = Nothing
        Using db As New AppClassesDataContext(Factory.ConnStr)
            retVal = db.MenuCategories.Where(Function(p) ID = Nothing OrElse p.ID = ID).ToList
        End Using
        Return retVal
    End Function
End Class
