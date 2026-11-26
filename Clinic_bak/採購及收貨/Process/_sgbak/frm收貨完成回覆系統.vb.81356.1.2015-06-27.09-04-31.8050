Imports BeautyBase
Imports BeautyDAL
Imports BeautyBase.Factory
Imports System.Text

Public Class frm收貨完成回覆系統
    Private _RecItems As List(Of rec010_item)
    Public Property RecItems() As List(Of rec010_item)
        Get
            Return _RecItems
        End Get
        Set(ByVal value As List(Of rec010_item))
            _RecItems = value
        End Set
    End Property

    Private _yr As Integer
    Public Property Yr() As Integer
        Get
            Return _yr
        End Get
        Set(ByVal value As Integer)
            _yr = value
        End Set
    End Property
    Private _Mon As Integer
    Public Property Mon() As Integer
        Get
            Return _Mon
        End Get
        Set(ByVal value As Integer)
            _Mon = value
        End Set
    End Property

    Private _ReturnMessage As String
    Public Property ReturnMessage() As String
        Get
            Return _ReturnMessage
        End Get
        Set(ByVal value As String)
            _ReturnMessage = value
        End Set
    End Property

    Private _FromCompanyId As Integer
    Public Property FromCompanyId() As Integer
        Get
            Return _FromCompanyId
        End Get
        Set(ByVal value As Integer)
            _FromCompanyId = value
        End Set
    End Property

    Private _ToCompanyId As Integer
    Public Property ToCompanyId() As Integer
        Get
            Return _ToCompanyId
        End Get
        Set(ByVal value As Integer)
            _ToCompanyId = value
        End Set
    End Property

    Private Sub frmProcessUnification_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pb.ShowProgressBar()
        'bwProcess.RunWorkerAsync()
        bwConn.RunWorkerAsync()
    End Sub

    Sub SendError(msg As String)
        BeginInvoke(Sub()
                        If Not String.IsNullOrEmpty(msg) Then
                            ErrorProvider1.SetError(UpdateStatus, Nothing)
                        Else
                            ErrorProvider1.SetError(UpdateStatus, msg)
                        End If
                    End Sub)

    End Sub

    Sub SendStatus(msg As String)
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              If String.IsNullOrEmpty(txtStatus.Text) Then
                                                  txtStatus.Text = msg
                                              Else
                                                  txtStatus.Text = msg & vbCrLf & txtStatus.Text
                                              End If

                                          End Sub))
        Else
            If String.IsNullOrEmpty(txtStatus.Text) Then
                txtStatus.Text = msg
            Else
                txtStatus.Text = msg & vbCrLf & txtStatus.Text
            End If
        End If
        
    End Sub
    Sub SendMessage(msg As String)
        BeginInvoke(Sub()
                        SendStatus(msg)
                        UpdateStatus.Text = msg
                    End Sub)
    End Sub

    Function ProcessData() As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            Dim db_t As New TimeiDataClassesDataContext(ConnStr_Timei)
            rs = SupFactory.Update收貨完成回覆系統(RecItems)
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function


    Private Sub bwProcess_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwProcess.DoWork
        e.Result = ProcessData()
    End Sub

    Public Event OnUpdateCompleted(rs As ReturnStatus)
    Private Sub bwProcess_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwProcess.RunWorkerCompleted
        Dim rs As ReturnStatus = e.Result
        BeginInvoke(Sub()
                        RaiseEvent OnUpdateCompleted(rs)
                        If rs.IsSuccess Then
                            Factory.ShowBalloonTip("回覆系統完成")
                            Me.DialogResult = Windows.Forms.DialogResult.OK
                        Else
                            Factory.ShowBalloonTip(rs.message, "回覆系統失敗")
                            Me.DialogResult = Windows.Forms.DialogResult.Abort
                        End If
                        Me.Close()
                    End Sub)
    End Sub

    Sub ConnCheck_SendStatus(sender As Object, msg As String)
        SendStatus(msg)
    End Sub

    Sub ConnCheck_CheckCompleted(sender As Object, msg As String)
        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(Sub()
                                              ConnStatus.Text = msg
                                          End Sub))
        Else
            ConnStatus.Text = msg
        End If
        

    End Sub

    Dim ConnChecker As ConnectionChecker
    Private Sub bwConn_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwConn.DoWork
        ConnChecker = New ConnectionChecker
        AddHandler ConnChecker.SendStatus, AddressOf ConnCheck_SendStatus
        AddHandler ConnChecker.CheckConnection_Completed, AddressOf ConnCheck_CheckCompleted
        ConnChecker.UpdateConnectionStatus()
    End Sub

    Private Sub bwConn_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwConn.RunWorkerCompleted
        BeginInvoke(New MethodInvoker(Sub()
                                          Dim status As String = ""
                                          Dim clr As Color
                                          If ConnChecker.ConnectionAvailable Then
                                              status = "連線正常"
                                              clr = Color.Green
                                          Else
                                              status = "無法連線"
                                              clr = Color.Red
                                          End If
                                          ConnStatus.Text = status
                                          ConnStatus.Appearance.ForeColor = clr

                                          Dim ConnAvaialbe As Boolean = False

                                          If ConnChecker.ConnectionAvailable Then
                                              ConnAvaialbe = True
                                          End If

                                          If ConnAvaialbe Then
                                              bwProcess.RunWorkerAsync()
                                          Else
                                              MessageBox.Show("未能連線到多點庫存管理", "系統警告", MessageBoxButtons.OK)
                                              Me.DialogResult = Windows.Forms.DialogResult.Cancel
                                          End If
                                      End Sub))


    End Sub
End Class