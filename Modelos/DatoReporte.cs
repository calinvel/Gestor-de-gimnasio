using System;

namespace KJC_ProFitManager.Modelos
{
    /// <summary>
    /// Modelo para reportes. Incluye el porcentaje para la barra gráfica.
    /// </summary>
    public class DatoReporte
    {
        public string Categoria { get; set; } // Ej: Masculino, Básico, Sucursal X
        public int Cantidad { get; set; }     // Ej: 10 clientes
        public double Porcentaje { get; set; } // Ej: 50.0 (para el gráfico)
    }
}