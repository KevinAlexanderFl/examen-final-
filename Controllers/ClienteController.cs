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
 public class ClienteController
 {
 private Conexion _conexion = new Conexion();

 public List<ClienteModel> ObtenerClientes()
 {
 List<ClienteModel> lista = new List<ClienteModel>();
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "SELECT ClienteId, Nombre, Telefono, Direccion FROM clientes";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 using (IDataReader dr = cmd.ExecuteReader())
 {
 while (dr.Read())
 {
 lista.Add(new ClienteModel
 {
 ClienteId = dr.GetInt32(dr.GetOrdinal("ClienteId")),
 Nombre = dr.IsDBNull(dr.GetOrdinal("Nombre")) ? null : dr.GetString(dr.GetOrdinal("Nombre")),
 Telefono = dr.IsDBNull(dr.GetOrdinal("Telefono")) ? null : dr.GetString(dr.GetOrdinal("Telefono")),
 Direccion = dr.IsDBNull(dr.GetOrdinal("Direccion")) ? null : dr.GetString(dr.GetOrdinal("Direccion"))
 });
 }
 }
 }
 }
 return lista;
 }

 public bool AgregarCliente(ClienteModel cliente)
 {
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "INSERT INTO clientes (Nombre, Telefono, Direccion) VALUES (@nombre, @telefono, @direccion)";
 using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
 {
 cmd.CommandText = sql;
 cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
 cmd.Parameters.AddWithValue("@telefono", (object)cliente.Telefono ?? DBNull.Value);
 cmd.Parameters.AddWithValue("@direccion", (object)cliente.Direccion ?? DBNull.Value);
 return cmd.ExecuteNonQuery() >0;
 }
 }
 }

 public bool EliminarCliente(int id)
 {
 using (IDbConnection cn = _conexion.AbrirConexion(0))
 {
 string sql = "DELETE FROM clientes WHERE ClienteId = @id";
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
