Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Butsind.Click
        Dim username As String = "Admin"
        Dim password As String = "00000000"
        If Textuser.Text = username And Textpass.Text = password Then
            MessageBox.Show("تم تسجيل الدخول بنجاح")
            Form2_Reservation.Show()
            Me.Hide()
        Else
            MessageBox.Show("اسم المستخدم او كلمه المرور غير صحيحه")
            Textpass.Clear()
            Textpass.Focus()


        End If


    End Sub

    Private Sub Label8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label8.Click

    End Sub
End Class
