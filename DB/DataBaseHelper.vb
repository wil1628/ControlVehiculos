Imports System.Data.SqlClient

Public Class DataBaseHelper

    Public ReadOnly ConectionString As String = ConfigurationManager.ConnectionStrings("TransporteDBConnectionString").ConnectionString


    Public Function create(Propietario As Propietario) As Boolean

        Try
            Dim sql As String = "INSERT INTO Propietarios(Nombre, Apellido1, Apellido2, FechaNacimiento, Nacionalidad)
                VALUES(@Nombre, @Apellido1, @Apellido2, @FechaNacimiento, @Nacionalidad)"
            Dim Parameters As New List(Of SqlParameter) From {
                New SqlParameter("@Nombre", Propietario.Nombre),
                New SqlParameter("@Apellido1", Propietario.Apellido1),
                New SqlParameter("@Apellido2", Propietario.Apellido2),
                New SqlParameter("@FechaNacimiento", Propietario.FechaNacimiento1),
                New SqlParameter("@Nacionalidad", Propietario.Nacionalidad)
            }

            Using connetion As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connetion)
                    command.Parameters.AddRange(Parameters.ToArray())
                    connetion.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try

        Return True

    End Function

    Public Function delete(idPropietario As Integer) As Boolean
        Try
            Dim sql As String = "DELETE FROM Propietarios WHERE IdPropietario = @IdPropietario"
            Dim Parameters As New List(Of SqlParameter) From {
                New SqlParameter("@IdPropietario", idPropietario)
            }
            Using connetion As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connetion)
                    command.Parameters.AddRange(Parameters.ToArray())
                    connetion.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function

    Public Function update(ByRef Propietario As Propietario) As String
        Try
            Dim sql As String = "UPDATE Propietarios SET Nombre = @Nombre, Apellido1 = @Apellido1, Apellido2 = @Apellido2,
                FechaNacimiento = @FechaNacimiento, Nacionalidad = @Nacionalidad WHERE IdPropietario = @IdPropietario"
            Dim Parameters As New List(Of SqlParameter) From {
                New SqlParameter("@IdPropietario", Propietario.IdPropietario),
                New SqlParameter("@Nombre", Propietario.Nombre),
                New SqlParameter("@Apellido1", Propietario.Apellido1),
                New SqlParameter("@Apellido2", Propietario.Apellido2),
                New SqlParameter("@FechaNacimiento", Propietario.FechaNacimiento1),
                New SqlParameter("@Nacionalidad", Propietario.Nacionalidad)
            }
            Using connetion As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connetion)
                    command.Parameters.AddRange(Parameters.ToArray())
                    connetion.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception

        End Try
        Return "Propietario actualizado correctamente"
    End Function

    'guardar los vehiculos
    Public Function createVehiculo(Vehiculo As Vehiculo) As Boolean
        Try
            Dim sql As String = "INSERT INTO Vehiculos(Placa, Marca, Modelo, Anio, Color, IdPropietario)
                VALUES(@Placa, @Marca, @Modelo, @Anio, @Color, @IdPropietario)"
            Dim Parameters As New List(Of SqlParameter) From {
                New SqlParameter("@Placa", Vehiculo.Placa),
                New SqlParameter("@Marca", Vehiculo.Marca),
                New SqlParameter("@Modelo", Vehiculo.Modelo),
                New SqlParameter("@Anio", Vehiculo.Anio),
                New SqlParameter("@Color", Vehiculo.Color),
                New SqlParameter("@IdPropietario", Vehiculo.IdPropietario)
            }
            Using connetion As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connetion)
                    command.Parameters.AddRange(Parameters.ToArray())
                    connetion.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function

    'Eliminar vehiculos
    Public Function deleteVehiculo(idVehiculo As Integer) As Boolean

        Try
            Dim sql As String = "DELETE FROM Vehiculos WHERE IdVehiculo = @IdVehiculo"
            Dim Parameters As New List(Of SqlParameter) From {
                New SqlParameter("@IdVehiculo", idVehiculo)
            }
            Using connetion As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connetion)
                    command.Parameters.AddRange(Parameters.ToArray())
                    connetion.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
        Return True

    End Function

    'Actualizar vehiculos
    Public Function updateVehiculo(ByRef Vehiculo As Vehiculo) As String
        Try
            Dim sql As String = "UPDATE Vehiculos SET Placa = @Placa, Marca = @Marca, Modelo = @Modelo,
                Anio = @Anio, Color = @Color, IdPropietario = @IdPropietario WHERE IdVehiculo = @IdVehiculo"
            Dim Parameters As New List(Of SqlParameter) From {
                New SqlParameter("@IdVehiculo", Vehiculo.IdVehiculo),
                New SqlParameter("@Placa", Vehiculo.Placa),
                New SqlParameter("@Marca", Vehiculo.Marca),
                New SqlParameter("@Modelo", Vehiculo.Modelo),
                New SqlParameter("@Anio", Vehiculo.Anio),
                New SqlParameter("@Color", Vehiculo.Color),
                New SqlParameter("@IdPropietario", Vehiculo.IdPropietario)
            }
            Using connetion As New SqlConnection(ConectionString)
                Using command As New SqlCommand(sql, connetion)
                    command.Parameters.AddRange(Parameters.ToArray())
                    connetion.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
        End Try
        Return "Vehículo actualizado correctamente"
    End Function

End Class
