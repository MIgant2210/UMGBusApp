using System;

namespace UMGBusApp.Models
{
    public class Mantenimiento
    {
        public int IdMantenimiento { get; set; }
        public int IdUnidad { get; set; }
        public DateTime FechaServicio { get; set; }
        public string Tipo { get; set; }
        public string Proveedor { get; set; }
        public decimal Costo { get; set; }
    }
}

