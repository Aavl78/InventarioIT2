<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormInventario.aspx.vb" Inherits="InventarioIT.FormInventario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <h2>Inventario de Activos por Empleado</h2>
    
    <div class="row mb-4">
        <div class="col-md-6">
            <p><strong>Seleccionar Empleado para ver Inventario:</strong></p>
            <asp:DropDownList ID="ddlEmpleados" 
                runat="server" 
                AutoPostBack="True" 
                OnSelectedIndexChanged="ddlEmpleados_SelectedIndexChanged"
                CssClass="form-control" />
        </div>
        <div class="col-md-6">
            <p><strong>Empleado Destino para Reasignación:</strong></p>
            <asp:DropDownList ID="ddlNuevoEmpleado" 
                runat="server" 
                CssClass="form-control" />
        </div>
    </div>
    
    <hr />

    <%-- Etiqueta para mensajes de éxito/error --%>
    <asp:Label ID="Lbl_Mensaje" runat="server" Text="" CssClass="d-block mb-3"></asp:Label>

    
    <asp:GridView ID="gvArticulos" 
        runat="server" 
        AutoGenerateColumns="False" 
        DataKeyNames="IdArticulo" 
        OnRowCommand="gvArticulos_RowCommand" 
        CssClass="table table-striped table-bordered">
        
        <Columns>
            <asp:BoundField DataField="TipoArticulo" HeaderText="Tipo" />
            <asp:BoundField DataField="Marca" HeaderText="Marca" />
            <asp:BoundField DataField="NumeroSerie" HeaderText="Serie" />
            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
            
            <asp:TemplateField HeaderText="Acción">
                <ItemTemplate>
                    <asp:LinkButton ID="btnReasignar" 
                        runat="server" 
                        Text="Reasignar a Destino" 
                        CommandName="Reasignar" 
                        CommandArgument='<%# Container.DataItemIndex %>' 
                        CssClass="btn btn-warning btn-sm" />
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>

</asp:Content>