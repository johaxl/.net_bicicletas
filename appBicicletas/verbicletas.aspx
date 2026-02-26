<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="verbicletas.aspx.cs" Inherits="appBicicletas.verbicletas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="text-align: right; margin-bottom: 20px;">
        <asp:TextBox ID="txtBuscarMarca" runat="server" CssClass="form-control" placeholder="Ingresa el tamaño"></asp:TextBox>
        <asp:Button ID="btn_buscar" runat="server" CssClass="btn btn-primary" Text="Buscar" OnClick="btn_buscar_Click" />
        <asp:Label ID="lblMensaje" runat="server" CssClass="alert" Visible="false"></asp:Label>
    </div>
    <div style="text-align: center; padding: 20px;">
        <h2 style="color: #333; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;">Mira nuestras bicicletas</h2>
        <p style="color: #666; font-size: 16px;">Encuentra la bicicleta ideal para ti</p>
        <table style="width: 100%; border-collapse: collapse;">
            <asp:Repeater ID="RepeaterBicicletas" runat="server" OnItemCommand="RepeaterBicicletas_ItemCommand">
                <HeaderTemplate>
                    <tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <td style="width: 25%; padding: 10px; vertical-align: top;">
                        <div style="border: 1px solid #ddd; border-radius: 8px; box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); overflow: hidden; text-align: center; transition: transform 0.3s;">
                            <div style="width: 100%; height: 200px; overflow: hidden;">
                                <img src='verbicletas.aspx?idBici=<%# Eval("idBici") %>' alt='<%# Eval("marcaBici") %>' 
                                     style="width: 100%; height: 100%; object-fit: cover; transition: transform 0.3s;" 
                                     onmouseover="this.style.transform='scale(1.1)';" 
                                     onmouseout="this.style.transform='scale(1)';" />
                            </div>
                            <div style="padding: 15px;">
                                <h4 style="margin: 10px 0; font-size: 18px;"><%# Eval("marcaBici") %> - <%# Eval("modeloBici") %></h4>
                               <asp:Button ID="btn_reservar" runat="server" CssClass="btn btn-success" 
                                   Text="Reservar" CommandArgument='<%# Eval("idBici") %>' CommandName="Reservar" />
                            </div>
                        </div>
                    </td>
                    <%# (Container.ItemIndex + 1) % 4 == 0 ? "</tr><tr>" : "" %>
                </ItemTemplate>
                <FooterTemplate>
                    </tr>
                </FooterTemplate>
            </asp:Repeater>
        </table>
    </div>
</asp:Content>
