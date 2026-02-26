<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="verReservas.aspx.cs" Inherits="appBicicletas.verReservas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div CssClass="container">
        <h1 style="text-align:center">
            Reservas
        </h1>
        <br>
        <br>
        <asp:Label ID="lblMensaje" runat="server" Text="Label"></asp:Label>
        <br />
        <br />
        <asp:GridView ID="gridViewReservas" CssClass="table table-bordered border-black" runat="server" AutoGenerateColumns="False" GridLines="None" CellPadding="4" OnRowCommand="gridViewReservas_RowCommand">
            <HeaderStyle BackColor="#BEDEC0" Font-Bold="True" ForeColor="Black" />
            <Columns>
                <asp:BoundField DataField="idReservas" HeaderText="ID" />
                <asp:BoundField DataField="cedUsuario" HeaderText="Cédula" />
                <asp:BoundField DataField="idBicicleta" HeaderText="ID bicicleta" />
                <asp:BoundField DataField="fechIni" DataFormatString="{0:yyyy-MM-dd}" HeaderText="Fecha de inicio" />
                <asp:BoundField DataField="fechFin" DataFormatString="{0:yyyy-MM-dd}" HeaderText="Fecha de finalización" />
                <asp:BoundField DataField="metodoPagoReservas" HeaderText="Método de pago" />
                <asp:BoundField DataField="promoReservas" HeaderText="Promoción" />
                <asp:BoundField DataField="montoReservas" HeaderText="Total" />
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate>
                        <asp:Label ID="lblEstado" runat="server" Text='<%# Eval("estado") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Acción">
                    <ItemTemplate>
                        <asp:Button ID="btnPagar" runat="server" Text="Marcar como Pagado" CssClass="btn btn-success" CommandName="Pagar" CommandArgument='<%# Eval("idReservas") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
