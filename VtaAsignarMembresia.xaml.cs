using KJC_ProFitManager.Datos;
using KJC_ProFitManager.Modelos;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
// Se elimina el 'using System;' que no era necesario.

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaAsignarMembresia.xaml
    /// Permite al personal del gimnasio asignar planes a clientes registrados.
    /// FIX CS0111/CS0121: Este código es limpio y no contiene métodos duplicados de VtaMenuPrincipal.
    /// </summary>
    public partial class VtaAsignarMembresia : Window
    {
        // Lista local de todos los clientes
        private List<Cliente> ListaClientes;

        // Lista estática de planes disponibles
        private readonly List<PlanMembresia> PlanesDisponibles = new List<PlanMembresia>
        {
            new PlanMembresia {
                Nombre = "Básico",
                Costo = 25.00m,
                Descripcion = "Acceso solo a la sucursal de registro."
            },
            new PlanMembresia {
                Nombre = "Pro",
                Costo = 35.00m,
                Descripcion = "Acceso a sucursal de registro + Coach personal para entrenamiento."
            },
            new PlanMembresia {
                Nombre = "Premium",
                Costo = 45.00m,
                Descripcion = "Acceso a las 3 sucursales + Coach personal + Plan nutricional constante."
            }
        };

        public VtaAsignarMembresia()
        {
            InitializeComponent();
            InicializarDatos();
        }

        private void InicializarDatos()
        {
            // 1. Cargar la lista de clientes existentes en el ComboBox
            ListaClientes = ClienteDAO.ListarTodosLosClientes();
            cmbClientes.ItemsSource = ListaClientes;

            // 2. Cargar los planes de membresía en el ListBox
            lbxPlanes.ItemsSource = PlanesDisponibles;
        }

        private void CmbClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbClientes.SelectedItem is Cliente clienteSeleccionado)
            {
                // Muestra la información actual del cliente
                lblClienteInfo.Text =
                    $"ID: {clienteSeleccionado.IdCliente}\n" +
                    $"Sucursal de registro: {clienteSeleccionado.Sucursal}\n" +
                    $"Plan actual: {clienteSeleccionado.PlanMembresia}\n" +
                    $"Costo actual: ${clienteSeleccionado.CostoPlan:N2}";

                // Deselecciona cualquier plan anterior y limpia la selección actual
                lblPlanSeleccionado.Text = "Plan Seleccionado: Ninguno (Costo: $0.00)";
                lbxPlanes.SelectedItem = null;
            }
        }

        private void LbxPlanes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbxPlanes.SelectedItem is PlanMembresia planSeleccionado)
            {
                // Actualiza la etiqueta con la información del plan seleccionado
                lblPlanSeleccionado.Text =
                    $"Plan Seleccionado: {planSeleccionado.Nombre} (Costo: ${planSeleccionado.Costo:N2})";
            }
            else
            {
                lblPlanSeleccionado.Text = "Plan Seleccionado: Ninguno (Costo: $0.00)";
            }
        }

        private void BtnAsignarMembresia_Click(object sender, RoutedEventArgs e)
        {
            // 1. Obtener cliente y plan seleccionados
            if (!(cmbClientes.SelectedItem is Cliente clienteSeleccionado))
            {
                MessageBox.Show("Debe seleccionar un cliente de la lista.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!(lbxPlanes.SelectedItem is PlanMembresia planSeleccionado))
            {
                MessageBox.Show("Debe seleccionar un plan de membresía.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Confirmación
            MessageBoxResult resultado = MessageBox.Show(
                $"¿Confirma asignar el plan {planSeleccionado.Nombre} (${planSeleccionado.Costo:N2}) " +
                $"al cliente {clienteSeleccionado.NombreCompleto}?",
                "Confirmar Asignación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                // 3. Llamar al DAO para actualizar la base de datos
                bool exito = ClienteDAO.ActualizarPlanCliente(
                    clienteSeleccionado.IdCliente,
                    planSeleccionado.Nombre,
                    planSeleccionado.Costo);

                if (exito)
                {
                    MessageBox.Show("Membresía asignada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Actualizar la lista y la información en la pantalla
                    InicializarDatos();
                    // Buscar el cliente actualizado en la nueva lista para mostrar su info
                    Cliente clienteActualizado = ListaClientes.FirstOrDefault(c => c.IdCliente == clienteSeleccionado.IdCliente);
                    if (clienteActualizado != null)
                    {
                        cmbClientes.SelectedItem = clienteActualizado;
                    }
                }
                else
                {
                    MessageBox.Show("Error al actualizar la membresía. Consulte la consola para más detalles.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}