using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class HorarioService
    {
        private readonly HorarioRepository repo = new HorarioRepository();

        public List<Horario> ObtenerTodos()
        {
            return repo.ObtenerHorarios();
        }

        public void Guardar(Horario horario)
        {
            repo.InsertarHorario(horario);
        }
    }
}
