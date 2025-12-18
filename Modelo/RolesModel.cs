using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Modelo
{
    /// <summary>
    /// Representa la entidad Roles en el sistema.
    /// Contiene el identificador del rol y su descripción.
    /// </summary>
    public class RolesModel
    {
        /// <summary>
        /// Identificador único del rol.
        /// </summary>
        public int RolesId { get; set; }

        /// <summary>
        /// Descripción o nombre del rol (por ejemplo: Administrador, Usuario).
        /// </summary>
        public string Detalle { get; set; }
    }
}
