using System;

namespace KJC_ProFitManager.Modelos
{
    /// <summary>
    /// Modelo que representa un plan de membresía del gimnasio.
    /// </summary>
    public class PlanMembresia
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Costo { get; set; }
    }
}