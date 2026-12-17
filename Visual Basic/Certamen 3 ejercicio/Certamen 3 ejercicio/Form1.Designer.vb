<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        cmbLibros = New ComboBox()
        rdbViña = New RadioButton()
        rdbValpo = New RadioButton()
        rdbQuilpue = New RadioButton()
        cmdBoleta = New Button()
        cmdSalir = New Button()
        cmdCarro = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(106, 52)
        Label1.Name = "Label1"
        Label1.Size = New Size(36, 15)
        Label1.TabIndex = 0
        Label1.Text = "libros"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(397, 122)
        Label2.Name = "Label2"
        Label2.Size = New Size(61, 15)
        Label2.TabIndex = 1
        Label2.Text = "sucursales"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(684, 373)
        Label3.Name = "Label3"
        Label3.Size = New Size(31, 15)
        Label3.TabIndex = 2
        Label3.Text = "total"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(684, 408)
        Label4.Name = "Label4"
        Label4.Size = New Size(36, 15)
        Label4.TabIndex = 3
        Label4.Text = "libros"
        ' 
        ' cmbLibros
        ' 
        cmbLibros.FormattingEnabled = True
        cmbLibros.Location = New Point(60, 85)
        cmbLibros.Name = "cmbLibros"
        cmbLibros.Size = New Size(121, 23)
        cmbLibros.TabIndex = 4
        ' 
        ' rdbViña
        ' 
        rdbViña.AutoSize = True
        rdbViña.Location = New Point(397, 150)
        rdbViña.Name = "rdbViña"
        rdbViña.Size = New Size(48, 19)
        rdbViña.TabIndex = 5
        rdbViña.TabStop = True
        rdbViña.Text = "Viña"
        rdbViña.UseVisualStyleBackColor = True
        ' 
        ' rdbValpo
        ' 
        rdbValpo.AutoSize = True
        rdbValpo.Location = New Point(397, 179)
        rdbValpo.Name = "rdbValpo"
        rdbValpo.Size = New Size(54, 19)
        rdbValpo.TabIndex = 6
        rdbValpo.TabStop = True
        rdbValpo.Text = "Valpo"
        rdbValpo.UseVisualStyleBackColor = True
        ' 
        ' rdbQuilpue
        ' 
        rdbQuilpue.AutoSize = True
        rdbQuilpue.Location = New Point(397, 204)
        rdbQuilpue.Name = "rdbQuilpue"
        rdbQuilpue.Size = New Size(67, 19)
        rdbQuilpue.TabIndex = 7
        rdbQuilpue.TabStop = True
        rdbQuilpue.Text = "Quilpue"
        rdbQuilpue.UseVisualStyleBackColor = True
        ' 
        ' cmdBoleta
        ' 
        cmdBoleta.Location = New Point(60, 390)
        cmdBoleta.Name = "cmdBoleta"
        cmdBoleta.Size = New Size(75, 23)
        cmdBoleta.TabIndex = 8
        cmdBoleta.Text = "Boleta"
        cmdBoleta.UseVisualStyleBackColor = True
        ' 
        ' cmdSalir
        ' 
        cmdSalir.Location = New Point(370, 390)
        cmdSalir.Name = "cmdSalir"
        cmdSalir.Size = New Size(75, 23)
        cmdSalir.TabIndex = 9
        cmdSalir.Text = "Salir"
        cmdSalir.UseVisualStyleBackColor = True
        ' 
        ' cmdCarro
        ' 
        cmdCarro.Location = New Point(684, 118)
        cmdCarro.Name = "cmdCarro"
        cmdCarro.Size = New Size(75, 51)
        cmdCarro.TabIndex = 10
        cmdCarro.Text = "Carrito"
        cmdCarro.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(cmdCarro)
        Controls.Add(cmdSalir)
        Controls.Add(cmdBoleta)
        Controls.Add(rdbQuilpue)
        Controls.Add(rdbValpo)
        Controls.Add(rdbViña)
        Controls.Add(cmbLibros)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbLibros As ComboBox
    Friend WithEvents rdbViña As RadioButton
    Friend WithEvents rdbValpo As RadioButton
    Friend WithEvents rdbQuilpue As RadioButton
    Friend WithEvents cmdBoleta As Button
    Friend WithEvents cmdSalir As Button
    Friend WithEvents cmdCarro As Button

End Class
