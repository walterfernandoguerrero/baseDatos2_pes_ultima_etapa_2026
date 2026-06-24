using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _01_Entidades;
using _02_Negocio;

namespace _04_Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=======================================");
                Console.WriteLine("    SISTEMA DE GESTIÓN DE SÚPER HÉROES ");
                Console.WriteLine("=======================================");
                Console.ResetColor();
                Console.WriteLine("1. Listar Súper Héroes Activos");
                Console.WriteLine("2. Agregar Nuevo Súper Héroe");
                Console.WriteLine("3. Modificar Súper Héroe");
                Console.WriteLine("4. Eliminar Súper Héroe (Baja Lógica)");
                Console.WriteLine("5. Salir");
                Console.WriteLine("---------------------------------------");
                Console.Write("Seleccione una opción: ");

                // Validamos que no rompa si meten una letra
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        listar();
                        break;
                    case 2:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Presione cualquier tecla para salir...");
                        break;
                    case 3:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Presione cualquier tecla para salir...");
                        break;
                    case 4:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Presione cualquier tecla para salir...");
                        break;
                    case 5:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Presione cualquier tecla para salir...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n Opción inválida. Intente de nuevo.");
                        Console.ResetColor();
                        Console.ReadKey();
                        // PresioneParaContinuar();
                        break;
                }

            } while (opcion != 5);


        }
        static void listar()
        {
            Console.Clear();
            try
            {
                SuperHeroeNegocio negocio = new SuperHeroeNegocio();
                // 1. Llamamos al método de la capa de negocio que nos devuelve la lista de objetos
                List<SuperHeroe> listaHeroes = negocio.ListarActivos();

                Console.WriteLine($"\n--- LISTADO DE {listaHeroes.Count} SÚPER HÉROES ACTIVOS ---");
                Console.WriteLine($"\n ");

                // 2. El ciclo foreach recorre la lista objeto por objeto
                foreach (SuperHeroe heroe in listaHeroes)
                {
                    // Se encarga solo de formatear los textos y controlar los valores NULL con los '??'
                    Console.WriteLine($"ID: {heroe.Id}, NOMBRE: {heroe.Nombre}, PELEAS GANADAS:{heroe.PeleasGanadas}");

                    Console.WriteLine(".............................................................");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errro de funcionamiento: {ex.ToString()}");
                
            }
            
            Console.ReadKey();
        }
        
    }
}
