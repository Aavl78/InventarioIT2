Imports System.Web.UI.WebControls
Imports System.Data
Imports InventarioIT.DataBaseHelper ' Asegúrate de que este Import apunte a tu DataBaseHelper
Imports InventarioIT.Utils
Public Class FormVerInv
    Inherits System.Web.UI.Page

    Protected dbHelper As New DataBaseHelper()
    Protected dbArticulo As New DbArticulo()
    Protected gvArticulos As GridView



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Usuario As Usuario = Session("Usuario")
        If Usuario Is Nothing Then
            ' Si no hay usuario en sesión, redirigir al login
            Response.Redirect("FormLogin.aspx")
            Return
        End If
        If Not IsPostBack Then

            CargarEmpleados() 'Carga lista empleados
        End If
    End Sub


    Private Sub CargarEmpleados()

        Dim dtEmpleados As DataTable = dbHelper.SelectAllEmpleados()

        ' Llenar el DropDownList
        ddlEmpleados.DataSource = dtEmpleados
        ddlEmpleados.DataTextField = "NombreCompleto"
        ddlEmpleados.DataValueField = "IdEmpleado"
        ddlEmpleados.DataBind()
        ddlEmpleados.Items.Insert(0, New ListItem("-- Seleccione Empleado --", "0"))
    End Sub

    Protected Sub ddlEmpleados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEmpleados.SelectedIndexChanged
        Lbl_Mensaje.Text = ""

        If ddlEmpleados.SelectedValue <> "0" Then
            Dim idEmpleado As Integer = CInt(ddlEmpleados.SelectedValue)
            CargarInventario(idEmpleado)
        Else
            gvArticulos.DataSource = Nothing 'Limpia 
            gvArticulos.DataBind()
        End If
    End Sub


    Private Sub CargarInventario(idEmpleado As Integer)
        Try
            Dim dtArticulos As DataTable = dbArticulo.SelectArticulosByEmpleado(idEmpleado)

            gvArticulos.DataSource = dtArticulos
            gvArticulos.DataBind()

            If dtArticulos Is Nothing OrElse dtArticulos.Rows.Count = 0 Then
                Lbl_Mensaje.Text = "<span class='text-info'>El empleado seleccionado no tiene artículos asignados.</span>"
            End If

        Catch ex As Exception
            SwalUtils.ShowSwalError(Me, "...")
        End Try
    End Sub

    Protected Sub lnkSalir_Click(sender As Object, e As EventArgs)
        System.Web.Security.FormsAuthentication.SignOut()
        Session.Abandon()
        Response.Redirect("~/FormLogin.aspx")
    End Sub
End Class