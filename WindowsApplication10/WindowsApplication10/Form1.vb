Public Class Form1
    Dim a As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = "Mohamed "
        TextBox2.Text = "Massad "
        TextBox3.Text = "Mohamed"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        a = TextBox2.Text
        Dim middle As String
        middle = a.Substring(0, 6)
        TextBox4.Text = middle
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        a = TextBox1.Text & TextBox2.Text & TextBox3.Text
        Dim x As String
        x = a.Remove(15, 7)
        TextBox4.Text = x

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        a = TextBox1.Text & TextBox2.Text & TextBox3.Text
        Dim newstr As String
        newstr = a.Insert(0, "Massad ")
        TextBox4.Text = newstr

    End Sub
End Class
