Imports System.ComponentModel

Partial Public Class img_unindex_db
    Inherits BaseBeauty
    Private _full_name As String
    Public ReadOnly Property NewProperty() As String
        Get
            If Not directory_path.EndsWith("\") Then
                directory_path &= "\"
                _full_name = String.Format("{0}{1}", directory_path, file_name)
                Return _full_name
            End If
            Return _full_name
        End Get
    End Property
End Class

Partial Public Class v_img_toc
    Implements INotifyPropertyChanged

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged


    Public ReadOnly Property full_name() As String
        Get
            If Not directory_path.EndsWith("\") Then
                directory_path &= "\"
            End If
            Return String.Format("{0}{1}", directory_path, file_name)
        End Get

    End Property
    Private _Tag As Object
    Public Property Tag() As Object
        Get
            Return _Tag
        End Get
        Set(ByVal value As Object)
            _Tag = value
        End Set
    End Property
End Class

Partial Class img_toc

    Private _doc_name As String
    Public Property doc_name() As String
        Get
            Return _doc_name
        End Get
        Set(ByVal value As String)
            If (_doc_name & "").Equals(value & "") = False Then
                Me._doc_name = value
                Me.SendPropertyChanged("doc_name")
            End If
        End Set
    End Property

    Private _doc_descr As String
    Public Property doc_descr() As String
        Get
            Return _doc_descr
        End Get
        Set(ByVal value As String)
            If (_doc_descr & "").Equals(value & "") = False Then
                Me._doc_descr = value
                Me.SendPropertyChanged("doc_descr")
            End If
        End Set
    End Property
    Private _cust_id As String
    Public Property cust_id() As String
        Get
            Return _cust_id
        End Get
        Set(ByVal value As String)
            If (_cust_id & "").Equals(value & "") = False Then
                _cust_id = value
                Me.SendPropertyChanged("cust_id")
            End If

        End Set
    End Property
    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            If (_cust_name & "").Equals(value & "") = False Then
                _cust_name = value
                Me.SendPropertyChanged("cust_name")
            End If
        End Set
    End Property
    Private _cust_birthday As Date?
    '<Global.System.Data.Linq.Mapping.ColumnAttribute()> _
    Public Property cust_birthday() As Date?
        Get
            Return _cust_birthday
        End Get
        Set(ByVal value As Date?)
            If (Me._cust_birthday.Equals(value) = False) Then
                _cust_birthday = value
                Me.SendPropertyChanged("cust_birthday")
            End If

        End Set
    End Property
    Private _doctor As String
    Public Property doctor() As String
        Get
            Return _doctor
        End Get
        Set(ByVal value As String)
            If (_doctor & "").Equals(value & "") = False Then
                _doctor = value
                Me.SendPropertyChanged("doctor")
            End If

        End Set
    End Property
    Private _doctor_id As String
    Public Property doctor_id() As String
        Get
            Return _doctor_id
        End Get
        Set(ByVal value As String)
            If (_doctor_id & "").Equals(value & "") = False Then
                _doctor_id = value
                Me.SendPropertyChanged("doctor_id")
            End If

        End Set
    End Property

    Private _period As String
    Public Property period() As String
        Get
            Return _period
        End Get
        Set(ByVal value As String)
            If (_period & "").Equals(value & "") = False Then
                _period = value
                Me.SendPropertyChanged("period")
            End If

        End Set
    End Property
    

    Private _image_content As System.Drawing.Image
    Public Property image_content() As System.Drawing.Image
        Get
            Return _image_content
        End Get
        Set(ByVal value As System.Drawing.Image)
            _image_content = value
        End Set
    End Property

End Class

