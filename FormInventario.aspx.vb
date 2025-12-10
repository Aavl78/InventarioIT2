Imports System.Web.UI.WebControls
Imports System.Data

Public Class FormInventario
    Inherits System.Web.UI.Page

    ' Instanciamos el DbHelper
    Protected dbHelper As New DataBaseHelper()
    Protected dbArticulo As New DbArticulo()
    Protected WithEvents hdnIdArticulo As HiddenField
    Protected WithEvents ddlTipoArticulo As DropDownList
    Protected WithEvents ddlEmpleados As DropDownList  ' <--- ¡ESTA ES LA LÍNEA CRUCIAL!
    Protected WithEvents Txt_Marca As TextBox
    Protected WithEvents Txt_Modelo As TextBox
    Protected WithEvents Txt_Serie As TextBox
    Protected WithEvents Txt_Descripcion As TextBox
    Protected WithEvents btn_Guardar As Button
    Protected WithEvents btn_Actualizar As Button
    Protected WithEvents btn_Cancelar As Button
    Protected WithEvents Lbl_Mensaje As Label
    Protected WithEvents Gv_Inventario As GridView
    Protected WithEvents ddlNuevoEmpleado As DropDownList
    Protected WithEvents gvArticulos As GridView

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Usuario As Usuario = Session("Usuario")
        If Usuario Is Nothing Then
            ' Si no hay usuario en sesión, redirigir al login
            Response.Redirect("FormLogin.aspx")
            Return
        End If
        If Not IsPostBack Then
            ' Solo cargamos los DropDownLists la primera vez que se carga la página
            CargarEmpleados()
        End If
    End Sub


    Private Sub CargarEmpleados()
        Dim dtEmpleados As DataTable = dbHelper.SelectAllEmpleados()

        ' Llenar el DropDownList PRINCIPAL (ddlEmpleados)
        ddlEmpleados.DataSource = dtEmpleados
        ddlEmpleados.DataTextField = "NombreCompleto"
        ''ddlEmpleados.DataTextField = "PrimerApellido"
        ''ddlEmpleados.DataTextField = "SegundoApellido"
        ddlEmpleados.DataValueField = "IdEmpleado"
        ddlEmpleados.DataBind()
        ddlEmpleados.Items.Insert(0, New ListItem("-- Seleccione Empleado Actual --", "0"))

        ' Llenar el DropDownList de DESTINO (ddlNuevoEmpleado)
        ddlNuevoEmpleado.DataSource = dtEmpleados
        ddlNuevoEmpleado.DataTextField = "NombreCompleto"
        ''ddlNuevoEmpleado.DataTextField = "PrimerApellido"
        ''ddlNuevoEmpleado.DataTextField = "SegundoApellido"
        ddlNuevoEmpleado.DataValueField = "IdEmpleado"
        ddlNuevoEmpleado.DataBind()
        ddlNuevoEmpleado.Items.Insert(0, New ListItem("-- Seleccione Empleado Destino --", "0"))
    End Sub


    Protected Sub ddlEmpleados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEmpleados.SelectedIndexChanged
        ' Limpiamos cualquier mensaje anterior
        Lbl_Mensaje.Text = ""

        If ddlEmpleados.SelectedValue <> "0" Then
            Dim idEmpleado As Integer = CInt(ddlEmpleados.SelectedValue)
            CargarInventario(idEmpleado)
        Else
            ' Si se selecciona la opción inicial, limpiamos el GridView
            gvArticulos.DataSource = Nothing
            gvArticulos.DataBind()
        End If
    End Sub

    Private Sub CargarInventario(idEmpleado As Integer)
        ' Usar la instancia del objeto, no el nombre de la clase estático
        Dim dtArticulos As DataTable = DbArticulo.SelectArticulosByEmpleado(idEmpleado)

        gvArticulos.DataSource = dtArticulos
        gvArticulos.DataBind()
    End Sub


    Protected Sub gvArticulos_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvArticulos.RowCommand
        If e.CommandName = "Reasignar" Then

            ' 1. Obtener el ID del nuevo empleado (Destino)
            Dim nuevoIdEmpleado As Integer
            If ddlNuevoEmpleado.SelectedValue = "0" Then
                Lbl_Mensaje.Text = "<span class='text-danger'>ERROR: Debe seleccionar un Empleado Destino válido.</span>"
                Return
            End If
            nuevoIdEmpleado = CInt(ddlNuevoEmpleado.SelectedValue)

            ' 2. Obtener el ID del Artículo que se va a reasignar
            Dim rowIndex As Integer = CInt(e.CommandArgument)
            ' Usamos DataKeys para obtener el IdArticulo (la clave de la fila)
            Dim idArticulo As Integer = CInt(gvArticulos.DataKeys(rowIndex).Value)

            ' Verificación de que no se reasigne al mismo empleado (opcional, pero útil)
            If nuevoIdEmpleado = CInt(ddlEmpleados.SelectedValue) Then
                Lbl_Mensaje.Text = "<span class='text-warning'>ADVERTENCIA: El artículo ya está asignado a este empleado.</span>"
                Return
            End If

            ' 3. Ejecutar la reasignación
            If DbArticulo.ReasignarArticulo(idArticulo, nuevoIdEmpleado) Then
                ' Éxito
                Lbl_Mensaje.Text = "<span class='text-success'>Artículo reasignado con éxito.</span>"

                ' 4. Recargar el inventario (se recarga el inventario del empleado ACTUAL)
                CargarInventario(CInt(ddlEmpleados.SelectedValue))
            Else
                ' Error
                Lbl_Mensaje.Text = "<span class='text-danger'>Error al reasignar el artículo. Consulte el log.</span>"
            End If
        End If
    End Sub

End Class