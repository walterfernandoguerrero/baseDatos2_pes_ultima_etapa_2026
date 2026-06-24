using System;
using System.Collections.Generic;
using System.Text;

namespace _01_Entidades
{
    public class SuperHeroe
    {
        
        // PROPIEDADES (Mapeo de la BD)
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int? EditorialId { get; set; }
        public int? Fuerza { get; set; }
        public int? Velocidad { get; set; }
        public decimal? Altura { get; set; }
        public int? Peso { get; set; }
        public int? PeleasGanadas { get; set; }
        public string UrlImagen { get; set; }
        public bool? Activo { get; set; }

        
        // CONSTRUCTOR VACÍO
        
        public SuperHeroe()
        {
            // Se deja vacío para permitir la instanciación libre
        }

        
        // CONSTRUCTOR COMPLETO (Con todos los parámetros)
        
        public SuperHeroe(int id, string nombre, int? editorialId, int? fuerza, int? velocidad,
                          decimal? altura, int? peso, int? peleasGanadas, string urlImagen, bool? activo)
        {
            Id = id;
            Nombre = nombre;
            EditorialId = editorialId;
            Fuerza = fuerza;
            Velocidad = velocidad;
            Altura = altura;
            Peso = peso;
            PeleasGanadas = peleasGanadas;
            UrlImagen = urlImagen;
            Activo = activo;
        }

        
        // MÉTODO TOSTRING OVERRIDE (Para depuración)
        
        public override string ToString()
        {
            // Usamos interpolación de cadenas ($) para que quede súper legible en el pizarrón
            return $"[ID: {Id}] {Nombre} | Editorial: {EditorialId ?? 0} | " +
                   $"Fuerza: {Fuerza ?? 0} | Velocidad: {Velocidad ?? 0} | " +
                   $"Altura: {Altura?.ToString() ?? "N/A"} m | Peso: {Peso ?? 0} kg | " +
                   $"Peleas Ganadas: {PeleasGanadas ?? 0} | Activo: {((Activo ?? false) ? "Sí" : "No")}";
        }
    }
}
