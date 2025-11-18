using System;
using System.Windows;
using System.Windows.Controls;
// 💡 AGREGADOS: Usings necesarios para acceder a las clases de lógica y datos
using KJC_ProFitManager.Datos;
using KJC_ProFitManager.Utilidades;

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaRegistrarUsuario.xaml
    /// Nota: El namespace debe ser 'KJC_ProFitManager.Vistas' para coincidir con el XAML.
    /// </summary>
    public partial class VtaRegistrarUsuario : Window
    {
        public VtaRegistrarUsuario()
        {
            // FIX CS0103: InitializeComponent() funciona porque la clase es 'partial'
            InitializeComponent();
        }

        /// <summary>
        /// Manejador de evento Click para el botón de registro.
        /// FIX CS061: Este método estaba ausente y es requerido por el XAML.
        /// </summary>
        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            // 1. Obtener y validar datos de la interfaz
            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string contrasena = pwbContrasena.Password.Trim(); // Contraseña SIN cifrar

            // Obtener el Rol seleccionado
            string rol = string.Empty;
            if (cmbRol.SelectedItem is ComboBoxItem selectedItem)
            {
                rol = selectedItem.Content.ToString();
            }

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(rol))
            {
                MessageBox.Show("Debe completar todos los campos.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // 2. 🔑 Aplicar el Cifrado SHA256 a la Contraseña usando la clase Seguridad
                string hashContrasena = Seguridad.SHA256Hash(contrasena);

                // 3. Llamar al método DAO para guardar el usuario con el HASH
                bool exito = UsuarioDAO.CrearUsuario(nombre, correo, hashContrasena, rol);

                if (exito)
                {
                    MessageBox.Show($"Usuario {nombre} creado exitosamente. La contraseña se ha cifrado.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Limpiar campos después de un registro exitoso
                    txtNombre.Clear();
                    txtCorreo.Clear();
                    pwbContrasena.Clear();
                    cmbRol.SelectedIndex = -1;
                }
                else
                {
                    // Manejo de errores (ej: correo duplicado)
                    MessageBox.Show("Error al crear el usuario. Verifique el correo (podría ya existir) o la conexión a la base de datos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado al registrar el usuario: " + ex.Message, "Error Crítico", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}