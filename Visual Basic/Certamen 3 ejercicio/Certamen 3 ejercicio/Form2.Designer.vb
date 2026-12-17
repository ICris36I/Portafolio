<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        lblSucursal = New Label()
        txtRut = New TextBox()
        txtNombre = New TextBox()
        txtTelefono = New TextBox()
        txtDireccion = New TextBox()
        txtTotalPago = New TextBox()
        txtTotalLibros = New TextBox()
        lstMetodoPago = New ListBox()
        ListBox2 = New ListBox()
        cmdPagar = New Button()
        cmdVolver = New Button()
        cmdSalir = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(42, 90)
        Label1.Name = "Label1"
        Label1.Size = New Size(28, 15)
        Label1.TabIndex = 0
        Label1.Text = "RUT"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(42, 120)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 15)
        Label2.TabIndex = 1
        Label2.Text = "NOMBRE"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(42, 149)
        Label3.Name = "Label3"
        Label3.Size = New Size(64, 15)
        Label3.TabIndex = 2
        Label3.Text = "TELEFONO"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(42, 180)
        Label4.Name = "Label4"
        Label4.Size = New Size(68, 15)
        Label4.TabIndex = 3
        Label4.Text = "DIRECCION"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(42, 212)
        Label5.Name = "Label5"
        Label5.Size = New Size(73, 15)
        Label5.TabIndex = 4
        Label5.Text = "TOTAL PAGO"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(42, 239)
        Label6.Name = "Label6"
        Label6.Size = New Size(80, 15)
        Label6.TabIndex = 5
        Label6.Text = "TOTAL LIBROS"
        ' 
        ' lblSucursal
        ' 
        lblSucursal.AutoSize = True
        lblSucursal.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblSucursal.Location = New Point(342, 40)
        lblSucursal.Name = "lblSucursal"
        lblSucursal.Size = New Size(70, 21)
        lblSucursal.TabIndex = 6
        lblSucursal.Text = "Sucursal"
        ' 
        ' txtRut
        ' 
        txtRut.Location = New Point(136, 87)
        txtRut.Name = "txtRut"
        txtRut.Size = New Size(100, 23)
        txtRut.TabIndex = 7
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(136, 116)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(100, 23)
        txtNombre.TabIndex = 8
        ' 
        ' txtTelefono
        ' 
        txtTelefono.Location = New Point(136, 150)
        txtTelefono.Name = "txtTelefono"
        txtTelefono.Size = New Size(100, 23)
        txtTelefono.TabIndex = 9
        ' 
        ' txtDireccion
        ' 
        txtDireccion.Location = New Point(136, 179)
        txtDireccion.Name = "txtDireccion"
        txtDireccion.Size = New Size(100, 23)
        txtDireccion.TabIndex = 10
        ' 
        ' txtTotalPago
        ' 
        txtTotalPago.Location = New Point(136, 208)
        txtTotalPago.Name = "txtTotalPago"
        txtTotalPago.Size = New Size(100, 23)
        txtTotalPago.TabIndex = 11
        ' 
        ' txtTotalLibros
        ' 
        txtTotalLibros.Location = New Point(136, 240)
        txtTotalLibros.Name = "txtTotalLibros"
        txtTotalLibros.Size = New Size(100, 23)
        txtTotalLibros.TabIndex = 12
        ' 
        ' lstMetodoPago
        ' 
        lstMetodoPago.FormattingEnabled = True
        lstMetodoPago.ItemHeight = 15
        lstMetodoPago.Items.AddRange(New Object() {"Efectivo", "debito", "credito", "transferencia"})
        lstMetodoPago.Location = New Point(615, 101)
        lstMetodoPago.Name = "lstMetodoPago"
        lstMetodoPago.Size = New Size(120, 94)
        lstMetodoPago.TabIndex = 13
        ' 
        ' ListBox2
        ' 
        ListBox2.FormattingEnabled = True
        ListBox2.ItemHeight = 15
        ListBox2.Location = New Point(415, 261)
        ListBox2.Name = "ListBox2"
        ListBox2.Size = New Size(120, 94)
        ListBox2.TabIndex = 14
        ' 
        ' cmdPagar
        ' 
        cmdPagar.Location = New Point(42, 402)
        cmdPagar.Name = "cmdPagar"
        cmdPagar.Size = New Size(75, 23)
        cmdPagar.TabIndex = 15
        cmdPagar.Text = "Pagar"
        cmdPagar.UseVisualStyleBackColor = True
        ' 
        ' cmdVolver
        ' 
        cmdVolver.Location = New Point(342, 402)
        cmdVolver.Name = "cmdVolver"
        cmdVolver.Size = New Size(75, 23)
        cmdVolver.TabIndex = 16
        cmdVolver.Text = "Volver"
        cmdVolver.UseVisualStyleBackColor = True
        ' 
        ' cmdSalir
        ' 
        cmdSalir.Location = New Point(689, 402)
        cmdSalir.Name = "cmdSalir"
        cmdSalir.Size = New Size(75, 23)
        cmdSalir.TabIndex = 17
        cmdSalir.Text = "Salir"
        cmdSalir.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(cmdSalir)
        Controls.Add(cmdVolver)
        Controls.Add(cmdPagar)
        Controls.Add(ListBox2)
        Controls.Add(lstMetodoPago)
        Controls.Add(txtTotalLibros)
        Controls.Add(txtTotalPago)
        Controls.Add(txtDireccion)
        Controls.Add(txtTelefono)
        Controls.Add(txtNombre)
        Controls.Add(txtRut)
        Controls.Add(lblSucursal)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblSucursal As Label
    Friend WithEvents txtRut As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents txtTotalPago As TextBox
    Friend WithEvents txtTotalLibros As TextBox
    Friend WithEvents lstMetodoPago As ListBox
    Friend WithEvents ListBox2 As ListBox
    Friend WithEvents cmdPagar As Button
    Friend WithEvents cmdVolver As Button
    Friend WithEvents cmdSalir As Button
End Class
