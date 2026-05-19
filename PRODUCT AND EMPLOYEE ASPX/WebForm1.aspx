<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="PRODUCT_AND_EMPLOYEE_ASPX.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">


         <div style="width: 887px">

            <div class="titulo">
                <asp:Label ID="Label1" runat="server" Text="GESTIÓN EMPLEADOS"></asp:Label>
             <div class="botón_derecho"><asp:Button ID="productos" runat="server" Text="PRODUCTOS" OnClick="productos_Click" /> </div>
            </div>
            <br />

                
                <!-- Aquí agregué la clase groupbox-izquierda -->
                <div class="groupbox groupbox-izquierda">

                    <asp:Label ID="Label2" runat="server" Text="DATOS PERSONALES"></asp:Label>
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="ID Empleado:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="id" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label4" runat="server" Text="Apellido"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="apellido" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label5" runat="server" Text="Nombre:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="nombre" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label6" runat="server" Text="Inicial Segundo N:"></asp:Label>
                       &nbsp;<asp:TextBox ID="inicial" runat="server"></asp:TextBox>
                       <br />
                       <asp:Label ID="Label12" runat="server" Text="Dirección:"></asp:Label>

                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <asp:TextBox ID="direccion" runat="server"></asp:TextBox>

                </div>

                <!-- Aquí agregué la clase groupbox-derecha -->
                <div class="groupbox groupbox-derecha">
                    <asp:Label ID="Label7" runat="server" Text="INFORMACIÓN DE CONTACTO"></asp:Label>
                    <br />
                    <asp:Label ID="Label8" runat="server" Text="Ciudad:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="ciudad" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label9" runat="server" Text="Cantón:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="canton" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label10" runat="server" Text="Código postal:"></asp:Label>
                    <asp:TextBox ID="postal" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label11" runat="server" Text="Teléfono:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="telefono" runat="server"></asp:TextBox>
                    <br />
                       <asp:Label ID="Label13" runat="server" Text="Email:"></asp:Label>
   
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
   
                    <asp:TextBox ID="email" runat="server"></asp:TextBox>
   
                </div>
             <br />
              <br />
             <br />
             <br />
             <br />
             <br />
             <br />
             <br />
             <br />
             <br />
         <div class="groupbox_abajo">

     <asp:Label ID="Label14" runat="server" Text="SEGURIDAD"></asp:Label>
                                      <br />
                                      <br />
                                      <asp:Label ID="Label15" runat="server" Text="Contraseña: "></asp:Label>

     
     
<asp:TextBox ID="contraseña" runat="server" TextMode="Password"></asp:TextBox>
<asp:CheckBox ID="ver_Contra" runat="server" Text="Ver contraseña" 
    onclick="togglePassword(this)" />
             
             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
              
             <asp:Label ID="Label16" runat="server" Text="Estado"></asp:Label>
             &nbsp;&nbsp;&nbsp;
             <asp:DropDownList ID="estado" runat="server">
             </asp:DropDownList>

     
     
             <br />

     
     
 </div>
             <br />
             <br />
             <center style="margin-left: 40px">
             <asp:Button ID="registrar" runat="server" Text="REGISTRAR" Width="95px" OnClick="registrar_Click" />
             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:Button ID="buscar" runat="server" Text="BUSCAR" Width="95px" OnClick="buscar_Click" />
             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:Button ID="actualizar" runat="server" Text="ACTUALIZAR" Width="95px" OnClick="actualizar_Click" />
             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:Button ID="eliminar" runat="server" Text="ELIMINAR" Width="95px" OnClick="eliminar_Click" />
                 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <asp:Button ID="limpiar" runat="server" Text="LIMPIAR" OnClick="limpiar_Click" />
                 </center>

        </div>

<script type="text/javascript">
    function togglePassword(checkbox) {
        var txtPassword = document.getElementById('<%= contraseña.ClientID %>');
        if (checkbox.checked) {
            // CheckBox marcado -> Mostrar contraseña visible
            txtPassword.type = 'text';
        } else {
            // CheckBox desmarcado -> Ocultar contraseña con ***
            txtPassword.type = 'password';

        }

      

    }
</script>
 

    </form>
</body>
</html>


<style>
        .titulo {
            width: 300px;
            margin: 0 auto;
            text-align: center;
        }

    .botón_derecho {
        margin-left: 300px; 
        width: 500px;
    }
        .groupbox {
            width: 300px;
            border: 1px solid gray;
            padding: 10px;
        }

        .groupbox_abajo{

             border: 1px solid gray;
        width: 786px;
        margin-left: 52px;
    }


        .groupbox-izquierda {
            float: left;
            margin-left: 50px; /* Ajusta este valor según necesites */
        }

        .groupbox-derecha {
            float: right;
            margin-right: 50px;
        margin-left: 80px;
    }

      

</style>
