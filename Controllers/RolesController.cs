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
    /// <summary>
    /// Controlador para operaciones relacionadas con roles. Incluye lógica de acceso a datos.
    /// </summary>
    public class RolesController
    {
        private Conexion _conexion = new Conexion();

        /// <summary>
        /// Obtiene todos los roles registrados.
        /// </summary>
        /// <returns>Lista de roles.</returns>
        public List<RolesModel> ObtenerRoles()
        {
            List<RolesModel> lista = new List<RolesModel>();
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = "SELECT RolesId, Detalle FROM roles";
                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (IDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new RolesModel
                            {
                                RolesId = dr.GetInt32(dr.GetOrdinal("RolesId")),
                                Detalle = dr.GetString(dr.GetOrdinal("Detalle"))
                            });
                        }
                    }
                }
            }
            return lista;
        }

        /// <summary>
        /// Agrega un nuevo rol a la base de datos.
        /// </summary>
        /// <param name="rol">Objeto rol a insertar.</param>
        /// <returns>True si fue agregado correctamente.</returns>
        public bool AgregarRol(RolesModel rol)
        {
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = "INSERT INTO roles (Detalle) VALUES (@detalle)";
                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@detalle", rol.Detalle);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Actualiza un rol existente.
        /// </summary>
        /// <param name="rol">Objeto rol actualizado.</param>
        /// <returns>True si fue modificado.</returns>
        public bool ActualizarRol(RolesModel rol)
        {
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = "UPDATE roles SET Detalle = @detalle WHERE RolesId = @id";
                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@detalle", rol.Detalle);
                    cmd.Parameters.AddWithValue("@id", rol.RolesId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Elimina un rol por su ID.
        /// </summary>
        /// <param name="id">ID del rol.</param>
        /// <returns>True si fue eliminado.</returns>
        public bool EliminarRol(String id)
        {
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = "DELETE FROM roles WHERE Detalle = @id";
                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
