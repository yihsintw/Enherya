Imports Microsoft.Office.Interop.Excel

Public Class frm客戶來源表格匯入
    Private _ImportList As List(Of NewCust_SourceInput)
    Public Property ImportList() As List(Of NewCust_SourceInput)
        Get
            Return _ImportList
        End Get
        Set(ByVal value As List(Of NewCust_SourceInput))
            _ImportList = value
        End Set
    End Property

    Private _SourceFrom As List(Of LookupString)
    Public Property SourceFrom() As List(Of LookupString)
        Get
            Return _SourceFrom
        End Get
        Set(ByVal value As List(Of LookupString))
            _SourceFrom = value
        End Set
    End Property
    Private _Yr As Integer
    Public Property Yr() As Integer
        Get
            Return _Yr
        End Get
        Set(ByVal value As Integer)
            _Yr = value
        End Set
    End Property

    Private _Mon As String
    Public Property Mon() As String
        Get
            Return _Mon
        End Get
        Set(ByVal value As String)
            _Mon = value
        End Set
    End Property

    Private Sub frm客戶來源表格匯入_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dteYrMon.Year = Yr
        dteYrMon.Month = Mon
        cbxSourceFrom.DataSource = SourceFrom
        cbxSourceFrom.DisplayMember = "descr"
        cbxSourceFrom.ValueMember = "code"
        cbxSourceFrom.SelectedIndex = 0


    End Sub

    Private Sub UltraToolbarsManager1_ToolClick(sender As Object, e As Infragistics.Win.UltraWinToolbars.ToolClickEventArgs) Handles UltraToolbarsManager1.ToolClick
        Select Case e.Tool.Key
            Case "取消"
                Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Case "匯入並儲存"
               
        End Select
    End Sub

    Private Sub grdNewCust_Paint(sender As Object, e As PaintEventArgs) Handles grdNewCust.Paint
        If grdNewCust.Rows IsNot Nothing AndAlso grdNewCust.Rows.Count > 0 Then
            btnImport.Enabled = True
        Else
            btnImport.Enabled = False
        End If
    End Sub

    Sub GetExcelData(FilePath As String)
        ' Create new Application.
        Dim excel As Application = New Application

        ' Open Excel spreadsheet.
        Dim w As Workbook = excel.Workbooks.Open(FilePath)

        ' Loop over all sheets.
        If w.Sheets.Count = 0 Then
            MessageBox.Show("找不到資料表")
            Exit Sub
        End If

        'For i As Integer = 1 To w.Sheets.Count

        ' Get sheet.
        Dim sheet As Worksheet
        Dim hasColumnHeader As Boolean = True
        If w.Sheets.Count > 1 Then
            Dim sheetList As New List(Of LookupString)
            For i As Integer = 1 To w.Sheets.Count
                sheetList.Add(New LookupString With {.descr = w.Sheets(i).Name, .code = i})
            Next
            Dim frm As New frm選取工作表
            frm.SheetList = sheetList
            If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            sheet = w.Sheets(frm.ReturnSheet)
            hasColumnHeader = frm.hasColumnHeader
        Else
            sheet = w.Sheets(1)
        End If

        ' Get range.
        Dim r As Range = sheet.UsedRange

        ' Load all cells into 2d array.
        Dim array(,) As Object = r.Value(XlRangeValueDataType.xlRangeValueDefault)
        ' Scan the cells.
        If array IsNot Nothing Then
            'Console.WriteLine("Length: {0}", array.Length)
            '' Get bounds of the array.
            Dim bound0 As Integer = array.GetUpperBound(0)
            Dim bound1 As Integer = array.GetUpperBound(1)

            'Console.WriteLine("Dimension 0: {0}", bound0)
            'Console.WriteLine("Dimension 1: {0}", bound1)

            If ImportList Is Nothing Then
                ImportList = New List(Of NewCust_SourceInput)
            End If
            For j As Integer = 1 To bound0
                If hasColumnHeader Then
                    If j = 1 Then
                        'Dim headerName = Trim(array(j, 4) & "")
                        'If headerName <> "客戶手機" Then

                        'End If
                        Continue For
                    End If
                End If
                Dim newImport As New NewCust_SourceInput
                Dim CustId As String = ""
                Dim CustName As String = ""
                Dim InputDate As Date?
                Dim ConsultContent As String = ""
                Dim PhoneMobile As String = ""

                For x As Integer = 1 To bound1
                    Dim s1 As String = array(j, x) & ""
                    Select Case x
                        Case 1
                            '日期
                            Dim dteValue As Date
                            If Date.TryParse(s1, dteValue) Then
                                InputDate = dteValue
                            End If
                        Case 2
                            '客戶姓名
                            CustName = s1
                        Case 3
                            '客戶編號
                            CustId = s1
                        Case 4
                            '客戶手機
                            PhoneMobile = s1
                        Case 5
                            '預諮詢內容
                            ConsultContent = s1
                    End Select
                Next

                'If String.IsNullOrEmpty(CustId) Then
                '    Continue For
                'End If
                newImport.pkey = Guid.NewGuid
                newImport.yr = Yr
                newImport.mon = Mon
                newImport.SourceFrom = cbxSourceFrom.Value
                newImport.InputDate = InputDate
                newImport.CustId = CustId
                newImport.CustName = CustName
                newImport.PhoneMobile = PhoneMobile
                newImport.ConsultContent = ConsultContent
                ImportList.Add(newImport)
            Next
        End If
        'Next

        ' Close.
        w.Close()

        LoadGrid()
    End Sub

    Sub LoadGrid()
        dsNewCust.Rows.SetCount(ImportList.Count)
        For i As Integer = 0 To ImportList.Count - 1
            Dim gr = grdNewCust.Rows(i)
            Dim dr As UltraDataRow = gr.ListObject
            gr.Tag = ImportList(i)
            dr.Tag = ImportList(i)
            If ImportList(i).InputDate.HasValue Then
                gr.Cells("InputDate").Value = ImportList(i).InputDate.Value.ToString("yyyy/MM/dd")
            End If
            gr.Cells("CustId").Value = ImportList(i).CustId
            gr.Cells("CustName").Value = ImportList(i).CustName
            gr.Cells("ConsultContent").Value = ImportList(i).ConsultContent
            gr.Cells("PhoneMobile").Value = ImportList(i).PhoneMobile
            gr.Update()
        Next
    End Sub

    Private Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        Dim dlg As New OpenFileDialog
        dlg.Filter = "Excel(All)|*.xls;*.xlsx|XLS|*.xls|Excel(XLSX)|*.xlsx"
        If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Dim filePath As String = dlg.FileName
            GetExcelData(filePath)
        End If

    End Sub

    Private UpdateYr As Integer, UpdateMon As Integer, UpdateSourceFrom As String
    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        UpdateYr = dteYrMon.Year
        UpdateMon = dteYrMon.Month
        UpdateSourceFrom = cbxSourceFrom.Value
        If MessageBox.Show(String.Format("目前要匯入的客戶來源為" & vbCrLf & "{0}年 {1}月" & vbCrLf & "[{2}]" & vbCrLf & vbCrLf & "繼續匯入?", UpdateYr, UpdateMon, UpdateSourceFrom), "客戶來源匯入確認", MessageBoxButtons.OKCancel) = System.Windows.Forms.DialogResult.Cancel Then
            Exit Sub
        End If
        If CustFactory.instance.ExistsNewCustData(UpdateYr, UpdateMon, UpdateSourceFrom) Then
            If MessageBox.Show(String.Format("[{0}]資料已經存在資料庫", UpdateSourceFrom) & vbCrLf & "確定要覆蓋資料庫?", "匯入確認", MessageBoxButtons.OKCancel) = System.Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
        End If
        Dim SvrDate = Factory.ServerDateTime
        For Each item In ImportList
            item.yr = UpdateYr
            item.mon = UpdateMon
            item.SourceFrom = UpdateSourceFrom
            item.CreateUser = CurrentUser.instance.LoginInfo.emp_name
            item.CreateDate = SvrDate
        Next
        If Not bwImport.IsBusy Then
            pb.ShowLoadingBar()
            bwImport.RunWorkerAsync()
        End If
    End Sub
    Dim pb As New frmLoadingData

    Private Sub bwImport_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwImport.DoWork
        e.Result = CustFactory.instance.ImportNewCustSource(UpdateYr, UpdateMon, UpdateSourceFrom, ImportList)
    End Sub

    Private Sub bwImport_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwImport.RunWorkerCompleted
        pb.Hide()
        If InvokeRequired Then
            BeginInvoke(Sub()
                            BackToImport(e.Result)
                        End Sub)
        Else
            BackToImport(e.Result)
        End If
    End Sub

    Sub BackToImport(rs As ReturnStatus)
        If rs.IsSuccess Then
            MessageBox.Show(String.Format("[{0}]" & vbCrLf & "共 {1} 筆匯入完成", UpdateSourceFrom, ImportList.Count))
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Else
            MessageBox.Show(rs.message, "匯入失敗", MessageBoxButtons.OK)
        End If
    End Sub
End Class