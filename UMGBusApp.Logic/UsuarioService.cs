using System.Collections.Generic;
using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class UsuarioService
    {
        private readonly UsuarioRepository repo = new UsuarioRepository();

        public Usuario Login(string usuario, string clave)
        {
            return repo.Autenticar(usuario, clave);
        }

        public List<Usuario> ObtenerTodos()
        {
            return repo.ObtenerUsuarios();
        }

        public void Guardar(Usuario usuario)
        {
            repo.InsertarUsuario(usuario);
        }

        public void Eliminar(int idUsuario)
        {
            repo.EliminarUsuario(idUsuario);
        }
    }
}
