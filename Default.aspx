<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="InventarioIT._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle">AQUI PONDREMOS UN MANUAL</h1>
            <p class="lead">MOSTRANDO EL USO BASICO DEL SISTEMA</p>
            
        </section>

        <div class="row">
            <section class="col-md-4" aria-labelledby="gettingStartedTitle">
                <h2 id="gettingStartedTitle">EMPLEADOS</h2>
                <p>
                   COMO CREAR, LEER, REESCRIBIR O ELIMINAR UN USUARIO "CRUD".
                </p>
               </section>
            <section class="col-md-4" aria-labelledby="librariesTitle">
                <h2 id="librariesTitle">INVENTARIOS</h2>
                <p>
                   COMO AGREGAR PRODUCTOS
                </p>
               
            </section>
            <section class="col-md-4" aria-labelledby="hostingTitle">
                <h2 id="hostingTitle">ASIGNACION DE ACTIVOS</h2>
                <p>
                    COMO REASIGNAR UN ACTIVO
                </p>
               
            </section>
        </div>
    </main>

</asp:Content>
