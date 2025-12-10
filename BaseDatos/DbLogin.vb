Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Collections.Generic

Public Class DbLogin
    '  Private ReadOnly DataBaseHelper As New DataBaseHelper()
    Public ReadOnly ConnectionString As String = ConfigurationManager.ConnectionStrings("inventariosConnectionString").ConnectionString

    'Dim dbHelper As New DbLogin()

    Public Sub New()

        EnsureErrorLogTableExists()
    End Sub



    ' Método para obtener la conexión
    Public Function GetConnection() As SqlConnection
        Dim conn As New SqlConnection(ConnectionString)
        Try
            conn.Open()
        Catch ex As SqlException
            LogError(ex, "GetConnection: Error al abrir la conexión.")
            Throw New Exception("Error al abrir la conexión a la base de datos: " & ex.Message)
        End Try
        Return conn
    End Function

    ' Método para ejecutar un comando SQL (INSERT, UPDATE, DELETE)
    Public Sub ExecuteNonQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing, Optional isStoredProcedure As Boolean = False)
        If String.IsNullOrWhiteSpace(query) Then
            Throw New ArgumentException("La consulta no puede estar vacía.")
        End If

        Using conn As SqlConnection = New SqlConnection(ConnectionString)
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                If isStoredProcedure Then
                    cmd.CommandType = CommandType.StoredProcedure
                End If
                Try
                    conn.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As Exception
                    LogError(ex, query)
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
        Using conn As SqlConnection = New SqlConnection(ConnectionString)
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                If isStoredProcedure Then
                    cmd.CommandType = CommandType.StoredProcedure
                End If
                Try
                    conn.Open() ' Abrir la conexión justo antes de la ejecución
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                Catch ex As Exception
                    LogError(ex, query) ' Registrar el error
                    Throw New Exception("Error al ejecutar la consulta: " & ex.Message)
                End Try
            End Using
        End Using
        Return dt
    End Function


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
            Using conn As New SqlConnection(ConnectionString)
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

    ' Método para registrar errores en un archivo (Fallback)
    Private Sub LogErrorToFile(message As String)
        ' Asegúrate de que esta ruta exista o cámbiala por una ruta válida en tu servidor
        Dim path As String = "C:\Logs\dblogin_error_log.txt"
        Try
            If Not IO.Directory.Exists(IO.Path.GetDirectoryName(path)) Then
                IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(path))
            End If
            IO.File.AppendAllText(path, $"{DateTime.Now}: {message}{Environment.NewLine}")
        Catch logFileEx As Exception
            ' No se puede registrar el error, ignorar o lanzar una excepción fatal.
        End Try
    End Sub

    ' Método para registrar errores en una tabla de auditoría.
    Private Sub LogError(ex As Exception, Optional query As String = "")
        Dim fullMessage As String = $"Message: {ex.Message}" & Environment.NewLine &
                                     $"StackTrace: {ex.StackTrace}" & Environment.NewLine &
                                     $"InnerException: {If(ex.InnerException IsNot Nothing, ex.InnerException.Message, "N/A")}" & Environment.NewLine &
                                     $"Query: {query}"

        ' Escapar comillas simples para evitar errores de SQL
        Dim errorMessage As String = fullMessage.Replace("'", "''")
        Dim severity As Integer = 16
        Dim state As Integer = 1
        Dim procedureName As String = If(ex.TargetSite IsNot Nothing, ex.TargetSite.Name, "N/A")
        Dim lineNumber As Integer = 0

        ' Obtener el número de línea si es posible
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
            ' Intentar registrar el Error usando ExecuteNonQuery, pero usando conexión directa
            Using conn As SqlConnection = New SqlConnection(ConnectionString)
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


    Public Function ValidateLogin(ByRef usuario As String, ByRef password As String) As Boolean
        Try
            Dim sql As String = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @Usuario AND Contrasena = @Password AND Activo = 1"
            Dim Parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Usuario", usuario),
                New SqlParameter("@Password", password)
            }

            Dim dt As DataTable = Me.ExecuteQuery(sql, Parametros)
            If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)(0)) > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            ' Manejo de errores (puedes registrar el error o mostrar un mensaje)

            Return False
        End Try
    End Function


    Public Function RegisterUser(usuario As Usuario) As String
        Try
            Dim sql As String = "INSERT INTO Usuarios (NombreUsuario, Contrasena, Email) VALUES (@Usuario, @Contrasena, @email)"

            Dim Parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Usuario", usuario.NombreUsuario),
                New SqlParameter("@Contrasena", usuario.Contrasena),
                New SqlParameter("@email", usuario.Email)
            }
            ' Usamos el método ExecuteNonQuery de esta misma clase
            Me.ExecuteNonQuery(sql, Parametros)
            Return "Usuario registrado correctamente."
        Catch ex As Exception
            ' Captura la excepción de SQL
            If TypeOf ex.InnerException Is SqlClient.SqlException Then
                Dim sqlEx As SqlClient.SqlException = DirectCast(ex.InnerException, SqlClient.SqlException)

                ' Error 2627 es la violación de clave única.
                If sqlEx.Number = 2627 Then
                    Return "Error: El nombre de usuario '" & usuario.NombreUsuario & "' ya está registrado. Por favor, elija otro."
                Else
                    ' Si es otro error de SQL, loggearlo y devolver un mensaje genérico.
                    Return "Error al registrar el usuario: " & sqlEx.Message
                End If
            End If

            ' El error ya fue registrado en LogError por ExecuteNonQuery
            Return "Error desconocido al registrar el usuario: " & ex.Message
        End Try
    End Function

    ' Método para obtener el objeto Usuario completo
    Public Function GetUser(usuario As String) As Usuario
        Dim Sql As String = "SELECT IdUsuario, NombreUsuario, Email, Rol, Activo FROM Usuarios WHERE NombreUsuario = @Usuario"
        Dim Parametros As New List(Of SqlParameter) From {
            New SqlParameter("@Usuario", usuario)
        }

        ' Usamos el método ExecuteQuery de esta misma clase
        Dim dt As DataTable = Me.ExecuteQuery(Sql, Parametros)

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim UsuariObj As New Usuario()
            UsuariObj.idUsuario = Convert.ToInt32(dt.Rows(0)("IdUsuario"))
            UsuariObj.NombreUsuario = dt.Rows(0)("NombreUsuario").ToString()
            UsuariObj.Email = dt.Rows(0)("Email").ToString()
            UsuariObj.Rol = dt.Rows(0)("Rol").ToString()
            UsuariObj.Estado = Convert.ToBoolean(dt.Rows(0)("Estado"))
            Return UsuariObj
        Else
            Return Nothing
        End If
    End Function

    Public Function CreateParameter(name As String, value As Object) As SqlParameter
        Return New SqlParameter(name, If(value IsNot Nothing, value, DBNull.Value))
    End Function

End Class