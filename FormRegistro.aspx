<%@ Page Title="Registro Disagro" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormRegistro.aspx.vb" Inherits="InventarioIT.FormRegistro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        .register-container {
            max-width: 450px;
            margin: 50px auto; 
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            background-color: #ffffff;
        }
    </style>

    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <div class="register-container">
                    
                    <h4 class="text-center mb-4 text-success">👤 Registrar Nuevo Usuario</h4>
                    <hr />

                    <asp:Panel ID="pnlRegistro" runat="server">
                        
                        <div class="mb-3">
                            <asp:Label ID="lblNombreUsuario" runat="server" Text="Usuario" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="form-control" placeholder="Nombre de usuario único"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtNombreUsuario" 
                                ErrorMessage="* Ingrese el nombre de usuario" ForeColor="Red" Display="Dynamic" ValidationGroup="RegistroGroup"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="lblEmail" runat="server" Text="Correo Electrónico" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" placeholder="usuario@dominio.com"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                                ErrorMessage="* Ingrese el correo electrónico" ForeColor="Red" Display="Dynamic" ValidationGroup="RegistroGroup"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                ErrorMessage="* Formato de correo inválido" ForeColor="Red" Display="Dynamic" ValidationGroup="RegistroGroup"></asp:RegularExpressionValidator>
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="lblPassword" runat="server" Text="Contraseña" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Mínimo 8 caracteres"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                                ErrorMessage="* Ingrese la contraseña" ForeColor="Red" Display="Dynamic" ValidationGroup="RegistroGroup"></asp:RequiredFieldValidator>
                        </div>
                        
                        <div class="d-grid gap-2 mt-4">
                            <asp:Button ID="btnRegistrar" runat="server" Text="Registrar Usuario" 
                                OnClick="btnRegistrar_Click" CssClass="btn btn-success btn-lg" ValidationGroup="RegistroGroup" />
                            <asp:Button ID="btnVolver" runat="server" Text="Volver al Login" 
                                OnClick="btnVolver_Click" CssClass="btn btn-secondary btn-sm" CausesValidation="false" />
                        </div>
                        
                    </asp:Panel>

                </div>
            </div>
        </div>
    </div>
</asp:Content>