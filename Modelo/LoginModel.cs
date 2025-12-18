using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace CRUD.Modelo
{
    /// <summary>
    /// Modelo encargado de verificar el inicio de sesión del usuario.
    /// Hereda propiedades básicas de UsuarioModel.
    /// </summary>
    public class LoginModel : UsuarioModel
    {
        private Connection.Conexion _conexion = new Connection.Conexion();
        public string NombreUsuario { get; set; }
        public string Contrasenia { get; set; }

        /// <summary>
        /// Mensaje de error en caso de fallo durante el login.
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Verifica las credenciales de un usuario contra la base de datos.
        /// </summary>
        /// <param name="loginModel">Objeto con NombreUsuario y Contrasenia.</param>
        /// <returns>Cadena \"ok\" si el login es exitoso; mensaje de error en caso contrario.</returns>
        public string VerificarLogin(LoginModel loginModel)
        {
            try
            {
                using (IDbConnection con = _conexion.AbrirConexion(0)) // 0 = MySQL
                {
                    string cadena = "SELECT * FROM Usuarios WHERE Nombre = @usuario AND password = @contrasenia";

                    using (MySqlCommand sqlCommand = new MySqlCommand(cadena, (MySqlConnection)con))
                    {
                        sqlCommand.Parameters.AddWithValue("@usuario", loginModel.NombreUsuario);
                        sqlCommand.Parameters.AddWithValue("@contrasenia", loginModel.Contrasenia);

                        using (MySqlDataReader dr = sqlCommand.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                return "ok";
                            }
                            else
                            {
                                Error = "El usuario o la contraseña son incorrectos.";
                                return Error;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Error = "Error al intentar el login: " + ex.Message;
                return Error;
            }
        }
    }
}
