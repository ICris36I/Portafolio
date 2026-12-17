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
        label = New Label()
        chkDragon = New CheckBox()
        chkElden = New CheckBox()
        chkMortal = New CheckBox()
        chkGuilty = New CheckBox()
        chkSpiderman = New CheckBox()
        cmdMostrar = New Button()
        cmdSalir = New Button()
        cmdVerImagen = New Button()
        RadioButtonNormal = New RadioButton()
        RadioButtonDeluxe = New RadioButton()
        RadioButtonDefinitive = New RadioButton()
        lblVersion = New Label()
        ListBox1 = New ListBox()
        Label1 = New Label()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' label
        ' 
        label.AutoSize = True
        label.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        label.ForeColor = Color.Black
        label.Location = New Point(291, 29)
        label.Name = "label"
        label.Size = New Size(158, 25)
        label.TabIndex = 0
        label.Text = "Tienda de Juegos"
        ' 
        ' chkDragon
        ' 
        chkDragon.AutoSize = True
        chkDragon.Location = New Point(66, 87)
        chkDragon.Name = "chkDragon"
        chkDragon.Size = New Size(200, 19)
        chkDragon.TabIndex = 1
        chkDragon.Text = "DRAGON BALL: SPARKING! ZERO"
        chkDragon.UseVisualStyleBackColor = True
        ' 
        ' chkElden
        ' 
        chkElden.AutoSize = True
        chkElden.Location = New Point(66, 112)
        chkElden.Name = "chkElden"
        chkElden.Size = New Size(91, 19)
        chkElden.TabIndex = 2
        chkElden.Text = "ELDEN RING"
        chkElden.UseVisualStyleBackColor = True
        ' 
        ' chkMortal
        ' 
        chkMortal.AutoSize = True
        chkMortal.Location = New Point(66, 137)
        chkMortal.Name = "chkMortal"
        chkMortal.Size = New Size(129, 19)
        chkMortal.TabIndex = 3
        chkMortal.Text = "MORTAL KOMBAT 1"
        chkMortal.UseVisualStyleBackColor = True
        ' 
        ' chkGuilty
        ' 
        chkGuilty.AutoSize = True
        chkGuilty.Location = New Point(66, 162)
        chkGuilty.Name = "chkGuilty"
        chkGuilty.Size = New Size(143, 19)
        chkGuilty.TabIndex = 4
        chkGuilty.Text = "GUILTY GEAR -STRIVE-"
        chkGuilty.UseVisualStyleBackColor = True
        ' 
        ' chkSpiderman
        ' 
        chkSpiderman.AutoSize = True
        chkSpiderman.Location = New Point(66, 187)
        chkSpiderman.Name = "chkSpiderman"
        chkSpiderman.Size = New Size(227, 19)
        chkSpiderman.TabIndex = 5
        chkSpiderman.Text = "MARVEL'S SPIDER-MAN REMASTERED"
        chkSpiderman.UseVisualStyleBackColor = True
        ' 
        ' cmdMostrar
        ' 
        cmdMostrar.Location = New Point(43, 395)
        cmdMostrar.Name = "cmdMostrar"
        cmdMostrar.Size = New Size(75, 23)
        cmdMostrar.TabIndex = 6
        cmdMostrar.Text = "Mostrar"
        cmdMostrar.UseVisualStyleBackColor = True
        ' 
        ' cmdSalir
        ' 
        cmdSalir.Location = New Point(682, 395)
        cmdSalir.Name = "cmdSalir"
        cmdSalir.Size = New Size(75, 23)
        cmdSalir.TabIndex = 7
        cmdSalir.Text = "Salir"
        cmdSalir.UseVisualStyleBackColor = True
        ' 
        ' cmdVerImagen
        ' 
        cmdVerImagen.Location = New Point(107, 280)
        cmdVerImagen.Name = "cmdVerImagen"
        cmdVerImagen.Size = New Size(75, 23)
        cmdVerImagen.TabIndex = 8
        cmdVerImagen.Text = "Imagenes"
        cmdVerImagen.UseVisualStyleBackColor = True
        ' 
        ' RadioButtonNormal
        ' 
        RadioButtonNormal.AutoSize = True
        RadioButtonNormal.Location = New Point(608, 112)
        RadioButtonNormal.Name = "RadioButtonNormal"
        RadioButtonNormal.Size = New Size(65, 19)
        RadioButtonNormal.TabIndex = 9
        RadioButtonNormal.TabStop = True
        RadioButtonNormal.Text = "Normal"
        RadioButtonNormal.UseVisualStyleBackColor = True
        ' 
        ' RadioButtonDeluxe
        ' 
        RadioButtonDeluxe.AutoSize = True
        RadioButtonDeluxe.Location = New Point(608, 136)
        RadioButtonDeluxe.Name = "RadioButtonDeluxe"
        RadioButtonDeluxe.Size = New Size(61, 19)
        RadioButtonDeluxe.TabIndex = 10
        RadioButtonDeluxe.TabStop = True
        RadioButtonDeluxe.Text = "Deluxe"
        RadioButtonDeluxe.UseVisualStyleBackColor = True
        ' 
        ' RadioButtonDefinitive
        ' 
        RadioButtonDefinitive.AutoSize = True
        RadioButtonDefinitive.Location = New Point(608, 161)
        RadioButtonDefinitive.Name = "RadioButtonDefinitive"
        RadioButtonDefinitive.Size = New Size(75, 19)
        RadioButtonDefinitive.TabIndex = 11
        RadioButtonDefinitive.TabStop = True
        RadioButtonDefinitive.Text = "Definitive"
        RadioButtonDefinitive.UseVisualStyleBackColor = True
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblVersion.Location = New Point(574, 80)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(176, 25)
        lblVersion.TabIndex = 12
        lblVersion.Text = "Versión del Juego/s"
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 15
        ListBox1.Items.AddRange(New Object() {"Pack de Musicas", "Contenido Exclusivo", "Mejoras Inmediatas Dentro del Juego"})
        ListBox1.Location = New Point(564, 260)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(214, 94)
        ListBox1.TabIndex = 13
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(574, 216)
        Label1.Name = "Label1"
        Label1.Size = New Size(194, 25)
        Label1.TabIndex = 14
        Label1.Text = "Complementos Extras"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(30, 243)
        Label2.Name = "Label2"
        Label2.Size = New Size(236, 25)
        Label2.TabIndex = 15
        Label2.Text = "Ver Portadas de los Juegos"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(ListBox1)
        Controls.Add(lblVersion)
        Controls.Add(RadioButtonDefinitive)
        Controls.Add(RadioButtonDeluxe)
        Controls.Add(RadioButtonNormal)
        Controls.Add(cmdVerImagen)
        Controls.Add(cmdSalir)
        Controls.Add(cmdMostrar)
        Controls.Add(chkSpiderman)
        Controls.Add(chkGuilty)
        Controls.Add(chkMortal)
        Controls.Add(chkElden)
        Controls.Add(chkDragon)
        Controls.Add(label)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents label As Label
    Friend WithEvents chkDragon As CheckBox
    Friend WithEvents chkElden As CheckBox
    Friend WithEvents chkMortal As CheckBox
    Friend WithEvents chkGuilty As CheckBox
    Friend WithEvents chkSpiderman As CheckBox
    Friend WithEvents cmdMostrar As Button
    Friend WithEvents cmdSalir As Button
    Friend WithEvents cmdVerImagen As Button
    Friend WithEvents RadioButtonNormal As RadioButton
    Friend WithEvents RadioButtonDeluxe As RadioButton
    Friend WithEvents RadioButtonDefinitive As RadioButton
    Friend WithEvents lblVersion As Label
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label

End Class
