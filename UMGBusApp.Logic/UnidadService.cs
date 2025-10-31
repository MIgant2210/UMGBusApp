using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class UnidadService
    {
        private readonly UnidadRepository repo = new UnidadRepository();

        public List<Unidad> ObtenerTodas()
        {
            return repo.ObtenerUnidades();
        }

        public void Guardar(Unidad unidad)
        {
            repo.InsertarUnidad(unidad);
        }
    }
}

