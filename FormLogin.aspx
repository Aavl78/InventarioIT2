<%@ Page Title="Iniciar Sesión" Language="vb" AutoEventWireup="false" CodeBehind="FormLogin.aspx.vb" Inherits="InventarioIT.FormLogin" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><%: Page.Title %></title>
    
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    
    <style>
        /* Estilos generales del contenedor */
        .login-container {
            max-width: 400px;
            margin: 80px auto; 
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            background-color: #ffffff;
        }
        .form-control-login {
            border-radius: 4px;
        }
        
        /* 🎨 COLORES BASADOS EN DISAGRO (#00A859 - Principal, #007D40 - Oscuro) 🎨 */
        
        /* Título */
        .login-container h4 {
            color: #00A859 !important; /* Verde Disagro Principal */
        }

        /* Botón Iniciar Sesión */
        .btn-primary {
            background-color: #00A859; 
            border-color: #00A859;
        }

        /* Hover del Botón */
        .btn-primary:hover, .btn-primary:focus {
            background-color: #007D40; /* Verde Oscuro para el efecto hover */
            border-color: #007D40;
        }
        
        /* Línea Horizontal (hr) */
        .login-container hr {
            border-top: 1px solid #007D40;
        }

        /* Enlace de Registro */
        .registro-link {
            margin-top: 20px;
            text-align: center;
            font-size: 0.9em;
        }
        .registro-link a {
            color: #007D40; /* Verde Oscuro para el enlace de texto */
            text-decoration: none;
        }
        .registro-link a:hover {
            text-decoration: underline;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-md-6">
                    <div class="login-container">
                        
                        <h4 class="text-center mb-4 text-primary">  <i class="fa-lock fa-2x"></i>🔐Acceso al Sistema de Inventario</h4>
                        <hr />

                        <asp:Panel ID="pnlLogin" runat="server">
                            
                            <div class="mb-3">
                                <asp:Label ID="lblUsuario" runat="server" Text="Usuario" CssClass="form-label"></asp:Label>
                                <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control form-control-login" placeholder="Nombre de Usuario"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtUsuario" 
                                    ErrorMessage="* Ingrese el usuario" ForeColor="Red" Display="Dynamic" ValidationGroup="LoginGroup"></asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-4">
                                <asp:Label ID="lblPassword" runat="server" Text="Contraseña" CssClass="form-label"></asp:Label>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control form-control-login" placeholder="Contraseña"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                                    ErrorMessage="* Ingrese la contraseña" ForeColor="Red" Display="Dynamic" ValidationGroup="LoginGroup"></asp:RequiredFieldValidator>
                            </div>
                            
                            <div class="d-grid gap-2">
                                <asp:Button ID="btnIniciarSesion" runat="server" Text="Iniciar Sesión" 
                                    OnClick="btnIniciarSesion_Click" CssClass="btn btn-primary btn-lg" ValidationGroup="LoginGroup" />
                            </div>
                            
                            <div class="registro-link">
                                ¿No tienes una cuenta? <a href="~/FormRegistro.aspx" runat="server">Regístrate aquí</a>
                            </div>
                        </asp:Panel>
                        
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="d-block mt-3 text-center"></asp:Label>

                    </div>
                </div>
            </div>
        </div>
        </form>
</body>
</html>