using System;

namespace UMGBusApp.Models
{
    public class Boleto
    {
        public int IdBoleto { get; set; }
        public int IdViaje { get; set; }
        public string NombrePasajero { get; set; }
        public DateTime FechaHora { get; set; }
        public decimal TarifaAplicada { get; set; }
        public string Estado { get; set; }
    }
}
