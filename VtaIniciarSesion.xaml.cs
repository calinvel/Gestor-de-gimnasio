using KJC_ProFitManager.Datos;
using KJC_ProFitManager.Utilidades;
using KJC_ProFitManager.Vistas; // 💡 ¡IMPORTANTE! Necesario para acceder a VtaRegistrarUsuario y VtaMenuPrincipal
using System.Windows;

namespace KJC_ProFitManager
{
    /// <summary>
    /// Lógica de interacción para VtaIniciarSesion.xaml
    /// </summary>
    public partial class VtaIniciarSesion : Window
    {
        public VtaIniciarSesion()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow regresar = new MainWindow();
            regresar.Show();
            this.Close();
        }

        private void BtnIniciarSesion_Click(object sender, RoutedEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContrasena.Password.Trim();

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
            {
                lblError.Text = "Debe ingresar correo y contraseña.";
                return;
            }

            // Encriptar la contraseña (para la verificación)
            string hash = Seguridad.SHA256Hash(contrasena);

            var usuario = UsuarioDAO.Login(correo, hash);

            if (usuario != null)
            {
                // Guardar datos en SesionActual
                SesionActual.NombreUsuario = usuario.NombreCompleto;
                SesionActual.RolUsuario = usuario.Rol;

                MessageBox.Show($"Bienvenido {usuario.NombreCompleto} ({usuario.Rol})", "Acceso concedido", MessageBoxButton.OK, MessageBoxImage.Information);

                // 🎯 CÓDIGO CORREGIDO: Abrir la ventana principal del sistema
                VtaMenuPrincipal menu = new VtaMenuPrincipal();
                menu.Show();
                // Se elimina el MessageBox de prueba.

                this.Close();
            }
            else
            {
                lblError.Text = "Correo o contraseña incorrectos.";
            }
        }

        /// <summary>
        /// 🎯 NUEVO MÉTODO: Abre la ventana de registro de usuarios.
        /// Este método se vincula al botón "REGISTRAR NUEVO USUARIO" en el XAML.
        /// </summary>
        private void BtnRegistrarUsuario_Click(object sender, RoutedEventArgs e)
        {
            VtaRegistrarUsuario registro = new VtaRegistrarUsuario();
            registro.ShowDialog(); // Usar ShowDialog() para que el usuario se concentre en esta ventana
        }
    }
}