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
    /// Representa la entidad Usuario en el sistema.
    /// </summary>
    public class UsuarioModel
    {
        /// <summary>
        /// Identificador único del usuario.
        /// </summary>
        public int UsuarioId { get; set; }

        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public string correo { get; set; }

        /// <summary>
        /// Contraseña del usuario (idealmente almacenada en forma hash).
        /// </summary>
        public string password { get; set; }

        /// <summary>
        /// Identificador del rol asignado al usuario.
        /// </summary>
        public int RolesId { get; set; }

        /// <summary>
        /// Nombre o detalle del rol asignado (por ejemplo: Administrador, Usuario).
        /// </summary>
        public string Rol { get; set; }
    }
}