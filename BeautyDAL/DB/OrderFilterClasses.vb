Partial Class v_order_payment
    Private _HasSpecialItem As Boolean
    Public Property HasSpecialItem() As Boolean
        Get
            Return _HasSpecialItem
        End Get
        Set(ByVal value As Boolean)
            _HasSpecialItem = value
        End Set
    End Property

    Private _HasSheetClaim As Boolean
    Public Property HasSheetClaim() As Boolean
        Get
            Return _HasSheetClaim
        End Get
        Set(ByVal value As Boolean)
            _HasSheetClaim = value
        End Set
    End Property

    Private _HasReceiptClaim As Boolean
    Public Property HasReceiptClaim() As Boolean
        Get
            Return _HasReceiptClaim
        End Get
        Set(ByVal value As Boolean)
            _HasReceiptClaim = value
        End Set
    End Property

    Private _comment As String
    Public Property comment() As String
        Get
            Return _comment
        End Get
        Set(ByVal value As String)
            _comment = value
        End Set
    End Property

End Class

Partial Class OrderFilter_Cust_CustID
    Inherits BaseBeauty
    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property
End Class

Partial Class OrderFilter_Cust_HealItem
    Inherits BaseBeauty
    Private _master_name As String
    Public Property master_name() As String
        Get
            Return _master_name
        End Get
        Set(ByVal value As String)
            _master_name = value
        End Set
    End Property

    Private _item_name As String
    Public Property item_name() As String
        Get
            Return _item_name
        End Get
        Set(ByVal value As String)
            _item_name = value
        End Set
    End Property
    Private _full_name As String
    Public Property full_name() As String
        Get
            Return _full_name
        End Get
        Set(ByVal value As String)
            _full_name = value
        End Set
    End Property
End Class

Partial Class OrderFilter_Cust_PaymentType
    Private _IsChecked As Boolean = False
    Public Property IsChecked() As Boolean
        Get
            Return _IsChecked
        End Get
        Set(ByVal value As Boolean)
            _IsChecked = value
        End Set
    End Property
    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
End Class

Partial Class OrderFilter_PaymentType

End Class

Partial Class OrderFilter_Cust_Receipt
    Inherits BaseBeauty
    Private _IsChecked As Boolean = False
    Public Property IsChecked() As Boolean
        Get
            Return _IsChecked
        End Get
        Set(ByVal value As Boolean)
            _IsChecked = value
        End Set
    End Property
    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
End Class

Partial Class OrderFilterClassesDataContext

End Class

Partial Class sp_OrderFilter_DisplayResult
    Private _IsChecked As Boolean = False
    Public Property IsChecked() As Boolean
        Get
            Return _IsChecked
        End Get
        Set(ByVal value As Boolean)
            _IsChecked = value
        End Set
    End Property
End Class

Partial Class OrderFilter_Exception
    Inherits BaseBeauty
    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property
    Private _sale_price As Integer
    Public Property sale_price() As Integer
        Get
            Return _sale_price
        End Get
        Set(ByVal value As Integer)
            _sale_price = value
        End Set
    End Property
    Private _payment As Integer
    Public Property payment() As Integer
        Get
            Return _payment
        End Get
        Set(ByVal value As Integer)
            _payment = value
        End Set
    End Property
    Private _order_date As DateTime
    Public Property order_date() As DateTime
        Get
            Return _order_date
        End Get
        Set(ByVal value As DateTime)
            _order_date = value
        End Set
    End Property
    Private _create_user As String
    Public Property create_user() As String
        Get
            Return _create_user
        End Get
        Set(ByVal value As String)
            _create_user = value
        End Set
    End Property
End Class

Partial Class v_order_list
    Inherits BaseBeauty
    Private _comment As String
    Public Property Comment() As String
        Get
            Return _comment
        End Get
        Set(ByVal value As String)
            _comment = value
        End Set
    End Property
End Class

Partial Class OrderFilter_HealItem
    Inherits BaseBeauty
    Private _master_name As String
    Public Property master_name() As String
        Get
            Return _master_name
        End Get
        Set(ByVal value As String)
            _master_name = value
        End Set
    End Property

    Private _item_name As String
    Public Property item_name() As String
        Get
            Return _item_name
        End Get
        Set(ByVal value As String)
            _item_name = value
        End Set
    End Property
    Private _full_name As String
    Public Property full_name() As String
        Get
            Return _full_name
        End Get
        Set(ByVal value As String)
            _full_name = value
        End Set
    End Property
End Class

Partial Class OrderFilter_Receipt
    Inherits BaseBeauty
    Private _IsChecked As Boolean = False
    Public Property IsChecked() As Boolean
        Get
            Return _IsChecked
        End Get
        Set(ByVal value As Boolean)
            _IsChecked = value
        End Set
    End Property
    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
End Class

Partial Class OrderFilter_OrderNumber
    Inherits BaseBeauty
    Private _cust_name As String
    Public Property cust_name() As String
        Get
            Return _cust_name
        End Get
        Set(ByVal value As String)
            _cust_name = value
        End Set
    End Property
    Private _sale_price As Integer
    Public Property sale_price() As Integer
        Get
            Return _sale_price
        End Get
        Set(ByVal value As Integer)
            _sale_price = value
        End Set
    End Property
    Private _payment As Integer
    Public Property payment() As Integer
        Get
            Return _payment
        End Get
        Set(ByVal value As Integer)
            _payment = value
        End Set
    End Property
    Private _order_date As DateTime
    Public Property order_date() As DateTime
        Get
            Return _order_date
        End Get
        Set(ByVal value As DateTime)
            _order_date = value
        End Set
    End Property
    Private _create_user As String
    Public Property create_user() As String
        Get
            Return _create_user
        End Get
        Set(ByVal value As String)
            _create_user = value
        End Set
    End Property
End Class

Partial Class OrderFilter_Name
    Inherits BaseBeauty
End Class

