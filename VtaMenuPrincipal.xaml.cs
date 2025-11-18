using System.Windows;
using KJC_ProFitManager.Utilidades; // Necesario para acceder a SesionActual
using KJC_ProFitManager.Vistas;    // 💡 ¡Importante para acceder a las ventanas (VtaRegistrar, VtaGraficos, etc)!

namespace KJC_ProFitManager.Vistas
{
    /// <summary>
    /// Lógica de interacción para VtaMenuPrincipal.xaml
    /// </summary>
    public partial class VtaMenuPrincipal : Window
    {
        public VtaMenuPrincipal()
        {
            InitializeComponent();
            // Llama a la función para cargar los datos del usuario logueado al iniciar la ventana
            CargarDatosUsuario();
        }

        private void CargarDatosUsuario()
        {
            // Cargar el nombre y rol del usuario desde la utilidad SesionActual
            // Si son nulos, muestra valores por defecto.
            lblNombreUsuario.Text = SesionActual.NombreUsuario ?? "Invitado";
            lblRolUsuario.Text = SesionActual.RolUsuario ?? "Desconocido";
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            // 1. Limpiar la sesión actual (variables estáticas)
            SesionActual.CerrarSesion();

            // 2. Mostrar la ventana de inicio (VtaIniciarSesion)
            VtaIniciarSesion login = new VtaIniciarSesion();
            login.Show();

            // 3. Cerrar la ventana actual del menú para que no quede abierta
            this.Close();
        }

        // ==========================================================
        // MANEJADORES DE BOTONES DEL PANEL DE CONTROL
        // ==========================================================

        /// <summary>
        /// Abre la ventana para registrar nuevos clientes (socios) del gimnasio.
        /// </summary>
        private void BtnSucursales_Click(object sender, RoutedEventArgs e)
        {
            VtaRegistrarCliente registrarCliente = new VtaRegistrarCliente();
            registrarCliente.ShowDialog();
        }

        /// <summary>
        /// Abre la ventana para asignar planes de membresía.
        /// </summary>
        private void BtnPlanes_Click(object sender, RoutedEventArgs e)
        {
            VtaAsignarMembresia asignarMembresia = new VtaAsignarMembresia();
            asignarMembresia.ShowDialog();
        }

        /// <summary>
        /// Abre la ventana de gestión de empleados.
        /// </summary>
        private void BtnEmpleados_Click(object sender, RoutedEventArgs e)
        {
            VtaGestionEmpleados gestionEmpleados = new VtaGestionEmpleados();
            gestionEmpleados.ShowDialog();
        }

        /// <summary>
        /// 🎯 CÓDIGO CORREGIDO: Abre la ventana de gráficos y reportes.
        /// Antes mostraba un mensaje de 'Pendiente', ahora abre la ventana real.
        /// </summary>
        private void BtnGraficos_Click(object sender, RoutedEventArgs e)
        {
            VtaGraficos ventanaGraficos = new VtaGraficos();
            ventanaGraficos.ShowDialog();
        }
    }
}