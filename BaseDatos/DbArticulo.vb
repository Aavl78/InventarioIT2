Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class DbArticulo

    ' La cadena de conexión se obtiene del archivo web.config
    Private ReadOnly ConectionString As String = ConfigurationManager.ConnectionStrings("inventariosConnectionString").ConnectionString



    Public Function CreateArticulo(articulo As ArticuloIT, ByRef errorMessage As String) As Boolean
        Using connection As New SqlConnection(ConectionString)
            connection.Open()
            Dim transaction As SqlTransaction = connection.BeginTransaction()
            Try
                ' 1. INSERTAR en ArticulosIT (y obtener el ID generado)
                Dim sqlArticulo As String = "INSERT INTO inventarios.dbo.ArticulosIT (TipoArticulo, Marca, NumeroSerie, Descripcion, IdEmpleado) " &
                                            "OUTPUT INSERTED.IdArticulo " &
                                            "VALUES(@TipoArticulo, @Marca, @NumeroSerie, @Descripcion, @IdEmpleado)"

                Dim idArticuloGenerado As Integer

                Using commandArticulo As New SqlCommand(sqlArticulo, connection, transaction)
                    commandArticulo.Parameters.AddWithValue("@TipoArticulo", articulo.TipoArticulo)
                    commandArticulo.Parameters.AddWithValue("@Marca", articulo.Marca)
                    commandArticulo.Parameters.AddWithValue("@NumeroSerie", articulo.NumeroSerie)
                    commandArticulo.Parameters.AddWithValue("@Descripcion", articulo.Descripcion)
                    commandArticulo.Parameters.AddWithValue("@IdEmpleado", articulo.IdEmpleado)

                    ' Ejecutar y obtener el IdArticulo generado
                    idArticuloGenerado = CInt(commandArticulo.ExecuteScalar())
                End Using

                ' 2. INSERTAR en DetallesArt
                Dim sqlDetalle As String = "INSERT INTO inventarios.dbo.DetallesArt (IdArticulo, Activo, FechaCompra, Proveedor, NFactura) " &
                                           "VALUES(@IdArticulo, @Activo, @FechaCompra, @Proveedor, @NFactura)"

                Using commandDetalle As New SqlCommand(sqlDetalle, connection, transaction)
                    commandDetalle.Parameters.AddWithValue("@IdArticulo", idArticuloGenerado)
                    commandDetalle.Parameters.AddWithValue("@Activo", articulo.Activo)
                    commandDetalle.Parameters.AddWithValue("@FechaCompra", articulo.FechaCompra)
                    commandDetalle.Parameters.AddWithValue("@Proveedor", articulo.Proveedor)
                    commandDetalle.Parameters.AddWithValue("@NFactura", articulo.NFactura)
                    commandDetalle.ExecuteNonQuery()
                End Using

                transaction.Commit()
                Return True
            Catch ex As Exception
                'transaction.Rollback()
                errorMessage = ex.Message ' Guarda el mensaje de error real de SQL/VB
                Return False
            End Try
        End Using
    End Function

    Public Function UpdateArticulo(articulo As ArticuloIT) As Boolean
        Using connection As New SqlConnection(ConectionString)
            connection.Open()
            Dim transaction As SqlTransaction = connection.BeginTransaction()
            Try
                ' 1. UPDATE en ArticulosIT
                Dim sqlArticulo As String = "UPDATE inventarios.dbo.ArticulosIT SET TipoArticulo = @TipoArticulo, Marca = @Marca, NumeroSerie = @NumeroSerie, Descripcion = @Descripcion, IdEmpleado = @IdEmpleado " &
                                            "WHERE IdArticulo = @IdArticulo"

                Using commandArticulo As New SqlCommand(sqlArticulo, connection, transaction)
                    commandArticulo.Parameters.AddWithValue("@TipoArticulo", articulo.TipoArticulo)
                    commandArticulo.Parameters.AddWithValue("@Marca", articulo.Marca)
                    commandArticulo.Parameters.AddWithValue("@NumeroSerie", articulo.NumeroSerie)
                    commandArticulo.Parameters.AddWithValue("@Descripcion", articulo.Descripcion)
                    commandArticulo.Parameters.AddWithValue("@IdEmpleado", articulo.IdEmpleado)
                    commandArticulo.Parameters.AddWithValue("@IdArticulo", articulo.IdArticulo)
                    commandArticulo.ExecuteNonQuery()
                End Using

                ' 2. UPDATE en DetallesArt 
                Dim sqlDetalle As String = "UPDATE inventarios.dbo.DetallesArt SET Activo = @Activo, FechaCompra = @FechaCompra, Proveedor = @Proveedor, NFactura = @NFactura " &
                                           "WHERE IdArticulo = @IdArticulo"

                Using commandDetalle As New SqlCommand(sqlDetalle, connection, transaction)
                    commandDetalle.Parameters.AddWithValue("@Activo", articulo.Activo)
                    commandDetalle.Parameters.AddWithValue("@FechaCompra", articulo.FechaCompra)
                    commandDetalle.Parameters.AddWithValue("@Proveedor", articulo.Proveedor)
                    commandDetalle.Parameters.AddWithValue("@NFactura", articulo.NFactura)
                    commandDetalle.Parameters.AddWithValue("@IdArticulo", articulo.IdArticulo)
                    commandDetalle.ExecuteNonQuery()
                End Using

                transaction.Commit()
                Return True
            Catch ex As Exception
                transaction.Rollback()
                Return False
            End Try
        End Using
    End Function

    Public Function DeleteArticulo(idArticulo As Integer) As Boolean
        Using connection As New SqlConnection(ConectionString)
            connection.Open()
            Dim transaction As SqlTransaction = connection.BeginTransaction()
            Try
                ' 1. DELETE en DetallesArt (Debe eliminarse primero debido a la FK)
                Dim sqlDetalle As String = "DELETE FROM inventarios.dbo.DetallesArt WHERE IdArticulo = @IdArticulo"
                Using commandDetalle As New SqlCommand(sqlDetalle, connection, transaction)
                    commandDetalle.Parameters.AddWithValue("@IdArticulo", idArticulo)
                    commandDetalle.ExecuteNonQuery()
                End Using

                ' 2. DELETE en ArticulosIT
                Dim sqlArticulo As String = "DELETE FROM inventarios.dbo.ArticulosIT WHERE IdArticulo = @IdArticulo"
                Using commandArticulo As New SqlCommand(sqlArticulo, connection, transaction)
                    commandArticulo.Parameters.AddWithValue("@IdArticulo", idArticulo)
                    commandArticulo.ExecuteNonQuery()
                End Using

                transaction.Commit()
                Return True
            Catch ex As Exception
                transaction.Rollback()
                Return False
            End Try
        End Using
    End Function

    Public Function SelectAllArticulos() As DataTable
        Dim dt As New DataTable()
        ' Consulta con JOIN para obtener datos de ArticulosIT, DetallesArt y el Nombre del Empleado
        Dim sql As String = "SELECT A.IdArticulo, A.TipoArticulo, A.Marca, A.NumeroSerie, A.Descripcion, " &
                            "A.IdEmpleado, " &
                            "E.Nombre + ' ' + E.PrimerApellido AS EmpleadoAsignado, " &
                            "D.Activo, D.FechaCompra, D.Proveedor, D.NFactura " &
                            "FROM inventarios.dbo.ArticulosIT A " &
                            "INNER JOIN inventarios.dbo.DetallesArt D ON A.IdArticulo = D.IdArticulo " &
                            "LEFT JOIN inventarios.dbo.Empleados E ON A.IdEmpleado = E.IdEmpleado " &
                            "ORDER BY A.TipoArticulo"

        Try
            Using connection As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connection)
                    Using adapter As New SqlDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' (Manejo de errores)
        End Try
        Return dt
    End Function
    Public Function SelectArticulosByEmpleado(idEmpleado As Integer) As DataTable
        Dim dt As New DataTable()
        Dim sql As String = "SELECT A.IdArticulo, A.TipoArticulo, A.Marca, A.NumeroSerie, A.Descripcion, " &
                            "A.IdEmpleado, " &
                            "E.Nombre + ' ' + E.PrimerApellido AS EmpleadoAsignado, " &
                            "D.Activo, D.FechaCompra, D.Proveedor, D.NFactura " &
                            "FROM inventarios.dbo.ArticulosIT A " &
                            "INNER JOIN inventarios.dbo.DetallesArt D ON A.IdArticulo = D.IdArticulo " &
                            "LEFT JOIN inventarios.dbo.Empleados E ON A.IdEmpleado = E.IdEmpleado " &
                            "WHERE A.IdEmpleado = @IdEmpleado " & ' <--- FILTRO AGREGADO
                            "ORDER BY A.TipoArticulo"

        Try
            Using connection As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connection)
                    ' AGREGAR PARÁMETRO
                    command.Parameters.AddWithValue("@IdEmpleado", idEmpleado)

                    Using adapter As New SqlDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' (Manejo de errores)
        End Try
        Return dt
    End Function
    Public Function ReasignarArticulo(idArticulo As Integer, nuevoIdEmpleado As Integer) As Boolean
        Dim sql As String = "UPDATE inventarios.dbo.ArticulosIT SET IdEmpleado = @NuevoIdEmpleado " &
                            "WHERE IdArticulo = @IdArticuloParam"

        Try
            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@NuevoIdEmpleado", nuevoIdEmpleado),
                New SqlParameter("@IdArticuloParam", idArticulo)
            }

            Using connection As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connection)
                    command.Parameters.AddRange(parametros.ToArray())
                    connection.Open()
                    Return command.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            ' Manejo de errores.
            Return False
        End Try
    End Function
    Public Function ExisteNumeroSerie(numeroSerie As String) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM inventarios.dbo.ArticulosIT WHERE NumeroSerie = @NumeroSerie"
        Dim count As Integer = 0

        Try
            Using connection As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connection)
                    command.Parameters.AddWithValue("@NumeroSerie", numeroSerie)
                    connection.Open()
                    count = CInt(command.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            ' En caso de error de conexión o BD, asumimos que no existe para no bloquear (o registrar el error)
            Return True ' Devolvemos True para forzar la revisión manual si hay fallo en la BD
        End Try

        ' Devuelve True si count > 0 (existe), False si count = 0 (no existe)
        Return count > 0
    End Function
End Class