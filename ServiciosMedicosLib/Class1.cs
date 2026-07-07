using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiciosMedicosLib
{
    public class Class1
    {
    }
    public class ConexionBD
    {
        public string cadena = " Data Source= localhost; Initial Catalog = ServiciosMedicos; Integrated Security=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);

        }
    }
    public class Usuario
    {
        public int IdUsuario {get; set;}
        public string  Nombreusuario {get; set;}
        public string Clave{get; set;}
        public string Rol{get; set;}

}
     public class UsuarioDAO
    {
        private ConexionBD conexionBD= new ConexionBD();
        public Usuario ValidarLogin(string usuario, string clave)
        {
           
            using (var conn= conexionBD.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Usuarios WHERE uSUARIO =@u AND Clave =@c", conn);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@C", clave);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Usuario
                    {
                        IdUsuario = (int)reader["IdUsuario"],
                        Nombreusuario= reader["Usuario"].ToString(),
                        Clave = reader["Clave"].ToString(),
                        Rol = reader["Rol"].ToString()

                    };
                }
                return null;
            }
        }
    }
}
