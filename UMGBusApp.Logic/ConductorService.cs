using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class ConductorService
    {
        private readonly ConductorRepository repo = new ConductorRepository();

        public List<Conductor> ObtenerTodos()
        {
            return repo.ObtenerConductores();
        }

        public void Guardar(Conductor conductor)
        {
            repo.InsertarConductor(conductor);
        }
    }
}
