using Ejercicio_2;

namespace Tp1
{
    internal class Program
    {

        static RepoClientes repoClientes = new RepoClientes();
        static RepoPaquetes repoPaquetes = new RepoPaquetes();

        static void Main()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=========== Bienvenido al Cablevisioninador =========== \n Seleccione la operacion deseada:");
                Console.WriteLine("1. Agregar Cliente");
                Console.WriteLine("2. Contratar Paquete");
                Console.WriteLine("3. Mostrar Clientes");
                Console.WriteLine("4. Agregar Paquete");
                Console.WriteLine("5. Agregar Canal a Paquete");
                Console.WriteLine("6. Agregar Serie a Canal");
                Console.WriteLine("7. Agregar Episodio a Serie");
                Console.WriteLine("8. Mostrar Paquetes y Series");
                Console.WriteLine("9. Total Recaudado");
                Console.WriteLine("10. Paquete Más Vendido");
                Console.WriteLine("11. Series con Ranking > 3.5");
                Console.WriteLine("12. Salir");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1": AgregarCliente(); break;
                    case "2": ContratarPaquete(); break;
                    case "3": MostrarClientes(); break;
                    case "4": AgregarPaquete(); break;
                    case "5": AgregarCanal(); break;
                    case "6": AgregarSerie(); break;
                    case "7": AgregarEpisodio(); break;
                    case "8": MostrarPaquetes(); break;
                    case "9": TotalRecaudado(); break;
                    case "10": PaqueteMasVendido(); break;
                    case "11": SeriesRanking(); break;
                    case "12": salir = true; break;
                }
                if (!salir) { Console.WriteLine("Presione Enter..."); Console.ReadLine(); }
            }
        }
        static void AgregarCliente()
        {
            Console.Write("Código: "); int codigo = int.Parse(Console.ReadLine());
            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Apellido: "); string apellido = Console.ReadLine();
            Console.Write("DNI: "); string dni = Console.ReadLine();

            DateTime fechaNacimiento;
            while (true)
            {
                Console.Write("Fecha Nacimiento (ddMMyy): ");
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "ddMMyy", null, System.Globalization.DateTimeStyles.None, out fechaNacimiento))
                    break;
                else
                    Console.WriteLine("Formato incorrecto. Intente nuevamente.");
            }

            repoClientes.Agregar(new Cliente(codigo, nombre, apellido, dni, fechaNacimiento));
            Console.WriteLine("Cliente agregado correctamente.");
        }

        static void ContratarPaquete()
        {
            MostrarClientes();
            Console.Write("Código del cliente: "); int cod = int.Parse(Console.ReadLine());
            Cliente c = repoClientes.ObtenerPorCodigo(cod);
            if (c != null)
            {
                var paquetes = repoPaquetes.Listar();
                for (int i = 0; i < paquetes.Count; i++) Console.WriteLine($"{i + 1}. {paquetes[i].Nombre} - {paquetes[i].CalcularPrecio():C}");
                Console.Write("Seleccionar paquete: "); int op = int.Parse(Console.ReadLine());
                if (op >= 1 && op <= paquetes.Count) c.PaqueteContratado = paquetes[op - 1];
            }
        }

        static void MostrarClientes() { foreach (var c in repoClientes.Listar()) Console.WriteLine(c); }
        static void AgregarPaquete()
        {
            Console.Write("Nombre del paquete: ");
            string nombre = Console.ReadLine();
            Console.Write("Precio base: ");
            decimal precio = decimal.Parse(Console.ReadLine());
            Console.Write("Tipo (1-Premium, 2-Silver): ");
            string tipo = Console.ReadLine();
            if (tipo == "1") repoPaquetes.Agregar(new Premium(nombre, precio));
            else if (tipo == "2") repoPaquetes.Agregar(new Silver(nombre, precio));
            Console.WriteLine("Paquete agregado correctamente.");
        }

        static void AgregarCanal()
        {
            var paquetes = repoPaquetes.Listar();
            for (int i = 0; i < paquetes.Count; i++) Console.WriteLine($"{i + 1}. {paquetes[i].Nombre}");
            Console.Write("Seleccionar paquete: ");
            int p = int.Parse(Console.ReadLine()) - 1;
            if (p >= 0 && p < paquetes.Count)
            {
                Console.Write("Nombre del canal: ");
                string nombre = Console.ReadLine();
                paquetes[p].AgregarCanal(new Canal(nombre));
                Console.WriteLine("Canal agregado correctamente.");
            }
        }

        static void AgregarSerie()
        {
            var paquetes = repoPaquetes.Listar();
            for (int i = 0; i < paquetes.Count; i++) Console.WriteLine($"{i + 1}. {paquetes[i].Nombre}");
            Console.Write("Seleccionar paquete: ");
            int p = int.Parse(Console.ReadLine()) - 1;
            if (p >= 0 && p < paquetes.Count)
            {
                var pkg = paquetes[p];
                for (int i = 0; i < pkg.Canales.Count; i++) Console.WriteLine($"{i + 1}. {pkg.Canales[i].Nombre}");
                Console.Write("Seleccionar canal: ");
                int c = int.Parse(Console.ReadLine()) - 1;
                if (c >= 0 && c < pkg.Canales.Count)
                {
                    Console.Write("Nombre Serie: "); string nombre = Console.ReadLine();
                    Console.Write("Temporadas: "); int temp = int.Parse(Console.ReadLine());
                    Console.Write("Ranking: "); double rank = double.Parse(Console.ReadLine());
                    Console.Write("Género (0-Accion,1-Drama,2-Comedia,3-Terror,4-Documental): "); int g = int.Parse(Console.ReadLine());
                    Console.Write("Director: "); string dir = Console.ReadLine();
                    pkg.Canales[c].AgregarSerie(new Serie(nombre, temp, rank, (GeneroEnum)g, dir));
                    Console.WriteLine("Serie agregada correctamente.");
                }
            }
        }

        static void AgregarEpisodio()
        {
            var paquetes = repoPaquetes.Listar();
            for (int pi = 0; pi < paquetes.Count; pi++)
            {
                Console.WriteLine($"{pi + 1}. {paquetes[pi].Nombre}");
                for (int ci = 0; ci < paquetes[pi].Canales.Count; ci++)
                {
                    Console.WriteLine($"  {ci + 1}. {paquetes[pi].Canales[ci].Nombre}");
                    for (int si = 0; si < paquetes[pi].Canales[ci].Series.Count; si++)
                        Console.WriteLine($"    {si + 1}. {paquetes[pi].Canales[ci].Series[si].Nombre}");
                }
            }

            Console.Write("Seleccionar paquete: "); int p = int.Parse(Console.ReadLine()) - 1;
            Console.Write("Seleccionar canal: "); int c = int.Parse(Console.ReadLine()) - 1;
            Console.Write("Seleccionar serie: "); int s = int.Parse(Console.ReadLine()) - 1;

            if (p >= 0 && p < paquetes.Count && c >= 0 && c < paquetes[p].Canales.Count && s >= 0 && s < paquetes[p].Canales[c].Series.Count)
            {
                var serie = paquetes[p].Canales[c].Series[s];
                Console.Write("Nombre Episodio: "); string nombre = Console.ReadLine();
                Console.Write("Duración: "); int dur = int.Parse(Console.ReadLine());
                serie.AgregarEpisodio(new Episodio(nombre, dur));
                Console.WriteLine("Episodio agregado correctamente.");
            }
        }

        static void MostrarPaquetes()
        {
            var paquetes = repoPaquetes.Listar();
            foreach (var p in paquetes)
            {
                Console.WriteLine(p);
                foreach (var canal in p.Canales)
                {
                    Console.WriteLine($"  {canal}");
                    foreach (var serie in canal.Series)
                    {
                        Console.WriteLine($"    {serie}");
                        foreach (var epi in serie.Episodios)
                            Console.WriteLine($"      {epi}");
                    }
                }
            }
        }

        static void TotalRecaudado()
        {
            var total = repoClientes.Listar().Sum(c => c.PaqueteContratado?.CalcularPrecio() ?? 0);
            Console.WriteLine($"Total recaudado: {total:C}");
        }

        static void PaqueteMasVendido()
        {
            var paqueteMasVendido = repoClientes.Listar()
                .Where(c => c.PaqueteContratado != null)
                .GroupBy(c => c.PaqueteContratado)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key;

            if (paqueteMasVendido != null)
                Console.WriteLine($"Paquete más vendido: {paqueteMasVendido.Nombre}");
            else
                Console.WriteLine("No hay paquetes contratados.");
        }

        static void SeriesRanking()
        {
            var series = repoPaquetes.Listar()
                .SelectMany(p => p.Canales)
                .SelectMany(c => c.Series)
                .Where(s => s.Ranking > 3.5);

            foreach (var s in series)
                Console.WriteLine(s);
        }

    }
}
