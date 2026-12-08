using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDekstop
{
    internal class Statisztika
    {
        private static List<Movie>movies= new List<Movie>();

        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();
            }
            catch(Exception ex)
            {
                Console.WriteLine("Nem sikerült kapcsolódni az adatbáztishoz");
                Console.WriteLine(ex.Message);

                Environment.Exit(1);
            }

            //FÜGGVÉNYEK MEGHÍVÁSA
            AtlagErtekeles();
            Console.WriteLine();
            LegmagasabbErtekeles();
            Console.WriteLine();
            FilmekSzama2000Utan();
            KeresesMufajAlapjan();
        }

        private static void AtlagErtekeles()
        {
            double atlag = movies.Average(m => m.Rating);
            Console.WriteLine($"A filmek átlagos értékelése: {atlag:F2}");
        }

        private static void LegmagasabbErtekeles()
        {
            Movie film = movies.OrderByDescending(m => m.Rating).First();
            Console.WriteLine($"Legmagasabb értékelés: ");
            Console.WriteLine($"Cím: {film.Title}");
            Console.WriteLine($"Megjelenés éve: {film.Year}");
            Console.WriteLine($"Értékelése: {film.Rating}");
        }

        public static void FilmekSzama2000Utan()
        {
            int db = movies.Count(m=>m.Year > 2000);
            Console.WriteLine($"2000 UTÁNI FILMEK SZÁMA: {db}");
        }

        private static void KeresesMufajAlapjan()
        {
            Console.Write("Add meg a keresett műfajt:");
            string mufaj = Console.ReadLine();

            var talalhato = movies.Where(m=>m.Genre == mufaj).OrderByDescending(m => m.Year).ToList();

            if(talalhato.Count > 0)
            {
                Console.WriteLine("Nincs ilyen műfajú film");
            }
            else
            {
                foreach(var film in talalhato)
                {
                    Console.WriteLine($"{film.Title} - {film.Year} - {film.Rating}");
                }
            }
        }
    }
}
