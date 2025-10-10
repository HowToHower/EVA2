
Imports MySql.Data.MySqlClient

Public Class Form1

    Dim connectionString As String = "server=localhost;database=registropersonas;user=root;password=;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarComunas()
    End Sub

    Private Sub CargarComunas()
        cbComuna.Items.Clear()
        Using conn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT NombreComuna FROM comuna ORDER BY NombreComuna ASC"
            Dim cmd As New MySqlCommand(query, conn)
            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    cbComuna.Items.Add(reader("NombreComuna").ToString())
                End While
            Catch ex As Exception
                MessageBox.Show("Error al cargar comunas: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Exit Sub

        Dim sexo As String = If(rbMasculino.Checked, "Masculino",
                          If(rbFemenino.Checked, "Femenino", "No especifica"))

        Using conn As New MySqlConnection(connectionString)
            Dim query As String = "INSERT INTO personas (RUT, Nombre, Apellido, Sexo, Comuna, Ciudad, Observacion) " &
                                  "VALUES (@RUT, @Nombre, @Apellido, @Sexo, @Comuna, @Ciudad, @Observacion)"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@RUT", txtRut.Text.Trim())
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim())
            cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text.Trim())
            cmd.Parameters.AddWithValue("@Sexo", sexo)
            cmd.Parameters.AddWithValue("@Comuna", cbComuna.Text)
            cmd.Parameters.AddWithValue("@Ciudad", txtCiudad.Text.Trim())
            cmd.Parameters.AddWithValue("@Observacion", txtObservacion.Text.Trim())

            Try
                conn.Open()
                cmd.ExecuteNonQuery()
                MessageBox.Show("Registro guardado exitosamente.")
                LimpiarFormulario()
            Catch ex As Exception
                MessageBox.Show("Error al guardar: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        If txtRut.Text.Trim() = "" Then
            MessageBox.Show("Debe ingresar un RUT.")
            Exit Sub
        End If

        Using conn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT * FROM personas WHERE RUT = @RUT"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@RUT", txtRut.Text.Trim())

            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    txtNombre.Text = reader("Nombre").ToString()
                    txtApellido.Text = reader("Apellido").ToString()
                    txtCiudad.Text = reader("Ciudad").ToString()
                    txtObservacion.Text = reader("Observacion").ToString()

                    Dim sexo As String = reader("Sexo").ToString()
                    rbMasculino.Checked = (sexo = "Masculino")
                    rbFemenino.Checked = (sexo = "Femenino")
                    NoEspecifica.Checked = (sexo = "No especifica")

                    cbComuna.Text = reader("Comuna").ToString()
                Else
                    MessageBox.Show("RUT no encontrado. Complete los datos para registrarlo.")
                    LimpiarFormulario(False)
                End If
            Catch ex As Exception
                MessageBox.Show("Error al buscar: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Function ValidarCampos() As Boolean
        If txtRut.Text.Trim() = "" OrElse
           txtNombre.Text.Trim() = "" OrElse
           txtApellido.Text.Trim() = "" OrElse
           txtCiudad.Text.Trim() = "" OrElse
           cbComuna.Text = "" Then
            MessageBox.Show("Debe completar todos los campos obligatorios.")
            Return False
        End If
        Return True
    End Function

    Private Sub LimpiarFormulario(Optional limpiarRut As Boolean = True)
        If limpiarRut Then txtRut.Clear()
        txtNombre.Clear()
        txtApellido.Clear()
        txtCiudad.Clear()
        txtObservacion.Clear()
        rbMasculino.Checked = False
        rbFemenino.Checked = False
        NoEspecifica.Checked = False
        cbComuna.Text = ""
        txtRut.Focus()
    End Sub

    Private Sub NoEspecifica_CheckedChanged(sender As Object, e As EventArgs) Handles NoEspecifica.CheckedChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtRut.Text.Trim() = "" Then
            MessageBox.Show("Debe ingresar un RUT para eliminar.")
            Exit Sub
        End If

        ' Confirmar eliminación
        Dim result As DialogResult = MessageBox.Show("¿Está seguro que desea eliminar este usuario?", "Confirmar Eliminación", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            Using conn As New MySqlConnection(connectionString)
                Dim query As String = "DELETE FROM personas WHERE RUT = @RUT"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@RUT", txtRut.Text.Trim())

                Try
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Registro eliminado exitosamente.")
                    LimpiarFormulario()
                Catch ex As Exception
                    MessageBox.Show("Error al eliminar: " & ex.Message)
                End Try
            End Using
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If txtRut.Text.Trim() = "" Then
            MessageBox.Show("Debe ingresar un RUT para actualizar.")
            Exit Sub
        End If

        If Not ValidarCampos() Then Exit Sub

        Dim sexo As String = If(rbMasculino.Checked, "Masculino",
                              If(rbFemenino.Checked, "Femenino", "No especifica"))

        Using conn As New MySqlConnection(connectionString)
            Dim query As String = "UPDATE personas SET Nombre = @Nombre, Apellido = @Apellido, Sexo = @Sexo, " &
                                  "Comuna = @Comuna, Ciudad = @Ciudad, Observacion = @Observacion " &
                                  "WHERE RUT = @RUT"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@RUT", txtRut.Text.Trim())
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim())
            cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text.Trim())
            cmd.Parameters.AddWithValue("@Sexo", sexo)
            cmd.Parameters.AddWithValue("@Comuna", cbComuna.Text)
            cmd.Parameters.AddWithValue("@Ciudad", txtCiudad.Text.Trim())
            cmd.Parameters.AddWithValue("@Observacion", txtObservacion.Text.Trim())

            Try
                conn.Open()
                cmd.ExecuteNonQuery()
                MessageBox.Show("Registro actualizado exitosamente.")
                LimpiarFormulario()
            Catch ex As Exception
                MessageBox.Show("Error al actualizar: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnVerDatos_Click(sender As Object, e As EventArgs) Handles btnVerDatos.Click
        Using conn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT RUT, Nombre, Apellido FROM personas"
            Dim cmd As New MySqlCommand(query, conn)

            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                Dim usuarios As New List(Of String)
                While reader.Read()
                    Dim rut As String = reader("RUT").ToString()
                    Dim nombre As String = reader("Nombre").ToString()
                    Dim apellido As String = reader("Apellido").ToString()
                    usuarios.Add($"RUT: {rut} | Nombre: {nombre} | Apellido: {apellido}")
                End While

                If usuarios.Count > 0 Then
                    MessageBox.Show(String.Join(Environment.NewLine, usuarios), "Usuarios Registrados")
                Else
                    MessageBox.Show("No hay usuarios registrados.")
                End If
            Catch ex As Exception
                MessageBox.Show("Error al recuperar los datos: " & ex.Message)
            End Try
        End Using
    End Sub
End Class