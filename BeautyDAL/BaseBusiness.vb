Public Enum enuRecordState
    None
    Inserted
    Modified
    Deleted
End Enum

Public Class BaseBusiness

    Private _record_state As enuRecordState
    Public Property record_state() As enuRecordState
        Get
            Return _record_state
        End Get
        Set(ByVal value As enuRecordState)
            _record_state = value
        End Set
    End Property
End Class