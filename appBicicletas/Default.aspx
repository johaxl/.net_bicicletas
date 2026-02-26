<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="appBicicletas._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .container {
            padding: 20px;
            background: linear-gradient(135deg, #B7E3A8, #6DB178);
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        .header-section {
            display: flex;
            align-items: center;
            margin-bottom: 20px;
        }

        .header-section img {
            width: 120px;
            margin-right: 20px;
        }

        .header-section h1 {
            font-size: 2.5rem;
            color: #4E7D51;
            margin: 0;
        }

        .header-section h3 {
            font-size: 1.5rem;
            color: #6B8E58;
        }

        .info-section {
            display: flex;
            align-items: center;
            background-color: white;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
        }

        .info-section p {
            flex: 1;
            font-size: 1.2rem;
            color: #333;
            margin: 0;
        }

        .info-section img {
            width: 250px;
            border-radius: 8px;
            margin-left: 20px;
        }

        .pricing-section {
            background-color: white;
            border-radius: 8px;
            padding: 20px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
        }

        .pricing-section h3,
        .pricing-section h4 {
            color: #4E7D51;
        }

        .pricing-section ul {
            padding-left: 20px;
        }

        .pricing-section li {
            font-size: 1.1rem;
            color: #555;
            margin-bottom: 5px;
        }
    </style>

    <div class="container">
        <!-- Sección de encabezado -->
        <div class="header-section">
            <img src="images/logo.png" alt="Bike Aventure Logo">
            <div>
                <h1>BIKE AVENTURE</h1>
                <h3>Disfruta de tu aventura en ruedas</h3>
            </div>
        </div>
        
        <!-- Secciones de información -->
        <div class="info-section">
            <p>Reserva tus bicicletas para la temporada 2025 del Camino de Santiago de forma fácil y cómoda a través de nuestra plataforma. Asegúrate de contar con el equipo perfecto para tu aventura reservando con antelación.</p>
            <img src="images/14.jpg" alt="Reserva tu bicicleta">
        </div>

        <div class="info-section">
            <p>Aquí podrás encontrar las distintas webs que tenemos para facilitaros el Camino de Santiago. Desde dos páginas webs <a href="#">Bicicaminos</a> y <a href="#">Bicigreen</a>, donde podrás encontrar distintos tipos de alojamientos a lo largo de los caminos, hasta nuestra <a href="#">Tienda Virtual del Bicigrino</a> para alquilar bicicletas.</p>
            <img src="images/15.jpg" alt="Camino de Santiago">
        </div>

        <div class="info-section">
            <p>No dejes pasar esta oportunidad de reservar tus bicicletas y adelantarte a posibles contratiempos como la gran demanda que se prevé.</p>
            <img src="images/16.jpg" alt="Alta demanda de bicicletas">
        </div>

        <!-- Sección de precios -->
        <div class="pricing-section">
            <h3>Tarifas de Alquiler de Bicicletas:</h3>
            <ul>
                <li>1 Hora: $5</li>
                <li>Medio Día (4 horas): $15</li>
                <li>Día Completo (8 horas): $25</li>
                <li>Fin de Semana (2 días): $40</li>
                <li>Semana Completa (7 días): $100</li>
            </ul>
            <h4>Extras Opcionales:</h4>
            <ul>
                <li>Casco: $2 por día</li>
                <li>Candado de seguridad: $1 por día</li>
                <li>Asiento infantil: $3 por día</li>
            </ul>
        </div>
    </div>
</asp:Content>
