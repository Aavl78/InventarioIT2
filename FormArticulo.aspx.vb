Imports System.Data
Imports System.Web.UI.WebControls
Imports System.Globalization ' Para manejar la conversión de fecha

Public Class FormArticulo
    Inherits System.Web.UI.Page

    ' DECLARACIÓN DE INSTANCIAS DE HELPERS:
    ' 1. Para operaciones de Artículos (CRUD)
    Protected dbHelperArticulos As New DbArticulo()
    ' 2. Para obtener la lista de Empleados (usando el nombre de clase correcto)
    Protected dbHelperEmpleados As New DataBaseHelper()

    ' DECLARACIONES MANUALES DE CONTROLES
    Protected WithEvents hdnIdArticulo As HiddenField
    Protected WithEvents hdnIdDetalle As HiddenField
    Protected WithEvents Txt_TipoArticulo As TextBox
    Protected WithEvents Txt_Marca As TextBox
    Protected WithEvents Txt_NumeroSerie As TextBox
    Protected WithEvents Txt_Descripcion As TextBox
    Protected WithEvents ddlEmpleado As DropDownList
    Protected WithEvents Txt_FechaCompra As TextBox
    Protected WithEvents Txt_Proveedor As TextBox
    Protected WithEvents Txt_NFactura As TextBox
    Protected WithEvents Chk_Activo As CheckBox
    Protected WithEvents btn_Guardar As Button
    Protected WithEvents btn_Actualizar As Button
    Protected WithEvents btn_Cancelar As Button
    Protected WithEvents Lbl_Mensaje As Label
    Protected WithEvents Gv_Articulos As GridView

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Usuario As Usuario = Session("Usuario")
        If Usuario Is Nothing Then
            ' Si no hay usuario en sesión, redirigir al login
            Response.Redirect("FormLogin.aspx")
            Return
        End If
        If Not IsPostBack Then
            CargarEmpleados()
            CargarArticulosGrid()
            ' Inicializa la fecha de compra con la fecha actual del servidor
            Txt_FechaCompra.Text = DateTime.Now.ToString("yyyy-MM-dd")
        End If
    End Sub

    ' MÉTODOS DE CARGA Y VISUALIZACIÓN

    Private Sub CargarEmpleados()
        ' Usa el helper de Empleados (DataBaseHelper)
        Dim dtEmpleados As DataTable = dbHelperEmpleados.SelectAllEmpleados()

        ddlEmpleado.DataSource = dtEmpleados
        ddlEmpleado.DataTextField = "NombreCompleto"
        ddlEmpleado.DataValueField = "IdEmpleado"
        ddlEmpleado.DataBind()

        ddlEmpleado.Items.Insert(0, New ListItem("-- Seleccione Empleado --", "0"))
    End Sub

    Private Sub CargarArticulosGrid()
        ' Usa el helper de Artículos (DbArticulo)
        Dim dtArticulos As DataTable = dbHelperArticulos.SelectAllArticulos()
        Gv_Articulos.DataSource = dtArticulos
        Gv_Articulos.DataBind()
    End Sub

    ' LÓGICA DE EVENTOS (CRUD)

    Protected Sub btn_Guardar_Click(sender As Object, e As EventArgs)
        If Page.IsValid Then
            Dim fecha As Date
            ' Valida y parsea la fecha
            If Not Date.TryParse(Txt_FechaCompra.Text, fecha) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorFecha", "Swal.fire('Error de Fecha', 'Formato de fecha de compra inválido.', 'error');", True)
                Return
            End If
            Dim serieAValidar As String = Txt_NumeroSerie.Text.Trim()

            If dbHelperArticulos.ExisteNumeroSerie(serieAValidar) Then
                ' Alerta al usuario sobre la duplicidad
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "AlertaSerie", "Swal.fire('Serie Duplicada', 'El número de serie " & serieAValidar & " ya existe en el inventario.', 'warning');", True)
                Return ' Detener la ejecución si la serie existe
            End If
            Dim errorCapturado As String = ""
            Dim nuevoArticulo As New ArticuloIT With {
             .TipoArticulo = Txt_TipoArticulo.Text,
             .Marca = Txt_Marca.Text,
             .NumeroSerie = Txt_NumeroSerie.Text,
             .Descripcion = Txt_Descripcion.Text,
             .IdEmpleado = CInt(ddlEmpleado.SelectedValue),
             .Activo = Txt_NActivo.Text,
             .FechaCompra = fecha,
             .Proveedor = Txt_Proveedor.Text,
             .NFactura = Txt_NFactura.Text
            }

            ' Usa el helper de Artículos (DbArticulo)
            If dbHelperArticulos.CreateArticulo(nuevoArticulo, errorCapturado) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "Swal.fire('Artículo Creado', 'El artículo y sus detalles han sido registrados.', 'success');", True)
                LimpiarControles()
                CargarArticulosGrid()
            Else
                Dim swalScriptError As String = $"Swal.fire({{
                title: '¡Error al Guardar!',
                html: 'No se pudo registrar el artículo en la base de datos.<br><small>Si el error persiste contacte al departamento de sistemas.</small>',
                icon: 'error',
                confirmButtonText: 'Regresar'
                }});"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorRegistroArticulo", swalScriptError, True)
            End If
        End If
    End Sub

    Protected Sub btn_Actualizar_Click(sender As Object, e As EventArgs)
        If Page.IsValid AndAlso Not String.IsNullOrEmpty(hdnIdArticulo.Value) Then
            Dim fecha As Date
            ' Valida y parsea la fecha

            If Not Date.TryParse(Txt_FechaCompra.Text, fecha) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorFecha", "Swal.fire('Error de Fecha', 'Formato de fecha de compra inválido.', 'error');", True)
                Return
            End If

            Dim articuloActualizado As New ArticuloIT With {
             .IdArticulo = CInt(hdnIdArticulo.Value),
             .TipoArticulo = Txt_TipoArticulo.Text,
             .Marca = Txt_Marca.Text,
             .NumeroSerie = Txt_NumeroSerie.Text,
             .Descripcion = Txt_Descripcion.Text,
             .IdEmpleado = CInt(ddlEmpleado.SelectedValue),
             .Activo = Txt_NActivo.Text,
             .FechaCompra = fecha,
             .Proveedor = Txt_Proveedor.Text,
             .NFactura = Txt_NFactura.Text
            }

            ' Usa el helper de Artículos (DbArticulo)
            If dbHelperArticulos.UpdateArticulo(articuloActualizado) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "Swal.fire('Artículo Actualizado!', 'El artículo ha sido modificado correctamente.', 'success');", True)
                LimpiarControles()
                CargarArticulosGrid()
                AlternarModoEdicion(False)
            Else
                Dim swalScriptError As String = $"Swal.fire({{
    title: '¡Error al actualizar!',
    html: 'No se pudo actualizar el artículo.<br><small>Si el error persiste contacte al departamento de sistemas.</small>',
    icon: 'error',
    confirmButtonText: 'Regresar'
}});"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorActualizacionArticulo", swalScriptError, True)
            End If
        End If
    End Sub

    Protected Sub Gv_Articulos_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id As Integer = CInt(Gv_Articulos.DataKeys(e.RowIndex).Value)

        ' Usa el helper de Artículos (DbArticulo)
        If dbHelperArticulos.DeleteArticulo(id) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Delete", "Swal.fire('Artículo Eliminado!', 'El artículo fue eliminado exitosamente.', 'success');", True)
        Else
            Dim swalScriptError As String = $"Swal.fire({{
    title: '¡Error al eliminar!',
    html: 'No se pudo eliminar el artículo. Asegúrese de que no haya dependencias externas.',
    icon: 'error',
    confirmButtonText: 'Regresar'
}});"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorDeleteArticulo", swalScriptError, True)
        End If

        CargarArticulosGrid()
    End Sub

    Protected Sub Gv_Articulos_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim row As GridViewRow = Gv_Articulos.SelectedRow()
        Dim rowIndex As Integer = Gv_Articulos.SelectedIndex

        ' El GridView debe estar boundeado a un DataTable para que esta línea funcione correctamente
        Dim dt As DataTable = CType(Gv_Articulos.DataSource, DataTable)

        ' Si Gv_Articulos.DataSource es Nothing o no es DataTable, recarga para obtener la fila:
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            dt = dbHelperArticulos.SelectAllArticulos()
            Gv_Articulos.DataSource = dt
            Gv_Articulos.DataBind()
            ' Reajustar la fila después del DataBind
            row = Gv_Articulos.SelectedRow()
        End If

        ' Asegurarse de que el índice sea válido
        If rowIndex >= dt.Rows.Count Then Return

        ' Obtener ID y cargar en HiddenField
        hdnIdArticulo.Value = Gv_Articulos.DataKeys(rowIndex).Value.ToString()

        ' Obtener el DataRow completo para acceder a todos los campos
        Dim dataRow As DataRow = dt.Rows(rowIndex)

        ' Cargar datos del ArticuloIT
        Txt_TipoArticulo.Text = dataRow("TipoArticulo").ToString()
        Txt_Marca.Text = dataRow("Marca").ToString()
        Txt_NumeroSerie.Text = dataRow("NumeroSerie").ToString()
        Txt_Descripcion.Text = dataRow("Descripcion").ToString()

        ' Seleccionar el Empleado
        Dim idEmpleado As Integer = CInt(dataRow("IdEmpleado"))
        ddlEmpleado.SelectedValue = idEmpleado.ToString()

        ' Cargar datos de DetallesArt
        Txt_NActivo.Text = dataRow("Activo").ToString()
        ' Formatear la fecha para que el control TextMode="Date" la acepte correctamente (yyyy-MM-dd)
        Txt_FechaCompra.Text = CType(dataRow("FechaCompra"), Date).ToString("yyyy-MM-dd")
        Txt_Proveedor.Text = dataRow("Proveedor").ToString()
        Txt_NFactura.Text = dataRow("NFactura").ToString()

        AlternarModoEdicion(True)
    End Sub

    Protected Sub btn_Cancelar_Click(sender As Object, e As EventArgs)
        LimpiarControles()
        AlternarModoEdicion(False)
    End Sub

    ' MÉTODOS AUXILIARES

    Private Sub LimpiarControles()
        Txt_TipoArticulo.Text = ""
        Txt_Marca.Text = ""
        Txt_NumeroSerie.Text = ""
        Txt_Descripcion.Text = ""
        ddlEmpleado.SelectedIndex = 0
        Txt_FechaCompra.Text = DateTime.Now.ToString("yyyy-MM-dd")
        Txt_Proveedor.Text = ""
        Txt_NFactura.Text = ""
        Txt_NActivo.Text = ""
        hdnIdArticulo.Value = ""
        Lbl_Mensaje.Text = ""
    End Sub

    Private Sub AlternarModoEdicion(isEditing As Boolean)
        btn_Guardar.Visible = Not isEditing
        btn_Actualizar.Visible = isEditing
        btn_Cancelar.Visible = isEditing
        Gv_Articulos.SelectedIndex = If(isEditing, Gv_Articulos.SelectedIndex, -1)
    End Sub
End Class