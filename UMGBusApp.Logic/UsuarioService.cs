using UMGBusApp.Data;
using UMGBusApp.Models;

namespace UMGBusApp.Logic
{
    public class UsuarioService
    {
        private readonly UsuarioRepository repo = new UsuarioRepository();

        public Usuario Login(string usuario, string clave)
        {
            return repo.ValidarUsuario(usuario, clave);
        }
    }
}
