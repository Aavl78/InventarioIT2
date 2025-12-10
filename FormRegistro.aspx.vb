Imports System.Web.UI.WebControls
Imports InventarioIT.Utils
'Namespace inventarioIT
Public Class FormRegistro
        Inherits System.Web.UI.Page


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

        Protected Sub btnRegistrar_Click(sender As Object, e As EventArgs) Handles btnRegistrar.Click

            If Page.IsValid Then

                Dim NombreUsuario As String = txtNombreUsuario.Text.Trim()
                Dim Email As String = txtEmail.Text.Trim()
                Dim ContrasenaTexto As String = txtPassword.Text.Trim()

                ' 1. Cifrar la contraseña antes de guardar
                ' Asumimos que Simple3Des está disponible
                Dim encrypted As New Simple3Des("MiClaveSecreta123")
                Dim ContrasenaCifrada As String = encrypted.EncryptData(ContrasenaTexto)

                ' 2. Crear el objeto Usuario con los datos
                Dim nuevoUsuario As New Usuario With {
               .NombreUsuario = NombreUsuario,
               .Contrasena = ContrasenaCifrada,
               .Email = Email,
               .Rol = "3",      ' Rol de Usuario por defecto
               .Estado = True   ' Usuario Activo
            }

            ' 3. Llamar a la capa de datos
            Dim dbLoginHelper As New DataBaseHelper()
            Dim resultadoRegistro As String = dbLoginHelper.RegisterUser(nuevoUsuario)

                ' 4. Mostrar resultado
                If resultadoRegistro.StartsWith("Error") Then
                    SwalUtils.ShowSwalError(Me, resultadoRegistro)
                Else
                    SwalUtils.ShowSwal(Me, resultadoRegistro)
                    LimpiarCampos()
                End If
            End If
        End Sub

        Protected Sub btnVolver_Click(sender As Object, e As EventArgs) Handles btnVolver.Click
            Response.Redirect("FormLogin.aspx") ' Redirigir a tu página de login
        End Sub

        Private Sub LimpiarCampos()
            txtNombreUsuario.Text = String.Empty
            txtEmail.Text = String.Empty
            txtPassword.Text = String.Empty
        End Sub

    End Class
'End Namespace