<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormVehiculo.aspx.vb" Inherits="ControlVehiculos1.FormVehiculo" %>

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

    <h2 class="text-center">Formulario de Vehiculos</h2>

    <asp:HiddenField ID="editando" runat="server" />

    <div class="container d-flex flex-grow-1 flex-wrap mb-3 gap-3 col-12 col-md">
        <asp:TextBox ID="txtPlaca" CssClass="form-control" Placeholder="Placa" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtMarca" CssClass="form-control" Placeholder="Marca" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtModelo" CssClass="form-control" Placeholder="Modelo" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtAnio" CssClass="form-control" Placeholder="Año" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtColor" CssClass="form-control" Placeholder="Color" runat="server"></asp:TextBox>
        <asp:DropDownList ID="dlPropietario" runat="server">
            <asp:ListItem Text="Seleccione un Propietario" Value="" />
        </asp:DropDownList>


        <asp:Button ID="btnGuardar" CssClass="btn btn-primary btn-hover-move" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        <asp:Button ID="btnActualizar" runat="server" CssClass="btn btn-primary btn-hover-move" Text="Actualizar" OnClick="btnActualizar_Click" />

        <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
    </div>

    <asp:GridView ID="gvVehiculos" CssClass="table table-striped table-hover table-success" runat="server" AutoGenerateColumns="False"
        DataKeyNames="IdVehiculo" DataSourceID="SqlVehiculos" OnRowDeleting="gvVehiculos_RowDeleting" OnRowUpdating="gvVehiculos_RowUpdating"
        OnSelectedIndexChanged="gvVehiculos_SelectedIndexChanged" OnRowEditing="gvVehiculos_RowEditing">
        <Columns>
            <asp:CommandField ShowSelectButton="True" ControlStyle-CssClass="btn btn-success" />
            <asp:BoundField DataField="IdVehiculo" HeaderText="IdVehiculo" InsertVisible="False" ReadOnly="True" SortExpression="IdVehiculo" />
            <asp:BoundField DataField="Placa" HeaderText="Placa" SortExpression="Placa" />
            <asp:BoundField DataField="Marca" HeaderText="Marca" SortExpression="Marca" />
            <asp:BoundField DataField="Modelo" HeaderText="Modelo" SortExpression="Modelo" />
            <asp:BoundField DataField="Anio" HeaderText="Anio" SortExpression="Anio" />
            <asp:BoundField DataField="Color" HeaderText="Color" SortExpression="Color" />
            <asp:BoundField DataField="Propietario" HeaderText="Propietario" SortExpression="Propietario" />
            <asp:CommandField ShowDeleteButton="True" ControlStyle-CssClass="btn btn-danger" />
        </Columns>
    </asp:GridView>


    <asp:SqlDataSource ID="SqlVehiculos" runat="server"
        ConnectionString="<%$ ConnectionStrings:TransporteDBConnectionString2 %>"
        ProviderName="<%$ ConnectionStrings:TransporteDBConnectionString2.ProviderName %>"
        SelectCommand="SELECT V.IdVehiculo, V.Placa, V.Marca, V.Modelo, V.Anio, V.Color,
                   P.Nombre + ' ' + P.Apellido1 + ' ' + P.Apellido2 AS Propietario
                   FROM Vehiculos V
                   INNER JOIN Propietarios P ON V.IdPropietario = P.IdPropietario"></asp:SqlDataSource>

    <asp:Button ID="btnPropietarios" runat="server" CssClass="btn btn-dark btn-hover-move" Text="Propietarios" OnClick="btnPropietarios_Click" />


</asp:Content>
