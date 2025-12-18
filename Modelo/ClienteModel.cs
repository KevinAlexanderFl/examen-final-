using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Modelo
{
 /// <summary>
 /// Representa la entidad Cliente.
 /// </summary>
 public class ClienteModel
 {
 public int ClienteId { get; set; }
 public string Nombre { get; set; }
 public string Telefono { get; set; }
 public string Direccion { get; set; }
 }
}
