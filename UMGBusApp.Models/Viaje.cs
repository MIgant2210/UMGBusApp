using System;

namespace UMGBusApp.Models
{
    public class Viaje
    {
        public int IdViaje { get; set; }
        public int IdUnidad { get; set; }
        public int IdConductor { get; set; }
        public int IdRuta { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
    }
}

