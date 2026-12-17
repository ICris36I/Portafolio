Public Class Form2
    Private Sub lblMostrar1_MouseMove(sender As Object, e As MouseEventArgs) Handles lblMostrar1.MouseMove
        PictureBox1.Visible = True

    End Sub

    Private Sub lblOcultar2_MouseMove(sender As Object, e As MouseEventArgs) Handles lblOcultar2.MouseMove
        PictureBox1.Visible = False
    End Sub

    Private Sub Label3_MouseMove(sender As Object, e As MouseEventArgs) Handles lblMostrar2.MouseMove
        PictureBox2.Visible = True

    End Sub

    Private Sub lblOcultar_MouseMove(sender As Object, e As MouseEventArgs) Handles lblOcultar.MouseMove
        PictureBox2.Visible = False


    End Sub

    Private Sub lblMostrar3_MouseMove(sender As Object, e As MouseEventArgs) Handles lblMostrar3.MouseMove
        PictureBox3.Visible = True

    End Sub

    Private Sub lblOcultar3_MouseMove(sender As Object, e As MouseEventArgs) Handles lblOcultar3.MouseMove
        PictureBox3.Visible = False
    End Sub

    Private Sub lblMostrar4_MouseMove(sender As Object, e As MouseEventArgs) Handles lblMostrar4.MouseMove
        PictureBox4.Visible = True

    End Sub

    Private Sub lblOcultar4_MouseMove(sender As Object, e As MouseEventArgs) Handles lblOcultar4.MouseMove
        PictureBox4.Visible = False
    End Sub

    Private Sub lblMostrar5_MouseMove(sender As Object, e As MouseEventArgs) Handles lblMostrar5.MouseMove
        PictureBox5.Visible = True

    End Sub

    Private Sub lblOcultar5_MouseMove(sender As Object, e As MouseEventArgs) Handles lblOcultar5.MouseMove
        PictureBox5.Visible = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles cmdVolver.Click
        Me.Hide()
        Form1.Show()
    End Sub
End Class