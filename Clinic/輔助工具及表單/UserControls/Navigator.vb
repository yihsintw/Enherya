Public Class Navigator

    Private _flowid As String
    Public Property flow_id() As String
        Get
            Return _flowid
        End Get
        Set(ByVal value As String)
            _flowid = value
        End Set
    End Property

    Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Sub New(ByVal flowid As String)
        InitializeComponent()

        flow_id = flowid
    End Sub


    Private Sub Navigator_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Select Case flow_id
            Case "2_1"
                Dim btnPrevious As New Button
                btnPrevious.Text = "回上頁"
                btnPrevious.Dock = DockStyle.Left
                btnPrevious.Font = New Font(FontFamily.GenericSansSerif, 11)
                Me.Controls.Add(btnPrevious)
        End Select
    End Sub
End Class
