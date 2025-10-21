Public Class FormPropietario
    Inherits System.Web.UI.Page
    Public propietario As New Propietario()
    Dim db As New DataBaseHelper()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub gvPropietarios_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Try
            Dim idPropietario As Integer = Convert.ToInt32(gvPropietarios.DataKeys(e.RowIndex).Values("IdPropietario"))
            db.delete(idPropietario)
            e.Cancel = True
            gvPropietarios.DataBind()

        Catch ex As Exception
            lblMensaje.Text = "Error al eliminar el propietario: " & ex.Message
        End Try

    End Sub

    Protected Sub gvPropietarios_RowEditing(sender As Object, e As GridViewEditEventArgs)



    End Sub

    Protected Sub gvPropietarios_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)

        gvPropietarios.EditIndex = -1
        gvPropietarios.DataBind()

    End Sub

    Protected Sub gvPropietarios_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)

        Dim idPropietario As Integer = Convert.ToInt32(gvPropietarios.DataKeys(e.RowIndex).Value)
        Dim propietario As Propietario = New Propietario With {
            .Nombre = e.NewValues("Nombre").ToString(),
            .Apellido1 = e.NewValues("Apellido1").ToString(),
            .Apellido2 = e.NewValues("Apellido2").ToString(),
            .FechaNacimiento1 = e.NewValues("FechaNacimiento").ToString(),
            .Nacionalidad = e.NewValues("Nacionalidad").ToString(),
            .IdPropietario = idPropietario
        }

        db.update(propietario)

        gvPropietarios.DataBind()
        e.Cancel = True
        gvPropietarios.EditIndex = -1

    End Sub

    Protected Sub gvPropietarios_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim row As GridViewRow = gvPropietarios.SelectedRow()
        Dim idPropietario As Integer = Convert.ToInt32(row.Cells(2).Text)
        Dim propietario As Propietario = New Propietario()

        txtNombre.Text = row.Cells(3).Text
        txtApellido1.Text = row.Cells(4).Text
        txtApellido2.Text = row.Cells(5).Text
        txtFechaNac.Text = row.Cells(6).Text
        txtNacionalidad.Text = row.Cells(7).Text

        editando.Value = idPropietario

    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        propietario.Nombre = txtNombre.Text
        propietario.Apellido1 = txtApellido1.Text
        propietario.Apellido2 = txtApellido2.Text
        propietario.FechaNacimiento1 = txtFechaNac.Text
        propietario.Nacionalidad = txtNacionalidad.Text
        If db.create(propietario) Then
            lblMensaje.Text = "Propietario guardado correctamente."
            gvPropietarios.DataBind()
            txtNombre.Text = ""
            txtApellido1.Text = ""
            txtApellido2.Text = ""
            txtFechaNac.Text = ""
            txtNacionalidad.Text = ""
        Else
            lblMensaje.Text = "Error al guardar el propietario."
        End If

        gvPropietarios.DataBind()

    End Sub

    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)

        Dim propietario As New Propietario With {
            .Nombre = txtNombre.Text,
            .Apellido1 = txtApellido1.Text,
            .Apellido2 = txtApellido2.Text,
            .FechaNacimiento1 = txtFechaNac.Text,
            .Nacionalidad = txtNacionalidad.Text,
            .IdPropietario = editando.Value()
        }

        db.update(propietario)
        gvPropietarios.DataBind()
        gvPropietarios.EditIndex = -1
        ' Limpiar los campos de texto
        txtNombre.Text = ""
        txtApellido1.Text = ""
        txtApellido2.Text = ""
        txtFechaNac.Text = ""
        txtNacionalidad.Text = ""

    End Sub

    Protected Sub btnVehiculos_Click(sender As Object, e As EventArgs)

        Response.Redirect("FormVehiculo.aspx")

    End Sub
End Class