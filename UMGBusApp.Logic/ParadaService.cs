using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class ParadaService
    {
        private readonly ParadaRepository repo = new ParadaRepository();

        public List<Parada> ObtenerTodos()
        {
            return repo.ObtenerParadas();
        }

        public void Guardar(Parada parada)
        {
            repo.InsertarParada(parada);
        }
    }
}

