Imports System.Data.SqlClient

Public Class FormVehiculo
    Inherits System.Web.UI.Page
    Dim db As New DataBaseHelper()
    Public vehiculo As New Vehiculo()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            cargarPropietarios()
        End If
    End Sub

    Private Sub cargarPropietarios()
        Dim con As New SqlConnection(db.ConectionString)
        Dim cmd As New SqlCommand("SELECT IdPropietario, Nombre FROM Propietarios", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        da.Fill(dt)

        dlPropietario.DataSource = dt
        dlPropietario.DataTextField = "Nombre"
        dlPropietario.DataValueField = "IdPropietario"
        dlPropietario.DataBind()

        dlPropietario.Items.Insert(0, New ListItem("Seleccione un Propietario", ""))
    End Sub

    Protected Sub btnPropietarios_Click(sender As Object, e As EventArgs)

        Response.Redirect("FormPropietario.aspx")

    End Sub

    Protected Sub gvVehiculos_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Try
            Dim idVehiculo As Integer = Convert.ToInt32(gvVehiculos.DataKeys(e.RowIndex).Values("IdVehiculo"))
            db.deleteVehiculo(idVehiculo)
            e.Cancel = True
            gvVehiculos.DataBind()

        Catch ex As Exception
            lblMensaje.Text = "Error al eliminar el propietario: " & ex.Message
        End Try

    End Sub

    Protected Sub gvVehiculos_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)

        Dim idVehiculo As Integer = Convert.ToInt32(gvVehiculos.DataKeys(e.RowIndex).Value)
        Dim vehiculo As Vehiculo = New Vehiculo With {
            .Placa = e.NewValues("Placa").ToString(),
            .Marca = e.NewValues("Marca").ToString(),
            .Modelo = e.NewValues("Modelo").ToString(),
            .Anio = Convert.ToInt32(e.NewValues("Anio")),
            .Color = e.NewValues("Color").ToString(),
            .IdPropietario = Convert.ToInt32(e.NewValues("IdPropietario")),
            .IdVehiculo = idVehiculo
        }

        db.updateVehiculo(vehiculo)
        gvVehiculos.DataBind()
        e.Cancel = True
        gvVehiculos.EditIndex = -1

    End Sub

    Protected Sub gvVehiculos_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim row As GridViewRow = gvVehiculos.SelectedRow()
        Dim idVehiculo As Integer = Convert.ToInt32(gvVehiculos.DataKeys(row.RowIndex).Value)

        txtPlaca.Text = row.Cells(2).Text
        txtMarca.Text = row.Cells(3).Text
        txtModelo.Text = row.Cells(4).Text
        txtAnio.Text = row.Cells(5).Text
        txtColor.Text = row.Cells(6).Text

        ' Si estás mostrando el nombre del propietario en lugar del ID:
        ' No puedes asignar directamente el texto al SelectedValue
        ' Debes buscar el valor correspondiente en el DropDownList

        Dim nombreCompleto As String = row.Cells(7).Text
        Dim item As ListItem = dlPropietario.Items.FindByText(nombreCompleto)
        If item IsNot Nothing Then
            dlPropietario.SelectedValue = item.Value
        Else
            dlPropietario.SelectedIndex = 0 ' O mostrar mensaje de error
        End If

        editando.Value = idVehiculo


    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        vehiculo.Placa = txtPlaca.Text
        vehiculo.Marca = txtMarca.Text
        vehiculo.Modelo = txtModelo.Text
        vehiculo.Anio = Convert.ToInt32(txtAnio.Text)
        vehiculo.Color = txtColor.Text
        vehiculo.IdPropietario = Convert.ToInt32(dlPropietario.SelectedValue)
        If editando.Value = "" Then
            If db.createVehiculo(vehiculo) Then
                lblMensaje.Text = "Vehículo guardado correctamente."
            Else
                lblMensaje.Text = "Error al guardar el vehículo."
            End If
        Else
            vehiculo.IdVehiculo = Convert.ToInt32(editando.Value)
            Dim resultado As String = db.updateVehiculo(vehiculo)
            lblMensaje.Text = resultado
        End If
        gvVehiculos.DataBind()
        txtPlaca.Text = ""
        txtMarca.Text = ""
        txtModelo.Text = ""
        txtAnio.Text = ""
        txtColor.Text = ""
        dlPropietario.SelectedIndex = 0


    End Sub

    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)

        ' Validar que se haya seleccionado un propietario
        If String.IsNullOrEmpty(dlPropietario.SelectedValue) Then
            lblMensaje.Text = "Debe seleccionar un propietario antes de actualizar."
            Exit Sub
        End If

        ' Validar que el año sea numérico
        Dim anio As Integer
        If Not Integer.TryParse(txtAnio.Text, anio) Then
            lblMensaje.Text = "El campo Año debe contener un número válido."
            Exit Sub
        End If

        ' Validar que el ID del vehículo esté presente
        If String.IsNullOrEmpty(editando.Value) Then
            lblMensaje.Text = "No se ha seleccionado ningún vehículo para actualizar."
            Exit Sub
        End If

        ' Construir el objeto Vehiculo
        Dim vehiculo As Vehiculo = New Vehiculo With {
        .Placa = txtPlaca.Text,
        .Marca = txtMarca.Text,
        .Modelo = txtModelo.Text,
        .Anio = anio,
        .Color = txtColor.Text,
        .IdPropietario = Convert.ToInt32(dlPropietario.SelectedValue),
        .IdVehiculo = Convert.ToInt32(editando.Value)
    }

        ' Actualizar en la base de datos
        Dim resultado As String = db.updateVehiculo(vehiculo)
        lblMensaje.Text = resultado

        ' Refrescar la tabla
        gvVehiculos.DataBind()

        ' Limpiar los campos
        txtPlaca.Text = ""
        txtMarca.Text = ""
        txtModelo.Text = ""
        txtAnio.Text = ""
        txtColor.Text = ""
        dlPropietario.SelectedIndex = 0
        editando.Value = ""


    End Sub

    Protected Sub gvVehiculos_RowEditing(sender As Object, e As GridViewEditEventArgs)

    End Sub
End Class