Public Class TimeComboBox
    Inherits Infragistics.Win.UltraWinEditors.UltraComboEditor

    Private _interval As Integer = 30
    Public Property spanInterval() As Integer
        Get
            Return _interval
        End Get
        Set(ByVal value As Integer)
            _interval = value
        End Set
    End Property


    Private _hour As Integer
    Public Property hour() As Integer
        Get
            Return _hour
        End Get
        Set(ByVal value As Integer)
            _hour = value
        End Set
    End Property

    Private _minute As Integer
    Public Property minute() As Integer
        Get
            Return _minute
        End Get
        Set(ByVal value As Integer)
            _minute = value
        End Set
    End Property

    Sub New()
        Me.Font = New Font("Microsoft Sans Serif", 10, FontStyle.Regular, GraphicsUnit.Point, Nothing)
        Me.Size = New Size(90, 25)
        LoadInitData()
        Me.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.SelectedIndex = 0
    End Sub

    Sub LoadInitData()
        Dim codeformat As String = ""
        Dim descrformat As String = ""
        'Dim spanMinute As Integer = 30
        Dim strMinute As String = ""
        Dim strHour As String = ""
        Me.Items.Clear()
        For i As Integer = 0 To 23
            For j As Integer = 0 To 60 / spanInterval - 1
                codeformat = String.Format("{0}:{1}", i.ToString().PadLeft(2, "0"), (j * spanInterval).ToString().PadLeft(2, "0"))
                strHour = i.ToString().PadLeft(2, "0")
                strMinute = (j * spanInterval).ToString().PadLeft(2, "0")
                codeformat = String.Format("{0}:{1}", strHour, strMinute)
                If i > 11 Then
                    If i = 12 Then
                        descrformat = String.Format("{0} {1}", "12:" & strMinute, "PM")
                    Else
                        descrformat = String.Format("{0} {1}", (i - 12).ToString().PadLeft(2, "0") & ":" & strMinute, "PM")
                    End If
                Else
                    If i = 0 Then
                        descrformat = String.Format("{0}:{1} {2}", "12", strMinute, "AM")
                    Else
                        descrformat = String.Format("{0}:{1} {2}", strHour, strMinute, "AM")
                    End If
                End If
                Me.Items.Add(descrformat)
            Next
        Next
    End Sub

    Public Sub Redatabind()
        LoadInitData()
    End Sub

    Private Sub TimeComboBox_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    End Sub

    Private Sub TimeComboBox_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SelectionChanged
        If Me.SelectedIndex > -1 Then
            Dim strValue As String = Me.Value
            If Not String.IsNullOrEmpty(strValue) Then

                If Integer.TryParse(strValue.Split(":")(0), hour) Then

                End If
                'hour = Integer.Parse(strValue.Split(":")(0))
                If Integer.TryParse(strValue.Split(":")(1), minute) Then

                End If
                'minute = strValue.Split(":")(1)
            End If
        End If
    End Sub

    Private Sub InitializeComponent()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TimeComboBox
        '
        Me.LimitToList = True
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class

