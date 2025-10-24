using System;
using System.Linq;

namespace Estacionamiento_control
{

    public enum TipoVehiculo
    {
        Carro = 1,
        Camion = 3,
        Trailer = 5
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            PisosDeEstacionamiento pisosDeEstacionamiento = new PisosDeEstacionamiento();

            while (true)
            {
                Console.WriteLine("======================================================================");
                Console.WriteLine("Bienvenido a Estacionamiento X");
                Console.WriteLine("=======================================================================");
                Console.WriteLine("En qué piso quieres gestionar?");
                Console.WriteLine("1 - Piso 1");
                Console.WriteLine("2 - Piso 2");
                Console.WriteLine("3 - Piso 3");
                Console.WriteLine("4 - Salir");
                Console.Write("Selecciona una opción: ");

                string input = Console.ReadLine();
                Console.WriteLine("=======================================================================");

                if (!int.TryParse(input, out int piso))
                {
                    Console.WriteLine("Entrada no válida. Intenta de nuevo.");
                    continue;
                }

                if (piso == 4)
                {
                    Console.WriteLine("Saliendo...");
                    break;
                }

  
                pisosDeEstacionamiento.SeleccionarPiso(piso);
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }

    class PisosDeEstacionamiento
    {
    
        private const int TotalEspaciosPorPiso = 10;


        private int[] _piso1Espacios = new int[TotalEspaciosPorPiso];
        private int[] _piso2Espacios = new int[TotalEspaciosPorPiso];
        private int[] _piso3Espacios = new int[TotalEspaciosPorPiso];


        private int _nextVehicleId = 1;

        public void SeleccionarPiso(int piso)
        {
            int[] espacios;
            switch (piso)
            {
                case 1:
                    espacios = _piso1Espacios;
                    break;
                case 2:
                    espacios = _piso2Espacios;
                    break;
                case 3:
                    espacios = _piso3Espacios;
                    break;
                default:
                    Console.WriteLine("Opción de piso no válida.");
                    return;
            }

            GestionarPiso(espacios, piso);
        }

        private void GestionarPiso(int[] espacios, int numeroPiso)
        {
            while (true)
            {
                Console.WriteLine($"\n--- Gestión del Piso {numeroPiso} ---");
                ConsultarEspacios(espacios, numeroPiso);
                Console.WriteLine("1 - Parquear un vehículo");
                Console.WriteLine("2 - Desparquear un vehículo");
                Console.WriteLine("3 - Volver al menú principal");
                Console.Write("Selecciona una acción: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int accion))
                {
                    Console.WriteLine("Entrada no válida. Intenta de nuevo.");
                    continue;
                }

                switch (accion)
                {
                    case 1:
                        ParquearVehiculo(espacios, numeroPiso);
                        break;
                    case 2:
                        DesparquearVehiculo(espacios, numeroPiso);
                        break;
                    case 3:
                        return; 
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        private void ConsultarEspacios(int[] espacios, int numeroPiso)
        {
            Console.WriteLine($"\nMapa de espacios en el piso {numeroPiso} (Total: {TotalEspaciosPorPiso}):");
            int espaciosLibres = 0;

            espaciosLibres = espacios.Count(e => e == 0);

            Console.Write("|");
            for (int i = 0; i < espacios.Length; i++)
            {
                string estado;
                if (espacios[i] == 0)
                {
                    estado = "L"; 
                }
                else
                {

                    estado = espacios[i].ToString();
                }
                Console.Write($" {estado} |");
            }
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine($"Total de espacios unitarios libres: {espaciosLibres}");

            if (espaciosLibres == 0)
            {
                Console.WriteLine("El piso está completamente lleno.");
            }
        }

        private void ParquearVehiculo(int[] espacios, int numeroPiso)
        {
            Console.WriteLine("\n--- Seleccionar Tipo de Vehículo ---");
            Console.WriteLine($"1 - Carro ({(int)TipoVehiculo.Carro} espacio)");
            Console.WriteLine($"2 - Camión ({(int)TipoVehiculo.Camion} espacios)");
            Console.WriteLine($"3 - Tráiler ({(int)TipoVehiculo.Trailer} espacios)");
            Console.Write("Selecciona el tipo (1-3): ");

            if (!int.TryParse(Console.ReadLine(), out int tipoVehiculoIndex) || tipoVehiculoIndex < 1 || tipoVehiculoIndex > 3)
            {
                Console.WriteLine("Selección de vehículo no válida.");
                return;
            }

            TipoVehiculo tipoVehiculo;
            switch (tipoVehiculoIndex)
            {
                case 1: tipoVehiculo = TipoVehiculo.Carro; break;
                case 2: tipoVehiculo = TipoVehiculo.Camion; break;
                case 3: tipoVehiculo = TipoVehiculo.Trailer; break;
                default: return; 
            }

            int requiredSpaces = (int)tipoVehiculo;
            int startIndex = BuscarBloqueContiguo(espacios, requiredSpaces);

            if (startIndex != -1)
            {

                int vehicleId = _nextVehicleId++;

                for (int i = 0; i < requiredSpaces; i++)
                {

                    espacios[startIndex + i] = vehicleId;
                }

                Console.WriteLine("=======================================================================");
                Console.WriteLine($"¡ÉXITO! Vehículo {tipoVehiculo} ({requiredSpaces} espacios) parqueado.");
                Console.WriteLine($"Ocupa los espacios {startIndex + 1} hasta {startIndex + requiredSpaces}. ID de vehículo: {vehicleId}");
                Console.WriteLine("=======================================================================");
            }
            else
            {
                Console.WriteLine($"No se encontró un bloque contiguo de {requiredSpaces} espacios libres para un {tipoVehiculo}.");
            }
        }

        private int BuscarBloqueContiguo(int[] espacios, int requiredSpaces)
        {
            if (requiredSpaces > espacios.Length) return -1;

            for (int i = 0; i <= espacios.Length - requiredSpaces; i++)
            {
                bool isFree = true;
                for (int j = 0; j < requiredSpaces; j++)
                {

                    if (espacios[i + j] != 0)
                    {
                        isFree = false;

                        i = i + j;
                        break;
                    }
                }

                if (isFree)
                {
                    return i; 
                }
            }
            return -1; 
        }

        private void DesparquearVehiculo(int[] espacios, int numeroPiso)
        {
            Console.Write($"\nIngresa el ID del vehículo a desparquear: ");
            if (!int.TryParse(Console.ReadLine(), out int vehicleIdToUnpark) || vehicleIdToUnpark <= 0)
            {
                Console.WriteLine("ID de vehículo no válido.");
                return;
            }

            int spacesFreed = 0;
            for (int i = 0; i < espacios.Length; i++)
            {
                if (espacios[i] == vehicleIdToUnpark)
                {
                    espacios[i] = 0; 
                    spacesFreed++;
                }
            }

            if (spacesFreed > 0)
            {
                Console.WriteLine($"=======================================================================");
                Console.WriteLine($"¡Desparqueo exitoso! ID {vehicleIdToUnpark} liberó {spacesFreed} espacios.");
                Console.WriteLine($"=======================================================================");
            }
            else
            {
                Console.WriteLine($"Error: No se encontró ningún vehículo con el ID {vehicleIdToUnpark} en el piso {numeroPiso}.");
            }
        }
    }
}