using CRUD.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Controllers
{
    public class AuthController
    {
        private readonly LoginModel _loginModel = new LoginModel();
        
        /// <summary>
        /// Verifica las credenciales del usuario.
        /// </summary>
        /// <param name="usuario">Objeto LoginModel con nombre de usuario y contraseña.</param>
        /// <returns>Cadena con resultado: \"ok\" si es válido o mensaje de error.</returns>
        public string Login(LoginModel usuario)
        {
            return _loginModel.VerificarLogin(usuario);
        }

        /// <summary>
        /// Cierra la sesión del usuario actual.
        /// </summary>
        public void LogOut()
        {
            Program.Nombreusuario = "";
            Program.Estado = 0;
            Program.UsuarioId = 0;
        }
    }
}
