using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public class RepoAlumnos
    {
        string cadenaConexion = "Data Source=(localdb)\\Servidores;Initial Catalog=AlumnoDb;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=False;Trust Server Certificate=False;Command Timeout=0";
        List<Alumno> listaAlumnos;
        public RepoAlumnos()
        {
            listaAlumnos = new();
            SqlConnection conexion = new(cadenaConexion);
        }
        public List<Alumno> Listar()
        {
            string consulta = "SELECT Id, Nombre, Nota FROM Alumnos";
            //SqlConnection conexion = new(cadenaConexion);
            using (SqlConnection conexion = new(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand comando = new(consulta, conexion))
                {
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read()) 
                        {
                            Alumno alumno = new();
                            alumno.Id = (int)reader["Id"];
                            alumno.Nombre = (string)reader["Nombre"];
                            alumno.Nota = (int)reader["Nota"];
                            listaAlumnos.Add(alumno);
                        }
                    }
                    
                }
            }
                return listaAlumnos;
        }
        public void Agregar(Alumno alumno)
        {
            string consulta = "INSERT INTO Alumnos (Nombre, Nota) VALUES (@nombre, @nota)";
            using (SqlConnection conexion = new(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand comando = new(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", alumno.Nombre);
                    comando.Parameters.AddWithValue("@nota", alumno.Nota);
                    comando.ExecuteNonQuery();
                }
            }
        }




        public void Agregarir(Alumno alumno)
        {
            string query = "INSERT INTO Alumnos (Nombre, Nota) VALUES (@nombre, @nota)";
            
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", alumno.Nombre);
                    comando.Parameters.AddWithValue("@nota", alumno.Nota);
                }
            }
        }
        public void Modificar(Alumno alumno)
        {
            string consulta = "UPDATE Alumnos SET Nombre = @nombre , Nota = @nota WHERE Id = @id";
            using (SqlConnection conexion = new(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand comando = new(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", alumno.Nombre);
                    comando.Parameters.AddWithValue("@nota", alumno.Nota);
                    comando.Parameters.AddWithValue("@id", alumno.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar()
        {
            string query = "DELETE * FROM Alumnos WHERE Id = @id";

        }
    }
}
