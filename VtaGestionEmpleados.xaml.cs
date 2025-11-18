using System.Windows;
using System.Collections.Generic;
using KJC_ProFitManager.Datos;
using KJC_ProFitManager.Modelos;
using System.Windows.Controls;

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaGestionEmpleados.xaml
    /// Muestra la lista de empleados y permite realizar acciones CRUD.
    /// </summary>
    public partial class VtaGestionEmpleados : Window
    {
        public VtaGestionEmpleados()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        /// <summary>
        /// Carga la lista de empleados desde la base de datos y la asigna al DataGrid.
        /// </summary>
        private void CargarEmpleados()
        {
            List<Empleado> empleados = EmpleadoDAO.ObtenerTodosLosEmpleados();
            dgEmpleados.ItemsSource = empleados;

            if (empleados == null || empleados.Count == 0)
            {
                // Solo un mensaje a la consola, ya que un MessageBox puede ser intrusivo al inicio.
                System.Console.WriteLine("No se encontraron registros de empleados.");
            }
        }

        // --- MANEJADORES DE BOTONES INFERIORES ---

        /// <summary>
        /// Abre la ventana modal para registrar un nuevo empleado.
        /// </summary>
        private void BtnRegistrarNuevoEmpleado_Click(object sender, RoutedEventArgs e)
        {
            VtaRegistrarEmpleado registro = new VtaRegistrarEmpleado();

            // Si el diálogo devuelve True (registro exitoso), recargar la lista
            if (registro.ShowDialog() == true)
            {
                CargarEmpleados();
                MessageBox.Show("Nuevo empleado registrado.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Simplemente recarga la lista de empleados.
        /// </summary>
        private void BtnRefrescarLista_Click(object sender, RoutedEventArgs e)
        {
            CargarEmpleados();
            MessageBox.Show("Lista de empleados actualizada.", "Refrescado", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // --- MANEJADORES DE BOTONES EN EL DATAGRID (CELDAS) ---

        /// <summary>
        /// Abre la ventana modal para editar la información del empleado seleccionado.
        /// FIX CS1061: Este método estaba faltando en el archivo anterior.
        /// </summary>
        private void BtnEditarEmpleado_Click(object sender, RoutedEventArgs e)
        {
            // Obtiene el botón que fue clickeado
            Button btn = sender as Button;

            // El DataContext del botón dentro de la celda es el objeto Empleado completo
            if (btn != null && btn.DataContext is Empleado empleadoAEditar)
            {
                VtaRegistrarEmpleado edicion = new VtaRegistrarEmpleado(empleadoAEditar);

                // Si el diálogo devuelve True (actualización exitosa), recargar la lista
                if (edicion.ShowDialog() == true)
                {
                    CargarEmpleados();
                    MessageBox.Show("Información actualizada.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        /// <summary>
        /// Cambia el estado (Activo/Inactivo) y la disponibilidad del empleado.
        /// FIX CS1061: Este método estaba faltando en el archivo anterior.
        /// </summary>
        private void BtnCambiarEstado_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.DataContext is Empleado empleado)
            {
                // Lógica de cambio de estado:

                // 1. Determinar el nuevo estado y disponibilidad
                string nuevoEstado = empleado.Estado == "Activo" ? "Inactivo" : "Activo";
                bool nuevaDisponibilidad = !empleado.Disponibilidad; // Invertir la disponibilidad

                MessageBoxResult resultado = MessageBox.Show(
                    $"¿Desea cambiar el estado de {empleado.NombreCompleto} a '{nuevoEstado}' y su disponibilidad a '{(nuevaDisponibilidad ? "En Turno" : "Libre")}'?",
                    "Confirmar Cambio de Estado",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (resultado == MessageBoxResult.Yes)
                {
                    // 2. Llamar al DAO para actualizar la BD
                    if (EmpleadoDAO.ActualizarEstadoEmpleado(empleado.IdEmpleado, nuevoEstado, nuevaDisponibilidad))
                    {
                        CargarEmpleados(); // Recargar el DataGrid para ver los cambios
                        MessageBox.Show("Estado y Disponibilidad actualizados con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el estado del empleado.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}