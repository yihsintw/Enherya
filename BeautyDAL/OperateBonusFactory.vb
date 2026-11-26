Public Class OperateBonusFactory

    Private _nurseBonusList As List(Of sp_getComm_OperateNurseBonusResult)
    Public Property nurseBonusList() As List(Of sp_getComm_OperateNurseBonusResult)
        Get
            Return _nurseBonusList
        End Get
        Set(ByVal value As List(Of sp_getComm_OperateNurseBonusResult))
            _nurseBonusList = value
        End Set
    End Property

    Private _beautyBonusList As List(Of sp_getComm_OperateBeautyBonusResult)
    Public Property beautyBonusList() As List(Of sp_getComm_OperateBeautyBonusResult)
        Get
            Return _beautyBonusList
        End Get
        Set(ByVal value As List(Of sp_getComm_OperateBeautyBonusResult))
            _beautyBonusList = value
        End Set
    End Property

    Private _doctorBonusList As List(Of sp_getComm_OperateDoctorBonusResult)
    Public Property doctorBonusList() As List(Of sp_getComm_OperateDoctorBonusResult)
        Get
            Return _doctorBonusList
        End Get
        Set(ByVal value As List(Of sp_getComm_OperateDoctorBonusResult))
            _doctorBonusList = value
        End Set
    End Property

End Class
