<%@ Page Title="Promociones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="promociones.aspx.cs" Inherits="appBicicletas.promociones" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Promociones de Bicicletas</h1>
        <p>¡Aprovecha nuestras increíbles ofertas en bicicletas!</p>
        
        <asp:Label ID="lblMensaje" runat="server" CssClass="text-info"></asp:Label>
        
        <div class="row">
            <asp:Repeater ID="RepeaterPromociones" runat="server" OnItemCommand="RepeaterPromociones_ItemCommand"><ItemTemplate>
        <div class="col-md-6">
            <div class="card mb-4">
                <img src='<%# "verbicletas.aspx?idBici=" + Eval("idBici") %>' class="card-img-top" alt='<%# Eval("marcaBici") %>' />
                <div class="card-body">
                    <h5 class="card-title"><%# Eval("marcaBici") %> - <%# Eval("modeloBici") %></h5>
                    <p class="card-text">Descuento: <%# Eval("descuBici") %>%</p>
                    <p class="card-text">Color: <%# Eval("colorBici") %></p>
                    <asp:Button ID="btn_reservar" runat="server" CssClass="btn btn-success" 
                        Text="Reservar" CommandArgument='<%# Eval("idBici") %>' CommandName="Reservar" />
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>

        </div>
    </div>
</asp:Content>
