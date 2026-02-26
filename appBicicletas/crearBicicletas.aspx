<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="crearBicicletas.aspx.cs" Inherits="appBicicletas.crearBicicletas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2 style="text-align:center;">Bicicletas disponibles</h2>
        <br />
        <asp:Button ID="btnCrearRegistro" CssClass="btn" style="background-color: #6DB178; color: white" runat="server" Text="Crear nuevo registro" OnClick="btnCrearRegistro_Click" />
        <br>
        <br /><br />
        <asp:GridView ID="gvBicicletas" runat="server" CssClass="table table-bordered border-black"
            AutoGenerateColumns="False" GridLines="None" CellPadding="4" DataKeyNames="idBici"
            OnRowUpdating="gvBicicletas_RowUpdating" OnRowEditing="gvBicicletas_RowEditing"
            OnRowCancelingEdit="gvBicicletas_RowCancelingEdit" OnRowDeleting="gvBicicletas_RowDeleting">
    
            <HeaderStyle BackColor="#6DB178" Font-Bold="True" ForeColor="White" />
    
            <Columns>
                <asp:BoundField DataField="idBici" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="marcaBici" HeaderText="Marca" />
                <asp:BoundField DataField="modeloBici" HeaderText="Modelo" />
                <asp:BoundField DataField="sizeBici" HeaderText="Tamaño" />
                <asp:BoundField DataField="pesoBici" HeaderText="Peso (kg)" />
                <asp:BoundField DataField="catBici" HeaderText="Categoría" />
                <asp:BoundField DataField="colorBici" HeaderText="Color" />
                <asp:BoundField DataField="precio" HeaderText="Precio por día" />
                <asp:BoundField DataField="descuBici" HeaderText="Descuento" />
                <asp:BoundField DataField="dispBici" HeaderText="Disponibilidad" />
                <asp:TemplateField HeaderText="Imagen">
                    <ItemTemplate>
                        <img src='<%# "crearBicicletas.aspx?handler=MostrarImagen&id=" + Eval("idBici") %>' alt="Imagen"
                             style="width:100px; height:100px; border-radius: 5px;" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="✏️ Editar"
                            CssClass="btn btn-warning btn-sm" />
                        <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="🗑️ Eliminar"
                            CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('¿Estás seguro de que deseas eliminar esta bicicleta?');" />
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
