using CRUD.Connection;
using CRUD.Modelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CRUD.Controllers
{
    /// <summary>
    /// Controlador para operaciones sobre Usuarios, incluye acceso a datos.
    /// </summary>
    public class UsuarioController
    {
        private Conexion _conexion = new Conexion();

        /// <summary>
        /// Obtiene todos los usuarios y sus roles desde la base de datos.
        /// </summary>
        /// <returns>Lista de objetos UsuarioModel.</returns>
        public List<UsuarioModel> ObtenerUsuarios()
        {
            List<UsuarioModel> lista = new List<UsuarioModel>();
            using (MySqlConnection cn = (MySqlConnection)_conexion.AbrirConexion(2)) // 2 = MySQL
            {
                const string sql = @"
                    SELECT u.UsuarioId,
                           u.Nombre,
                           u.correo,
                           u.password,
                           u.RolesId,
                           r.Detalle AS Rol
                    FROM   usuarios u
                    LEFT JOIN roles r ON r.RolesId = u.RolesId";

                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new UsuarioModel
                        {
                            UsuarioId = dr.GetInt32("UsuarioId"),
                            Nombre = dr.GetString("Nombre"),
                            correo = dr.GetString("correo"),
                            password = dr.GetString("password"),
                            RolesId = dr.IsDBNull(dr.GetOrdinal("RolesId")) ? 0 : dr.GetInt32("RolesId"),
                            Rol = dr.IsDBNull(dr.GetOrdinal("Rol")) ? null : dr.GetString("Rol")
                        });
                    }
                }
            }
            return lista;
        }

        /// <summary>
        /// Inserta un nuevo usuario con contraseña hasheada.
        /// </summary>
        /// <param name="usuario">Datos del usuario.</param>
        /// <param name="passwordPlano">Contraseña sin hash.</param>
        /// <returns>True si se insertó correctamente.</returns>
        public bool AgregarUsuario(UsuarioModel usuario, string passwordPlano)
        {
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = "INSERT INTO usuarios (Nombre, correo, password, RolesId) VALUES (@nombre, @correo, @password, @rol)";
                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@correo", usuario.correo);
                    cmd.Parameters.AddWithValue("@password", ObtenerHash(passwordPlano));
                    cmd.Parameters.AddWithValue("@rol", usuario.RolesId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Actualiza los datos de un usuario. Si se incluye nueva contraseña, también la actualiza.
        /// </summary>
        /// <param name="usuario">Usuario actualizado.</param>
        /// <param name="passwordPlano">Contraseña opcional sin hash.</param>
        /// <returns>True si se actualizó correctamente.</returns>
        public bool ActualizarUsuario(UsuarioModel usuario, string passwordPlano = null)
        {
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = string.IsNullOrEmpty(passwordPlano)
                    ? "UPDATE usuarios SET Nombre=@nombre, correo=@correo, RolesId=@rol WHERE UsuarioId=@id"
                    : "UPDATE usuarios SET Nombre=@nombre, correo=@correo, password=@password, RolesId=@rol WHERE UsuarioId=@id";

                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@correo", usuario.correo);
                    cmd.Parameters.AddWithValue("@rol", usuario.RolesId);
                    cmd.Parameters.AddWithValue("@id", usuario.UsuarioId);

                    if (!string.IsNullOrEmpty(passwordPlano))
                        cmd.Parameters.AddWithValue("@password", ObtenerHash(passwordPlano));

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Elimina un usuario de la base de datos por ID.
        /// </summary>
        /// <param name="id">ID del usuario.</param>
        /// <returns>True si fue eliminado.</returns>
        public bool EliminarUsuario(int id)
        {
            using (IDbConnection cn = _conexion.AbrirConexion(0))
            {
                string sql = "DELETE FROM usuarios WHERE UsuarioId = @id";
                using (MySqlCommand cmd = (MySqlCommand)cn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Devuelve el hash SHA-256 de una cadena.
        /// </summary>
        /// <param name="input">Texto original.</param>
        /// <returns>Cadena hash.</returns>
        private string ObtenerHash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (var b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
