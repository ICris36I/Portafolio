Imports System.Data.OleDb
Imports System.Data

Public Class Form1
    Private conex As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\OneDrive\Escritorio\Visual Basic\Certamen 3 ejercicio\BDlibros.mdb")
    Private sentSQL As OleDbCommand
    Private leer As OleDbDataReader
    Public boton As String
    Sub connect()
        Try
            conex.Open()
            MsgBox("Conectaito")
        Catch ex As Exception
            MsgBox("ERROR" & ex.Message)
        End Try
    End Sub
    Sub llenacombo()
        Dim slqL As String = ("SELECT descripL FROM lib")
        Try

            sentSQL = New OleDbCommand(slqL, conex)
            leer = sentSQL.ExecuteReader()
            While leer.Read()
                cmbLibros.Items.Add(leer("descripL")).ToString()
            End While
            leer.Close()
        Catch ex As Exception

        End Try

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connect()
        llenacombo()
    End Sub

    Private Sub cmdSalir_Click(sender As Object, e As EventArgs) Handles cmdSalir.Click
        End

    End Sub

    Private Sub cmdBoleta_Click(sender As Object, e As EventArgs) Handles cmdBoleta.Click
        Dim seleccion As String = cmbLibros.SelectedItem.ToString()

        Me.Hide()
        Form2.Show()
        Dim pepe As String
        pepe = "HOLA"
        Dim formulario As New Form2()


        MessageBox.Show("Libros escogidos: " & boton, "El pepe", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)


    End Sub

    Function ValorLibro(descripL As String) As Integer
        Try
            Dim valor As Integer
            Dim sqlw As String = "SELECT precio FROM lib WHERE descripL= '" & descripL & "'"
            sentSQL = New OleDbCommand(sqlw, conex)
            leer = sentSQL.ExecuteReader
            leer.Read()
            valor = leer("precio")
            Return valor
        Catch ex As Exception
            MsgBox("ERROR: ", ex.Message)
            Return 0
        End Try
    End Function

    Private Sub cmdCarro_Click(sender As Object, e As EventArgs) Handles cmdCarro.Click
        boton = boton + " " + cmbLibros.Text

    End Sub
End Class
