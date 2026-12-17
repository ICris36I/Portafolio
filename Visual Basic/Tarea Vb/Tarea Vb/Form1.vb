Imports System.IO.Packaging
Imports System.Reflection.Emit
Imports System.Runtime.Intrinsics.Wasm

Public Class Form1
    Dim a, b, c, d, f, g, h, i, j, k, l, m As String

    Private Sub cmdVerImagen_Click(sender As Object, e As EventArgs) Handles cmdVerImagen.Click
        Me.Hide()
        Form2.Show()

    End Sub

    Private Sub cmdSalir_Click(sender As Object, e As EventArgs) Handles cmdSalir.Click
        End

    End Sub

    Private Sub cmdMostrar_Click(sender As Object, e As EventArgs) Handles cmdMostrar.Click
        If chkDragon.Checked = True Then
            a = a + 54990
            b = "DRAGON BALL: SPARKING! ZERO"
        End If
        If chkElden.Checked = True Then
            a = a + 38490
            c = " ELDEN RING"
        End If
        If chkGuilty.Checked = True Then
            a = a + 30000
            d = " GUILTY GEAR -STRIVE-"
        End If
        If chkMortal.Checked = True Then
            a = a + 36990
            f = " MORTAL KOMBAT 1"
        End If
        If chkSpiderman.Checked = True Then
            a = a + 42000
            g = " MARVEL'S SPIDER-MAN REMASTERED"
        End If
        If RadioButtonNormal.Checked = True Then
            a = a + 0
            h = "Normal"
        ElseIf RadioButtonDeluxe.Checked = True Then
            a = a + 15000
            h = "Deluxe"
        Else
            a = a + 30000
            h = "Definitive"
        End If

        If ListBox1.SelectedItem = "Pack de Musicas" Then
            a = a + 5000
            i = "Pack de Musicas"
        ElseIf ListBox1.SelectedItem = "Contenido Exclusivo" Then
            a = a + 3000
            i = "Contenido Exclusivo"
        Else
            a = a + 4000
            i = "Mejoras Inmediatas"
        End If

        MessageBox.Show("Valor Final: " & a & vbCrLf & "Juegos Comprados: " & b & c & d & f & g & vbCrLf & "Versión del juego/s: " & h & vbCrLf & "Complementos: " & i, "Precio Juego/s", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

    End Sub
End Class
