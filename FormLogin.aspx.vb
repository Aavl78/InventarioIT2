Imports System.Web.UI.WebControls
Imports InventarioIT.Utils


Public Class FormLogin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub


    Protected Sub btnIniciarSesion_Click(sender As Object, e As EventArgs) Handles btnIniciarSesion.Click

        ' 1. Limpieza y validación de campos vacíos
        Dim Usuario As String = txtUsuario.Text.Trim()
        Dim ContrasenaTexto As String = txtPassword.Text.Trim()

        If String.IsNullOrWhiteSpace(Usuario) OrElse String.IsNullOrWhiteSpace(ContrasenaTexto) Then
            SwalUtils.ShowSwalError(Me, "Por favor, ingrese el usuario y la contraseña.")
            Return
        End If

        ' 2. Cifrado de la contraseña de entrada
        Dim encrypted As New Simple3Des("MiClaveSecreta123")
        Dim passCifrada As String = encrypted.EncryptData(ContrasenaTexto)

        ' 3. Llamar a la capa de datos para validar
        Dim dbHelper As New DataBaseHelper()
        ' Ahora ValidateLogin devuelve una cadena de resultado (EXITO, FALLO, ERROR_DB)
        Dim resultadoLogin As String = dbHelper.ValidateLogin(Usuario, passCifrada)

        If resultadoLogin = "EXITO" Then

            ' 4. Si es éxito, obtener el objeto Usuario para la sesión
            Dim User As Usuario = dbHelper.GetUser(Usuario)

            If User IsNot Nothing Then
                Session("Usuario") = User

                ' Redirección basada en Rol
                If User.Rol = "2" Then
                    Response.Redirect("FormEmpleado.aspx")
                Else
                    Response.Redirect("FormVerInv.aspx")
                End If
            Else
                ' Caso raro: Login válido pero GetUser falló o no devolvió el objeto
                SwalUtils.ShowSwalError(Me, "Error de sesión: Usuario no encontrado tras validación.")
            End If

        ElseIf resultadoLogin = "FALLO" Then
            ' 5. Credenciales incorrectas
            SwalUtils.ShowSwalError(Me, "Usuario o contraseña incorrectos. Verifique sus credenciales.")

        ElseIf resultadoLogin.StartsWith("ERROR_DB:") Then
            ' 6. Error de diagnóstico de base de datos (para saber la causa real)
            SwalUtils.ShowSwalError(Me, "Error de Sistema al iniciar sesión: " & resultadoLogin)

        Else
            ' 7. Cualquier otro fallo inesperado
            SwalUtils.ShowSwalError(Me, "Error inesperado durante el login. Intente de nuevo.")
        End If

    End Sub



End Class