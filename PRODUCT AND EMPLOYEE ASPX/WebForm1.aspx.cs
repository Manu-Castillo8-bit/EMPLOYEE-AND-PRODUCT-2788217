using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Text.RegularExpressions;

namespace PRODUCT_AND_EMPLOYEE_ASPX
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Desktop\Employee.accdb";

        // Método para limpiar campos
        private void LimpiarCampos()
        {
            id.Text = "";
            apellido.Text = "";
            nombre.Text = "";
            inicial.Text = "";
            direccion.Text = "";
            ciudad.Text = "";
            canton.Text = "";
            postal.Text = "";
            telefono.Text = "";
            email.Text = "";
            contraseña.Text = "";
            estado.SelectedIndex = 0;
        }

        // Método de validación completa
        private bool ValidarCampos()
        {
            // Validar ID (solo números y letras, longitud 1-10)
            if (string.IsNullOrWhiteSpace(id.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El ID del empleado es obligatorio.');", true);
                return false;
            }
            if (id.Text.Length > 10)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El ID no puede tener más de 10 caracteres.');", true);
                return false;
            }

            // Validar Apellido (solo letras, espacios y tildes)
            if (string.IsNullOrWhiteSpace(apellido.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El apellido es obligatorio.');", true);
                return false;
            }
            if (apellido.Text.Length > 50)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El apellido no puede tener más de 50 caracteres.');", true);
                return false;
            }
            if (!Regex.IsMatch(apellido.Text, @"^[a-zA-ZáéíóúñÁÉÍÓÚÑ\s]+$"))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El apellido solo puede contener letras y espacios.');", true);
                return false;
            }

            // Validar Nombre (solo letras, espacios y tildes)
            if (string.IsNullOrWhiteSpace(nombre.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El nombre es obligatorio.');", true);
                return false;
            }
            if (nombre.Text.Length > 50)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El nombre no puede tener más de 50 caracteres.');", true);
                return false;
            }
            if (!Regex.IsMatch(nombre.Text, @"^[a-zA-ZáéíóúñÁÉÍÓÚÑ\s]+$"))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El nombre solo puede contener letras y espacios.');", true);
                return false;
            }

            // Validar Inicial Segundo Nombre (opcional, máximo 1 caracter)
            if (!string.IsNullOrEmpty(inicial.Text) && inicial.Text.Length > 1)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('La inicial del segundo nombre debe ser un solo caracter.');", true);
                return false;
            }

            // Validar Dirección (opcional, máximo 100 caracteres)
            if (!string.IsNullOrEmpty(direccion.Text) && direccion.Text.Length > 100)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('La dirección no puede tener más de 100 caracteres.');", true);
                return false;
            }

            // Validar Ciudad (opcional, solo letras)
            if (!string.IsNullOrEmpty(ciudad.Text))
            {
                if (ciudad.Text.Length > 50)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('La ciudad no puede tener más de 50 caracteres.');", true);
                    return false;
                }
                if (!Regex.IsMatch(ciudad.Text, @"^[a-zA-ZáéíóúñÁÉÍÓÚÑ\s]+$"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('La ciudad solo puede contener letras y espacios.');", true);
                    return false;
                }
            }

            // Validar Cantón/Estado (opcional, solo letras)
            if (!string.IsNullOrEmpty(canton.Text))
            {
                if (canton.Text.Length > 50)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El cantón no puede tener más de 50 caracteres.');", true);
                    return false;
                }
                if (!Regex.IsMatch(canton.Text, @"^[a-zA-ZáéíóúñÁÉÍÓÚÑ\s]+$"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El cantón solo puede contener letras y espacios.');", true);
                    return false;
                }
            }

            // Validar Código Postal (solo números, 5 dígitos)
            if (!string.IsNullOrEmpty(postal.Text))
            {
                if (!Regex.IsMatch(postal.Text, @"^\d{5}$"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El código postal debe tener 5 dígitos numéricos.');", true);
                    return false;
                }
            }

            // Validar Teléfono (solo números, 8-15 dígitos)
            if (!string.IsNullOrEmpty(telefono.Text))
            {
                if (!Regex.IsMatch(telefono.Text, @"^\d{8,15}$"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El teléfono debe contener entre 8 y 15 dígitos numéricos.');", true);
                    return false;
                }
            }

            // Validar Email
            if (!string.IsNullOrEmpty(email.Text))
            {
                if (!Regex.IsMatch(email.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Ingrese un correo electrónico válido (ejemplo: usuario@dominio.com).');", true);
                    return false;
                }
                if (email.Text.Length > 100)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('El email no puede tener más de 100 caracteres.');", true);
                    return false;
                }
            }

            // Validar Contraseña (mínimo 4 caracteres)
            if (!string.IsNullOrEmpty(contraseña.Text))
            {
                if (contraseña.Text.Length < 4)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('La contraseña debe tener al menos 4 caracteres.');", true);
                    return false;
                }
                if (contraseña.Text.Length > 50)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('La contraseña no puede tener más de 50 caracteres.');", true);
                    return false;
                }
            }

            // Validar Estado
            if (string.IsNullOrEmpty(estado.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Por favor seleccione un estado (Activo/Inactivo).');", true);
                return false;
            }

            return true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar estados en el DropDownList
                estado.Items.Clear();
                estado.Items.Add(new ListItem("Seleccione", ""));
                estado.Items.Add(new ListItem("Activo", "Activo"));
                estado.Items.Add(new ListItem("Inactivo", "Inactivo"));
            }
        }

        protected void productos_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm2.aspx");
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
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    // Verificar si el empleado ya existe
                    string checkQuery = "SELECT COUNT(*) FROM EMPLOYEE WHERE EmployeeID = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("?", id.Text);
                        int existe = (int)checkCmd.ExecuteScalar();

                        if (existe > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Ya existe un empleado con este ID.');", true);
                            return;
                        }
                    }

                    string query = @"INSERT INTO EMPLOYEE 
                           ([EmployeeID], [LastName], [FirstName], [MiddleInitial], [Address], [City], [State], [ZipCode], [Phone], [EmailAddress], [Password], [Status]) 
                           VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", id.Text);
                        cmd.Parameters.AddWithValue("?", apellido.Text);
                        cmd.Parameters.AddWithValue("?", nombre.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(inicial.Text) ? (object)DBNull.Value : inicial.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(direccion.Text) ? (object)DBNull.Value : direccion.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(ciudad.Text) ? (object)DBNull.Value : ciudad.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(canton.Text) ? (object)DBNull.Value : canton.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(postal.Text) ? (object)DBNull.Value : postal.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(telefono.Text) ? (object)DBNull.Value : telefono.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(email.Text) ? (object)DBNull.Value : email.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(contraseña.Text) ? (object)DBNull.Value : contraseña.Text);
                        cmd.Parameters.AddWithValue("?", estado.SelectedValue);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Empleado registrado exitosamente.');", true);
                            LimpiarCampos();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error al registrar el empleado.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {errorMsg}');", true);
            }
        }

        protected void ver_Contra_CheckedChanged(object sender, EventArgs e)
        {
            string textoActual = contraseña.Text;

            if (ver_Contra.Checked)
            {
                contraseña.TextMode = TextBoxMode.SingleLine;
            }
            else
            {
                contraseña.TextMode = TextBoxMode.Password;
            }

            contraseña.Text = textoActual;
        }

        protected void buscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(id.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Por favor ingrese un ID de empleado para buscar.');", true);
                    return;
                }

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM EMPLOYEE WHERE [EmployeeID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", id.Text);

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                apellido.Text = reader["LastName"].ToString();
                                nombre.Text = reader["FirstName"].ToString();
                                inicial.Text = reader["MiddleInitial"].ToString();
                                direccion.Text = reader["Address"].ToString();
                                ciudad.Text = reader["City"].ToString();
                                canton.Text = reader["State"].ToString();
                                postal.Text = reader["ZipCode"].ToString();
                                telefono.Text = reader["Phone"].ToString();
                                email.Text = reader["EmailAddress"].ToString();
                                contraseña.Text = reader["Password"].ToString();
                                contraseña.TextMode = TextBoxMode.SingleLine;
                                ver_Contra.Checked = true;

                                string estadoValor = reader["Status"].ToString();
                                if (estado.Items.FindByValue(estadoValor) != null)
                                {
                                    estado.SelectedValue = estadoValor;
                                }
                                else
                                {
                                    estado.SelectedIndex = 0;
                                }

                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Empleado encontrado exitosamente.');", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No se encontró un empleado con este ID.');", true);
                                LimpiarCampos();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error al buscar: {errorMsg}');", true);
            }
        }

        protected void actualizar_Click(object sender, EventArgs e)
        {
            // Validar campos antes de actualizar
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(id.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Por favor ingrese un ID de empleado para actualizar.');", true);
                    return;
                }

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE EMPLOYEE SET 
                           [LastName] = ?,
                           [FirstName] = ?,
                           [MiddleInitial] = ?,
                           [Address] = ?,
                           [City] = ?,
                           [State] = ?,
                           [ZipCode] = ?,
                           [Phone] = ?,
                           [EmailAddress] = ?,
                           [Password] = ?,
                           [Status] = ?
                           WHERE [EmployeeID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", apellido.Text);
                        cmd.Parameters.AddWithValue("?", nombre.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(inicial.Text) ? (object)DBNull.Value : inicial.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(direccion.Text) ? (object)DBNull.Value : direccion.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(ciudad.Text) ? (object)DBNull.Value : ciudad.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(canton.Text) ? (object)DBNull.Value : canton.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(postal.Text) ? (object)DBNull.Value : postal.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(telefono.Text) ? (object)DBNull.Value : telefono.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(email.Text) ? (object)DBNull.Value : email.Text);
                        cmd.Parameters.AddWithValue("?", string.IsNullOrEmpty(contraseña.Text) ? (object)DBNull.Value : contraseña.Text);
                        cmd.Parameters.AddWithValue("?", estado.SelectedValue);
                        cmd.Parameters.AddWithValue("?", id.Text);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Empleado actualizado exitosamente.');", true);
                            LimpiarCampos();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No se encontró el empleado para actualizar.');", true);
                            LimpiarCampos();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error al actualizar: {errorMsg}');", true);
            }
        }

        protected void eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(id.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Por favor ingrese un ID de empleado para eliminar.');", true);
                    return;
                }

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    // Verificar si existe el registro
                    string checkQuery = "SELECT COUNT(*) FROM EMPLOYEE WHERE [EmployeeID] = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("?", id.Text);
                        int existe = (int)checkCmd.ExecuteScalar();

                        if (existe == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No existe un empleado con este ID.');", true);
                            return;
                        }
                    }

                    string query = "DELETE FROM EMPLOYEE WHERE [EmployeeID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", id.Text);
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Empleado eliminado exitosamente.');", true);
                            LimpiarCampos();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No se pudo eliminar el empleado.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error al eliminar: {errorMsg}');", true);
            }
        }

        protected void limpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}