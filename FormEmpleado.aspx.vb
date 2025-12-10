Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

' Asegúrate de que la clase Empleado esté definida en tu proyecto (Ej: Empleado.vb)

Public Class FormEmpleado
    Inherits System.Web.UI.Page

    Protected dbHelper As New DataBaseHelper()


    ' DECLARACIONES MANUALES DE CONTROLES (Solución al Error que me tiraba de Carga de Tipo)

    Protected WithEvents ddlEmpleados As DropDownList
    Protected WithEvents hdnIdEmpleado As HiddenField
    Protected WithEvents Txt_Nombre As TextBox
    Protected WithEvents Txt_PrimerApellido As TextBox
    Protected WithEvents Txt_SegundoApellido As TextBox
    Protected WithEvents Txt_Correo As TextBox
    Protected WithEvents Txt_Telefono As TextBox
    Protected WithEvents ddlDepartamento As DropDownList
    Protected WithEvents btn_Guardar As Button
    Protected WithEvents btn_Actualizar As Button
    Protected WithEvents btn_Cancelar As Button
    Protected WithEvents Lbl_Mensaje As Label
    Protected WithEvents Gv_Empleados As GridView


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Usuario As Usuario = Session("Usuario")
        If Usuario Is Nothing Then
            ' Si no hay usuario en sesión, redirigir al login
            Response.Redirect("FormLogin.aspx")
            Return
        End If
        If Not IsPostBack Then
            CargarDepartamentos()
            CargarEmpleadosGrid()
        End If
    End Sub


    ' MÉTODOS DE CARGA Y VISUALIZACIÓN

    Private Sub CargarDepartamentos()
        Dim dtDepartamentos As DataTable = dbHelper.SelectAllDepartamentos()

        ddlDepartamento.DataSource = dtDepartamentos
        ddlDepartamento.DataTextField = "NombreDepartamento"
        ddlDepartamento.DataValueField = "IdDepartamento"
        ddlDepartamento.DataBind()

        ddlDepartamento.Items.Insert(0, New ListItem("-- Seleccione --", "0"))
    End Sub

    Private Sub CargarEmpleadosGrid()
        ' Consulta SQL que une Empleados con Departamentos para mostrar el nombre.
        Dim sql As String = "SELECT E.*, D.NombreDepartamento FROM inventarios.dbo.Empleados E INNER JOIN inventarios.dbo.Departamentos D ON E.IdDepartamento = D.IdDepartamento ORDER BY E.Nombre"

        ' Usa el método genérico para ejecutar el SELECT con JOIN
        Dim dtEmpleados As DataTable = ObtenerDatosGenerico(sql)

        Gv_Empleados.DataSource = dtEmpleados
        Gv_Empleados.DataBind()
    End Sub


    ' Método temporal para ejecutar consultas SELECT que necesiten un JOIN 
    ' y que el DbHelper no maneja con un método específico.

    Private Function ObtenerDatosGenerico(sql As String) As DataTable
        Dim dt As New DataTable()
        Try
            ' Usa la ConectionString que debe ser pública en DbHelper
            Using connection As New SqlConnection(dbHelper.ConectionString)
                Using command As New SqlCommand(sql, connection)
                    Using adapter As New SqlDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Muestra el error de conexión o SQL en la etiqueta de mensaje
            Lbl_Mensaje.Text = "<span class='text-danger'>ERROR (SQL/Conexión): </span>" & ex.Message

        End Try
        Return dt
    End Function


    Protected Sub btn_Guardar_Click(sender As Object, e As EventArgs)
        If Page.IsValid Then
            Dim nuevoEmpleado As New Empleado With {
            .Nombre = Txt_Nombre.Text,
            .PrimerApellido = Txt_PrimerApellido.Text,
            .SegundoApellido = Txt_SegundoApellido.Text,
            .Correo = Txt_Correo.Text,
            .Telefono = Txt_Telefono.Text,
            .IdDepartamento = CInt(ddlDepartamento.SelectedValue)
            }

            If dbHelper.CreateEmpleado(nuevoEmpleado) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "Swal.fire('Empleado Creado', 'El empleado ha sido creado correctamente.', 'success');", True)
                LimpiarControles()
                CargarEmpleadosGrid()
            Else
                Dim swalScriptError As String = $"Swal.fire({{
    title: '¡Error al Guardar!',
    html: 'No se pudo registrar al empleado en la base de datos.<br><small>{"Si la informacion es correcta contacta al departamento de sistemas"}</small>',
    icon: 'error',
    confirmButtonText: 'Regresar'
}});"

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorRegistroEmpleado", swalScriptError, True)
                'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "Swal.fire('Error', 'Error al crear empleado.', 'ops');", True)

            End If
        End If
    End Sub

    Protected Sub btn_Actualizar_Click(sender As Object, e As EventArgs)
        If Page.IsValid AndAlso Not String.IsNullOrEmpty(hdnIdEmpleado.Value) Then
            Dim empleadoActualizado As New Empleado With {
                .IdEmpleado = CInt(hdnIdEmpleado.Value),
                .Nombre = Txt_Nombre.Text,
                .PrimerApellido = Txt_PrimerApellido.Text,
                .SegundoApellido = Txt_SegundoApellido.Text,
                .Correo = Txt_Correo.Text,
                .Telefono = Txt_Telefono.Text,
                .IdDepartamento = CInt(ddlDepartamento.SelectedValue)
            }

            If dbHelper.UpdateEmpleado(empleadoActualizado) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "Swal.fire('Empleado Actualizado!', 'El empleado ha sido modificado correctamente.', 'success');", True)
                LimpiarControles()
                CargarEmpleadosGrid()
                AlternarModoEdicion(False)
            Else
                Dim swalScriptError As String = $"Swal.fire({{
    title: '¡Error al actualizar!',
    html: 'No se pudo actualizar al empleado en la base de datos.<br><small>{"Si la informacion es correcta contacta al departamento de sistemas"}</small>',
    icon: 'error',
    confirmButtonText: 'Regresar'
}});"

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorRegistroEmpleado", swalScriptError, True)
                'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "Swal.fire('Error', 'Error al crear empleado.', 'ops');", True)
            End If
        End If
    End Sub

    Protected Sub Gv_Empleados_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id As Integer = CInt(Gv_Empleados.DataKeys(e.RowIndex).Value)

        If dbHelper.DeleteEmpleado(id) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Delete", "Swal.fire('Empleado Eliminado!', 'El empleado ha sido eliminado.', 'Delete');", True)

        Else
            Dim swalScriptError As String = $"Swal.fire({{
    title: '¡Error al eliminar!',
    html: 'No puede eliminar al empleado.<br><small>{"Reasigne los articulos primero."}</small>',
    icon: 'error',
    confirmButtonText: 'Regresar'
}});"

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorRegistroEmpleado", swalScriptError, True)
            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "Swal.fire('Error', 'Error al crear empleado.', 'ops');", True)

        End If

        CargarEmpleadosGrid()
    End Sub

    Protected Sub Gv_Empleados_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim row As GridViewRow = Gv_Empleados.SelectedRow()

        ' Obtener ID y cargar en HiddenField
        hdnIdEmpleado.Value = Gv_Empleados.DataKeys(Gv_Empleados.SelectedIndex).Value.ToString()

        'Cargar datos en TextBoxes (usando el índice de celda y limpiando el HTML)
        Txt_Nombre.Text = Server.HtmlDecode(row.Cells(2).Text).Trim()
        Txt_PrimerApellido.Text = Server.HtmlDecode(row.Cells(3).Text).Trim()
        Txt_SegundoApellido.Text = Server.HtmlDecode(row.Cells(4).Text).Trim()
        Txt_Correo.Text = Server.HtmlDecode(row.Cells(5).Text).Trim()
        Txt_Telefono.Text = Server.HtmlDecode(row.Cells(6).Text).Trim()

        'Seleccionar el Departamento correcto en el DropDownList
        Dim nombreDepto As String = Server.HtmlDecode(row.Cells(5).Text).Trim()

        Dim itemToSelect As ListItem = ddlDepartamento.Items.FindByText(nombreDepto)
        If itemToSelect IsNot Nothing Then
            ddlDepartamento.SelectedIndex = ddlDepartamento.Items.IndexOf(itemToSelect)
        End If

        AlternarModoEdicion(True)
    End Sub

    Protected Sub btn_Cancelar_Click(sender As Object, e As EventArgs)
        LimpiarControles()
        AlternarModoEdicion(False)
    End Sub

    ' MÉTODOS 


    Private Sub LimpiarControles()
        Txt_Nombre.Text = ""
        Txt_PrimerApellido.Text = ""
        Txt_SegundoApellido.Text = ""
        Txt_Correo.Text = ""
        Txt_Telefono.Text = ""
        ddlDepartamento.SelectedIndex = 0
        hdnIdEmpleado.Value = ""
        Lbl_Mensaje.Text = ""
    End Sub

    Private Sub AlternarModoEdicion(isEditing As Boolean)
        btn_Guardar.Visible = Not isEditing
        btn_Actualizar.Visible = isEditing
        btn_Cancelar.Visible = isEditing
        Gv_Empleados.SelectedIndex = If(isEditing, Gv_Empleados.SelectedIndex, -1)
    End Sub

    Public Overrides Function Equals(obj As Object) As Boolean
        Dim empleado = TryCast(obj, FormEmpleado)
        Return empleado IsNot Nothing AndAlso
               EqualityComparer(Of TextBox).Default.Equals(Me.Txt_PrimerApellido, empleado.Txt_PrimerApellido)
    End Function
End Class