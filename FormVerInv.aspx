<%@ Page Title="Inventario por Empleado" Language="vb" AutoEventWireup="false" CodeBehind="FormVerInv.aspx.vb" Inherits="InventarioIT.FormVerInv" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><%: Page.Title %></title>
    
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    
    <style>
        /* Estilo para el botón Salir (usando Verde Disagro) */
 .btn-outline-secondary {
     color: #f8f9fa; /* Texto Verde Oscuro */
     border-color:  #007D40;
     background-color: #007D40;
     font-weight: 500; /* Lo hace legible */
        }
 /* Hover: Se rellena con el Verde Principal Disagro */
        .btn-outline-secondary:hover {
            color: white; /* Texto blanco en hover */
            background-color: #00A859; /* Relleno con Verde Principal */
            border-color: #00A859;
        }
        

        /* Verde Disagro Principal: #00A859 | Verde Oscuro: #007D40 */
        
        /* Estilo para el fondo general */
        body {
            background-color: #f8f9fa; 
            padding-top: 20px;
        }

        /* Contenedor principal con sombra */
        .card-disagro {
            box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.15);
            border: none;
        }

        /* Título del Formulario - Verde Principal */
        .titulo-disagro {
            color: #00A859;
            font-weight: 600;
            margin-bottom: 0.5rem;
        }

        /* Línea divisoria - Verde Oscuro */
        .hr-disagro {
            border-top: 2px solid #007D40;
            opacity: 1;
        }
        
        /* Estilo del Encabezado de la Tabla (GridView Header) */
        .table-disagro th {
            background-color: #007D40 !important; /* Verde Oscuro */
            color: white !important;
            font-weight: bold;
            border-color: #00A859 !important; /* Borde con Verde Principal */
        }
    </style>
</head>
<body>
    
    <form id="form1" runat="server">
        <div class="container">
            <div class="d-flex justify-content-end mt-3 mb-3">
                <asp:LinkButton ID="lnkSalir" runat="server"
                    OnClick="lnkSalir_Click"
                    CssClass="nav-link btn btn-sm btn-outline-secondary"
                    Text="Cerrar Sesión 🚪" CausesValidation="False"/>
                        </div>
            <div class="card p-4 card-disagro">
                <div class="card-body">

                    <h2 class="titulo-disagro">Inventario de Activos por Empleado</h2>
                    
                    <div class="row mb-4">
                        <div class="col-md-6">
                            <p><strong>Seleccionar Empleado para ver Inventario: </strong></p>
                            <asp:DropDownList ID="ddlEmpleados" 
                                runat="server" 
                                AutoPostBack="True" 
                                OnSelectedIndexChanged="ddlEmpleados_SelectedIndexChanged"
                                CssClass="form-control" />
                        </div>
                         
                    </div>
                    
                    <hr class="hr-disagro" />

                    <%-- Etiqueta para mensajes de éxito/error --%>
                    <asp:Label ID="Lbl_Mensaje" runat="server" Text="" CssClass="d-block mb-3 text-success"></asp:Label>

                    
                    <asp:GridView ID="GvArticulos" 
                        runat="server" 
                        AutoGenerateColumns="False" 
                        CssClass="table table-striped table-bordered mt-4 table-disagro" 
                        GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="TipoArticulo" HeaderText="Tipo de Artículo" />
                            <asp:BoundField DataField="Marca" HeaderText="Marca" />
                            <asp:BoundField DataField="NumeroSerie" HeaderText="Serie" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                            <asp:BoundField DataField="Activo" HeaderText="No. Activo" />
                            <asp:BoundField DataField="FechaCompra" HeaderText="F. Compra" DataFormatString="{0:yyyy-MM-dd}" />
                        </Columns>
                    </asp:GridView>
                    
                </div>
            </div>
            </div>
    </form>
</body>
</html>