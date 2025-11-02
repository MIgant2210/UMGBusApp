using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class BoletoService
    {
        private readonly BoletoRepository repo = new BoletoRepository();

        public List<Boleto> ObtenerTodos()
        {
            return repo.ObtenerBoletos();
        }

        public void Guardar(Boleto boleto)
        {
            repo.InsertarBoleto(boleto);
        }
    }
}
