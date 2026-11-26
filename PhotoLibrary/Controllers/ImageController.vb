Public Class ImageController
    Shared img_root_dir As String = ""
    Shared _Configs As List(Of img_config)
    Public Shared Property Configs() As List(Of img_config)
        Get
            Return _Configs
        End Get
        Set(ByVal value As List(Of img_config))
            _Configs = value
        End Set
    End Property

    Shared connstr As String = BeautyBase.Factory.ConnStr
    Shared _instance As ImageController = Nothing
    Public Shared ReadOnly Property instance() As ImageController
        Get
            If Configs Is Nothing Then
                RefreshConfigs()
            End If
            If _instance Is Nothing Then
                _instance = New ImageController
            End If
            Return _instance
        End Get
    End Property

    Shared Sub RefreshConfigs()
        Dim conn = BeautyBase.Factory.ConnStr
        Using db As New ImageDataClassesDataContext(connstr)
            Configs = db.img_configs.ToList
            Dim qry = Configs.Where(Function(p) p.conf_name = "img_root_dir").FirstOrDefault
            If qry IsNot Nothing Then
                img_root_dir = qry.conf_value
            Else
                Dim newConfig As New img_config
                newConfig.conf_name = "img_root_dir"
                newConfig.conf_value = ""
                db.img_configs.InsertOnSubmit(newConfig)
                db.SubmitChanges()
            End If
        End Using
    End Sub

    Function SearchUnindexFiles() As List(Of System.IO.FileInfo)
        Dim path = img_root_dir

    End Function
End Class
