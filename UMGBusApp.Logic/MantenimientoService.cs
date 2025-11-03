using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class MantenimientoService
    {
        private readonly MantenimientoRepository repo = new MantenimientoRepository();

        public List<Mantenimiento> ObtenerTodos()
        {
            return repo.ObtenerMantenimientos();
        }

        public void Guardar(Mantenimiento mantenimiento)
        {
            repo.InsertarMantenimiento(mantenimiento);
        }
    }
}

