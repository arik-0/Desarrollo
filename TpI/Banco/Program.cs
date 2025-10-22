using System.Globalization;

namespace Banco
{
    internal class Program
    {
            static Banco banco = new Banco();

            static void Main()
            {
                bool salir = false;
                while (!salir)
                {
                    Console.Clear();
                    Console.WriteLine("=== BANCOTRON 3000 - MENU PRINCIPAL ===");
                    Console.WriteLine("1) Gestionar Clientes");
                    Console.WriteLine("2) Gestionar Cuentas");
                    Console.WriteLine("3) Operaciones Bancarias");
                    Console.WriteLine("4) Listados");
                    Console.WriteLine("0) Salir");
                    Console.Write("Opción: ");
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1": MenuClientes(); break;
                        case "2": MenuCuentas(); break;
                        case "3": MenuOperaciones(); break;
                        case "4": MenuListados(); break;
                        case "0": salir = true; break;
                        default: Console.WriteLine("Opción inválida."); Console.ReadKey(); break;
                    }
                }
            }

            // gestion clientes
            static void MenuClientes()
            {
                bool volver = false;
                while (!volver)
                {
                    Console.Clear();
                    Console.WriteLine("=== GESTION DE CLIENTES ===");
                    Console.WriteLine("1) Agregar Cliente");
                    Console.WriteLine("2) Modificar Cliente");
                    Console.WriteLine("3) Eliminar Cliente");
                    Console.WriteLine("0) Volver");
                    Console.Write("Opción: ");
                    string opcion = Console.ReadLine();

                    try
                    {
                        switch (opcion)
                        {
                            case "1": AgregarCliente(); break;
                            case "2": ModificarCliente(); break;
                            case "3": EliminarCliente(); break;
                            case "0": volver = true; break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        Console.ReadKey();
                    }
                }
            }

            static void AgregarCliente()
            {
                Console.Write("DNI: ");
                string dni = Console.ReadLine();
                Console.Write("Nombre y Apellido: ");
                string nombre = Console.ReadLine();
                Console.Write("Teléfono: ");
                string tel = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Fecha de nacimiento (dd/MM/yyyy): ");
                DateTime fnac = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                var cliente = new Cliente(dni, nombre, tel, email, fnac);
                banco.AgregarCliente(cliente);
                Console.WriteLine("Cliente agregado correctamente.");
                Console.ReadKey();
            }

            static void ModificarCliente()
            {
                Console.Write("DNI del cliente a modificar: ");
                string dni = Console.ReadLine();
                Console.Write("Nuevo Nombre (enter para no cambiar): ");
                string nombre = Console.ReadLine();
                Console.Write("Nuevo Teléfono (enter para no cambiar): ");
                string tel = Console.ReadLine();
                Console.Write("Nuevo Email (enter para no cambiar): ");
                string email = Console.ReadLine();
                Console.Write("Nueva Fecha de nacimiento (dd/MM/yyyy): ");
                DateTime fnac = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                banco.ModificarCliente(dni, nombre, tel, email, fnac);
                Console.WriteLine("Cliente modificado correctamente.");
                Console.ReadKey();
            }

            static void EliminarCliente()
            {
                Console.Write("DNI del cliente a eliminar: ");
                string dni = Console.ReadLine();
                banco.EliminarCliente(dni);
                Console.WriteLine("Cliente eliminado correctamente.");
                Console.ReadKey();
            }

            //gestion cuentas
            static void MenuCuentas()
            {
                bool volver = false;
                while (!volver)
                {
                    Console.Clear();
                    Console.WriteLine("=== GESTION DE CUENTAS ===");
                    Console.WriteLine("1) Agregar Cuenta");
                    Console.WriteLine("2) Cambiar Titular");
                    Console.WriteLine("3) Eliminar Cuenta");
                    Console.WriteLine("0) Volver");
                    Console.Write("Opción: ");
                    string opcion = Console.ReadLine();

                    try
                    {
                        switch (opcion)
                        {
                            case "1": AgregarCuenta(); break;
                            case "2": CambiarTitular(); break;
                            case "3": EliminarCuenta(); break;
                            case "0": volver = true; break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        Console.ReadKey();
                    }
                }
            }

            static void AgregarCuenta()
            {
                Console.Write("DNI del titular: ");
                string dni = Console.ReadLine();
                var titular = banco.BuscarClientePorDni(dni);
                if (titular == null) throw new Exception("Cliente no encontrado.");

                Console.Write("Código de cuenta: ");
                string codigo = Console.ReadLine();
                Console.WriteLine("Tipo de cuenta: 1) Caja de Ahorro  2) Cuenta Corriente");
                string tipo = Console.ReadLine();

                Cuenta cuenta = null;
                if (tipo == "1")
                {
                    Console.Write("Límite de extracción: ");
                    decimal limite = decimal.Parse(Console.ReadLine());
                    cuenta = new CajaDeAhorros(codigo, titular, limite);
                }
                else if (tipo == "2")
                {
                    Console.Write("Descubierto máximo: ");
                    decimal descubierto = decimal.Parse(Console.ReadLine());
                    cuenta = new CuentaCorriente(codigo, titular, descubierto);
                }
                else
                {
                    throw new Exception("Tipo inválido.");
                }

                banco.AgregarCuenta(cuenta);
                Console.WriteLine("Cuenta creada correctamente.");
                Console.ReadKey();
            }

            static void CambiarTitular()
            {
                Console.Write("Código de cuenta: ");
                string codigo = Console.ReadLine();
                var cuenta = banco.BuscarCuentaPorCodigo(codigo);
                if (cuenta == null) throw new Exception("Cuenta no encontrada.");

                Console.Write("DNI del nuevo titular: ");
                string dniNuevo = Console.ReadLine();
                var clienteNuevo = banco.BuscarClientePorDni(dniNuevo);
                if (clienteNuevo == null) throw new Exception("Cliente no encontrado.");

                cuenta.CambiarTitular(clienteNuevo);
                Console.WriteLine("Titular cambiado correctamente.");
                Console.ReadKey();
            }

            static void EliminarCuenta()
            {
                Console.Write("Código de cuenta a eliminar: ");
                string codigo = Console.ReadLine();
                banco.EliminarCuenta(codigo);
                Console.WriteLine("Cuenta eliminada correctamente.");
                Console.ReadKey();
            }

            // operaciones
            static void MenuOperaciones()
            {
                Console.Clear();
                Console.WriteLine("=== OPERACIONES ===");
                Console.Write("Código de cuenta: ");
                string codigo = Console.ReadLine();
                var cuenta = banco.BuscarCuentaPorCodigo(codigo);
                if (cuenta == null) { Console.WriteLine("Cuenta no encontrada."); Console.ReadKey(); return; }

                Console.WriteLine("1) Depósito");
                Console.WriteLine("2) Extracción");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                try
                {
                    Console.Write("Monto: ");
                    decimal monto = decimal.Parse(Console.ReadLine());

                    if (opcion == "1") cuenta.Depositar(monto);
                    else if (opcion == "2") cuenta.Extraer(monto);
                    else throw new Exception("Opción inválida.");

                    Console.WriteLine("Operación realizada correctamente.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                Console.ReadKey();
            }

            // listados
            static void MenuListados()
            {
                Console.Clear();
                Console.WriteLine("=== LISTADOS ===");
                Console.WriteLine("1) Listar clientes");
                Console.WriteLine("2) Listar cuentas");
                Console.WriteLine("3) Buscar cliente por DNI");
                Console.WriteLine("4) Buscar cliente por nombre");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        foreach (var c in banco.ListarClientes()) Console.WriteLine(c);
                        break;
                    case "2":
                        foreach (var cta in banco.ListarCuentas()) Console.WriteLine(cta);
                        break;
                    case "3":
                        Console.Write("DNI: ");
                        var c1 = banco.BuscarClientePorDni(Console.ReadLine());
                        Console.WriteLine(c1.ToString() ?? "No encontrado.");
                        break;
                    case "4":
                        Console.Write("Nombre: ");
                        var lista = banco.BuscarClientePorNombre(Console.ReadLine());
                        foreach (var cli in lista) Console.WriteLine(cli);
                        break;
                }
                Console.ReadKey();
            }
        
    }
}
