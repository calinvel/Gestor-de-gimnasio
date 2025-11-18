using System;

namespace KJC_ProFitManager.Modelos
{
    /// <summary>
    /// Modelo de datos para un Empleado del gimnasio.
    /// </summary>
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Cargo { get; set; }
        public string Sucursal { get; set; }
        public DateTime FechaContratacion { get; set; }
        public string Estado { get; set; }
        public bool Disponibilidad { get; set; } // 1=En Turno/Trabajando, 0=Libre

        // Propiedad calculada para mostrar la disponibilidad en texto
        public string DisponibilidadTexto => Disponibilidad ? "En Turno" : "Libre";

        // Propiedad calculada para mostrar el estado en texto
        public string EstadoTexto => Estado;
    }
}