using KJC_ProFitManager.Modelos;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; 
using System.Windows; // Necesario para MessageBox

namespace KJC_ProFitManager.Datos
{
    /// <summary>
    /// Objeto de Acceso a Datos (DAO) para la gestión de Empleados.
    /// Maneja la comunicación con la tabla 'Empleado' de la base de datos.
    /// </summary>
    public class EmpleadoDAO
    {
        
        /// <summary>
        /// Obtiene una lista de todos los empleados activos e inactivos.
        /// </summary>
        /// <returns>Una lista de objetos Empleado.</returns>
        // El método es estático para ser llamado directamente desde la capa de Vistas (EmpleadoDAO.ObtenerTodosLosEmpleados()).
        public static List<Empleado> ObtenerTodosLosEmpleados()
        {
            List<Empleado> listaEmpleados = new List<Empleado>();
            string consulta = "SELECT IdEmpleado, NombreCompleto, Correo, Telefono, Cargo, Sucursal, FechaContratacion, Estado, Disponibilidad FROM Empleado";

            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Empleado empleado = new Empleado
                                {
                                    IdEmpleado = reader.GetInt32(reader.GetOrdinal("IdEmpleado")),
                                    NombreCompleto = reader.GetString(reader.GetOrdinal("NombreCompleto")),
                                    Correo = reader.GetString(reader.GetOrdinal("Correo")),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono")) ? string.Empty : reader.GetString(reader.GetOrdinal("Telefono")),
                                    Cargo = reader.GetString(reader.GetOrdinal("Cargo")),
                                    Sucursal = reader.GetString(reader.GetOrdinal("Sucursal")),
                                    FechaContratacion = reader.GetDateTime(reader.GetOrdinal("FechaContratacion")),
                                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
                                    Disponibilidad = reader.GetBoolean(reader.GetOrdinal("Disponibilidad"))
                                };
                                listaEmpleados.Add(empleado);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener la lista de empleados: {ex.Message}", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.WriteLine($"Error SQL en EmpleadoDAO: {ex.Message}");
            }

            return listaEmpleados;
        }

        /// <summary>
        /// Registra un nuevo empleado en la base de datos.
        /// </summary>
        public static bool RegistrarEmpleado(Empleado empleado)
        {
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = @"
                        INSERT INTO Empleado (NombreCompleto, Correo, Telefono, Cargo, Sucursal, Estado, Disponibilidad) 
                        VALUES (@nombre, @correo, @telefono, @cargo, @sucursal, @estado, @disponibilidad)";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", empleado.NombreCompleto);
                        cmd.Parameters.AddWithValue("@correo", empleado.Correo);
                        cmd.Parameters.AddWithValue("@telefono", empleado.Telefono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@cargo", empleado.Cargo);
                        cmd.Parameters.AddWithValue("@sucursal", empleado.Sucursal);
                        cmd.Parameters.AddWithValue("@estado", empleado.Estado);
                        cmd.Parameters.AddWithValue("@disponibilidad", empleado.Disponibilidad);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Error SQL: Ya existe un empleado con ese correo electrónico.", "Error de Duplicidad", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Error de base de datos al registrar empleado: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                Console.WriteLine("Error al registrar empleado: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado al registrar empleado: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Actualiza el estado o la disponibilidad de un empleado.
        /// Se usa para el botón "Cambiar Estado/Disponibilidad".
        /// </summary>
        public static bool ActualizarEstadoEmpleado(int idEmpleado, string nuevoEstado, bool nuevaDisponibilidad)
        {
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = @"
                        UPDATE Empleado 
                        SET Estado = @estado, Disponibilidad = @disponibilidad
                        WHERE IdEmpleado = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                        cmd.Parameters.AddWithValue("@disponibilidad", nuevaDisponibilidad);
                        cmd.Parameters.AddWithValue("@id", idEmpleado);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estado: {ex.Message}", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.WriteLine("Error al actualizar estado de empleado: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Actualiza la información básica de un empleado existente (nombre, correo, cargo, teléfono).
        /// Se usa en el modo edición de VtaRegistrarEmpleado.
        /// </summary>
        public static bool ActualizarInfoEmpleado(Empleado empleado)
        {
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = @"
                        UPDATE Empleado 
                        SET NombreCompleto = @nombre, Correo = @correo, Telefono = @telefono, Cargo = @cargo, Sucursal = @sucursal
                        WHERE IdEmpleado = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", empleado.NombreCompleto);
                        cmd.Parameters.AddWithValue("@correo", empleado.Correo);
                        cmd.Parameters.AddWithValue("@telefono", empleado.Telefono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@cargo", empleado.Cargo);
                        cmd.Parameters.AddWithValue("@sucursal", empleado.Sucursal);
                        cmd.Parameters.AddWithValue("@id", empleado.IdEmpleado);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Error: Ya existe otro empleado con ese correo electrónico.", "Error de Duplicidad", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Error al actualizar info: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado al actualizar info de empleado: " + ex.Message);
                return false;
            }
        }
    }
}