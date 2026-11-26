Imports Infragistics.Win.UltraWinListView
Imports System.IO
Imports BeautyDAL

Public Class frmImgPropertyEditor
    Private _selectedListViewItem As UltraListViewItem
    Public Property selectedListViewItem() As UltraListViewItem
        Get
            Return _selectedListViewItem
        End Get
        Set(ByVal value As UltraListViewItem)
            _selectedListViewItem = value
        End Set
    End Property

    Private _lv As UltraListView
    Public Property lvImg() As UltraListView
        Get
            Return _lv
        End Get
        Set(ByVal value As UltraListView)
            _lv = value
        End Set
    End Property

    Dim pb As frmLoadingData = My.Forms.frmLoadingData
    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "儲存變更"
                If Not bwUpdateProperties.IsBusy Then
                    pb.ShowLoadingBar("儲存變更...")
                    bwUpdateProperties.RunWorkerAsync()
                End If
            Case "關閉"
                Me.Close()
        End Select
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private _toc As v_img_toc
    Public Property toc() As v_img_toc
        Get
            Return _toc
        End Get
        Set(ByVal value As v_img_toc)
            _toc = value
        End Set
    End Property

    Sub LoadProperties()
        Dim f As FileInfo = selectedListViewItem.Tag
        pbxSelected.Image = Image.FromFile(f.FullName).GetThumbnailImage(320, 240, Nothing, Nothing)
        pbxSelected.Tag = selectedListViewItem

        txtName.DataBindings.Clear()
        txtDescription.DataBindings.Clear()
        txtCustID.DataBindings.Clear()
        txtCustName.DataBindings.Clear()
        dtpBirthday.DataBindings.Clear()
        txtDoctor.DataBindings.Clear()
        cboPeriod.DataBindings.Clear()
        dtpPhotoTime.DataBindings.Clear()

        Dim dcs = Factory.GetDataColumns(Factory.ConnStr, "v_img_toc")
        toc = Factory.CloneProperties(Of v_img_toc)(dcs, selectedListViewItem.SubItems(0).Tag)

        txtName.DataBindings.Add("text", toc, "doc_name", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDescription.DataBindings.Add("text", toc, "doc_descr", True, DataSourceUpdateMode.OnPropertyChanged)

        txtCustID.DataBindings.Add("text", toc, "cust_id", True, DataSourceUpdateMode.OnPropertyChanged)
        txtCustName.DataBindings.Add("text", toc, "cust_name", True, DataSourceUpdateMode.OnPropertyChanged)
        dtpBirthday.DataBindings.Add("Value", toc, "cust_birthday", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctor.DataBindings.Add("text", toc, "doctor", True, DataSourceUpdateMode.OnPropertyChanged)
        txtDoctor.DataBindings.Add("tag", toc, "doctor_id", True, DataSourceUpdateMode.OnPropertyChanged)
        cboPeriod.DataBindings.Add("value", toc, "period", True, DataSourceUpdateMode.OnPropertyChanged)
        dtpPhotoTime.DataBindings.Add("value", toc, "photo_time", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Private Sub frmImgPropertyEditor_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadProperties()
    End Sub

    Private Sub btnFindCustomer_Click(sender As Object, e As EventArgs) Handles btnFindCustomer.Click
        Dim frm As New Selectors.frmSelectCustomer
        Dim cust_id As String = ""
        If frm.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            If frm.returnCustomer IsNot Nothing Then
                Dim cust As customer = frm.returnCustomer
                cust_id = cust.cust_id
                Dim cust_name As String = cust.cust_name
                Dim dob = cust.birthday
                txtCustID.Text = cust_id
                txtCustName.Text = cust_name
            End If
        Else
            txtCustID.Text = String.Empty
            txtCustName.Text = String.Empty
        End If

    End Sub

    Private Sub btnDoctor_Click(sender As Object, e As EventArgs) Handles btnDoctor.Click
        Dim frm As New Selectors.EmployeeSelectWithPosition
        frm.positionList = New String() {"醫生"}.ToList
        If frm.ShowDialog(Me) = DialogResult.OK Then
            Dim emps = frm.returnRows
            Dim emp = emps(0)
            txtDoctor.Text = emp.emp_name
            txtDoctor.Tag = emp.emp_id
        Else
            txtDoctor.Text = String.Empty
            txtDoctor.Tag = String.Empty
        End If

    End Sub

    Private Sub bwUpdateProperties_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpdateProperties.DoWork
        Dim rs As ReturnStatus = ImageController.instance.UpdateToc(toc)
        e.Result = rs
    End Sub

    Private Sub bwUpdateProperties_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwUpdateProperties.RunWorkerCompleted
        BeginInvoke(Sub()
                        pb.Hide()
                        Dim rs As ReturnStatus = e.Result
                        If rs.IsSuccess Then
                            selectedListViewItem.Value = toc.doc_name
                            selectedListViewItem.SubItems("doc_descr").Value = toc.doc_descr
                            selectedListViewItem.SubItems("cust_name").Value = toc.cust_name
                            selectedListViewItem.SubItems("doctor").Value = toc.doctor
                            selectedListViewItem.SubItems("period").Value = toc.period
                            If toc.photo_time.HasValue Then
                                selectedListViewItem.SubItems("photo_time").Value = toc.photo_time.Value.ToString("yyyy年MM月dd日")
                            Else
                                selectedListViewItem.SubItems("photo_time").Value = String.Empty
                            End If
                            selectedListViewItem.SubItems(0).Tag = toc
                            lvImg.Refresh()
                            Me.Close()
                        Else
                            MessageBox.Show(rs.message, "更新失敗", MessageBoxButtons.OK)
                        End If
                    End Sub)
    End Sub
End Class