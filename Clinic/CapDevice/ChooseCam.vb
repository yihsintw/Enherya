Imports DirectX.Capture

Public Class ChooseCam
    Inherits System.Windows.Forms.Form

#Region " C鏚igo generado por el Dise鎙dor de Windows Forms "

    Public Sub New()
        MyBase.New()

        'El Dise鎙dor de Windows Forms requiere esta llamada.
        InitializeComponent()

        'Agregar cualquier inicializaci鏮 despu廥 de la llamada a InitializeComponent()
        Dim j As Short
        Dim f As Filter

        'Add to cboCamaras available cameras
        cboCamaras.Items.Clear()
        For j = 0 To Dispositivos.VideoInputDevices.Count - 1
            f = Dispositivos.VideoInputDevices(j)
            cboCamaras.Items.Add(f.Name)
        Next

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
    Friend WithEvents cboCamaras As System.Windows.Forms.ComboBox
    Public WithEvents cmdCancel As System.Windows.Forms.Button
    Public WithEvents cmdOK As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.cboCamaras = New System.Windows.Forms.ComboBox
        Me.cmdCancel = New System.Windows.Forms.Button
        Me.cmdOK = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'cboCamaras
        '
        Me.cboCamaras.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboCamaras.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCamaras.Location = New System.Drawing.Point(40, 16)
        Me.cboCamaras.Name = "cboCamaras"
        Me.cboCamaras.Size = New System.Drawing.Size(184, 21)
        Me.cboCamaras.TabIndex = 4
        '
        'cmdCancel
        '
        Me.cmdCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCancel.BackColor = System.Drawing.SystemColors.Control
        Me.cmdCancel.Cursor = System.Windows.Forms.Cursors.Default
        Me.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdCancel.Location = New System.Drawing.Point(168, 56)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.cmdCancel.Size = New System.Drawing.Size(81, 25)
        Me.cmdCancel.TabIndex = 5
        Me.cmdCancel.Text = "取消"
        Me.cmdCancel.UseVisualStyleBackColor = False
        '
        'cmdOK
        '
        Me.cmdOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
        Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
        Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdOK.Location = New System.Drawing.Point(72, 56)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.cmdOK.Size = New System.Drawing.Size(81, 25)
        Me.cmdOK.TabIndex = 3
        Me.cmdOK.Text = "選取"
        Me.cmdOK.UseVisualStyleBackColor = False
        '
        'ChooseCam
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(264, 93)
        Me.Controls.Add(Me.cboCamaras)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.cmdOK)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ChooseCam"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "選擇影像裝置"
        Me.ResumeLayout(False)

    End Sub

#End Region


    Private _deviceName As String
    Public Property deviceName() As String
        Get
            Return _deviceName
        End Get
        Set(ByVal value As String)
            _deviceName = value
        End Set
    End Property

    Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
        'Dim IdVentana As String

        If cboCamaras.SelectedItem = Nothing Then
            MsgBox("請選擇一個可用的視訊裝罝.", MsgBoxStyle.Exclamation, "Error")
            Exit Sub
        End If

        CaptureInformation.Camera = Dispositivos.VideoInputDevices(cboCamaras.SelectedIndex)
        CaptureInformation.CaptureInfo = New Capture(CaptureInformation.Camera, Nothing)
        deviceName = Dispositivos.VideoInputDevices(cboCamaras.SelectedIndex).Name

        Dim camObj As New BeautyDAL.cam_setting
        camObj.computer_name = My.Computer.Name
        camObj.device_name = Dispositivos.VideoInputDevices(cboCamaras.SelectedIndex).Name

        Dim rs As BeautyBase.ReturnStatus = BeautyBase.Factory.UpdateCAMSetting(camObj)
        If rs.IsSuccess Then
            DialogResult = Windows.Forms.DialogResult.OK ' Me.Dispose()
        Else
            BeautyBase.Factory.ShowBalloonTip(rs.message, "設定失敗")
        End If

    End Sub

    Private Sub cmdCancel_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub


End Class
