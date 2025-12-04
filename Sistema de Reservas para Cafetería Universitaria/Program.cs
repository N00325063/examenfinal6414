using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Reservas_para_Cafetería_Universitaria
{
    internal class Program
    {

        // Constantes
        const int TURNOS = 2;          // 0: mañana, 1: tarde
        const int MAX_RESERVAS = 20;   // máximo por turno
        const string TURNO_NOMBRES = "Mañana,Tarde";

        // Estructura para los combos
        struct Combo
        {
            public string Nombre;
            public double Precio;
        }

     
        static Combo[] combos = new Combo[3];
        static string[,] reservas = new string[TURNOS, MAX_RESERVAS]; 
        static int[] contadorReservas = new int[TURNOS]; 

        static void Main()
        {
            InicializarCombos();
            MostrarTitulo();

            while (true)
            {
                MostrarMenu();
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": MostrarCombos(); break;
                    case "2": RegistrarReserva(); break;
                    case "3": CancelarReserva(); break;
                    case "4": ListarReservasPorTurno(); break;
                    case "5": GenerarReportes(); break;
                    case "6": BuscarReservaPorNombre(); break;
                    case "7":
                        Console.WriteLine("¡Gracias por usar CaféReserva! ");
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
                Console.WriteLine();
            }
        }

        static void InicializarCombos()
        {
            combos[0] = new Combo { Nombre = "Café + Pan", Precio = 8.50 };
            combos[1] = new Combo { Nombre = "Jugo + Sándwich", Precio = 12.00 };
            combos[2] = new Combo { Nombre = "Té + Galletas", Precio = 7.00 };
        }

        static void MostrarTitulo()
        {
            Console.Clear();
            
            Console.WriteLine("         CaféReserva - U 2025              ");
            Console.WriteLine("  Sistema de Reservas para Cafetería U.      ");
            Console.WriteLine("\n");
        }

        static void MostrarMenu()
        {
            Console.WriteLine(" 1. Mostrar menú de combos ");
            Console.WriteLine(" 2. Registrar reserva");
            Console.WriteLine(" 3. Cancelar reserva");
            Console.WriteLine(" 4. Listar reservas por turno");
            Console.WriteLine(" 5. Reportes (ingresos)");
            Console.WriteLine(" 6. Buscar reserva por nombre");
            Console.WriteLine(" 7. Salir");
            Console.WriteLine(new string('─', 50));
        }

        static void MostrarCombos()
        {
            Console.WriteLine("\n MENÚ DE COMBOS:");
            for (int i = 0; i < combos.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {combos[i].Nombre} - S/ {combos[i].Precio:F2}");
            }
            Console.WriteLine();
        }

        static int SeleccionarTurno()
        {
            while (true)
            {
                Console.WriteLine(" Seleccione turno:");
                Console.WriteLine("  1. Mañana");
                Console.WriteLine("  2. Tarde");
                Console.Write("→ ");

                string input = Console.ReadLine();
                if (int.TryParse(input, out int t) && (t == 1 || t == 2))
                {
                    return t - 1;
                }

                Console.WriteLine(" Turno inválido. Por favor, ingrese 1 (Mañana) o 2 (Tarde).\n");
            }
        }

        static void RegistrarReserva()
        {
            Console.WriteLine("\n REGISTRAR RESERVA");
            int turno = SeleccionarTurno();
            if (turno == -1) return;

            if (contadorReservas[turno] >= MAX_RESERVAS)
            {
                Console.WriteLine($" Límite alcanzado (20 reservas) para el turno de {TURNO_NOMBRES.Split(',')[turno]}.");
                return;
            }

            Console.Write(" Ingrese su nombre: ");
            string nombre = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine(" Nombre inválido.");
                return;
            }

            MostrarCombos();
            Console.Write(" Seleccione número de combo (1-3): ");
            if (!int.TryParse(Console.ReadLine(), out int numCombo) || numCombo < 1 || numCombo > 3)
            {
                Console.WriteLine(" Combo inválido.");
                return;
            }

            int indice = contadorReservas[turno];
            reservas[turno, indice] = $"{nombre}|{numCombo - 1}";
            contadorReservas[turno]++;

            Console.WriteLine($"Reserva registrada exitosamente para {nombre} en turno de {TURNO_NOMBRES.Split(',')[turno]}.");
        }

        static void CancelarReserva()
        {
            Console.WriteLine("\nCANCELAR RESERVA");
            int turno = SeleccionarTurno();
            if (turno == -1) return;

            if (contadorReservas[turno] == 0)
            {
                Console.WriteLine($" No hay reservas en el turno de {TURNO_NOMBRES.Split(',')[turno]}.");
                return;
            }

            Console.Write(" Ingrese el nombre del estudiante: ");
            string nombreABuscar = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(nombreABuscar))
            {
                Console.WriteLine(" Nombre inválido.");
                return;
            }

            bool encontrada = false;
            for (int i = 0; i < contadorReservas[turno]; i++)
            {
                string registro = reservas[turno, i];
                string[] partes = registro.Split('|');
                if (partes[0].Equals(nombreABuscar, StringComparison.OrdinalIgnoreCase))
                {
                    // Eliminar desplazando
                    for (int j = i; j < contadorReservas[turno] - 1; j++)
                    {
                        reservas[turno, j] = reservas[turno, j + 1];
                    }
                    reservas[turno, contadorReservas[turno] - 1] = ""; // limpiar último
                    contadorReservas[turno]--;

                    Console.WriteLine($" Reserva de '{nombreABuscar}' cancelada del turno de {TURNO_NOMBRES.Split(',')[turno]}.");
                    encontrada = true;
                    break;
                }
            }

            if (!encontrada)
            {
                Console.WriteLine($" No se encontró ninguna reserva para '{nombreABuscar}' en ese turno.");
            }
        }

        static void ListarReservasPorTurno()
        {
            Console.WriteLine("\n LISTADO DE RESERVAS");
            int turno = SeleccionarTurno();
            if (turno == -1) return;

            string nombreTurno = TURNO_NOMBRES.Split(',')[turno];
            Console.WriteLine($"\nTurno: {nombreTurno}");
            if (contadorReservas[turno] == 0)
            {
                Console.WriteLine("   (Sin reservas)");
                return;
            }

            Console.WriteLine($"   Total: {contadorReservas[turno]} reserva(s)");
            Console.WriteLine("   # | Estudiante        | Combo");
            Console.WriteLine("   ──┼───────────────────┼──────────────────");

            for (int i = 0; i < contadorReservas[turno]; i++)
            {
                string registro = reservas[turno, i];
                string[] partes = registro.Split('|');
                string nombreEst = partes[0];
                int idxCombo = int.Parse(partes[1]);
                Console.WriteLine($"   {i + 1,2} | {nombreEst,-17} | {combos[idxCombo].Nombre}");
            }
        }

        static double CalcularIngresosPorTurno(int turno)
        {
            double total = 0;
            for (int i = 0; i < contadorReservas[turno]; i++)
            {
                string registro = reservas[turno, i];
                int idxCombo = int.Parse(registro.Split('|')[1]);
                total += combos[idxCombo].Precio;
            }
            return total;
        }

        static void GenerarReportes()
        {
            Console.WriteLine("\n REPORTE DE INGRESOS");
            double totalGeneral = 0;

            for (int t = 0; t < TURNOS; t++)
            {
                string nombreTurno = TURNO_NOMBRES.Split(',')[t];
                double ingresos = CalcularIngresosPorTurno(t);
                int reservasCount = contadorReservas[t];
                Console.WriteLine($"\n Turno {nombreTurno}:");
                Console.WriteLine($"   • Reservas: {reservasCount}");
                Console.WriteLine($"   • Ingresos: S/ {ingresos:F2}");
                totalGeneral += ingresos;
            }

            Console.WriteLine($"\n TOTAL GENERAL: S/ {totalGeneral:F2}");
        }

        static void BuscarReservaPorNombre()
        {
            Console.WriteLine("\n BUSCAR RESERVA POR NOMBRE");
            Console.Write(" Ingrese nombre del estudiante: ");
            string nombreABuscar = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(nombreABuscar))
            {
                Console.WriteLine(" Nombre inválido.");
                return;
            }

            bool encontrado = false;
            for (int t = 0; t < TURNOS; t++)
            {
                string nombreTurno = TURNO_NOMBRES.Split(',')[t];
                for (int i = 0; i < contadorReservas[t]; i++)
                {
                    string registro = reservas[t, i];
                    string[] partes = registro.Split('|');
                    if (partes[0].Equals(nombreABuscar, StringComparison.OrdinalIgnoreCase))
                    {
                        int idxCombo = int.Parse(partes[1]);
                        Console.WriteLine($"Encontrado en turno de {nombreTurno}:");
                        Console.WriteLine($"   Estudiante: {partes[0]}");
                        Console.WriteLine($"   Combo: {combos[idxCombo].Nombre} (S/ {combos[idxCombo].Precio:F2})");
                        encontrado = true;
                    }
                }
            }

            if (!encontrado)
            {
                Console.WriteLine($" No se encontraron reservas para '{nombreABuscar}'.");
            }
        }
    
    }
}
