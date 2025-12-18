using CRUD.Connection;
using CRUD.Modelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Controllers
{
 public class VentaController
 {
 private Conexion _conexion = new Conexion();

 public List<VentaModel> ObtenerVentas()
 {
 List<VentaModel> lista = new List<VentaModel>();
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "SELECT VentaId, ClienteId, ProductoId, Fecha, Cantidad FROM ventas";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 using (IDataReader dr = cmd.ExecuteReader())
 {
 while (dr.Read())
 {
 lista.Add(new VentaModel
 {
 VentaId = dr.GetInt32(dr.GetOrdinal("VentaId")),
 ClienteId = dr.GetInt32(dr.GetOrdinal("ClienteId")),
 ProductoId = dr.GetInt32(dr.GetOrdinal("ProductoId")),
 Fecha = dr.IsDBNull(dr.GetOrdinal("Fecha")) ? DateTime.MinValue : dr.GetDateTime(dr.GetOrdinal("Fecha")),
 Cantidad = dr.IsDBNull(dr.GetOrdinal("Cantidad")) ?0 : dr.GetInt32(dr.GetOrdinal("Cantidad"))
 });
 }
 }
 }
 }
 return lista;
 }

 public bool AgregarVenta(VentaModel venta)
 {
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "INSERT INTO ventas (ClienteId, ProductoId, Fecha, Cantidad) VALUES (@clienteId, @productoId, @fecha, @cantidad)";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 cmd.Parameters.AddWithValue("@clienteId", venta.ClienteId);
 cmd.Parameters.AddWithValue("@productoId", venta.ProductoId);
 cmd.Parameters.AddWithValue("@fecha", venta.Fecha);
 cmd.Parameters.AddWithValue("@cantidad", venta.Cantidad);
 return cmd.ExecuteNonQuery() >0;
 }
 }
 }

 public bool EliminarVenta(int id)
 {
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "DELETE FROM ventas WHERE VentaId = @id";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 cmd.Parameters.AddWithValue("@id", id);
 return cmd.ExecuteNonQuery() >0;
 }
 }
 }
 }
}
