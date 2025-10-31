using System;

namespace UMGBusApp.Models
{
    public class Conductor
    {
        public int IdConductor { get; set; }
        public string NombreCompleto { get; set; }
        public string DPI { get; set; }
        public string Licencia { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Estado { get; set; }
    }
}

