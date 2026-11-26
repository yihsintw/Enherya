Imports BeautyDAL
Imports BeautyBase
Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Using db As New BeautyClassesDataContext
        '    Dim qry = db.customer_1s.ToList()
        '    Dim cust As customer
        '    For Each item In qry
        '        cust = New customer
        '        cust.cust_id = item.cust_id
        '        cust.cust_name = Trim(item.cust_name & "")
        '        cust.address = Trim(item.address & "")
        '        cust.phone_home = Trim(item.phone_home & "")
        '        cust.phone_work = Trim(item.phone_work & "")
        '        cust.phone_mobile = Trim(item.phone_mobile & "")
        '        cust.email = Trim(item.email & "")
        '        cust.remark = item.memo
        '        cust.create_date = DateTime.Now()
        '        If item.birthday IsNot Nothing Then
        '            Dim arr = item.birthday.Split("-")
        '            Dim yr As Integer
        '            If arr(0) = "00" Then
        '                yr = 1988
        '            Else
        '                yr = Convert.ToInt32(arr(0)) + 1911
        '            End If

        '            Dim mn As Integer = Convert.ToInt32(arr(1))

        '            Dim d As Integer = Convert.ToInt32(arr(2))

        '            cust.birthday = New DateTime(yr, mn, d)
        '            Dim minDate As New DateTime(1753, 1, 1)
        '            Dim maxdate As New DateTime(9999, 12, 31)

        '        End If

        '        Try
        '            db.customers.InsertOnSubmit(cust)
        '            db.SubmitChanges()
        '        Catch ex As Exception
        '            Dim aa As String = cust.birthday
        '        End Try
        '    Next

        'End Using
    End Sub
End Class
