using System;

namespace UMGBusApp.Models
{
    public class Unidad
    {
        public int IdUnidad { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; }
        public DateTime FechaAdquisicion { get; set; }
    }
}

