using KJC_ProFitManager.Datos;
using KJC_ProFitManager.Modelos;
using System;
using System.Windows;
using System.Windows.Controls;

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaRegistrarCliente.xaml
    /// Permite al personal del gimnasio registrar nuevos socios.
    /// </summary>
    public partial class VtaRegistrarCliente : Window
    {
        public VtaRegistrarCliente()
        {
            InitializeComponent();
        }

        private void BtnRegistrarCliente_Click(object sender, RoutedEventArgs e)
        {
            // 1. Obtener y validar datos
            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string genero = (cmbGenero.SelectedItem as ComboBoxItem)?.Content.ToString();
            string sucursal = (cmbSucursal.SelectedItem as ComboBoxItem)?.Content.ToString();

            // Validación de campos obligatorios
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(correo) ||
                string.IsNullOrEmpty(genero) || string.IsNullOrEmpty(sucursal) ||
                string.IsNullOrEmpty(txtEdad.Text) || string.IsNullOrEmpty(txtPeso.Text) ||
                string.IsNullOrEmpty(txtEstatura.Text))
            {
                MessageBox.Show("Debe completar todos los campos del formulario.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validación y conversión de valores numéricos
            if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0)
            {
                MessageBox.Show("La Edad debe ser un número entero válido.", "Error de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(txtPeso.Text.Replace(',', '.'), out decimal peso) || peso <= 0) // Permite coma o punto decimal
            {
                MessageBox.Show("El Peso debe ser un número válido (ej: 75.5).", "Error de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtEstatura.Text, out int estaturaCm) || estaturaCm <= 0)
            {
                MessageBox.Show("La Estatura debe ser un número entero válido en centímetros.", "Error de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 2. Crear el objeto Cliente
            Cliente nuevoCliente = new Cliente
            {
                NombreCompleto = nombre,
                Correo = correo,
                Edad = edad,
                Genero = genero,
                Peso = peso,
                EstaturaCm = estaturaCm,
                Sucursal = sucursal
            };

            // 3. Llamar al DAO para registrar
            bool exito = ClienteDAO.RegistrarCliente(nuevoCliente);

            if (exito)
            {
                MessageBox.Show($"Cliente {nombre} registrado exitosamente en la sucursal {sucursal}.", "Registro Exitoso", MessageBoxButton.OK, MessageBoxImage.Information);

                // Limpiar el formulario
                LimpiarCampos();
            }
            // Si hay un error (ej: correo duplicado), ya lo maneja ClienteDAO y muestra el MessageBox.
        }

        /// <summary>
        /// Método auxiliar para limpiar todos los campos del formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCorreo.Clear();
            txtEdad.Clear();
            txtPeso.Clear();
            txtEstatura.Clear();
            cmbGenero.SelectedIndex = -1;
            cmbSucursal.SelectedIndex = -1;
            txtNombre.Focus(); // Coloca el foco al inicio
        }
    }
}