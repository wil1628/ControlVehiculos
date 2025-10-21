<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormPropietario.aspx.vb" Inherits="ControlVehiculos1.FormPropietario" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .btn-hover-move {
            transition: transform 0.5s ease, box-shadow 0.2s;
        }

            .btn-hover-move:hover {
                transform: translateY(-4px) scale(1.04);
                box-shadow: 0 6px 18px rgba(0,0,0,0.15);
            }
    </style>

    <h2 class="text-center">Formulario de Propietarios</h2>

    <asp:HiddenField ID="editando" runat="server" />

    <div class="container d-flex flex-grow-1 flex-wrap mb-3 gap-3 col-12 col-md">

        <asp:TextBox ID="txtNombre" CssClass="form-control" Placeholder="Nombre" runat="server"></asp:TextBox>

        <asp:TextBox ID="txtApellido1" CssClass="form-control" Placeholder="Primer Apellido" runat="server"></asp:TextBox>

        <asp:TextBox ID="txtApellido2" CssClass="form-control" Placeholder="Segundo Apellido" runat="server"></asp:TextBox>

        <asp:TextBox ID="txtFechaNac" runat="server" TextMode="Date" />

        <asp:TextBox ID="txtNacionalidad" CssClass="form-control" Placeholder="Nacionalidad" runat="server"></asp:TextBox>

        <asp:Button ID="btnGuardar" CssClass="btn btn-primary btn-hover-move" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        <asp:Button ID="btnActualizar" runat="server" CssClass="btn btn-primary btn-hover-move" Text="Actualizar" OnClick="btnActualizar_Click" />

        <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>

    </div>

    <asp:GridView ID="gvPropietarios" CssClass="table table-striped table-hover table-success"
        runat="server" AutoGenerateColumns="False" DataKeyNames="IdPropietario"
        OnRowDeleting="gvPropietarios_RowDeleting" OnRowEditing="gvPropietarios_RowEditing"
        OnRowCancelingEdit="gvPropietarios_RowCancelingEdit" OnRowUpdating="gvPropietarios_RowUpdating"
        OnSelectedIndexChanged="gvPropietarios_SelectedIndexChanged" DataSourceID="SqlPropietarios">
        <Columns>
            
            <asp:CommandField ShowEditButton="False" ControlStyle-CssClass="btn btn-primary" />
            <asp:CommandField ShowSelectButton="True" ControlStyle-CssClass="btn btn-success" />
            <asp:BoundField DataField="IdPropietario" HeaderText="IdPropietario" InsertVisible="False" ReadOnly="True" SortExpression="IdPropietario" />
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" />
            <asp:BoundField DataField="Apellido1" HeaderText="Primer Apellido" SortExpression="Apellido1" />
            <asp:BoundField DataField="Apellido2" HeaderText="Segundo Apellido" SortExpression="Apellido2" />
            <asp:BoundField DataField="FechaNacimiento" HeaderText="FechaNacimiento" SortExpression="FechaNacimiento" />
            <asp:BoundField DataField="Nacionalidad" HeaderText="Nacionalidad" SortExpression="Nacionalidad" />
            <asp:CommandField ShowDeleteButton="True" ControlStyle-CssClass="btn btn-danger" />
        </Columns>
    </asp:GridView>

    <asp:Button ID="btnVehiculos" runat="server" CssClass="btn btn-dark btn-hover-move" Text="Vehiculos" OnClick="btnVehiculos_Click"/>



    <asp:SqlDataSource ID="SqlPropietarios" runat="server" ConnectionString="<%$ ConnectionStrings:TransporteDBConnectionString %>" ProviderName="<%$ ConnectionStrings:TransporteDBConnectionString.ProviderName %>" SelectCommand="SELECT * FROM [Propietarios]"></asp:SqlDataSource>



</asp:Content>
