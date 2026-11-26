Imports BeautyBase
Imports BeautyDAL

Public Class frmAddrGen

    Private _zip_code As String
    Public Property zip_code() As String
        Get
            Return _zip_code
        End Get
        Set(ByVal value As String)
            _zip_code = value
        End Set
    End Property

    Private _full_address As String
    Public Property full_address() As String
        Get
            Return _full_address
        End Get
        Set(ByVal value As String)
            _full_address = value
        End Set
    End Property

    Private Sub txtZipCode_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtZipCode.ValueChanged
        Dim strZipCode As String = Trim(txtZipCode.Text & "")
        If strZipCode.Length = 3 Then
            Dim qry = Factory.GetZipCodeArea(strZipCode)
            If qry.Count > 0 Then
                cbxArea.Value = qry(0).code
                cbxSection.Value = strZipCode
            End If
        ElseIf strZipCode.Length = 5 Then
            If cbxArea.SelectedIndex > -1 AndAlso cbxSection.SelectedIndex > -1 Then
                cbxStreet.Value = strZipCode
            End If
        End If
        zip_code = strZipCode
    End Sub

    Private Sub frmAddrGen_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cbxArea.DataSource = Factory.GetZipCodeArea()
        cbxArea.DisplayMember = "descr"
        cbxArea.ValueMember = "code"

        cbxSection.DataSource = Factory.GetZipCodeSection()
        cbxSection.DisplayMember = "descr"
        cbxSection.ValueMember = "code"
    End Sub

    Private Sub cbxArea_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxArea.ValueChanged
        Dim strArea As String = cbxArea.Value
        Dim qry = Factory.GetZipCodeSection(strArea)
        cbxSection.DataSource = qry
        cbxSection.DisplayMember = "descr"
        cbxSection.ValueMember = "code"
        If Not String.IsNullOrEmpty(txtZipCode.Value) AndAlso txtZipCode.Text.Length >= 3 Then
            cbxSection.Value = txtZipCode.Text.Substring(0, 3)
        End If

        If cbxArea.SelectedIndex > -1 Then
            CombineAddress()
        End If
    End Sub

    Private Sub cbxSection_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxSection.ValueChanged
        If cbxSection.SelectedIndex > -1 Then
            Dim zipcode As String = cbxSection.Value
            txtZipCode.Value = zipcode

            Dim qry = Factory.GetZipCodeArea(zipcode)
            If qry.Count > 0 Then
                cbxArea.Value = qry(0).code
            End If

            If cbxArea.SelectedIndex > -1 Then
                Dim qry1 = Factory.GetZipCodeStreet(cbxArea.Value, cbxSection.Text)
                cbxStreet.DataSource = qry1
                cbxStreet.DisplayMember = "descr"
                cbxStreet.ValueMember = "code"
            End If

            CombineAddress()
        End If
    End Sub

    Private Sub cbxStreet_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbxStreet.ValueChanged
        If cbxStreet.SelectedIndex > -1 Then
            Dim strStreet As String = cbxStreet.Text.Split("-")(0)
            Dim strZipCode As String = cbxStreet.Value
            txtZipCode.Text = strZipCode

            CombineAddress()
        End If
    End Sub

    Sub CombineAddress()
        Dim strArea As String = ""
        Dim strSection As String = ""
        Dim strStreet As String = ""

        If cbxArea.SelectedIndex > -1 Then
            strArea = cbxArea.Text
        End If

        If cbxSection.SelectedIndex > -1 Then
            strSection = cbxSection.Text
        End If

        If cbxStreet.SelectedIndex > -1 Then
            strStreet = cbxStreet.Text.Split("-")(0)
        End If

        txtAddress.Text = String.Format("{0}{1}{2}", strArea, strSection, strStreet)
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        zip_code = txtZipCode.Text
        full_address = txtAddress.Text
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub txtAddress_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAddress.ValueChanged

    End Sub
End Class