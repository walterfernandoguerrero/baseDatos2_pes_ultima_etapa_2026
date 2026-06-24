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
            SuperHeroeNegocio negocio = new SuperHeroeNegocio();
            // 1. Llamamos al método de la capa de negocio que nos devuelve la lista de objetos
            List<SuperHeroe> listaHeroes = negocio.ListarActivos();

            Console.WriteLine($"\n--- LISTADO DE {listaHeroes.Count} SÚPER HÉROES ACTIVOS ---");

            // 2. El ciclo foreach recorre la lista objeto por objeto
            foreach (SuperHeroe heroe in listaHeroes)
            {
                // ¡Acá es donde el ToString() que armamos antes hace toda la magia!
                // Se encarga solo de formatear los textos y controlar los valores NULL con los '??'
                Console.WriteLine(heroe.ToString());

                Console.WriteLine("----------------------------------------------------------------");
            }

        }
    }
}
