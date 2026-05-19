using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Text.RegularExpressions;

namespace PRODUCT_AND_EMPLOYEE_ASPX
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Desktop\Employee.accdb";

        // Método para limpiar campos
        private void LimpiarCampos()
        {
            id_prod.Text = "";
            id_categoria.Text = "";
            suplier_id.Text = "";
            producto.Text = "";
            descripcion.Text = "";
            precio.Text = "";
            can_stock.Text = "";
            can_pedido.Text = "";
            reorden.Text = "";
            imagen.Text = "";
        }

        // Método para mostrar mensajes
        private void MostrarMensaje(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "mensaje", script, true);
        }

        // Método de validación completa
        private bool ValidarCampos()
        {
            // Validar ID del Producto
            if (string.IsNullOrWhiteSpace(id_prod.Text))
            {
                MostrarMensaje("El ID del producto es obligatorio.");
                return false;
            }
            if (id_prod.Text.Length > 10)
            {
                MostrarMensaje("El ID del producto no puede tener más de 10 caracteres.");
                return false;
            }
            if (!Regex.IsMatch(id_prod.Text, @"^[a-zA-Z0-9]+$"))
            {
                MostrarMensaje("El ID del producto solo puede contener letras y números.");
                return false;
            }

            // Validar ID de Categoría
            if (!string.IsNullOrEmpty(id_categoria.Text))
            {
                if (!Regex.IsMatch(id_categoria.Text, @"^\d+$"))
                {
                    MostrarMensaje("El ID de categoría solo puede contener números.");
                    return false;
                }
                if (id_categoria.Text.Length > 5)
                {
                    MostrarMensaje("El ID de categoría no puede tener más de 5 dígitos.");
                    return false;
                }
            }

            // Validar ID del Proveedor
            if (!string.IsNullOrEmpty(suplier_id.Text))
            {
                if (!Regex.IsMatch(suplier_id.Text, @"^\d+$"))
                {
                    MostrarMensaje("El ID del proveedor solo puede contener números.");
                    return false;
                }
                if (suplier_id.Text.Length > 5)
                {
                    MostrarMensaje("El ID del proveedor no puede tener más de 5 dígitos.");
                    return false;
                }
            }

            // Validar Nombre del Producto
            if (string.IsNullOrWhiteSpace(producto.Text))
            {
                MostrarMensaje("El nombre del producto es obligatorio.");
                return false;
            }
            if (producto.Text.Length > 50)
            {
                MostrarMensaje("El nombre del producto no puede tener más de 50 caracteres.");
                return false;
            }

            // Validar Descripción
            if (!string.IsNullOrEmpty(descripcion.Text) && descripcion.Text.Length > 200)
            {
                MostrarMensaje("La descripción no puede tener más de 200 caracteres.");
                return false;
            }

            // Validar Precio
            if (!string.IsNullOrEmpty(precio.Text))
            {
                decimal precioNum;
                if (!decimal.TryParse(precio.Text, out precioNum))
                {
                    MostrarMensaje("El precio debe ser un número válido.");
                    return false;
                }
                if (precioNum < 0)
                {
                    MostrarMensaje("El precio no puede ser negativo.");
                    return false;
                }
                if (precioNum > 999999.99m)
                {
                    MostrarMensaje("El precio no puede ser mayor a 999,999.99.");
                    return false;
                }
            }

            // Validar Cantidad en Stock
            if (string.IsNullOrWhiteSpace(can_stock.Text))
            {
                MostrarMensaje("La cantidad en stock es obligatoria.");
                return false;
            }
            int stockNum;
            if (!int.TryParse(can_stock.Text, out stockNum))
            {
                MostrarMensaje("La cantidad en stock debe ser un número entero válido.");
                return false;
            }
            if (stockNum < 0)
            {
                MostrarMensaje("La cantidad en stock no puede ser negativa.");
                return false;
            }
            if (stockNum > 999999)
            {
                MostrarMensaje("La cantidad en stock no puede ser mayor a 999,999.");
                return false;
            }

            // Validar Cantidad en Pedido
            if (!string.IsNullOrEmpty(can_pedido.Text))
            {
                int pedidoNum;
                if (!int.TryParse(can_pedido.Text, out pedidoNum))
                {
                    MostrarMensaje("La cantidad en pedido debe ser un número entero válido.");
                    return false;
                }
                if (pedidoNum < 0)
                {
                    MostrarMensaje("La cantidad en pedido no puede ser negativa.");
                    return false;
                }
                if (pedidoNum > stockNum)
                {
                    MostrarMensaje($"La cantidad en pedido ({pedidoNum}) no puede ser mayor al stock disponible ({stockNum}).");
                    return false;
                }
            }

            // Validar Nivel de Reorden
            if (!string.IsNullOrEmpty(reorden.Text))
            {
                int reordenNum;
                if (!int.TryParse(reorden.Text, out reordenNum))
                {
                    MostrarMensaje("El nivel de reorden debe ser un número entero válido.");
                    return false;
                }
                if (reordenNum < 0)
                {
                    MostrarMensaje("El nivel de reorden no puede ser negativo.");
                    return false;
                }
                if (reordenNum > stockNum)
                {
                    MostrarMensaje("El nivel de reorden no puede ser mayor al stock actual.");
                    return false;
                }
            }

            // Validar Ruta de Imagen
            if (!string.IsNullOrEmpty(imagen.Text))
            {
                if (imagen.Text.Length > 255)
                {
                    MostrarMensaje("La ruta de la imagen no puede tener más de 255 caracteres.");
                    return false;
                }
                string extension = System.IO.Path.GetExtension(imagen.Text).ToLower();
                if (!string.IsNullOrEmpty(extension) && extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".gif" && extension != ".bmp")
                {
                    MostrarMensaje("La imagen debe tener una extensión válida (.jpg, .jpeg, .png, .gif, .bmp).");
                    return false;
                }
            }

            return true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void registrar_Click(object sender, EventArgs e)
        {
            // Validar campos antes de registrar
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                int stockIngresado = Convert.ToInt32(can_stock.Text);
                int cantidadPedido = string.IsNullOrEmpty(can_pedido.Text) ? 0 : Convert.ToInt32(can_pedido.Text);
                int stockDisponible = stockIngresado - cantidadPedido;

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM PRODUCT WHERE ProductID = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("?", id_prod.Text);
                        int existe = (int)checkCmd.ExecuteScalar();

                        if (existe > 0)
                        {
                            MostrarMensaje("Ya existe un producto con este ID.");
                            return;
                        }
                    }

                    string query = @"INSERT INTO PRODUCT 
                           ([ProductID], [CategoryID], [SupplierID], [ProductName], [Description], [ImagePath], [Price], [NumberInStock], [NumberOnOrder], [ReorderLevel]) 
                           VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", id_prod.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(id_categoria.Text) ? (object)DBNull.Value : id_categoria.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(suplier_id.Text) ? (object)DBNull.Value : suplier_id.Text);
                        cmd.Parameters.AddWithValue("?", producto.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(descripcion.Text) ? (object)DBNull.Value : descripcion.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(imagen.Text) ? (object)DBNull.Value : imagen.Text);

                        // Manejar precio vacío
                        if (string.IsNullOrEmpty(precio.Text))
                        {
                            cmd.Parameters.AddWithValue("?", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("?", Convert.ToDecimal(precio.Text));
                        }

                        cmd.Parameters.AddWithValue("?", stockDisponible);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(can_pedido.Text) ? (object)DBNull.Value : can_pedido.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(reorden.Text) ? (object)DBNull.Value : reorden.Text);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            string mensaje = $"✅ PRODUCTO REGISTRADO EXITOSAMENTE\n\n📦 Stock ingresado: {stockIngresado}\n📦 Pedido: {cantidadPedido}\n✅ Stock disponible: {stockDisponible}";
                            MostrarMensaje(mensaje);
                            LimpiarCampos();
                        }
                        else
                        {
                            MostrarMensaje("❌ Error al registrar el producto.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"❌ Error: {ex.Message}");
            }
        }

        protected void buscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(id_prod.Text))
                {
                    MostrarMensaje("Por favor ingrese un ID de producto para buscar.");
                    return;
                }

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM PRODUCT WHERE [ProductID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", id_prod.Text);
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                id_categoria.Text = reader["CategoryID"].ToString();
                                suplier_id.Text = reader["SupplierID"].ToString();
                                producto.Text = reader["ProductName"].ToString();
                                descripcion.Text = reader["Description"].ToString();
                                precio.Text = reader["Price"].ToString();
                                can_stock.Text = reader["NumberInStock"].ToString();
                                can_pedido.Text = reader["NumberOnOrder"].ToString();
                                reorden.Text = reader["ReorderLevel"].ToString();
                                imagen.Text = reader["ImagePath"].ToString();

                                MostrarMensaje($"✅ PRODUCTO ENCONTRADO\n\n📦 ID: {id_prod.Text}\n📦 Nombre: {producto.Text}\n📦 Stock: {can_stock.Text}");
                            }
                            else
                            {
                                MostrarMensaje("❌ No se encontró un producto con este ID.");
                                LimpiarCampos();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"❌ Error al buscar: {ex.Message}");
            }
        }

        protected void actualizar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(id_prod.Text))
                {
                    MostrarMensaje("Por favor ingrese un ID de producto para actualizar.");
                    return;
                }

                int stockIngresado = Convert.ToInt32(can_stock.Text);
                int cantidadPedido = string.IsNullOrEmpty(can_pedido.Text) ? 0 : Convert.ToInt32(can_pedido.Text);
                int stockDisponible = stockIngresado - cantidadPedido;

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM PRODUCT WHERE [ProductID] = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("?", id_prod.Text);
                        int existe = (int)checkCmd.ExecuteScalar();

                        if (existe == 0)
                        {
                            MostrarMensaje("No se encontró el producto para actualizar.");
                            return;
                        }
                    }

                    string query = @"UPDATE PRODUCT SET 
                           [ProductName] = ?,
                           [CategoryID] = ?,
                           [SupplierID] = ?,
                           [Description] = ?,
                           [Price] = ?,
                           [NumberInStock] = ?,
                           [NumberOnOrder] = ?,
                           [ReorderLevel] = ?,
                           [ImagePath] = ?
                           WHERE [ProductID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", producto.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(id_categoria.Text) ? (object)DBNull.Value : id_categoria.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(suplier_id.Text) ? (object)DBNull.Value : suplier_id.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(descripcion.Text) ? (object)DBNull.Value : descripcion.Text);

                        if (string.IsNullOrEmpty(precio.Text))
                        {
                            cmd.Parameters.AddWithValue("?", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("?", Convert.ToDecimal(precio.Text));
                        }

                        cmd.Parameters.AddWithValue("?", stockDisponible);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(can_pedido.Text) ? (object)DBNull.Value : can_pedido.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(reorden.Text) ? (object)DBNull.Value : reorden.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(imagen.Text) ? (object)DBNull.Value : imagen.Text);
                        cmd.Parameters.AddWithValue("?", id_prod.Text);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            can_stock.Text = stockDisponible.ToString();

                            string mensaje = $"✅ PRODUCTO ACTUALIZADO EXITOSAMENTE\n\n📦 Stock ingresado: {stockIngresado}\n📦 Pedido: {cantidadPedido}\n✅ Stock disponible: {stockDisponible}";
                            MostrarMensaje(mensaje);
                        }
                        else
                        {
                            MostrarMensaje("❌ Error al actualizar el producto.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"❌ Error al actualizar: {ex.Message}");
            }
        }

        protected void eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(id_prod.Text))
                {
                    MostrarMensaje("Por favor ingrese un ID de producto para eliminar.");
                    return;
                }

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM PRODUCT WHERE [ProductID] = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("?", id_prod.Text);
                        int existe = (int)checkCmd.ExecuteScalar();

                        if (existe == 0)
                        {
                            MostrarMensaje("No existe un producto con este ID.");
                            return;
                        }
                    }

                    string query = "DELETE FROM PRODUCT WHERE [ProductID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", id_prod.Text);
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MostrarMensaje($"✅ PRODUCTO ELIMINADO EXITOSAMENTE\n\n📦 ID: {id_prod.Text}\n📦 Nombre: {producto.Text}");
                            LimpiarCampos();
                        }
                        else
                        {
                            MostrarMensaje("❌ No se pudo eliminar el producto.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"❌ Error al eliminar: {ex.Message}");
            }
        }

        protected void limpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            MostrarMensaje("✓ Todos los campos han sido limpiados.");
        }

        protected void empleados_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm1.aspx");
        }
    }
}