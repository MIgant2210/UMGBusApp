using System;
using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class BitacoraService
    {
        private readonly BitacoraRepository repo = new BitacoraRepository();

        public void Registrar(int idUsuario, string accion)
        {
            var log = new Bitacora
            {
                IdUsuario = idUsuario,
                FechaHora = DateTime.Now,
                Accion = accion
            };
            repo.RegistrarAccion(log);
        }

        public List<Bitacora> ObtenerTodos()
        {
            return repo.ObtenerTodos();
        }

        public List<Bitacora> ObtenerFiltrados(int idUsuario, DateTime desde, DateTime hasta)
        {
            return repo.ObtenerFiltrados(idUsuario, desde, hasta);
        }
    }
}


