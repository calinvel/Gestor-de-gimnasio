using System.Windows;
using KJC_ProFitManager.Datos;
using KJC_ProFitManager.Modelos;
using System.Windows.Controls;
using System;
using System.Linq;

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaRegistrarEmpleado.xaml
    /// Se utiliza para registrar nuevos empleados o editar existentes.
    /// </summary>
    public partial class VtaRegistrarEmpleado : Window
    {
        // Propiedad para saber si estamos en modo edición
        private Empleado _empleadoActual;

        // Constructor para modo REGISTRO
        public VtaRegistrarEmpleado()
        {
            InitializeComponent();
            this.Title = "Registrar Nuevo Empleado";
            BtnGuardar.Content = "REGISTRAR";
        }

        // Constructor para modo EDICIÓN
        public VtaRegistrarEmpleado(Empleado empleado)
        {
            InitializeComponent();
            _empleadoActual = empleado;
            CargarDatosEmpleado();
            this.Title = $"Editar Empleado: {empleado.NombreCompleto}";
            BtnGuardar.Content = "ACTUALIZAR";
            // Ocultar el estado y disponibilidad en el modo de registro
            // Esto se maneja en el DataGrid principal, no en el modal de edición de datos básicos.
        }

        /// <summary>
        /// Carga los datos del empleado en los campos si estamos en modo edición.
        /// </summary>
        private void CargarDatosEmpleado()
        {
            if (_empleadoActual != null)
            {
                txtNombre.Text = _empleadoActual.NombreCompleto;
                txtCorreo.Text = _empleadoActual.Correo;
                txtTelefono.Text = _empleadoActual.Telefono;

                // Seleccionar el cargo
                SeleccionarItemComboBox(cmbCargo, _empleadoActual.Cargo);

                // Seleccionar la sucursal
                SeleccionarItemComboBox(cmbSucursal, _empleadoActual.Sucursal);
            }
        }

        /// <summary>
        /// Método auxiliar para seleccionar un item en un ComboBox por su Content.
        /// </summary>
        private void SeleccionarItemComboBox(ComboBox cmb, string valor)
        {
            if (cmb.Items.Cast<ComboBoxItem>().FirstOrDefault(i => i.Content.ToString() == valor) is ComboBoxItem item)
            {
                cmb.SelectedItem = item;
            }
        }

        /// <summary>
        /// Maneja el guardado o actualización de los datos del empleado.
        /// </summary>
        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // 1. Recoger datos
            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string cargo = (cmbCargo.SelectedItem as ComboBoxItem)?.Content.ToString();
            string sucursal = (cmbSucursal.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(cargo) || string.IsNullOrEmpty(sucursal))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios (Nombre, Correo, Cargo, Sucursal).", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Crear o actualizar el objeto Empleado
            if (_empleadoActual == null)
            {
                // Modo Registro
                Empleado nuevoEmpleado = new Empleado
                {
                    NombreCompleto = nombre,
                    Correo = correo,
                    Telefono = telefono,
                    Cargo = cargo,
                    Sucursal = sucursal,
                    Estado = "Activo", // Valor por defecto
                    Disponibilidad = true // Valor por defecto
                };

                if (EmpleadoDAO.RegistrarEmpleado(nuevoEmpleado))
                {
                    MessageBox.Show("Empleado registrado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true; // Indica éxito para refrescar la lista principal
                    this.Close();
                }
            }
            else
            {
                // Modo Edición
                _empleadoActual.NombreCompleto = nombre;
                _empleadoActual.Correo = correo;
                _empleadoActual.Telefono = telefono;
                _empleadoActual.Cargo = cargo;
                _empleadoActual.Sucursal = sucursal;

                if (EmpleadoDAO.ActualizarInfoEmpleado(_empleadoActual))
                {
                    MessageBox.Show("Información del empleado actualizada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true; // Indica éxito
                    this.Close();
                }
            }
        }
    }
}