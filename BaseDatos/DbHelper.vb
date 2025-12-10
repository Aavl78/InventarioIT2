Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Collections.Generic
Imports System.Linq ' Necesario para .Last() en LogError

Public Class DataBaseHelper

    ' La cadena de conexión se obtiene del archivo web.config
    Public ReadOnly ConectionString As String = ConfigurationManager.ConnectionStrings("inventariosConnectionString").ConnectionString

    Public Sub New()
        ' Se asegura que la tabla de logeo de errores exista.
        EnsureErrorLogTableExists()
    End Sub

    Public Function RegisterUser(usuario As Usuario) As String

        Try
            ' VALIDACIÓN PREVIA (Evita el error 2627 en la DB)
            If CheckUserExists(usuario.NombreUsuario) Then
                Return "Error de duplicidad: El nombre de usuario '" & usuario.NombreUsuario & "' ya existe. Por favor, elija otro."
            End If

            ' INSERT (Solo si la validación previa fue exitosa)
            Dim sql As String = "INSERT INTO Usuarios (NombreUsuario, Contrasena, Email) VALUES (@Usuario, @Contrasena, @email)"

            Dim Parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Usuario", usuario.NombreUsuario),
                New SqlParameter("@Contrasena", usuario.Contrasena),
                New SqlParameter("@email", usuario.Email)
            }

            Me.ExecuteNonQuery(sql, Parametros)
            Return "Usuario registrado correctamente."

        Catch ex As Exception

            ' Devolver el mensaje de la excepción lanzada por ExecuteNonQuery/ExecuteQuery
            Return "Error al registrar el usuario: " & ex.Message
        End Try
    End Function





    ' --- MÉTODOS BASE (Conexión, ExecuteNonQuery/Query) ---

    Public Function GetConnection() As SqlConnection
        Dim conn As New SqlConnection(ConectionString)
        Try
            conn.Open()
        Catch ex As SqlException
            ' Nota: No llamamos a LogError aquí para evitar recursividad si falla la conexión
            Throw New Exception("Error al abrir la conexión a la base de datos: " & ex.Message)
        End Try
        Return conn
    End Function

    ' Método para ejecutar un comando SQL (INSERT, UPDATE, DELETE)
    Public Sub ExecuteNonQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing, Optional isStoredProcedure As Boolean = False)
        If String.IsNullOrWhiteSpace(query) Then
            Throw New ArgumentException("La consulta no puede estar vacía.")
        End If

        Using conn As SqlConnection = GetConnection() ' Usamos GetConnection que abre la conexión
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                If isStoredProcedure Then
                    cmd.CommandType = CommandType.StoredProcedure
                End If
                Try
                    cmd.ExecuteNonQuery()
                Catch ex As Exception
                    LogError(ex, query) ' Registrar el error en caso de excepción
                    Throw New Exception("Error al ejecutar el comando: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' Método para ejecutar una consulta SQL y devolver un DataTable
    Public Function ExecuteQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing, Optional isStoredProcedure As Boolean = False) As DataTable
        If String.IsNullOrWhiteSpace(query) Then
            Throw New ArgumentException("La consulta no puede estar vacía.")
        End If

        Dim dt As New DataTable()
        Using conn As SqlConnection = GetConnection() ' Usamos GetConnection que abre la conexión
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                If isStoredProcedure Then
                    cmd.CommandType = CommandType.StoredProcedure
                End If
                Try
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                Catch ex As Exception
                    LogError(ex, query) ' Registrar el error en caso de excepción
                    Throw New Exception("Error al ejecutar la consulta: " & ex.Message)
                End Try
            End Using
        End Using
        Return dt
    End Function

    ' --- MÉTODOS DE AUTENTICACIÓN (Login y Usuario) ---


    Public Function ValidateLogin(ByVal usuario As String, ByVal passwordCifrada As String) As String

        Try
            Dim sql As String = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @Usuario AND Contrasena = @Password AND Estado = 1"


            Dim userParam As New SqlParameter("@Usuario", SqlDbType.NVarChar, 50)
            userParam.Value = usuario

            Dim passParam As New SqlParameter("@Password", SqlDbType.NVarChar, 150)
            passParam.Value = passwordCifrada

            Dim Parametros As New List(Of SqlParameter) From {userParam, passParam}

            Dim dt As DataTable = Me.ExecuteQuery(sql, Parametros)

            ' Verificación Segura del COUNT(*) (Si llega aquí, ExecuteQuery fue exitoso)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim resultCount As Integer
                If Integer.TryParse(dt.Rows(0)(0).ToString(), resultCount) AndAlso resultCount > 0 Then
                    Return "EXITO" ' ⬅️ Devuelve una cadena de éxito
                End If
            End If

            Return "FALLO" ' ⬅️ Devuelve una cadena de fallo si las credenciales no son correctas

        Catch ex As Exception

            Return "ERROR_DB: " & ex.Message
        End Try
    End Function

    ' Método para obtener el objeto Usuario completo
    Public Function GetUser(usuario As String) As Usuario
        Dim Sql As String = "SELECT IdUsuario, NombreUsuario, Email, Rol, Estado FROM Usuarios WHERE NombreUsuario = @Usuario"
        Dim Parametros As New List(Of SqlParameter) From {
            New SqlParameter("@Usuario", usuario)
        }

        Dim dt As DataTable = Me.ExecuteQuery(Sql, Parametros)

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim UsuariObj As New Usuario()
            UsuariObj.idUsuario = Convert.ToInt32(dt.Rows(0)("IdUsuario"))
            UsuariObj.NombreUsuario = dt.Rows(0)("NombreUsuario").ToString()
            UsuariObj.Email = dt.Rows(0)("Email").ToString()
            UsuariObj.Rol = dt.Rows(0)("Rol").ToString()
            If dt.Columns.Contains("Estado") AndAlso dt.Rows(0)("Estado") IsNot DBNull.Value Then
                UsuariObj.Estado = Convert.ToBoolean(dt.Rows(0)("Estado"))
            Else
                UsuariObj.Estado = False
            End If

            Return UsuariObj
        Else
            Return Nothing
        End If
    End Function

    ' --- MÉTODOS CRUD DE EMPLEADOS/DEPARTAMENTOS (Tus métodos existentes) ---

    Public Function CreateEmpleado(empleado As Empleado) As Boolean
        Try
            Dim sql As String = "INSERT INTO inventarios.dbo.Empleados (Nombre, PrimerApellido, SegundoApellido, Correo, Telefono, IdDepartamento) " &
                                "VALUES(@Nombre, @PrimerApellido, @SegundoApellido, @Correo, @Telefono, @IdDepartamento)"

            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Nombre", empleado.Nombre),
                New SqlParameter("@PrimerApellido", empleado.PrimerApellido),
                New SqlParameter("@SegundoApellido", empleado.SegundoApellido),
                New SqlParameter("@Correo", empleado.Correo),
                New SqlParameter("@Telefono", empleado.Telefono),
                New SqlParameter("@IdDepartamento", empleado.IdDepartamento)
            }

            Me.ExecuteNonQuery(sql, parametros)
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' ... (Continúa con tus otros métodos CRUD de Empleados) ...
    Public Function UpdateEmpleado(empleado As Empleado) As Boolean
        Try
            Dim sql As String = "UPDATE inventarios.dbo.Empleados SET Nombre = @Nombre, PrimerApellido = @PrimerApellido, SegundoApellido = @SegundoApellido, Correo = @Correo, Telefono = @Telefono, IdDepartamento = @IdDepartamento " &
                                "WHERE IdEmpleado = @IdEmpleado"

            Dim Parametros As New List(Of SqlParameter) From {
                New SqlParameter("@IdEmpleado", empleado.IdEmpleado),
                New SqlParameter("@Nombre", empleado.Nombre),
                New SqlParameter("@PrimerApellido", empleado.PrimerApellido),
                New SqlParameter("@SegundoApellido", empleado.SegundoApellido),
                New SqlParameter("@Correo", empleado.Correo),
                New SqlParameter("@Telefono", empleado.Telefono),
                New SqlParameter("@IdDepartamento", empleado.IdDepartamento)
            }

            ' ExecuteNonQuery levanta una excepción si falla, el Try/Catch devuelve False
            Me.ExecuteNonQuery(sql, Parametros)
            Return True ' Si llega aquí, la ejecución fue exitosa
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function DeleteEmpleado(id As Integer) As Boolean
        Try
            Dim sql As String = "DELETE FROM inventarios.dbo.Empleados WHERE IdEmpleado = @Id"
            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Id", id)
            }

            ' ExecuteNonQuery levanta una excepción si falla, el Try/Catch devuelve False
            Me.ExecuteNonQuery(sql, parametros)
            Return True ' Si llega aquí, la ejecución fue exitosa
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function SelectAllEmpleados() As DataTable
        ' El alias E para Empleados y D para Departamentos en caso de JOIN
        Dim sql As String = "SELECT E.IdEmpleado, " &
                            "E.Nombre + ' ' + E.PrimerApellido + ' ' + E.SegundoApellido AS NombreCompleto, " &
                            "E.Correo, E.IdDepartamento, D.NombreDepartamento " &
                            "FROM inventarios.dbo.Empleados E INNER JOIN inventarios.dbo.Departamentos D ON E.IdDepartamento = D.IdDepartamento " &
                            "ORDER BY E.PrimerApellido"

        Try
            Return Me.ExecuteQuery(sql)
        Catch ex As Exception
            Return New DataTable()
        End Try
    End Function

    ' --- MÉTODOS CRUD DE DEPARTAMENTOS ---


    Public Function SelectAllDepartamentos() As DataTable
        Dim sql As String = "SELECT IdDepartamento, NombreDepartamento FROM inventarios.dbo.Departamentos ORDER BY NombreDepartamento"
        Try
            Return Me.ExecuteQuery(sql)
        Catch ex As Exception
            Return New DataTable()
        End Try
    End Function

    ' --- MÉTODOS DE LOGEO DE ERRORES (Traídos de DbLogin) ---

    Private Sub EnsureErrorLogTableExists()
        Dim query As String = "
            IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ErrorLog')
            BEGIN
                CREATE TABLE ErrorLog (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ErrorMessage NVARCHAR(MAX),
                    ErrorSeverity INT,
                    ErrorState INT,
                    ErrorProcedure NVARCHAR(200),
                    ErrorLine INT,
                    ErrorDateTime DATETIME DEFAULT GETDATE()
                )
            END"

        Try
            Using conn As New SqlConnection(ConectionString)
                Using cmd As New SqlCommand(query, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            ' Fallback si falla la creación de la tabla
            LogErrorToFile($"FALLO CREACIÓN TABLA LOG: {ex.Message}")
        End Try
    End Sub

    Private Sub LogErrorToFile(message As String)
        Dim path As String = "C:\Logs\db_error_log.txt"
        Try
            If Not IO.Directory.Exists(IO.Path.GetDirectoryName(path)) Then
                IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(path))
            End If
            IO.File.AppendAllText(path, $"{DateTime.Now}: {message}{Environment.NewLine}")
        Catch logFileEx As Exception
            ' No se puede registrar el error, ignorar.
        End Try
    End Sub

    Private Sub LogError(ex As Exception, Optional query As String = "")
        Dim fullMessage As String = $"Message: {ex.Message}" & Environment.NewLine &
                                     $"StackTrace: {ex.StackTrace}" & Environment.NewLine &
                                     $"InnerException: {If(ex.InnerException IsNot Nothing, ex.InnerException.Message, "N/A")}" & Environment.NewLine &
                                     $"Query: {query}"

        Dim errorMessage As String = fullMessage.Replace("'", "''")
        Dim severity As Integer = 16
        Dim state As Integer = 1
        Dim procedureName As String = If(ex.TargetSite IsNot Nothing, ex.TargetSite.Name, "N/A")
        Dim lineNumber As Integer = 0

        If ex.StackTrace IsNot Nothing AndAlso ex.StackTrace.Contains(":line ") Then
            Integer.TryParse(ex.StackTrace.Split(":line ").Last().Split(" "c)(0), lineNumber)
        End If

        Dim logQuery As String = "
        INSERT INTO ErrorLog (ErrorMessage, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorDateTime) 
        VALUES (@ErrorMessage, @ErrorSeverity, @ErrorState, @ErrorProcedure, @ErrorLine, GETDATE())"

        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@ErrorMessage", errorMessage),
            New SqlParameter("@ErrorSeverity", severity),
            New SqlParameter("@ErrorState", state),
            New SqlParameter("@ErrorProcedure", procedureName),
            New SqlParameter("@ErrorLine", lineNumber)
        }

        Try
            ' Intentar registrar el Error usando conexión directa para evitar recursividad
            Using conn As SqlConnection = New SqlConnection(ConectionString)
                Using cmd As New SqlCommand(logQuery, conn)
                    cmd.Parameters.AddRange(parameters.ToArray())
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch logEx As Exception
            ' Fallback: guardar en archivo si falla el log a la base de datos
            LogErrorToFile(fullMessage)
        End Try
    End Sub



    ' Función auxiliar para buscar la SqlException anidada
    Public Function CheckUserExists(nombreUsuario As String) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @Usuario"

        Dim parametros As New List(Of SqlParameter) From {
        New SqlParameter("@Usuario", nombreUsuario)
    }

        Try
            ' Usamos ExecuteQuery, que devuelve un DataTable
            Dim dt As DataTable = Me.ExecuteQuery(sql, parametros)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                ' Si la cuenta es > 0, el usuario existe.
                Return Convert.ToInt32(dt.Rows(0)(0)) > 0
            End If
            Return False

        Catch ex As Exception
            ' Si ExecuteQuery falla por un problema de conexión/SQL, asumimos error.
            ' El error ya fue registrado en LogError.
            Throw New Exception("Error al verificar la existencia del usuario.", ex)
        End Try
    End Function

    Public Function SelectAllArticulosAsignados() As DataTable
        Try
            Dim sqlArticulos As String = "SELECT " &
            "ISNULL(E.Nombre, '') + ' ' + ISNULL(E.PrimerApellido, '') AS NombreCompleto, " &
            "A.TipoArticulo, " &
            "A.Marca, " &
            "A.NumeroSerie, " &
            "A.Descripcion, " &
            "DA.Activo, " &
            "DA.FechaCompra " &
            "FROM ArticulosIT A " &
            "INNER JOIN DetallesArt DA ON A.IdDetalle = DA.IdDetalle " &
            "INNER JOIN Empleados E ON A.IdEmpleado = E.IdEmpleado " &
            "WHERE A.IdEmpleado IS NOT NULL " &
            "ORDER BY E.PrimerApellido"
            Return Me.ExecuteQuery(sqlArticulos)

        Catch ex As Exception
            LogError(ex, "SelectAllArticulosAsignados")
            Throw New Exception("Error al obtener la lista completa de artículos asignados.", ex)
        End Try
    End Function

End Class