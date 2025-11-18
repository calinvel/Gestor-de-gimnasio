using System.Windows;
using System.Collections.Generic;
using KJC_ProFitManager.Datos; // Necesario para ClienteDAO
using KJC_ProFitManager.Modelos; // Necesario para DatoReporte
using System.Windows.Controls;

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaGraficos.xaml
    /// Muestra reportes de agregación de clientes por Género, Sucursal y Plan.
    /// </summary>
    public partial class VtaGraficos : Window
    {
        // Ya no necesitamos una instancia del DAO, ya que los métodos son estáticos.

        public VtaGraficos()
        {
            InitializeComponent();
            // No hacemos ninguna llamada inicial; el usuario debe presionar un botón.
        }

        /// <summary>
        /// Método auxiliar para cargar y mostrar cualquier reporte en el DataGrid.
        /// </summary>
        private void MostrarReporte(List<DatoReporte> datos, string titulo)
        {
            // Asigna los datos a la fuente de la tabla
            dgReportes.ItemsSource = datos;

            // Actualiza el título del reporte en el encabezado
            lblTituloReporte.Text = titulo;

            if (datos == null || datos.Count == 0)
            {
                lblTituloReporte.Text += " (¡No se encontraron datos!)";
            }
        }

        // --- MANEJADORES DE BOTONES DE REPORTE ---

        /// <summary>
        /// Muestra el reporte de clientes agrupados por Género.
        /// </summary>
        private void BtnReporteGenero_Click(object sender, RoutedEventArgs e)
        {
            // Llama al método estático directamente desde la clase ClienteDAO
            List<DatoReporte> reporte = ClienteDAO.ContarClientesPorGenero();
            MostrarReporte(reporte, "Distribución de Clientes por Género");
        }

        /// <summary>
        /// Muestra el reporte de clientes agrupados por Sucursal.
        /// </summary>
        private void BtnReporteSucursal_Click(object sender, RoutedEventArgs e)
        {
            // Llama al método estático directamente desde la clase ClienteDAO
            List<DatoReporte> reporte = ClienteDAO.ContarClientesPorSucursal();
            MostrarReporte(reporte, "Distribución de Clientes por Sucursal");
        }

        /// <summary>
        /// Muestra el reporte de clientes agrupados por Tipo de Plan de Membresía.
        /// </summary>
        private void BtnReportePlan_Click(object sender, RoutedEventArgs e)
        {
            // Llama al método estático directamente desde la clase ClienteDAO
            List<DatoReporte> reporte = ClienteDAO.ContarClientesPorTipoPlan();
            MostrarReporte(reporte, "Distribución de Clientes por Plan de Membresía");
        }
    }
}