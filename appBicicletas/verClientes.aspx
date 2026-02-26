<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="verClientes.aspx.cs" Inherits="appBicicletas.verClientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 style="text-align:center">Clientes registrados</h2>
        <br />
        <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="alert" />
        <br />
        <asp:GridView ID="gridViewClientes" runat="server" CssClass="table table-bordered border-black" 
                      AutoGenerateColumns="False" GridLines="None" CellPadding="4" DataKeyNames="cedUsu" 
                      OnRowEditing="gridViewClientes_RowEditing" OnRowUpdating="gridViewClientes_RowUpdating"
                      OnRowCancelingEdit="gridViewClientes_RowCancelingEdit" OnRowDeleting="gridViewClientes_RowDeleting">
            <HeaderStyle BackColor="#BEDEC0" Font-Bold="True" ForeColor="Black" />
            <Columns>
                <asp:BoundField DataField="cedUsu" HeaderText="Cédula" />
                <asp:BoundField DataField="nomUsu" HeaderText="Nombres" />
                <asp:BoundField DataField="apeUsu" HeaderText="Apellidos" />
                <asp:BoundField DataField="numUsu" HeaderText="Teléfono" />
                <asp:BoundField DataField="mailUsu" HeaderText="Correo electrónico" />
                <asp:BoundField DataField="passUsu" HeaderText="Contraseña" />
                <asp:BoundField DataField="perfilUsu" HeaderText="Perfil" />

                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="✏️ Editar"
                            CssClass="btn btn-warning btn-sm" />
                        <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="🗑️ Eliminar"
                            CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('¿Estás seguro de que deseas eliminar este cliente?');" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Button ID="btnUpdate" runat="server" CommandName="Update" Text="💾 Guardar"
                            CssClass="btn btn-success btn-sm" />
                        <asp:Button ID="btnCancel" runat="server" CommandName="Cancel" Text="❌ Cancelar"
                            CssClass="btn btn-secondary btn-sm" />
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
