Imports BeautyDAL
Imports System.IO
Imports System.ComponentModel
Imports BeautyBase

Public Class ImageViewer
    Const app_code As String = "Img"
    Dim imgObj As BeautyDAL.image_repository
    Dim imageLibrary As List(Of image_repository)

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoadImage.Click
        imgObj = ImageFactory.ImportImageWidthDialog()
        If imgObj IsNot Nothing Then
            AddHandler CType(imgObj, INotifyPropertyChanged).PropertyChanged, AddressOf OnImageRepositoryPropertyChanged
            'imageLibrary.Add(imgObj)

            imageBindingSource.Add(imgObj)
            'lbxImages.DataSource = Nothing
            'lbxImages.DataSource = imageLibrary
            'lbxImages.DisplayMember = "img_id"
            'lbxImages.SelectedIndex = lbxImages.Items.Count - 1
            btnInsert.PerformClick()
            imageBindingSource.MoveLast()
        End If
    End Sub

    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_modify, True) Then
            Exit Sub
        End If

        For Each item In imageLibrary
            If item.RecordState = BaseBeauty.enuRecordState.Inserted Then
                ImageFactory.InsertImageToRepository(item)
            ElseIf item.RecordState = BaseBeauty.enuRecordState.Modified Then
                ImageFactory.UpdateImageToRepository(item)
            End If
            item.RecordState = BaseBeauty.enuRecordState.None
        Next
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        imgObj = ImageFactory.GetImageByID("P00000009")
        Dim ms As New MemoryStream(imgObj.image_content.ToArray)
        pbxImage.Image = Image.FromStream(ms)
    End Sub

    Private Sub ImageViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadImages()
        BindingImageList()
        BindingControls()
    End Sub

    Sub LoadImages()
        imageLibrary = ImageFactory.GetImagesFromLibrary(False)

        For Each item In imageLibrary
            'item.content_image = Image.FromStream(New MemoryStream(item.image_content.ToArray()))
            'item.content_bytes = item.image_content.ToArray()
            AddHandler CType(item, INotifyPropertyChanged).PropertyChanged, AddressOf OnImageRepositoryPropertyChanged
        Next
        imageBindingSource.DataSource = imageLibrary
        BindingNavigator1.BindingSource = imageBindingSource
    End Sub

    Sub OnImageRepositoryPropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        Dim obj As image_repository = CType(sender, image_repository)
        If obj.RecordState <> BaseBeauty.enuRecordState.Inserted AndAlso obj.RecordState = BaseBeauty.enuRecordState.None Then
            obj.RecordState = BaseBeauty.enuRecordState.Modified
        End If
    End Sub

    Sub BindingControls()
        txtImageFileName.DataBindings.Clear()
        txtImageFileName.DataBindings.Add(New Binding("text", imageBindingSource, "image_name"))
        txtImageDescription.DataBindings.Clear()
        txtImageDescription.DataBindings.Add(New Binding("text", imageBindingSource, "image_descr"))
        'pbxImage.DataBindings.Clear()
        'pbxImage.DataBindings.Add(New Binding("image", imageBindingSource, "content_image"))
    End Sub

    Sub BindingImageList()
        lbxImages.DataSource = imageBindingSource
        lbxImages.DisplayMember = "img_id"
    End Sub

    Private Sub ImageIDListContextMenuStrip_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ImageIDListContextMenuStrip.Opening
        If lbxImages.SelectedIndices.Count = 0 Then
            e.Cancel = True
        End If
    End Sub

    Private Sub mnuDeletePic_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDeletePic.Click
        If lbxImages.SelectedIndices.Count > 0 Then
            Dim idx As Integer = lbxImages.SelectedIndex
            Dim img As image_repository = lbxImages.SelectedValue
            ImageFactory.DeleteImageFromRepository(img)
            imageLibrary.Remove(img)
            lbxImages.DataSource = Nothing
            lbxImages.DataSource = imageLibrary
            lbxImages.DisplayMember = "img_id"
            lbxImages.SelectedIndex = -1

            'If imageLibrary.Count > idx - 1 Then
            '    lbxImages.SelectedIndex = idx - 1
            'End If
        End If
    End Sub

    Private Sub BindingNavigatorAddNewItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click
    End Sub


    Private Sub BindingSource1_AddingNew(ByVal sender As System.Object, ByVal e As System.ComponentModel.AddingNewEventArgs) Handles imageBindingSource.AddingNew
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_insert, True) Then
            Exit Sub
        End If
        btnLoadImage.PerformClick()
    End Sub

    Private Sub BindingNavigator1_ItemRemoved(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemEventArgs) Handles BindingNavigator1.ItemRemoved

    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click
        If Not Emp.Permission(app_code, Emp.enuPermissionType.enable_delete, True) Then
            Exit Sub
        End If

        Dim img As image_repository = imageBindingSource.Current
        If MessageBox.Show("確定刪除?", "刪除提示", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
            ImageFactory.DeleteImageFromRepository(img)
            imageBindingSource.RemoveCurrent()
            'imageBindingSource.EndEdit()
            imageBindingSource_PositionChanged(Nothing, Nothing)
        End If
    End Sub

    Private Sub imageBindingSource_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imageBindingSource.PositionChanged
        If imageBindingSource.Current IsNot Nothing Then
            Dim img_id As String = CType(imageBindingSource.Current, image_repository).img_id
            ProgressBarStatus.ShowProgressBar()
            If Not BackgroundWorker1.IsBusy Then
                BackgroundWorker1.RunWorkerAsync(img_id)
            End If
        End If

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = ImageFactory.GetImageByID(e.Argument)
    End Sub

    Delegate Sub deleBackToMain(ByVal obj As image_repository)
    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If Me.InvokeRequired Then
            Me.Invoke(New deleBackToMain(AddressOf BackToMain), e.Result)
        Else
            BackToMain(e.Result)
        End If
    End Sub

    Sub BackToMain(ByVal obj As image_repository)
        If obj IsNot Nothing Then
            pbxImage.Image = Image.FromStream(New MemoryStream(obj.image_content.ToArray()))
        End If
        ProgressBarStatus.HideProgressBar()
    End Sub
End Class
