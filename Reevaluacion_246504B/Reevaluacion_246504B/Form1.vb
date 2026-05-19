Public Class Form1
    Dim temp As Integer = 18
    Dim temp2 As Integer = 24
    Dim temp3 As Integer = 32
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.Text = "Modo Aire Acondicionado" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = False
            Label3.Text = "Temperatura del sistema:  "
            Label4.Text = temp
        ElseIf ComboBox1.Text = "Modo Ventilación" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = False
            Label3.Text = " Temperatura del sistema:  "
            Label4.Text = temp2
        ElseIf ComboBox1.text = "Modo Calefacción" Then
            PictureBox1.Visible = False
            PictureBox2.Visible = True
            Label3.Text = " Temperatura del sistema: "
            Label4.Text = temp3
        End If
    End Sub
End Class
