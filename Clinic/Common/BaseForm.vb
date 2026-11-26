Public Class BaseForm
    Private _currentFormMode As BeautyBase.Factory.enuFormMode = BeautyBase.Factory.enuFormMode.Display
    Public Property CurrentFormMode() As BeautyBase.Factory.enuFormMode
        Get
            Return _currentFormMode
        End Get
        Set(ByVal value As BeautyBase.Factory.enuFormMode)
            _currentFormMode = value
        End Set
    End Property
End Class