<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="PRODUCT_AND_EMPLOYEE_ASPX.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
       
         <div style="width: 993px">

            <div class="titulo">
                <asp:Label ID="Label1" runat="server" Text="GESTIÓN PRODUCTOS"></asp:Label>
             <div class="botón_derecho"><asp:Button ID="empleados" runat="server" Text="EMPLEADOS" OnClick="empleados_Click" /> </div>
            </div>
            <br />

                
                <!-- Aquí agregué la clase groupbox-izquierda -->
                <div class="groupbox groupbox-izquierda">

                    <asp:Label ID="Label2" runat="server" Text="INFORMACIÓN DEL PRODUCTO"></asp:Label>
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="ID producto:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="id_prod" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label4" runat="server" Text="ID_categoría:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="id_categoria" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Suplier" runat="server" Text="Suplier_ID:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="suplier_id" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label6" runat="server" Text="Producto"></asp:Label>
                       &nbsp;<asp:TextBox ID="producto" runat="server" Width="224px"></asp:TextBox>
                       <br />
                       <asp:Label ID="Label12" runat="server" Text="Descripción:"></asp:Label>

                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <asp:TextBox ID="descripcion" runat="server"></asp:TextBox>

                </div>

                <!-- Aquí agregué la clase groupbox-derecha -->
                <div class="groupbox groupbox-derecha">
                    <br />
                    <asp:Label ID="Label8" runat="server" Text="Precio:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="precio" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label9" runat="server" Text="Cantidad en stock:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="can_stock" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label10" runat="server" Text="Cantidad en pedido:"></asp:Label>
<asp:TextBox ID="can_pedido" runat="server" ></asp:TextBox>                    <br />
                    <asp:Label ID="Label11" runat="server" Text="Nivel de reorden:"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="reorden" runat="server"></asp:TextBox>
                    <br />
   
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
             <br />
             <br />
             <br />
         <div class="groupbox_abajo">

             <br />

     <asp:Label ID="Label14" runat="server" Text="Imagen:"></asp:Label>
                                      &nbsp;&nbsp;&nbsp;
             <asp:TextBox ID="imagen" runat="server"></asp:TextBox>
                                      <br />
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
            width: 349px;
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
            margin-left: 50px;
        height: 180px;
    }

        .groupbox-derecha {
            float: right;
            margin-right: 50px;
        margin-left: 80px;
        height: 176px;
    }

      

</style>
