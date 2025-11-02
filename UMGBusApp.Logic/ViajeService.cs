using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class ViajeService
    {
        private readonly ViajeRepository repo = new ViajeRepository();

        public List<Viaje> ObtenerTodos()
        {
            return repo.ObtenerViajes();
        }

        public void Guardar(Viaje viaje)
        {
            repo.InsertarViaje(viaje);
        }
    }
}
