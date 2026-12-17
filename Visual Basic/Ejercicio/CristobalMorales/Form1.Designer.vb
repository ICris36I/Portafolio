<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtnombre = New System.Windows.Forms.TextBox()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.txtFono = New System.Windows.Forms.TextBox()
        Me.chkPapasFritas = New System.Windows.Forms.CheckBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.chkBebida = New System.Windows.Forms.CheckBox()
        Me.chkArosCebo = New System.Windows.Forms.CheckBox()
        Me.cmdSalir = New System.Windows.Forms.Button()
        Me.chkBoleta = New System.Windows.Forms.Button()
        Me.ComboBoxDeliveryServir = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.RadioButtonItaliano = New System.Windows.Forms.RadioButton()
        Me.RadioButton2Completo = New System.Windows.Forms.RadioButton()
        Me.RadioButton3Panchito = New System.Windows.Forms.RadioButton()
        Me.RadioButton4AS = New System.Windows.Forms.RadioButton()
        Me.RadioButton5Rodeo = New System.Windows.Forms.RadioButton()
        Me.RadioButton6Crispi = New System.Windows.Forms.RadioButton()
        Me.ListBox1MedioDePago = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(66, 47)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombre"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(66, 84)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Dirección"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(66, 115)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(31, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Fono"
        '
        'txtnombre
        '
        Me.txtnombre.Location = New System.Drawing.Point(124, 44)
        Me.txtnombre.Name = "txtnombre"
        Me.txtnombre.Size = New System.Drawing.Size(100, 20)
        Me.txtnombre.TabIndex = 3
        '
        'txtDireccion
        '
        Me.txtDireccion.Location = New System.Drawing.Point(124, 81)
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(100, 20)
        Me.txtDireccion.TabIndex = 4
        '
        'txtFono
        '
        Me.txtFono.Location = New System.Drawing.Point(124, 112)
        Me.txtFono.Name = "txtFono"
        Me.txtFono.Size = New System.Drawing.Size(100, 20)
        Me.txtFono.TabIndex = 5
        '
        'chkPapasFritas
        '
        Me.chkPapasFritas.AutoSize = True
        Me.chkPapasFritas.Location = New System.Drawing.Point(610, 271)
        Me.chkPapasFritas.Name = "chkPapasFritas"
        Me.chkPapasFritas.Size = New System.Drawing.Size(84, 17)
        Me.chkPapasFritas.TabIndex = 12
        Me.chkPapasFritas.Text = "Papas Fritas"
        Me.chkPapasFritas.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(616, 47)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 13)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Tipo Completo"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(621, 242)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(58, 13)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "Agregados"
        '
        'chkBebida
        '
        Me.chkBebida.AutoSize = True
        Me.chkBebida.Location = New System.Drawing.Point(610, 307)
        Me.chkBebida.Name = "chkBebida"
        Me.chkBebida.Size = New System.Drawing.Size(59, 17)
        Me.chkBebida.TabIndex = 15
        Me.chkBebida.Text = "Bebida"
        Me.chkBebida.UseVisualStyleBackColor = True
        '
        'chkArosCebo
        '
        Me.chkArosCebo.AutoSize = True
        Me.chkArosCebo.Location = New System.Drawing.Point(610, 342)
        Me.chkArosCebo.Name = "chkArosCebo"
        Me.chkArosCebo.Size = New System.Drawing.Size(100, 17)
        Me.chkArosCebo.TabIndex = 16
        Me.chkArosCebo.Text = "Aros de Cebolla"
        Me.chkArosCebo.UseVisualStyleBackColor = True
        '
        'cmdSalir
        '
        Me.cmdSalir.Location = New System.Drawing.Point(614, 418)
        Me.cmdSalir.Name = "cmdSalir"
        Me.cmdSalir.Size = New System.Drawing.Size(95, 32)
        Me.cmdSalir.TabIndex = 17
        Me.cmdSalir.Text = "&Salir"
        Me.cmdSalir.UseVisualStyleBackColor = True
        '
        'chkBoleta
        '
        Me.chkBoleta.Location = New System.Drawing.Point(90, 422)
        Me.chkBoleta.Name = "chkBoleta"
        Me.chkBoleta.Size = New System.Drawing.Size(87, 25)
        Me.chkBoleta.TabIndex = 18
        Me.chkBoleta.Text = "Boleta"
        Me.chkBoleta.UseVisualStyleBackColor = True
        '
        'ComboBoxDeliveryServir
        '
        Me.ComboBoxDeliveryServir.FormattingEnabled = True
        Me.ComboBoxDeliveryServir.Items.AddRange(New Object() {"Delivery", "Servir"})
        Me.ComboBoxDeliveryServir.Location = New System.Drawing.Point(124, 239)
        Me.ComboBoxDeliveryServir.Name = "ComboBoxDeliveryServir"
        Me.ComboBoxDeliveryServir.Size = New System.Drawing.Size(60, 21)
        Me.ComboBoxDeliveryServir.TabIndex = 19
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(34, 242)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(84, 13)
        Me.Label6.TabIndex = 20
        Me.Label6.Text = "Delivery o Servir"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(39, 169)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(79, 13)
        Me.Label7.TabIndex = 23
        Me.Label7.Text = "Medio de Pago"
        '
        'RadioButtonItaliano
        '
        Me.RadioButtonItaliano.AutoSize = True
        Me.RadioButtonItaliano.Location = New System.Drawing.Point(619, 78)
        Me.RadioButtonItaliano.Name = "RadioButtonItaliano"
        Me.RadioButtonItaliano.Size = New System.Drawing.Size(59, 17)
        Me.RadioButtonItaliano.TabIndex = 24
        Me.RadioButtonItaliano.TabStop = True
        Me.RadioButtonItaliano.Text = "Italiano"
        Me.RadioButtonItaliano.UseVisualStyleBackColor = True
        '
        'RadioButton2Completo
        '
        Me.RadioButton2Completo.AutoSize = True
        Me.RadioButton2Completo.Location = New System.Drawing.Point(620, 101)
        Me.RadioButton2Completo.Name = "RadioButton2Completo"
        Me.RadioButton2Completo.Size = New System.Drawing.Size(69, 17)
        Me.RadioButton2Completo.TabIndex = 25
        Me.RadioButton2Completo.TabStop = True
        Me.RadioButton2Completo.Text = "Completo"
        Me.RadioButton2Completo.UseVisualStyleBackColor = True
        '
        'RadioButton3Panchito
        '
        Me.RadioButton3Panchito.AutoSize = True
        Me.RadioButton3Panchito.Location = New System.Drawing.Point(620, 124)
        Me.RadioButton3Panchito.Name = "RadioButton3Panchito"
        Me.RadioButton3Panchito.Size = New System.Drawing.Size(67, 17)
        Me.RadioButton3Panchito.TabIndex = 26
        Me.RadioButton3Panchito.TabStop = True
        Me.RadioButton3Panchito.Text = "Panchito"
        Me.RadioButton3Panchito.UseVisualStyleBackColor = True
        '
        'RadioButton4AS
        '
        Me.RadioButton4AS.AutoSize = True
        Me.RadioButton4AS.Location = New System.Drawing.Point(620, 147)
        Me.RadioButton4AS.Name = "RadioButton4AS"
        Me.RadioButton4AS.Size = New System.Drawing.Size(39, 17)
        Me.RadioButton4AS.TabIndex = 27
        Me.RadioButton4AS.TabStop = True
        Me.RadioButton4AS.Text = "AS"
        Me.RadioButton4AS.UseVisualStyleBackColor = True
        '
        'RadioButton5Rodeo
        '
        Me.RadioButton5Rodeo.AutoSize = True
        Me.RadioButton5Rodeo.Location = New System.Drawing.Point(620, 170)
        Me.RadioButton5Rodeo.Name = "RadioButton5Rodeo"
        Me.RadioButton5Rodeo.Size = New System.Drawing.Size(57, 17)
        Me.RadioButton5Rodeo.TabIndex = 28
        Me.RadioButton5Rodeo.TabStop = True
        Me.RadioButton5Rodeo.Text = "Rodeo"
        Me.RadioButton5Rodeo.UseVisualStyleBackColor = True
        '
        'RadioButton6Crispi
        '
        Me.RadioButton6Crispi.AutoSize = True
        Me.RadioButton6Crispi.Location = New System.Drawing.Point(619, 193)
        Me.RadioButton6Crispi.Name = "RadioButton6Crispi"
        Me.RadioButton6Crispi.Size = New System.Drawing.Size(50, 17)
        Me.RadioButton6Crispi.TabIndex = 29
        Me.RadioButton6Crispi.TabStop = True
        Me.RadioButton6Crispi.Text = "Crispi"
        Me.RadioButton6Crispi.UseVisualStyleBackColor = True
        '
        'ListBox1MedioDePago
        '
        Me.ListBox1MedioDePago.FormattingEnabled = True
        Me.ListBox1MedioDePago.Items.AddRange(New Object() {"Debito", "Credito", "Juna", "Efectivo"})
        Me.ListBox1MedioDePago.Location = New System.Drawing.Point(124, 165)
        Me.ListBox1MedioDePago.Name = "ListBox1MedioDePago"
        Me.ListBox1MedioDePago.Size = New System.Drawing.Size(113, 56)
        Me.ListBox1MedioDePago.TabIndex = 30
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(851, 478)
        Me.Controls.Add(Me.ListBox1MedioDePago)
        Me.Controls.Add(Me.RadioButton6Crispi)
        Me.Controls.Add(Me.RadioButton5Rodeo)
        Me.Controls.Add(Me.RadioButton4AS)
        Me.Controls.Add(Me.RadioButton3Panchito)
        Me.Controls.Add(Me.RadioButton2Completo)
        Me.Controls.Add(Me.RadioButtonItaliano)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.ComboBoxDeliveryServir)
        Me.Controls.Add(Me.chkBoleta)
        Me.Controls.Add(Me.cmdSalir)
        Me.Controls.Add(Me.chkArosCebo)
        Me.Controls.Add(Me.chkBebida)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.chkPapasFritas)
        Me.Controls.Add(Me.txtFono)
        Me.Controls.Add(Me.txtDireccion)
        Me.Controls.Add(Me.txtnombre)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtnombre As TextBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents txtFono As TextBox
    Friend WithEvents chkPapasFritas As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents chkBebida As CheckBox
    Friend WithEvents chkArosCebo As CheckBox
    Friend WithEvents cmdSalir As Button
    Friend WithEvents chkBoleta As Button
    Friend WithEvents ComboBoxDeliveryServir As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents RadioButtonItaliano As RadioButton
    Friend WithEvents RadioButton2Completo As RadioButton
    Friend WithEvents RadioButton3Panchito As RadioButton
    Friend WithEvents RadioButton4AS As RadioButton
    Friend WithEvents RadioButton5Rodeo As RadioButton
    Friend WithEvents RadioButton6Crispi As RadioButton
    Friend WithEvents ListBox1MedioDePago As ListBox
End Class
