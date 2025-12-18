using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Connection
{
    public class Conexion
    {
        //sqlconnecction Sirve para abrir o cerar la conexion a la base de datos
        private readonly string cadenaConexionSqlServer =
            "server=(local);database=Cuarto_MaySep2025;uid=cuarto;pwd=123;Trusted_Connection=True";

        private readonly string cadenaConexionMySql =
            "server=localhost;database=Cuarto_MaySep2025;uid=root;pwd=;";
        private SqlConnection conexion;
        private MySqlConnection conexionMySql;


        public IDbConnection AbrirConexion(int tipobase = 1)
        {

            if (tipobase == 1)
            {
                conexion = new SqlConnection(cadenaConexionSqlServer);
                conexion.Open();
                return conexion;
            }
            else
            {
                conexionMySql = new MySqlConnection(cadenaConexionMySql);
                conexionMySql.Open();
                return conexionMySql;
            }

        }

        public void CerrarConexion(int tipobase = 1)
        {
            if (tipobase == 1)
            {
                if (conexion != null && conexion.State == ConnectionState.Open)
                    conexion.Close();
            }
            else
            {
                if (conexionMySql != null && conexionMySql.State == ConnectionState.Open)
                    conexionMySql.Close();
            }
        }
    }
}
