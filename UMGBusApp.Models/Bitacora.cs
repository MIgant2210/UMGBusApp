using System;

namespace UMGBusApp.Models
{
    public class Bitacora
    {
        public int IdLog { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaHora { get; set; }
        public string Accion { get; set; }
        public string Tabla { get; set; }           // Propiedad faltante
        public string Descripcion { get; set; }     // Propiedad faltante

        // Constructor por defecto
        public Bitacora()
        {
            FechaHora = DateTime.Now;
        }

        // Constructor con parámetros
        public Bitacora(int idUsuario, string accion, string tabla, string descripcion)
        {
            IdUsuario = idUsuario;
            Accion = accion;
            Tabla = tabla;
            Descripcion = descripcion;
            FechaHora = DateTime.Now;
        }
    }
}
