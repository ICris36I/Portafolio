Public Class Form1
    Dim a, b, c, d, e, f, t, agregadonom1, agregadonom2, agregadonom3 As String
    Dim o, p, q, r, s, total, completo, agregado, descuentototal As Integer
    Dim descuento As Double
    Private Sub cmdSalir_Click(sender As Object, e As EventArgs) Handles cmdSalir.Click
        End

    End Sub

    Private Sub chkBoleta_Click(sender As Object, e As EventArgs) Handles chkBoleta.Click
        a = InputBox("Ingrese Propina", "Propina")
        If a = "" Then
            MsgBox("No se ingresó Propina")
            Exit Sub

        End If

        b = txtnombre.Text
        c = txtDireccion.Text
        d = txtFono.Text

        If RadioButtonItaliano.Checked = True Then
            completo = completo + 2000

        ElseIf RadioButton2Completo.Checked = True Then
            completo = completo + 2000
        ElseIf RadioButton3Panchito.Checked = True Then
            completo = completo + 1800
        ElseIf RadioButton4AS.Checked = True Then
            completo = completo + 3500
        ElseIf RadioButton5Rodeo.Checked = True Then
            completo = completo + 2200
        ElseIf RadioButton6Crispi.Checked = True Then
            completo = completo + 3000
        End If

        If chkPapasFritas.Checked = True Then
            agregado = agregado + 1500
            agregadonom1 = " Papas Fritas "

        End If
        If chkBebida.Checked = True Then
            agregado = agregado + 2000
            agregadonom2 = " Bebida "
        End If
        If chkArosCebo.Checked = True Then
            agregado = agregado + 3000
            agregadonom3 = " Aros de Cebolla "
        End If


        If ListBox1MedioDePago.SelectedItem = "Debito" Then
            descuentototal = total * (0.05)
            t = "Descuento del 15%"
        End If
        If ListBox1MedioDePago.SelectedItem = "Credito" Then
            descuentototal = total + (0)
            t = "No aplica descuento "

        End If
        If ListBox1MedioDePago.SelectedItem = "Juna" Then
            descuentototal = total * (0.5)
            t = "Descuento del 50%"

        End If
        If ListBox1MedioDePago.SelectedItem = "Efectivo" Then
            descuentototal = total * (0.1)
            t = "Descuento del 10%"
        End If




        total = agregado + completo + a + descuentototal





        MessageBox.Show("Nombre: " & b & vbCrLf & "Dirección: " & c & vbCrLf & "Fono: " & d & vbCrLf & "Precio del Completo " & completo & vbCrLf & "Agregado" & agregadonom1 & agregadonom2 & agregadonom3 & vbCrLf & t & vbCrLf & "Total: " & total, "Completos", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
    End Sub
End Class
