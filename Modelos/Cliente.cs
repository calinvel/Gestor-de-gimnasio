using System;

namespace KJC_ProFitManager.Modelos
{
    /// <summary>
    /// Modelo de datos para un Cliente (Socio) del gimnasio.
    /// </summary>
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public int Edad { get; set; }
        public string Genero { get; set; }
        public decimal Peso { get; set; } // Usar decimal para precisión en el peso
        public int EstaturaCm { get; set; }
        public string Sucursal { get; set; }
        // 🎯 FIX CS1061: Propiedades añadidas para la gestión de membresías
        public string PlanMembresia { get; set; }
        public decimal CostoPlan { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
    }
}