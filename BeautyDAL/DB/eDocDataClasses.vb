Partial Public Class PortraitRightProcedureType
    Inherits BaseBeauty
End Class

Partial Public Class eDocDataClassesDataContext
End Class

Partial Public Class MedEdu
    Inherits BaseBeauty
End Class

Partial Public Class MedEdu_Form
    Inherits BaseBeauty
End Class

Partial Public Class TreatDocLink
    Inherits BaseBeauty

    Public Property full_name As String
End Class

Partial Public Class ElecDoc
    Inherits BaseBeauty

End Class

Public Class TreatDocMaintainViewModel
    Public Property heal_detail_no As String
    Public Property IsChecked As Boolean = False
    Public Property MasterName As String
    Public Property ItemName As String
    Public Property PartName As String
    Public Property DetailName As String
    Public Property FullName As String
    Public Property DocCount As Integer

    Public Property MasterNo As String
    Public Property ItemNo As String
    Public Property PartNo As String
    Public Property DetailNo As String
End Class

