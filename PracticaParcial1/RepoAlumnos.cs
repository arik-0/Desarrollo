using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace PracticaParcial1
{
    public class RepoAlumnos
    {
        
        // conexion = new ("Data Source=(localdb)\\Servidores;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=True;Trust Server Certificate=False;Command Timeout=0");
        private List<Alumno> alumnos;
        string cadenaConexion = ("Data Source=(localdb)\\Servidores;Initial Catalog=AlumnoDb;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=False;Trust Server Certificate=False;Command Timeout=0");
        public RepoAlumnos()
        {
            alumnos = new List<Alumno>();
        }
        
       /* public List<Alumno> Listar()
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                string sql = "SELECT * FROM Alumnos";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        alumnos.Add(new Alumno
                        {
                            Id = (int)reader["Id"],
                            Nombre = reader["Nombre"].ToString(),
                            Nota = (int)reader["Nota"]
                        });
                    }
                }
            }
            return alumnos;
        }*/
       public List<Alumno> Listar()
       {
            alumnos.Clear(); // Limpiar la lista antes de llenarla nuevamente
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                string query = "Select * from Alumnos";
                using (SqlCommand comandopimbale = new SqlCommand(query, conn)) 
                using(SqlDataReader reader = comandopimbale.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Alumno nuevoAlumno = new Alumno();
                        nuevoAlumno.Id = (int)reader["Id"];
                        nuevoAlumno.Nombre = reader["Nombre"].ToString();
                        nuevoAlumno.Nota = (int)reader["Nota"];
                        alumnos.Add(nuevoAlumno);
                    }
                }
            }
            return alumnos;
       }


        public List<Alumno> ListarSinId()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            string query = "Select Nombre, nota from Alumnos Order By nota ASC";
            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Alumno nuevoAlumno = new Alumno();
                        nuevoAlumno.Nombre = reader["Nombre"].ToString();
                        nuevoAlumno.Nota = (int)reader["nota"];
                        alumnos.Add(nuevoAlumno);
                    }
                }
                return alumnos;
            }
        }

        public List<Alumno> ListarAprobados()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            string query = "Select * from Alumnos where Nota >= 6";
            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Alumno nuevoAlumno = new Alumno();
                        nuevoAlumno.Id = (int)reader["Id"];
                        nuevoAlumno.Nombre = reader["Nombre"].ToString();
                        nuevoAlumno.Nota = (int)reader["Nota"];
                        alumnos.Add(nuevoAlumno);
                    }
                }
                return alumnos;
            }
        }

        public void Agregar(Alumno nuevo)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                string sql = "INSERT INTO Alumnos (Nombre, Nota) VALUES (@nombre, @nota)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nuevo.Nombre);
                    cmd.Parameters.AddWithValue("@nota", nuevo.Nota);
                    cmd.ExecuteNonQuery();
                }
            }
        }



    }
}
