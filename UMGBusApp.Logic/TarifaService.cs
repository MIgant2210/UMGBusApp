using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class TarifaService
    {
        private readonly TarifaRepository repo = new TarifaRepository();

        public List<Tarifa> ObtenerTodos()
        {
            return repo.ObtenerTarifas();
        }

        public void Guardar(Tarifa tarifa)
        {
            repo.InsertarTarifa(tarifa);
        }
    }
}

