using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // Apartado 2.1 a) Crear lista y añadir películas
        List<Pelicula> peliculas = new List<Pelicula>();

        peliculas.Add(new Pelicula("Interstellar", "Christopher Nolan", 2014, true));
        peliculas.Add(new Pelicula("El Padrino", "Francis Ford Coppola", 1972, false));
        peliculas.Add(new Pelicula("Origen", "Christopher Nolan", 2010, true));

        // Apartado 2.1 b) Mostrar todas
        Console.WriteLine("Todas las películas:");
        foreach (Pelicula p in peliculas)
        {
            Console.WriteLine(p.ToString());
        }

        // Apartado 2.1 c) Solo directores con "Nolan"
        Console.WriteLine("\nPelículas de Nolan:");
        foreach (Pelicula p in peliculas)
        {
            if (p.Director.Contains("Nolan"))
            {
                Console.WriteLine(p.ToString());
            }
        }

        // Apartado 2.2 Fecha actual
        Console.WriteLine("\nFecha actual: " + DateTime.Now.ToShortDateString());

        // Apartado 2.3 Guardar fichero
        GuardarPeliculas(peliculas, "peliculas.txt");

        Console.WriteLine("\nPelículas guardadas correctamente.");
    }

    static void GuardarPeliculas(List<Pelicula> lista, string ruta)
    {
        StreamWriter sw = new StreamWriter(ruta);

        foreach (Pelicula p in lista)
        {
            sw.WriteLine(
                p.Titulo + ";" +
                p.Director + ";" +
                p.Anyo + ";" +
                p.Disponible
            );
        }

        sw.Close();
    }
}