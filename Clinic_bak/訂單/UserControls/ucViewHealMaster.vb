Imports BeautyBase
Imports BeautyDAL

Public Class ucViewHealMaster
    Dim pbxImage As New ucImageViewerOnly With {.Name = "pbxImage"}

    'Dim dataObject As Object

    Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        'pbxImage.Dock = DockStyle.Fill
        'pnlImage.Controls.Add(pbxImage)

        'pbxImage.DataBindings.Add("image", bsData, "image_content")
        'txtDescription.DataBindings.Add("text", bsData, "description")
        'txtInstruction.DataBindings.Add("text", bsData, "instruction")
    End Sub
    Public Sub New(ByVal dataobj As Object)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        pbxImage.Dock = DockStyle.Fill
        pnlImage.Controls.Add(pbxImage)

        bsData.DataSource = dataobj
        lblItemName.DataBindings.Add("text", bsData, "full_name")
        pbxImage.DataBindings.Add("image", bsData, "image_content", True, DataSourceUpdateMode.Never, My.Resources.no_picture)
        txtDescription.DataBindings.Add("text", bsData, "description")
        txtInstruction.DataBindings.Add("text", bsData, "instruction")
    End Sub

    Sub LoadData(ByVal dataobj As Object)
        If pnlImage.Controls.Find("pbxImage", False) Is Nothing Then
            pbxImage.Dock = DockStyle.Fill
            pnlImage.Controls.Add(pbxImage)
        End If

        pbxImage.DataBindings.Clear()
        txtDescription.DataBindings.Clear()
        txtInstruction.DataBindings.Clear()
        lblItemName.DataBindings.Clear()

        bsData.DataSource = dataobj

        lblItemName.DataBindings.Add("text", bsData, "full_name")
        pbxImage.DataBindings.Add("image", bsData, "image_content", True, DataSourceUpdateMode.OnPropertyChanged, My.Resources.no_picture)
        txtDescription.DataBindings.Add("text", bsData, "description")
        txtInstruction.DataBindings.Add("text", bsData, "instruction")
    End Sub

End Class
