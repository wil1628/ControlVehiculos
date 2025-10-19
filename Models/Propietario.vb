Public Class Propietario

    Private _idPropietario As Integer
    Private _nombre As String
    Private _apellido1 As String
    Private _apellido2 As String
    Private fechaNacimiento As String
    Private _nacionalidad As String

    Public Property IdPropietario As Integer
        Get
            Return _idPropietario
        End Get
        Set(value As Integer)
            _idPropietario = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property Apellido1 As String
        Get
            Return _apellido1
        End Get
        Set(value As String)
            _apellido1 = value
        End Set
    End Property

    Public Property Apellido2 As String
        Get
            Return _apellido2
        End Get
        Set(value As String)
            _apellido2 = value
        End Set
    End Property

    Public Property FechaNacimiento1 As String
        Get
            Return fechaNacimiento
        End Get
        Set(value As String)
            fechaNacimiento = value
        End Set
    End Property

    Public Property Nacionalidad As String
        Get
            Return _nacionalidad
        End Get
        Set(value As String)
            _nacionalidad = value
        End Set
    End Property

    Public Sub New(idPropietario As Integer, Nombre As String, apellido1 As String,
                   apellido2 As String, fechaNacimiento As String, nacionalidad As String)
        Me.IdPropietario = idPropietario
        Me.Nombre = Nombre
        Me.Apellido1 = apellido1
        Me.Apellido2 = apellido2
        Me.FechaNacimiento1 = fechaNacimiento
        Me.Nacionalidad = nacionalidad
    End Sub

    Public Sub New()

    End Sub


End Class
