Imports BeautyBase.Factory

Public Class EmpAccountMaintain
    Dim availPositions As List(Of BeautyDAL.sec_Position)
    Dim usrLoginInfo As BeautyBase.UserLoginInfo

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitLoad()
    End Sub

    Sub InitLoad()

        Dim db As New BeautyDAL.BeautyClassesDataContext(ConnStr)
        Dim qry = From p In db.sec_Positions Select p
        '載入可用職位清單
        availPositions = qry.ToList()

        '載入權限清單
        Dim qryPriority = From p In db.sec_PriorityLevels Select p
        cbxPriority.DisplayMember = "priority_name"
        cbxPriority.ValueMember = "priority_id"
        Dim obj As New BeautyDAL.sec_PriorityLevel With {.priority_id = 99, .priority_name = "none"}
        Dim lst = qryPriority.ToList()
        lst.Insert(0, obj)
        cbxPriority.DataSource = lst
    End Sub

    ''' <summary>
    ''' 驗證使用者
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim strUserID As String = txtUserID.Text
        Dim strUserPass As String = txtPass.Text
        '登入驗證,並回傳ReturnStatus物件供確認
        Dim rs As BeautyBase.ReturnStatus = BeautyBase.CurrentUser.instance.Login(strUserID, strUserPass)
        If rs.IsSuccess Then
            LoadUserInfo()
        Else
            MessageBox.Show(rs.message)
        End If
    End Sub

    ''' <summary>
    ''' 載任目前驗證過的使用者資訊
    ''' </summary>
    ''' <remarks></remarks>
    Sub LoadUserInfo()
        usrLoginInfo = BeautyBase.CurrentUser.instance.LoginInfo
        txtEmpName.DataBindings.Clear()
        txtPriorityID.DataBindings.Clear()
        cbxPriority.DataBindings.Clear()
        txtEmpName.DataBindings.Add(New Binding("text", usrLoginInfo, "emp_name"))
        txtPriorityID.DataBindings.Add(New Binding("text", usrLoginInfo, "priority_id"))
        cbxPriority.DataBindings.Add(New Binding("SelectedValue", usrLoginInfo, "priority_id"))

        Me.Refresh()
        lbxPositions.DisplayMember = "position"
        lbxPositions.ValueMember = "position_id"
        lbxPositions.DataSource = usrLoginInfo.Positions

        LoadAvailPositions(usrLoginInfo.Positions)
    End Sub

    ''' <summary>
    ''' 載入可用職位清單
    ''' </summary>
    ''' <param name="existing_items"></param>
    ''' <remarks></remarks>
    Sub LoadAvailPositions(Optional ByVal existing_items As List(Of BeautyDAL.sec_Position) = Nothing)
        Dim emp_id As String = BeautyBase.CurrentUser.instance.LoginInfo.emp_id
        Dim dbSec As New BeautyDAL.BeautyClassesDataContext(ConnStr)

        Dim qry = (From p In availPositions _
                  Where existing_items.Where(Function(pp) pp.position_id = p.position_id).Count = 0 _
                  Select p).ToList

        lbxAvailPositions.DisplayMember = "position"
        lbxAvailPositions.ValueMember = "position_id"
        lbxAvailPositions.DataSource = qry
    End Sub

    ''' <summary>
    ''' 從目前職位清單,移除一個職位
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnRemovePosition_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemovePosition.Click
        If lbxPositions.SelectedIndices.Count > 0 Then
            BeautyBase.CurrentUser.instance.LoginInfo.Positions.RemoveAt(lbxPositions.SelectedIndex)
            lbxPositions.DisplayMember = "position"
            lbxPositions.ValueMember = "position_id"
            lbxPositions.DataSource = (From p In BeautyBase.CurrentUser.instance.LoginInfo.Positions Select p).ToList()
            LoadAvailPositions(BeautyBase.CurrentUser.instance.LoginInfo.Positions)
        End If
    End Sub

    ''' <summary>
    ''' 加入新的職位
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnAddPosition_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddPosition.Click
        If lbxAvailPositions.SelectedIndices.Count > 0 Then
            Dim item As BeautyDAL.sec_Position = CType(lbxAvailPositions.DataSource, List(Of BeautyDAL.sec_Position))(lbxAvailPositions.SelectedIndex)
            BeautyBase.CurrentUser.instance.LoginInfo.Positions.Add(item)
            lbxPositions.DataSource = Nothing
            lbxPositions.DisplayMember = "position"
            lbxPositions.ValueMember = "position_id"
            lbxPositions.DataSource = BeautyBase.CurrentUser.instance.LoginInfo.Positions
            LoadAvailPositions(BeautyBase.CurrentUser.instance.LoginInfo.Positions)
        End If
    End Sub

    ''' <summary>
    ''' 更新資料
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim db As New BeautyDAL.BeautyClassesDataContext(BeautyBase.Factory.ConnStr)
        Dim qry = From u In db.empp010s Where u.emp_id = usrLoginInfo.emp_id Select u
        If qry.Count > 0 Then
            Dim emp As BeautyDAL.empp010 = qry.FirstOrDefault

            emp.emp_name = usrLoginInfo.emp_name
            emp.priority_id = usrLoginInfo.priority_id
            db.sec_EmpInPositions.DeleteAllOnSubmit(emp.sec_EmpInPositions)

            Dim ep As BeautyDAL.sec_EmpInPosition
            For Each item In usrLoginInfo.Positions
                ep = New BeautyDAL.sec_EmpInPosition
                ep.emp_id = usrLoginInfo.emp_id
                ep.position_id = item.position_id
                db.sec_EmpInPositions.InsertOnSubmit(ep)
            Next
            db.SubmitChanges()
            MessageBox.Show("更新完成", "更新")
        End If
    End Sub


    ''' <summary>
    ''' 選取權限後,變更權限ID
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cbxPriority_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxPriority.SelectedIndexChanged
        txtPriorityID.Text = cbxPriority.SelectedValue
    End Sub
End Class
