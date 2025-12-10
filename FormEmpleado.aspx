<%@ Page Title="Empleados Disagro" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormEmpleado.aspx.vb" Inherits="InventarioIT.FormEmpleado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Mantenimiento de Empleados</h2>

    <asp:HiddenField ID="hdnIdEmpleado" runat="server" />
    
    <div class="form-group mb-3">
        <label>Nombre:</label>
        <asp:TextBox ID="Txt_Nombre" runat="server" CssClass="form-control" placeholder="Nombre" />
        <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="Txt_Nombre" ErrorMessage="* Nombre requerido" ForeColor="Red" Display="Dynamic" />
    </div>
    
    <div class="form-group mb-3">
        <label>Primer Apellido:</label>
        <asp:TextBox ID="Txt_PrimerApellido" runat="server" CssClass="form-control" placeholder="Primer Apellido" />
        <asp:RequiredFieldValidator ID="rfvPrimerApellido" runat="server" ControlToValidate="Txt_PrimerApellido" ErrorMessage="* Primer Apellido requerido" ForeColor="Red" Display="Dynamic" />
    </div>

    <div class="form-group mb-3">
        <label>Segundo Apellido:</label>
        <asp:TextBox ID="Txt_SegundoApellido" runat="server" CssClass="form-control" placeholder="Segundo Apellido" />
        </div>
    
    <div class="form-group mb-3">
        <label>Correo:</label>
        <asp:TextBox ID="Txt_Correo" runat="server" CssClass="form-control" placeholder="Correo" TextMode="Email" />
        <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="Txt_Correo" ErrorMessage="* Correo requerido" ForeColor="Red" Display="Dynamic" />
        </div>

 

    <div Class="form-group mb-3">
        <label>Teléfono : </label>
        <asp:TextBox ID="Txt_Telefono" runat="server" CssClass="form-control" placeholder="Teléfono" TextMode="Number" />
        <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="Txt_Telefono" ErrorMessage="* Teléfono requerido" ForeColor="Red" Display="Dynamic" />
        
    </div> 

    <div class="form-group mb-3">
        <label>Departamento : </label>
        <asp:DropDownList ID="ddlDepartamento" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator ID="rfvDepartamento" runat="server" ControlToValidate="ddlDepartamento" InitialValue="0" ErrorMessage="* Departamento requerido" ForeColor="Red" Display="Dynamic" />
    </div>
    
    <div class="mt-4 mb-3">
        <asp:Button ID="btn_Guardar" CssClass="btn btn-primary" runat="server" Text="Guardar Nuevo" OnClick="btn_Guardar_Click" />
        <asp:Button ID="btn_Actualizar" CssClass="btn btn-success" runat="server" Text="Actualizar" OnClick="btn_Actualizar_Click" Visible="False" />
        <asp:Button ID="btn_Cancelar" CssClass="btn btn-secondary" runat="server" Text="Cancelar Edición" OnClick="btn_Cancelar_Click" Visible="False" />
    </div>
    
    <p><asp:Label ID="Lbl_Mensaje" runat="server" /></p>
    
    <asp:ValidationSummary ID="vsEmpleado" runat="server" ShowSummary="True" HeaderText="Corrige los siguientes errores: " CssClass="alert alert-warning" />

    <%-- GridView (sin cambios) --%>
    <asp:GridView ID="Gv_Empleados" 
        runat="server" 
        AutoGenerateColumns="False" 
        DataKeyNames="IdEmpleado"
        OnRowDeleting="Gv_Empleados_RowDeleting"
        OnSelectedIndexChanged="Gv_Empleados_SelectedIndexChanged"
        CssClass="table table-striped table-bordered mt-4">
        
        <Columns>
            <asp:CommandField ShowSelectButton="True" ControlStyle-CssClass="btn btn-info btn-sm" SelectText="Editar" />
            <asp:BoundField DataField="IdEmpleado" HeaderText="ID" ReadOnly="True" SortExpression="IdEmpleado" />
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" />
            <asp:BoundField DataField="PrimerApellido" HeaderText="Primer Apellido" SortExpression="Primer Apellido" />
            <asp:BoundField DataField="SegundoApellido" HeaderText="Segundo Apellido" SortExpression="Segundo Apellido" />
            <asp:BoundField DataField="Correo" HeaderText="Correo" SortExpression="Correo" />
            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" SortExpression="Telefono" />
            <asp:BoundField DataField="NombreDepartamento" HeaderText="Departamento" SortExpression="NombreDepartamento" />
            <asp:CommandField ShowDeleteButton="True" ControlStyle-CssClass="btn btn-danger btn-sm" />
        </Columns>
    </asp:GridView>

</asp:Content>