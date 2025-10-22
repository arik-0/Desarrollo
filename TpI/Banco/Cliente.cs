using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{
    public class Cliente
    {
        public string Dni { get; private set; }
        public string NombreApellido { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime FechaNacimiento { get; set; }

        public int Edad => DateTime.Now.Year - FechaNacimiento.Year -
                          (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear ? 1 : 0);

        public Cliente(string dni, string nombreApellido, string telefono, string email, DateTime fechaNacimiento)
        {
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI es obligatorio.");
            if (string.IsNullOrWhiteSpace(nombreApellido))
                throw new ArgumentException("El nombre y apellido es obligatorio.");
            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono es obligatorio.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio.");

            Dni = dni;
            NombreApellido = nombreApellido;
            Telefono = telefono;
            Email = email;
            FechaNacimiento = fechaNacimiento;
        }

        public override string ToString()
        {
            return $"[{Dni}] {NombreApellido} - Tel: {Telefono} - Email: {Email} - Edad: {Edad}";
        }
    }
}
