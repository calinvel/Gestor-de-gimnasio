using KJC_ProFitManager.Modelos;
using Microsoft.Data.SqlClient; // 🎯 Usamos la librería correcta para SQL Server
using System;
using System.Collections.Generic;
using System.Linq; // Necesario para la función Sum()
using System.Windows; // Necesario para MessageBox

namespace KJC_ProFitManager.Datos
{
    /// <summary>
    /// Objeto de Acceso a Datos (DAO) para la gestión de Clientes (Socios).
    /// Contiene métodos para Registro, Membresías y Reportes.
    /// </summary>
    public class ClienteDAO
    {
        // =============================================================
        // 1. MÉTODOS PARA REGISTRO DE CLIENTES (VtaRegistrarCliente)
        // =============================================================

        public static bool RegistrarCliente(Cliente nuevoCliente)
        {
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = @"
                        INSERT INTO Cliente (NombreCompleto, Correo, Edad, Genero, Peso, EstaturaCm, Sucursal, FechaRegistro, Estado) 
                        VALUES (@nombre, @correo, @edad, @genero, @peso, @estatura, @sucursal, GETDATE(), 1)";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nuevoCliente.NombreCompleto);
                        cmd.Parameters.AddWithValue("@correo", nuevoCliente.Correo);
                        cmd.Parameters.AddWithValue("@edad", nuevoCliente.Edad);
                        cmd.Parameters.AddWithValue("@genero", nuevoCliente.Genero);
                        cmd.Parameters.AddWithValue("@peso", nuevoCliente.Peso);
                        cmd.Parameters.AddWithValue("@estatura", nuevoCliente.EstaturaCm);
                        cmd.Parameters.AddWithValue("@sucursal", nuevoCliente.Sucursal);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("El correo electrónico ya se encuentra registrado.", "Error de Duplicidad", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Error SQL al registrar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        // =============================================================
        // 2. MÉTODOS PARA GESTIÓN DE MEMBRESÍAS (VtaAsignarMembresia)
        // =============================================================

        public static List<Cliente> ListarTodosLosClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = "SELECT * FROM Cliente WHERE Estado = 1 ORDER BY NombreCompleto";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Cliente
                                {
                                    IdCliente = Convert.ToInt32(reader["IdCliente"]),
                                    NombreCompleto = reader["NombreCompleto"].ToString(),
                                    Correo = reader["Correo"].ToString(),
                                    Edad = Convert.ToInt32(reader["Edad"]),
                                    Genero = reader["Genero"].ToString(),
                                    Peso = Convert.ToDecimal(reader["Peso"]),
                                    EstaturaCm = Convert.ToInt32(reader["EstaturaCm"]),
                                    Sucursal = reader["Sucursal"].ToString(),
                                    PlanMembresia = reader["PlanMembresia"] != DBNull.Value ? reader["PlanMembresia"].ToString() : "Ninguno",
                                    CostoPlan = reader["CostoPlan"] != DBNull.Value ? Convert.ToDecimal(reader["CostoPlan"]) : 0.00m,
                                    FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"]),
                                    Estado = Convert.ToBoolean(reader["Estado"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar clientes: " + ex.Message);
            }
            return lista;
        }

        public static bool ActualizarPlanCliente(int idCliente, string plan, decimal costo)
        {
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = "UPDATE Cliente SET PlanMembresia = @plan, CostoPlan = @costo WHERE IdCliente = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@plan", plan);
                        cmd.Parameters.AddWithValue("@costo", costo);
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar plan: " + ex.Message);
                return false;
            }
        }

        // =============================================================
        // 3. MÉTODOS PARA REPORTES Y GRÁFICOS (VtaGraficos)
        // =============================================================

        /// <summary>
        /// Método auxiliar para calcular qué porcentaje representa cada fila respecto al total.
        /// </summary>
        private static void CalcularPorcentajes(List<DatoReporte> lista)
        {
            if (lista == null || lista.Count == 0) return;

            // Usamos Sum() de System.Linq para obtener el total de todas las cantidades
            double total = lista.Sum(x => (double)x.Cantidad);

            if (total > 0)
            {
                foreach (var item in lista)
                {
                    item.Porcentaje = (item.Cantidad / total) * 100;
                }
            }
        }

        /// <summary>
        /// Reporte: Cantidad de clientes por Género.
        /// </summary>
        public static List<DatoReporte> ContarClientesPorGenero()
        {
            List<DatoReporte> reporte = new List<DatoReporte>();
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = "SELECT Genero AS Categoria, COUNT(IdCliente) AS Cantidad FROM Cliente GROUP BY Genero";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reporte.Add(new DatoReporte
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"])
                                });
                            }
                        }
                    }
                }
                CalcularPorcentajes(reporte); // 🎯 Calculamos el %
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en reporte de género: " + ex.Message);
            }
            return reporte;
        }

        /// <summary>
        /// Reporte: Cantidad de clientes por Sucursal.
        /// </summary>
        public static List<DatoReporte> ContarClientesPorSucursal()
        {
            List<DatoReporte> reporte = new List<DatoReporte>();
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    string query = "SELECT Sucursal AS Categoria, COUNT(IdCliente) AS Cantidad FROM Cliente GROUP BY Sucursal";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reporte.Add(new DatoReporte
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"])
                                });
                            }
                        }
                    }
                }
                CalcularPorcentajes(reporte); // 🎯 Calculamos el %
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en reporte de sucursales: " + ex.Message);
            }
            return reporte;
        }

        /// <summary>
        /// Reporte: Cantidad de clientes por Tipo de Plan.
        /// </summary>
        public static List<DatoReporte> ContarClientesPorTipoPlan()
        {
            List<DatoReporte> reporte = new List<DatoReporte>();
            try
            {
                using (SqlConnection conexion = ComunDB.ObtenerConexion())
                {
                    // Contamos los clientes agrupados por plan
                    string query = "SELECT PlanMembresia AS Categoria, COUNT(IdCliente) AS Cantidad FROM Cliente WHERE PlanMembresia IS NOT NULL GROUP BY PlanMembresia";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reporte.Add(new DatoReporte
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"])
                                });
                            }
                        }
                    }
                }
                CalcularPorcentajes(reporte); // 🎯 Calculamos el %
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en reporte de planes: " + ex.Message);
            }
            return reporte;
        }
    }
}