using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Modelo
{
 public class VentaModel
 {
 public int VentaId { get; set; }
 public int ClienteId { get; set; }
 public int ProductoId { get; set; }
 public DateTime Fecha { get; set; }
 public int Cantidad { get; set; }
 }
}
