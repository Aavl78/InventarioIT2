Imports System.Web.UI
Imports System.Web.UI.WebControls ' Para asegurar que ScriptManager esté disponible

Namespace Utils
    Public Module SwalUtils

        Public Sub ShowSwalMessage(page As System.Web.UI.Page, title As String, message As String, icon As String)
            ' Limpiar las comillas simples para evitar la inyección de JavaScript/ruptura del script
            title = title.Replace("'", "")
            message = message.Replace("'", "")

            ' Usar ScriptManager para registrar el script en la página ASP.NET
            ' Guid.NewGuid().ToString() asegura un nombre de script único
            ScriptManager.RegisterStartupScript(page, page.GetType(), Guid.NewGuid().ToString(), ShowSwalScript(title, message, icon), True)
        End Sub

        ' CORRECCIÓN: Usar String.Format en lugar de interpolación ($"...")
        Public Function ShowSwalScript(title As String, message As String, icon As String) As String
            ' La cadena final a generar es: swal.fire({title: 'Título', text: 'Mensaje', icon: 'icono'});
            Return String.Format("swal.fire({{title: '{0}', text: '{1}', icon: '{2}'}});", title, message, icon)
        End Function

        Public Sub ShowSwalError(page As System.Web.UI.Page, title As String, message As String)
            ShowSwalMessage(page, title, message, "error")
        End Sub

        Public Sub ShowSwalError(page As System.Web.UI.Page, message As String)
            ShowSwalMessage(page, "Error", message, "error")
        End Sub

        Public Sub ShowSwal(page As System.Web.UI.Page, title As String, Optional message As String = "", Optional icon As String = "success")
            ShowSwalMessage(page, title, message, icon)
        End Sub
    End Module
End Namespace