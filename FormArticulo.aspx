    <%@ Page Title="Gestión de Artículos IT" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormArticulo.aspx.vb" Inherits="InventarioIT.FormArticulo" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%-- Estilo Verde Disagro --%>
    <style>
        .btn-disagro {
            background-color: #00703C; /* Verde Disagro: un verde bosque oscuro */
            border-color: #00703C;
            color: white;
        }
        .btn-disagro:hover {
            background-color: #005a30;
            border-color: #005a30;
            color: white;
        }
        .text-disagro {
            color: #00703C;
        }
        .border-disagro {
            border-color: #00703C !important;
        }
    </style>
    
    <h2>Gestión de Artículos de Inventario IT</h2>

    <asp:HiddenField ID="hdnIdArticulo" runat="server" />
    <asp:HiddenField ID="hdnIdDetalle" runat="server" />

    <div class="row">
        <%-- COLUMNA 1: Datos del Artículo --%>
        <div class="col-md-6 border-end border-disagro">
            <h5 class="text-disagro">Datos del Artículo</h5>
            
            <div class="form-group mb-3">
                <label>Tipo de Artículo:</label>
                <asp:TextBox ID="Txt_TipoArticulo" runat="server" CssClass="form-control" placeholder="Ej: Laptop, Monitor, Teléfono" />
                <asp:RequiredFieldValidator ID="rfvTipo" runat="server" ControlToValidate="Txt_TipoArticulo" ErrorMessage="* Tipo requerido" ForeColor="Red" Display="Dynamic" />
            </div>

            <div class="form-group mb-3">
                <label>Marca:</label>
                <asp:TextBox ID="Txt_Marca" runat="server" CssClass="form-control" placeholder="Ej: Dell, HP, Cisco" />
                <asp:RequiredFieldValidator ID="rfvMarca" runat="server" ControlToValidate="Txt_Marca" ErrorMessage="* Marca requerida" ForeColor="Red" Display="Dynamic" />
            </div>

            <div class="form-group mb-3">
                <label>Número de Serie:</label>
                <asp:TextBox ID="Txt_NumeroSerie" runat="server" CssClass="form-control" placeholder="Número de Serie Único" />
                <asp:RequiredFieldValidator ID="rfvSerie" runat="server" ControlToValidate="Txt_NumeroSerie" ErrorMessage="* Serie requerida" ForeColor="Red" Display="Dynamic" />
            </div>
            
             <div class="form-group mb-3">
                <label>Descripción:</label>
                <asp:TextBox ID="Txt_Descripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>

            <div class="form-group mb-3">
                <label>Asignar a Empleado:</label>
                <asp:DropDownList ID="ddlEmpleado" runat="server" InitialValue="0" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvEmpleado" runat="server" ControlToValidate="ddlEmpleado" InitialValue="0" ErrorMessage="* Asignación requerida" ForeColor="Red" Display="Dynamic" />
            </div>
        </div>

        <%-- COLUMNA 2: Detalles de Compra (DetallesArt) --%>
        <div class="col-md-6">
            <h5 class="text-disagro">Detalles de Compra/Activo</h5>
            
            <div class="form-group mb-3">
                <label>Fecha de Compra:</label>
                <asp:TextBox ID="Txt_FechaCompra" runat="server" CssClass="form-control" TextMode="Date" />
                <asp:RequiredFieldValidator ID="rfvFechaCompra" runat="server" ControlToValidate="Txt_FechaCompra" ErrorMessage="* Fecha requerida" ForeColor="Red" Display="Dynamic" />
            </div>

            <div class="form-group mb-3">
                <label>Proveedor:</label>
                <asp:TextBox ID="Txt_Proveedor" runat="server" CssClass="form-control" placeholder="Nombre del proveedor" />
            </div>

            <div class="form-group mb-3">
                <label>Número de Factura:</label>
                <asp:TextBox ID="Txt_NFactura" runat="server" CssClass="form-control" placeholder="Ej: 123456" />
            </div>

              <div class="form-group mb-3">
                <label>Número de Activo:</label>
                <asp:TextBox ID="Txt_NActivo" runat="server" CssClass="form-control" placeholder="Ej: 123456" />
            </div>
        </div>
    </div>
    
    <div class="mt-4 mb-3">
        <asp:Button ID="btn_Guardar" CssClass="btn btn-disagro" runat="server" Text="Guardar Artículo" OnClick="btn_Guardar_Click" />
        <asp:Button ID="btn_Actualizar" CssClass="btn btn-success" runat="server" Text="Actualizar" OnClick="btn_Actualizar_Click" Visible="False" />
        <asp:Button ID="btn_Cancelar" CssClass="btn btn-secondary" runat="server" Text="Cancelar Edición" OnClick="btn_Cancelar_Click" Visible="False" />
    </div>
    
    <p><asp:Label ID="Lbl_Mensaje" runat="server" /></p>
    
    <asp:ValidationSummary ID="vsArticulo" runat="server" ShowSummary="True" HeaderText="Corrige los siguientes errores: " CssClass="alert alert-warning" />

    <%-- GridView para Listar Artículos --%>
    <asp:GridView ID="Gv_Articulos" 
        runat="server" 
        AutoGenerateColumns="False" 
        DataKeyNames="IdArticulo"
        OnRowDeleting="Gv_Articulos_RowDeleting"
        OnSelectedIndexChanged="Gv_Articulos_SelectedIndexChanged"
        CssClass="table table-striped table-bordered mt-4">
        
        <Columns>
            <asp:CommandField ShowSelectButton="True" ControlStyle-CssClass="btn btn-info btn-sm" SelectText="Editar" />
            <asp:BoundField DataField="IdArticulo" HeaderText="ID" ReadOnly="True" SortExpression="IdArticulo" />
            <asp:BoundField DataField="TipoArticulo" HeaderText="Tipo" SortExpression="TipoArticulo" />
            <asp:BoundField DataField="Marca" HeaderText="Marca" SortExpression="Marca" />
            <asp:BoundField DataField="NumeroSerie" HeaderText="Serie" SortExpression="NumeroSerie" />
            <asp:BoundField DataField="EmpleadoAsignado" HeaderText="Asignado a" SortExpression="EmpleadoAsignado" />
            <asp:BoundField DataField="Activo" HeaderText="No. Activo" SortExpression="Activo" />
            <asp:BoundField DataField="FechaCompra" HeaderText="F. Compra" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:CommandField ShowDeleteButton="True" ControlStyle-CssClass="btn btn-danger btn-sm" />
        </Columns>
    </asp:GridView>


</asp:Content>
