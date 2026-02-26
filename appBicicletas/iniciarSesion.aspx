<%@ Page Title="Inicio de Sesión" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="iniciarSesion.aspx.cs" Inherits="appBicicletas.iniciarSesion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .login-container {
            display: flex;
            justify-content: space-between;
            align-items: center;
            height: 80vh;
            padding: 20px;
            background: linear-gradient(135deg, #B7E3A8, #6DB178);
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        .form-card {
            width: 40%;
            padding: 40px;
            background-color: white;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }

        .form-card h2 {
            text-align: center;
            color: #4E7D51;
            margin-bottom: 20px;
        }

        .form-card .form-control {
            margin-bottom: 15px;
            border-radius: 5px;
            border: 1px solid #6DB178;
            padding: 10px;
        }

        .form-card .btn {
            background-color: #6DB178;
            color: white;
            width: 100%;
            padding: 10px;
            border: none;
            border-radius: 5px;
            font-weight: bold;
            transition: background-color 0.3s ease;
        }

        .form-card .btn:hover {
            background-color: #4E7D51;
        }

        .logo-section {
            width: 50%;
            text-align: center;
            color: white;
        }

        .logo-section img {
            max-width: 300px;
            margin-bottom: 20px;
        }

        .logo-section p {
            font-size: 1.5rem;
            font-weight: 500;
            font-style: italic;
            line-height: 1.5;
        }
    </style>

    <div class="login-container">
        <!-- Sección del formulario -->
        <div class="form-card">
            <h2>Inicio de sesión</h2>
            <asp:Label ID="lblEmail" runat="server" Text="Correo electrónico"></asp:Label>
            <asp:TextBox ID="txtEmail" runat="server" placeholder="ejemplo@gmail.com" CssClass="form-control"></asp:TextBox>
            
            <asp:Label ID="lblPass" runat="server" Text="Contraseña"></asp:Label>
            <asp:TextBox ID="txtPass" runat="server" placeholder="*****" TextMode="Password" CssClass="form-control"></asp:TextBox>
            
            <asp:Button ID="btnIngresar" runat="server" CssClass="btn mb-3" Text="Ingresar" OnClick="btnIngresar_Click1" />
            <asp:Button ID="btnRegistrar" runat="server" CssClass="btn" Text="Regístrate" PostBackUrl="~/registroCliente.aspx" />

            <br />
            <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="text-danger"></asp:Label>
        </div>

        <!-- Sección del logo -->
        <div class="logo-section">
            <img src="images/logo.png" alt="Bike Aventure Logo">
            <p>“¡Bienvenido! Pedalea hacia la aventura. <br> Inicia sesión para comenzar tu recorrido.” 🚴‍♂️</p>
        </div>
    </div>
</asp:Content>
