Imports System.ComponentModel
Public Class BaseBeauty
    'Implements INotifyPropertyChanged

    Enum enuRecordState
        None
        Modified
        Deleted
        Inserted
    End Enum


    Private _record_state As enuRecordState = enuRecordState.None
    Public Property RecordState() As enuRecordState
        Get
            Return _record_state
        End Get
        Set(ByVal value As enuRecordState)
            _record_state = value
        End Set
    End Property


    'Public Event PropertyChanged(ByVal sender As Object, ByVal e As System.ComponentModel.PropertyChangedEventArgs) Implements System.ComponentModel.INotifyPropertyChanged.PropertyChanged
End Class
