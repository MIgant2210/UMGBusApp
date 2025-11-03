using System;

namespace UMGBusApp.Models
{
    public class Horario
    {
        public int IdHorario { get; set; }
        public int IdRuta { get; set; }
        public TimeSpan HoraSalida { get; set; }
        public TimeSpan HoraLlegada { get; set; }
    }
}
