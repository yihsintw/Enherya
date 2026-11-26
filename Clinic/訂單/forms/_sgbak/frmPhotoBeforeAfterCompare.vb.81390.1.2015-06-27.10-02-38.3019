Imports BeautyDAL
Imports BeautyBase

Public Class frmPhotoBeforeAfterCompare
    Dim pbxBefore As ucImageViewer
    Dim pbxAfter As ucImageViewer

    Private Sub frmPhotoBeforeAfterCompare_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadInit()
    End Sub

    Sub LoadInit()
        pbxAfter = New ucImageViewer
        AddHandler pbxAfter.OnImageChanged, AddressOf OnAfterImageChanged
        pbxAfter.Dock = DockStyle.Fill
        pbxAfter.Name = "pbxAfter"

        pbxBefore = New ucImageViewer
        AddHandler pbxBefore.OnImageChanged, AddressOf OnBeforeImageChanged
        pbxBefore.Dock = DockStyle.Fill
        pbxBefore.Name = "pbxBefore"

        pnlAfter.Controls.Add(pbxAfter)
        pnlBefore.Controls.Add(pbxBefore)
        BindingImages()
    End Sub

    Sub OnAfterImageChanged(ByVal img_id As String)
        orderHeader.after_therapy = img_id
    End Sub

    Sub OnBeforeImageChanged(ByVal img_id As String)
        orderHeader.before_therapy = img_id
    End Sub


    Sub BindingImages()
        If orderHeader IsNot Nothing Then
            pbxBefore.DataBindings.Add("img_id", orderHeader, "before_therapy")
            pbxAfter.DataBindings.Add("img_id", orderHeader, "after_therapy")
        End If
    End Sub
End Class