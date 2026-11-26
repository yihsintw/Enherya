Imports DirectX.Capture
Imports System.IO
Imports BeautyBase

Public Class VideoViewer
    Inherits System.Windows.Forms.Form


    Private _insertImage As Boolean = True
    Public Property insertImage() As Boolean
        Get
            Return _insertImage
        End Get
        Set(ByVal value As Boolean)
            _insertImage = value
        End Set
    End Property

    Private _img_id As String
    Public Property img_id() As String
        Get
            Return _img_id
        End Get
        Set(ByVal value As String)
            _img_id = value
        End Set
    End Property

#Region " generado por el Dise鎙dor de Windows Forms "

    Public Property pcbImage() As Image
        Get
            Return pcbFrame.Image
        End Get
        Set(ByVal value As Image)
            pcbFrame.Image = value
        End Set
    End Property

    Public Sub New()
        MyBase.New()

        'El Dise鎙dor de Windows Forms requiere esta llamada.
        InitializeComponent()

        CaptureInformation.CaptureInfo.PreviewWindow = Me.videoBoard

        'Define RefreshImage as event handler of FrameCaptureComplete
        AddHandler CaptureInformation.CaptureInfo.FrameCaptureComplete, AddressOf RefreshImage

        CaptureInformation.Counter = 1
        CaptureInformation.CounterFrames = 1

        CaptureInformation.ConfWindow = New CW()
        CaptureInformation.ConfWindow.Refresh()
        'CaptureInformation.ConfWindow.Show()
        'Initialization of ConfWindow
        'CaptureInformation.ConfWindow = New CW()
        'CaptureInformation.ConfWindow.Refresh()
        'CaptureInformation.ConfWindow.Show()
        insertImage = True
    End Sub

    Public Sub New(ByVal isInsertImage)
        Me.New()
        insertImage = isInsertImage
    End Sub

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Requerido por el Dise鎙dor de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Dise鎙dor de Windows Forms requiere el siguiente procedimiento
    'Puede modificarse utilizando el Dise鎙dor de Windows Forms. 
    'No lo modifique con el editor de c鏚igo.
    Friend WithEvents videoBoard As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents cmdStop As System.Windows.Forms.Button
    Friend WithEvents cmdFrame As System.Windows.Forms.Button
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents cmdStart As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents pcbFrame As System.Windows.Forms.PictureBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.videoBoard = New System.Windows.Forms.Panel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.cmdStop = New System.Windows.Forms.Button
        Me.cmdStart = New System.Windows.Forms.Button
        Me.Button1 = New System.Windows.Forms.Button
        Me.cmdFrame = New System.Windows.Forms.Button
        Me.pcbFrame = New System.Windows.Forms.PictureBox
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.pcbFrame, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'videoBoard
        '
        Me.videoBoard.Location = New System.Drawing.Point(2, 0)
        Me.videoBoard.Name = "videoBoard"
        Me.videoBoard.Size = New System.Drawing.Size(480, 360)
        Me.videoBoard.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 366)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(977, 49)
        Me.Panel1.TabIndex = 5
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Panel2, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel3, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(977, 49)
        Me.TableLayoutPanel1.TabIndex = 7
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(491, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(483, 43)
        Me.Panel2.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.cmdFrame)
        Me.Panel3.Controls.Add(Me.cmdStop)
        Me.Panel3.Controls.Add(Me.cmdStart)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(3, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(482, 43)
        Me.Panel3.TabIndex = 0
        '
        'cmdStop
        '
        Me.cmdStop.Enabled = False
        Me.cmdStop.Location = New System.Drawing.Point(90, 3)
        Me.cmdStop.Name = "cmdStop"
        Me.cmdStop.Size = New System.Drawing.Size(75, 23)
        Me.cmdStop.TabIndex = 9
        Me.cmdStop.Text = "停止"
        Me.cmdStop.Visible = False
        '
        'cmdStart
        '
        Me.cmdStart.Location = New System.Drawing.Point(9, 3)
        Me.cmdStart.Name = "cmdStart"
        Me.cmdStart.Size = New System.Drawing.Size(75, 23)
        Me.cmdStart.TabIndex = 9
        Me.cmdStart.Text = "錄影"
        Me.cmdStart.Visible = False
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Image = Global.Clinic13.My.Resources.Resources.handpoint
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(191, 5)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(123, 35)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "選取這張照片"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cmdFrame
        '
        Me.cmdFrame.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrame.Image = Global.Clinic13.My.Resources.Resources.camera2
        Me.cmdFrame.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdFrame.Location = New System.Drawing.Point(204, 5)
        Me.cmdFrame.Name = "cmdFrame"
        Me.cmdFrame.Size = New System.Drawing.Size(77, 35)
        Me.cmdFrame.TabIndex = 7
        Me.cmdFrame.Text = "照像"
        Me.cmdFrame.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pcbFrame
        '
        Me.pcbFrame.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pcbFrame.Location = New System.Drawing.Point(488, 0)
        Me.pcbFrame.Name = "pcbFrame"
        Me.pcbFrame.Size = New System.Drawing.Size(480, 360)
        Me.pcbFrame.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbFrame.TabIndex = 4
        Me.pcbFrame.TabStop = False
        '
        'VideoViewer
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(977, 415)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pcbFrame)
        Me.Controls.Add(Me.videoBoard)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "VideoViewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "視訊檢視器"
        Me.Panel1.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.pcbFrame, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Public Sub RefreshImage(ByVal Frame As System.Windows.Forms.PictureBox)
        Dim s() As String
        s = CaptureInformation.PathVideo.Split(".")
        Me.pcbFrame.Image = Frame.Image
        Me.pcbFrame.Image.Save(s(0) + CStr(CaptureInformation.CounterFrames) + ".png")
        CaptureInformation.CounterFrames += 1
        Me.pcbFrame.Refresh()
    End Sub

    Private Sub cmdFrame_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFrame.Click
        CaptureInformation.CaptureInfo.CaptureFrame()

    End Sub

    Private Sub cmdStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdStart.Click
        CaptureInformation.CaptureInfo.Start()
        cmdStart.Enabled = False
        cmdStop.Enabled = True
    End Sub

    Private Sub cmdStop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdStop.Click
        CaptureInformation.CaptureInfo.Stop()
        ConfParamCam()
        PrepareCam(CaptureInformation.PathVideo)
        cmdStart.Enabled = True
        cmdStop.Enabled = False
    End Sub

    Private Sub VideoViewer_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If CaptureInformation.CaptureInfo IsNot Nothing Then
            CaptureInformation.CaptureInfo.DisposeCapture()
            CaptureInformation.CaptureInfo.Dispose()
            CaptureInformation.CaptureInfo = Nothing
        End If

        If CaptureInformation.Camera IsNot Nothing Then
            CaptureInformation.Camera = Nothing
        End If
        If CaptureInformation.CaptureInfo IsNot Nothing Then
            CaptureInformation.CaptureInfo.Dispose()
            CaptureInformation.CaptureInfo = Nothing
        End If

        If CaptureInformation.ConfWindow IsNot Nothing Then
            CaptureInformation.ConfWindow.Dispose()
            CaptureInformation.ConfWindow = Nothing
        End If

        CaptureInformation = Nothing

        Dispositivos = Nothing
    End Sub


    Private _imgObj As BeautyDAL.image_repository
    Public Property imgObj() As BeautyDAL.image_repository
        Get
            Return _imgObj
        End Get
        Set(ByVal value As BeautyDAL.image_repository)
            _imgObj = value
        End Set
    End Property

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        imgObj = New BeautyDAL.image_repository
        Try
            imgObj.img_id = ImageFactory.GetNewImageID
            imgObj.image_name = "視訊截取"
            imgObj.image_descr = CaptureInformation.Camera.Name
            imgObj.image_height = pcbImage.Height
            imgObj.image_width = pcbImage.Width
            imgObj.image_type = "PNG"
            imgObj.content_image = pcbImage
            'Dim tempPath As String = "c:\windows\temp\profile.png"
            'pcbImage.Save(tempPath)
            Dim imgBytes() As Byte = New Byte() {}
            ImageFactory.Image2Byte(pcbImage, imgBytes, System.Drawing.Imaging.ImageFormat.Png)
            imgObj.image_content = imgBytes 'imgBytes
            If insertImage Then
                ImageFactory.InsertImageToRepository(imgObj)
            End If
            img_id = imgObj.img_id
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Catch ex As Exception
            BeautyBase.Factory.ShowBalloonTip(ex.Message, "選取圖片失敗")
        End Try
    End Sub

End Class
