Imports System.Data.OleDb

Public Class Form2
    Public pepe As String
    Private conex As New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\user\OneDrive\Escritorio\Visual Basic\BDlibros.mdb")
    Private sentSQL As OleDbCommand
    Private leer As OleDbDataReader
    Sub connect()
        Try
            conex.Open()
            MsgBox("Conectaito")
        Catch ex As Exception
            MsgBox("ERROR" & ex.Message)
        End Try
    End Sub
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub cmdSalir_Click(sender As Object, e As EventArgs) Handles cmdSalir.Click
        End
        conex.Close()

    End Sub
    Sub guardar(totPago As Integer)
        Try
            Dim sqlI As String = "INSERT INTO Cliente(rut, nombre, direccion, fono, totPago)VALUES('" & txtRut.Text & "', '" & txtNombre.Text & "', '" & txtDireccion.Text & "', '" & txtTelefono.Text & "', " & totPago & ")"
            sentSQL = New OleDbCommand(sqlI, conex)
            leer = sentSQL.ExecuteReader
            MsgBox("Datos Guardados")
        Catch ex As Exception
            MsgBox("ERROR PAPITO: " & ex.Message)
        End Try

    End Sub
    Private Sub cmdVolver_Click(sender As Object, e As EventArgs) Handles cmdVolver.Click
        Me.Hide()
        Form1.Show()
    End Sub
End Class