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
        Label5 = New Label()
        Panel1 = New Panel()
        NoEspecifica = New RadioButton()
        rbFemenino = New RadioButton()
        rbMasculino = New RadioButton()
        txtRut = New TextBox()
        txtNombre = New TextBox()
        txtApellido = New TextBox()
        txtCiudad = New TextBox()
        txtObservacion = New TextBox()
        Label6 = New Label()
        Label7 = New Label()
        cbComuna = New ComboBox()
        btnBuscar = New Button()
        btnGuardar = New Button()
        btnEliminar = New Button()
        btnActualizar = New Button()
        btnVerDatos = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(37, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(28, 15)
        Label1.TabIndex = 0
        Label1.Text = "Rut:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(71, 58)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nombres:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(71, 90)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 15)
        Label3.TabIndex = 2
        Label3.Text = "Apellidos:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(26, 16)
        Label4.Name = "Label4"
        Label4.Size = New Size(32, 15)
        Label4.TabIndex = 3
        Label4.Text = "Sexo"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(24, 251)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 15)
        Label5.TabIndex = 4
        Label5.Text = "Comuna:"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(NoEspecifica)
        Panel1.Controls.Add(rbFemenino)
        Panel1.Controls.Add(rbMasculino)
        Panel1.Controls.Add(Label4)
        Panel1.Location = New Point(12, 119)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(383, 118)
        Panel1.TabIndex = 5
        ' 
        ' NoEspecifica
        ' 
        NoEspecifica.AutoSize = True
        NoEspecifica.Location = New Point(276, 76)
        NoEspecifica.Name = "NoEspecifica"
        NoEspecifica.Size = New Size(96, 19)
        NoEspecifica.TabIndex = 6
        NoEspecifica.TabStop = True
        NoEspecifica.Text = "No especifica"
        NoEspecifica.UseVisualStyleBackColor = True
        ' 
        ' rbFemenino
        ' 
        rbFemenino.AutoSize = True
        rbFemenino.Location = New Point(154, 77)
        rbFemenino.Name = "rbFemenino"
        rbFemenino.Size = New Size(78, 19)
        rbFemenino.TabIndex = 5
        rbFemenino.TabStop = True
        rbFemenino.Text = "Femenino"
        rbFemenino.UseVisualStyleBackColor = True
        ' 
        ' rbMasculino
        ' 
        rbMasculino.AutoSize = True
        rbMasculino.Location = New Point(33, 76)
        rbMasculino.Name = "rbMasculino"
        rbMasculino.Size = New Size(80, 19)
        rbMasculino.TabIndex = 4
        rbMasculino.TabStop = True
        rbMasculino.Text = "Masculino"
        rbMasculino.UseVisualStyleBackColor = True
        ' 
        ' txtRut
        ' 
        txtRut.Location = New Point(71, 9)
        txtRut.Name = "txtRut"
        txtRut.Size = New Size(122, 23)
        txtRut.TabIndex = 6
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(136, 58)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(209, 23)
        txtNombre.TabIndex = 7
        ' 
        ' txtApellido
        ' 
        txtApellido.Location = New Point(136, 90)
        txtApellido.Name = "txtApellido"
        txtApellido.Size = New Size(209, 23)
        txtApellido.TabIndex = 8
        ' 
        ' txtCiudad
        ' 
        txtCiudad.Location = New Point(136, 297)
        txtCiudad.Name = "txtCiudad"
        txtCiudad.Size = New Size(209, 23)
        txtCiudad.TabIndex = 9
        ' 
        ' txtObservacion
        ' 
        txtObservacion.Location = New Point(136, 342)
        txtObservacion.Name = "txtObservacion"
        txtObservacion.Size = New Size(209, 23)
        txtObservacion.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(35, 305)
        Label6.Name = "Label6"
        Label6.Size = New Size(48, 15)
        Label6.TabIndex = 11
        Label6.Text = "Ciudad:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(12, 342)
        Label7.Name = "Label7"
        Label7.Size = New Size(73, 15)
        Label7.TabIndex = 12
        Label7.Text = "Observacion"
        ' 
        ' cbComuna
        ' 
        cbComuna.FormattingEnabled = True
        cbComuna.Location = New Point(136, 251)
        cbComuna.Name = "cbComuna"
        cbComuna.Size = New Size(209, 23)
        cbComuna.TabIndex = 13
        ' 
        ' btnBuscar
        ' 
        btnBuscar.Location = New Point(199, 9)
        btnBuscar.Name = "btnBuscar"
        btnBuscar.Size = New Size(75, 23)
        btnBuscar.TabIndex = 14
        btnBuscar.Text = "Buscar"
        btnBuscar.UseVisualStyleBackColor = True
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Location = New Point(24, 394)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(101, 30)
        btnGuardar.TabIndex = 15
        btnGuardar.Text = "GuardarSQL"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(250, 398)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(95, 26)
        btnEliminar.TabIndex = 16
        btnEliminar.Text = "EliminarSQL"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' btnActualizar
        ' 
        btnActualizar.Location = New Point(24, 470)
        btnActualizar.Name = "btnActualizar"
        btnActualizar.Size = New Size(101, 30)
        btnActualizar.TabIndex = 17
        btnActualizar.Text = "ActualizarSQL"
        btnActualizar.UseVisualStyleBackColor = True
        ' 
        ' btnVerDatos
        ' 
        btnVerDatos.Location = New Point(250, 470)
        btnVerDatos.Name = "btnVerDatos"
        btnVerDatos.Size = New Size(85, 30)
        btnVerDatos.TabIndex = 18
        btnVerDatos.Text = "Ver DatosSQL"
        btnVerDatos.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(451, 588)
        Controls.Add(btnVerDatos)
        Controls.Add(btnActualizar)
        Controls.Add(btnEliminar)
        Controls.Add(btnGuardar)
        Controls.Add(btnBuscar)
        Controls.Add(cbComuna)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(txtObservacion)
        Controls.Add(txtCiudad)
        Controls.Add(txtApellido)
        Controls.Add(txtNombre)
        Controls.Add(txtRut)
        Controls.Add(Panel1)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents NoEspecifica As RadioButton
    Friend WithEvents rbFemenino As RadioButton
    Friend WithEvents rbMasculino As RadioButton
    Friend WithEvents txtRut As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtCiudad As TextBox
    Friend WithEvents txtObservacion As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents cbComuna As ComboBox
    Friend WithEvents btnBuscar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnVerDatos As Button

End Class
