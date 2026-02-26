<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="registroCliente.aspx.cs" Inherits="appBicicletas.registroCliente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <br>
        <br>
        <br>
        <center>
            <div class="card shadow-lg p-4" style="max-width: 400px; background-color: #BEDEC0">
                <h2 class="text-center mb-4">Únete a nosotros</h2>
                <asp:Label ID="lblCedula" runat="server" style="text-align: left" Text="Cédula"></asp:Label>
                <asp:TextBox ID="txtCedula" runat="server" placeholder="1234567890" CssClass="form-control w-100"></asp:TextBox>
                <br>
                <asp:Label ID="lblNombres" runat="server" style="text-align: left" Text="Nombres"></asp:Label>
                <asp:TextBox ID="txtNombres" runat="server" placeholder="Bryan Santiago" CssClass="form-control w-100"></asp:TextBox>
                <br>
                <asp:Label ID="lblApellidos" runat="server" style="text-align: left" Text="Apellidos"></asp:Label>
                <asp:TextBox ID="txtApellidos" runat="server" placeholder="Medina Carrera" CssClass="form-control w-100"></asp:TextBox>
                <br>
                <asp:Label ID="lblTelf" runat="server" style="text-align: left" Text="Teléfono"></asp:Label>
                <asp:TextBox ID="txtTelf" runat="server" placeholder="0987654321" CssClass="form-control w-100"></asp:TextBox>
                <br>
                <asp:Label ID="lblEmail" runat="server" style="text-align: left" Text="Correo eletrónico"></asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" placeholder="ejemplo@gmail.com" CssClass="form-control w-100"></asp:TextBox>
                <br>
                <asp:Label ID="lblPass" runat="server" style="text-align: left" Text="Contraseña"></asp:Label>
                <asp:TextBox ID="txtPass" runat="server" placeholder="contraseñaSegura123" CssClass="form-control w-100" TextMode="Password"></asp:TextBox>
                <br>
                <asp:Label ID="lblPassConf" runat="server" style="text-align: left" Text="Confirmar contraseña"></asp:Label>
                <asp:TextBox ID="txtPassConf" runat="server" placeholder="contraseñaSegura123" CssClass="form-control w-100" TextMode="Password"></asp:TextBox>
                <br>
                <asp:Button ID="btnIngresar" runat="server" CssClass="btn w-100 mb-3" style="background-color: #6DB178; color:white" Text="Crear cuenta" OnClick="btnIngresar_Click" />
                <asp:Button ID="btnRegistrar" runat="server" CssClass="btn w-100 mb-3" style="background-color: #6DB178; color:white" Text="Ya tengo cuenta" OnClick="btnRegistrar_Click" />
                <br>
                <asp:Label ID="lblMensaje" runat="server" Text="Mensaje"></asp:Label>
            </div>
        </center>
    </div>
</asp:Content>
