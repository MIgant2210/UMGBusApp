using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class RutaService
    {
        private readonly RutaRepository repo = new RutaRepository();

        public List<Ruta> ObtenerTodas()
        {
            return repo.ObtenerRutas();
        }

        public void Guardar(Ruta ruta)
        {
            repo.InsertarRuta(ruta);
        }
    }
}

