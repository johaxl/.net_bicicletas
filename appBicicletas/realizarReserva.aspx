<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="realizarReserva.aspx.cs" Inherits="appBicicletas.realizarReserva" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1 style="text-align:center">Realiza tu reserva</h1>
        <br />
        <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="alert" />
        <br />
        <center>
            <center class="card shadow-lg p-4" style="max-width: 400px; background-color: #BEDEC0">
            <asp:TextBox ID="txtCedula" runat="server" CssClass="d-none"></asp:TextBox>
            <asp:Label ID="lblBicicleta" runat="server" Text="Nombre de la bicicleta"></asp:Label>
            <asp:TextBox ID="txtNombreBicicleta" runat="server" placeholder="Bicicleta" CssClass="form-control w-100"></asp:TextBox>
            <br />
            <asp:Label ID="lblSize" runat="server" Text="Tamaño"></asp:Label>
            <asp:TextBox ID="txtSize" runat="server" placeholder="26 pulgadas" CssClass="form-control w-100"></asp:TextBox>
            <br />
            <asp:Label ID="lblModelo" runat="server" Text="Modelo"></asp:Label>
            <asp:TextBox ID="txtModelo" runat="server" placeholder="Modelo" CssClass="form-control w-100"></asp:TextBox>
            <br />
            <asp:Label ID="lblCat" runat="server" Text="Categoría"></asp:Label>
            <asp:TextBox ID="txtCat" runat="server" placeholder="Categoría" CssClass="form-control w-100"></asp:TextBox>
            <br />
            <asp:Label ID="lblColor" runat="server" Text="Color"></asp:Label>
            <asp:TextBox ID="txtColor" runat="server" placeholder="Rojo" CssClass="form-control w-100"></asp:TextBox>
            <br />
            <asp:Label ID="lblFechIni" runat="server" Text="Fecha de inicio"></asp:Label>
            <asp:TextBox ID="txtFechIni" runat="server" TextMode="Date" CssClass="form-control w-100" AutoPostBack="true" OnTextChanged="CalcularTarifa"></asp:TextBox>
            <br />
            <asp:Label ID="lblFechFin" runat="server" Text="Fecha de finalización"></asp:Label>
            <asp:TextBox ID="txtFechFin" runat="server" TextMode="Date" CssClass="form-control w-100" AutoPostBack="true" OnTextChanged="CalcularTarifa"></asp:TextBox>
            <br />
            <asp:Label ID="lblPrecio" runat="server" Text="Precio por día"></asp:Label>
            <asp:TextBox ID="txtPrecio" runat="server" placeholder="10.00" CssClass="form-control w-100" ReadOnly="True"></asp:TextBox>
            <br />
            <asp:Label ID="lblTarifa" runat="server" Text="Tarifa"></asp:Label>
            <asp:TextBox ID="txtTarifa" runat="server" placeholder="20.00" CssClass="form-control w-100" ReadOnly="True"></asp:TextBox>
            <br />
            <asp:Label ID="lblMetodoPago" runat="server" Text="Método de pago"></asp:Label>
            <asp:DropDownList ID="dropDownListPago" runat="server" CssClass="form-control w-100">
                <asp:ListItem>Efectivo</asp:ListItem>
                <asp:ListItem>Transferencia</asp:ListItem>
            </asp:DropDownList>
            <br />
            <asp:Label ID="lblEstado" runat="server" Text="Estado"></asp:Label>
            <asp:TextBox ID="txtEstado" runat="server" CssClass="form-control w-100" ReadOnly="True" Text="Pendiente"></asp:TextBox>
            <br />
            <asp:Button ID="btnReservar" runat="server" CssClass="btn btn-success w-100" Text="Registrar reserva" OnClick="btnReservar_Click" />
            <asp:Button ID="btnCancelar" runat="server" CssClass="btn btn-secondary w-100 mt-2" Text="Cancelar" OnClick="btnCancelar_Click" />
        </center>
    </center>
</asp:Content>
