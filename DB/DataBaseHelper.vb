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

    Public Function update(Propietario As Propietario) As Boolean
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
            Return False
        End Try
        Return True
    End Function

End Class
