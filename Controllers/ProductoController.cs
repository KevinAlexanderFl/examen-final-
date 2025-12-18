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
 public class ProductoController
 {
 private Conexion _conexion = new Conexion();

 public List<ProductoModel> ObtenerProductos()
 {
 List<ProductoModel> lista = new List<ProductoModel>();
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "SELECT ProductoId, Nombre, Precio, Stock FROM productos";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 using (IDataReader dr = cmd.ExecuteReader())
 {
 while (dr.Read())
 {
 lista.Add(new ProductoModel
 {
 ProductoId = dr.GetInt32(dr.GetOrdinal("ProductoId")),
 Nombre = dr.IsDBNull(dr.GetOrdinal("Nombre")) ? null : dr.GetString(dr.GetOrdinal("Nombre")),
 Precio = dr.IsDBNull(dr.GetOrdinal("Precio")) ?0 : dr.GetDecimal(dr.GetOrdinal("Precio")),
 Stock = dr.IsDBNull(dr.GetOrdinal("Stock")) ?0 : dr.GetInt32(dr.GetOrdinal("Stock"))
 });
 }
 }
 }
 }
 return lista;
 }

 public bool AgregarProducto(ProductoModel producto)
 {
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "INSERT INTO productos (Nombre, Precio, Stock) VALUES (@nombre, @precio, @stock)";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
 cmd.Parameters.AddWithValue("@precio", producto.Precio);
 cmd.Parameters.AddWithValue("@stock", producto.Stock);
 return cmd.ExecuteNonQuery() >0;
 }
 }
 }

 public bool EliminarProducto(int id)
 {
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "DELETE FROM productos WHERE ProductoId = @id";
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
