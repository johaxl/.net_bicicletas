<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="registroBicicletas.aspx.cs" Inherits="appBicicletas.registroBicicletas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
    <br><br>
    <center>
        <div class="card shadow-lg p-4" style="max-width: 400px; background-color: #BEDEC0">
            <h2 class="text-center mb-4">Nuevo registro</h2>
            <asp:Label ID="lblMarca" runat="server" Text="Marca"></asp:Label>
            <asp:TextBox ID="txtMarca" runat="server" placeholder="SANTA CRUZ" CssClass="form-control w-100"></asp:TextBox>
            <br>
            <asp:Label ID="lblModelo" runat="server" Text="Modelo"></asp:Label>
            <asp:TextBox ID="txtModelo" runat="server" placeholder="V10" CssClass="form-control w-100"></asp:TextBox>
            <br>
            <asp:Label ID="lblSize" runat="server" Text="Tamaño"></asp:Label>
            <asp:TextBox ID="txtSize" runat="server" placeholder="29" CssClass="form-control w-100"></asp:TextBox>
            <br>
            <asp:Label ID="lblPeso" runat="server" Text="Peso"></asp:Label>
            <asp:TextBox ID="txtPeso" runat="server" placeholder="16.5" CssClass="form-control w-100"></asp:TextBox>
            <br>
            <asp:Label ID="lblCategoria" runat="server" Text="Categoría"></asp:Label>
            <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-control w-100">
                <asp:ListItem Text="Selecciona una categoría" Value="" />
                <asp:ListItem Text="Montaña" Value="Montaña" />
                <asp:ListItem Text="Ruta" Value="Ruta" />
                <asp:ListItem Text="Eléctrica" Value="Eléctrica" />
                <asp:ListItem Text="Urbana" Value="Urbana" />
                <asp:ListItem Text="BMX" Value="BMX" />
            </asp:DropDownList>
            <br>
            <asp:Label ID="lblColor" runat="server" Text="Color"></asp:Label>
            <asp:TextBox ID="txtColor" runat="server" placeholder="Rojo" CssClass="form-control w-100"></asp:TextBox>
            <br>
            <asp:Label ID="lblDescuento" runat="server" Text="Descuento"></asp:Label>
            <asp:DropDownList ID="ddlDescuento" runat="server" CssClass="form-control w-100">
                <asp:ListItem Text="Selecciona un descuento" Value="" />
                <asp:ListItem Text="Sin descuento" Value="0" />
                <asp:ListItem Text="20%" Value="20" />
                <asp:ListItem Text="30%" Value="30" />
                <asp:ListItem Text="15%" Value="15" />
                <asp:ListItem Text="20%" Value="20" />
                <asp:ListItem Text="30%" Value="30" />
            </asp:DropDownList>
            <br>
            <asp:Label ID="lblDisponibilidad" runat="server" Text="Disponibilidad"></asp:Label>
            <asp:DropDownList ID="ddlDisponibilidad" runat="server" CssClass="form-control w-100">
                <asp:ListItem Text="Selecciona disponibilidad" Value="" />
                <asp:ListItem Text="Libre" Value="Libre" />
                <asp:ListItem Text="Ocupado" Value="Ocupado" />
            </asp:DropDownList>
            <br>
            <asp:Label ID="lblPrecio" runat="server" Text="Precio por dia"></asp:Label>
            <asp:TextBox ID="txtPrecio" runat="server" placeholder="10.00" CssClass="form-control w-100"></asp:TextBox>
            <br>
            <asp:Label ID="lblImagenUrl" runat="server" Text="Suba una imagen"></asp:Label>
            <asp:FileUpload ID="fileImagen" runat="server" CssClass="form-control w-100" accept="image/*"/>
            <br>
            <asp:Button ID="btnCrear" runat="server" CssClass="btn w-100 mb-3" style="background-color: #6DB178; color:white" Text="Crear" OnClick="btnCrear_Click" />
            <br>
            <asp:Button ID="btnCancelar" runat="server" CssClass="btn w-100 mb-3" style="background-color: #6DB178; color:white" Text="Cancelar" OnClick="btnCancelar_Click" />
            <br>
            <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" />
        </div>
    </center>
</div>
</asp:Content>
