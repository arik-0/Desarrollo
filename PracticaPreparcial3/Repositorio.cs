using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace PracticaPreparcial3
{
    public class Repositorio
    {
        SqlDataReader reader;
        List<Alumno> alumnos;
        string cadena = "Data Source=(localdb)\\Servidores;Initial Catalog=AlumnoDb;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=False;Trust Server Certificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0";
        public Repositorio() 
        {
            alumnos = new List<Alumno>();
        }
        public List<Alumno> Listar() 
        {
            alumnos.Clear();
            string query = "Select * From Alumnos";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        Alumno alumno = new Alumno
                        {
                            Id = (int)reader["Id"],
                            Nombre = (string)reader["Nombre"],
                            Nota = (int)reader["Nota"]
                        };
                        alumnos.Add(alumno);
                    }
                }

                conexion.Close();
            }
            return alumnos;
        }
        public void Agregar(Alumno nuevoalumno)
        {
            string query = "Insert Into Alumnos(Nombre, Nota) Values(@Nombre, @Nota)";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", nuevoalumno.Nombre);
                    comando.Parameters.AddWithValue("@Nota", nuevoalumno.Nota);
                    comando.ExecuteNonQuery();
                }
                conexion.Close();
            }
        }
        public void Eliminar(Alumno alumno)
        {
            string query = "Delete  From Alumnos Where id=@id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", alumno.Id);
                    comando.ExecuteNonQuery() ;
                }

                conexion.Close();
            }
        }
        public void Modificar(Alumno alumno)
        {
            string query = "Update Alumnos Set Nombre = @nombre, Nota = @nota Where id = @id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", alumno.Id);
                    comando.Parameters.AddWithValue("@nombre", alumno.Nombre);
                    comando.Parameters.AddWithValue("@nota", alumno.Nota);
                    comando.ExecuteNonQuery() ;
                }
                conexion.Close();
            }

        }
    }
}
