using KJC_ProFitManager.Modelos;
using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography; // Se mantiene por si se necesita otra funcionalidad
using System.Text;

namespace KJC_ProFitManager.Datos
{
    class UsuarioDAO
    {
        public static Usuario Login(string correo, string hashContrasena)
        {
            using (SqlConnection conexion = ComunDB.ObtenerConexion())
            {
                string query = "SELECT * FROM Usuario WHERE Correo=@Correo AND ContrasenaHash=@Hash AND Estado=1";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Hash", hashContrasena);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                NombreCompleto = reader["NombreCompleto"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                ContrasenaHash = reader["ContrasenaHash"].ToString(),
                                Rol = reader["Rol"].ToString(),
                                FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"]),
                                Estado = Convert.ToBoolean(reader["Estado"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Inserta un nuevo usuario en la base de datos utilizando el hash de la contraseña.
        /// </summary>
        /// <param name="nombre">Nombre completo del usuario.</param>
        /// <param name="correo">Correo electrónico (debe ser único).</param>
        /// <param name="hashContrasena">La contraseña ya hasheada (SHA256).</param>
        /// <param name="rol">Rol del usuario (Ej: Gerente, Coach).</param>
        /// <returns>True si el usuario fue creado, False si hubo un error (Ej: Correo duplicado).</returns>
        public static bool CrearUsuario(string nombre, string correo, string hashContrasena, string rol)
        {
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    // Se utiliza la columna ContrasenaHash para guardar el valor cifrado
                    string query = @"
                        INSERT INTO Usuario (NombreCompleto, Correo, ContrasenaHash, Rol) 
                        VALUES (@nombre, @correo, @hash, @rol)";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@correo", correo);
                        cmd.Parameters.AddWithValue("@hash", hashContrasena); // Guardamos el hash
                        cmd.Parameters.AddWithValue("@rol", rol);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                // Manejar la excepción específica de duplicidad de correo (violación de UNIQUE constraint)
                if (ex.Number == 2627 || ex.Number == 2601) // 2627/2601 son códigos comunes de violaciones de clave única/primaria
                {
                    Console.WriteLine("Error SQL: El correo ya existe. " + ex.Message);
                }
                else
                {
                    Console.WriteLine("Error al crear usuario: " + ex.Message);
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado al crear usuario: " + ex.Message);
                return false;
            }
        }
    }
}