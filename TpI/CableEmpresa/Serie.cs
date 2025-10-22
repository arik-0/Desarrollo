using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class Serie
    {
        public string Nombre { get; set; }
        public int Temporadas { get; set; }
        public List<Episodio> Episodios { get; set; } = new List<Episodio>();
        public double Ranking { get; set; }
        public GeneroEnum Genero { get; set; }
        public string Director { get; set; }

        public Serie(string nombre, int temporadas, double ranking, GeneroEnum genero, string director)
        {
            Nombre = nombre;
            Temporadas = temporadas;
            Ranking = ranking;
            Genero = genero;
            Director = director;
        }

        public void AgregarEpisodio(Episodio e) => Episodios.Add(e);

        public override string ToString() => $"{Nombre} - {Temporadas} temporadas - Ranking: {Ranking} - {Genero} - Director: {Director}";
    }

}
