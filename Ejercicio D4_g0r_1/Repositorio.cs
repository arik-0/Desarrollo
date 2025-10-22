using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Ejercicio_D4_g0r_1
{
    public class Repositorio
    {
        string cadena = "Data Source=(localdb)\\Servidores;Initial Catalog=club;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=False;Trust Server Certificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0";
        List<Socio> listaSocios;
        public Repositorio()
        {
            listaSocios = new List<Socio>();
        }
        public List<Socio> Listar()
        {
            listaSocios.Clear();
            string query = "Select * From Socios";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        Socio nuevoSocio = new();
                        nuevoSocio.Id = (int)reader["Id"];
                        nuevoSocio.Nombre = reader["nombre"].ToString();
                        nuevoSocio.Apellido = reader["apellido"].ToString();
                        nuevoSocio.DNI = int.Parse(reader["dni"].ToString());
                        nuevoSocio.NroSocio = (int)reader["numero_socio"];
                        nuevoSocio.FechaNac = Convert.ToDateTime(reader["fecha_nacimiento"]);
                        nuevoSocio.CuotaAldia = Convert.ToByte(reader["cuota_al_dia"]);
                        
                        listaSocios.Add(nuevoSocio);
                    }
                }
            }
            return listaSocios;
        }
        public void Agregar(Socio nuevoSocio)
        {
            string query = "Insert Into Socios(nombre, apellido, dni, fecha_nacimiento, numero_socio, cuota_al_dia) Values(@nombre, @apellido, @dni, @fecha_nacimiento, @numero_socio, @cuota_al_dia)";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nuevoSocio.Nombre);
                    comando.Parameters.AddWithValue("@apellido", nuevoSocio.Apellido);
                    comando.Parameters.AddWithValue("@dni", nuevoSocio.DNI);
                    comando.Parameters.AddWithValue("@fecha_nacimiento", nuevoSocio.FechaNac);
                    comando.Parameters.AddWithValue("@numero_socio", nuevoSocio.NroSocio);
                    comando.Parameters.AddWithValue("@cuota_al_dia", nuevoSocio.CuotaAldia);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void Modificar(Socio nuevoSocio)
        {
            string query = "Update Socios Set nombre =@nombre, apellido=@apellido, dni=@dni, fecha_nacimiento=@fecha_nacimiento, numero_socio=@numero_socio, cuota_al_dia = @cuota_al_dia Where id = @id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", nuevoSocio.Id);
                    comando.Parameters.AddWithValue("@nombre", nuevoSocio.Nombre);
                    comando.Parameters.AddWithValue("@apellido", nuevoSocio.Apellido);
                    comando.Parameters.AddWithValue("@dni", nuevoSocio.DNI);
                    comando.Parameters.AddWithValue("@fecha_nacimiento", nuevoSocio.FechaNac);
                    comando.Parameters.AddWithValue("@numero_socio", nuevoSocio.NroSocio);
                    comando.Parameters.AddWithValue("@cuota_al_dia", nuevoSocio.CuotaAldia);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void Eliminar(Socio socioAEliminar)
        {
            string query = "Delete From Socios Where id = @id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id",socioAEliminar.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public List<Socio> ListarSociosMayoresA(int edad)
        {
            List<Socio> resultado = new List<Socio>();
            foreach (var socio in listaSocios)
            {
                int edadSocio = CalcularEdad(socio.FechaNac);
                if (edadSocio > edad)
                {
                    resultado.Add(socio);
                }
            }
            return resultado;
        }
        public int CalcularEdad(DateTime fechaNacimiento)
        {
            var hoy = DateTime.Today;
            int edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
            return edad;
        }

    }
}
