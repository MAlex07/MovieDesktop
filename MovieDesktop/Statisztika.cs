using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    internal class Statisztika
    {
        private static List<Movie> movies = new List<Movie>();

        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();

            }
            catch(Exception ex)
            {
                Console.WriteLine("Nem sikerült kapcsolódni az adatbázishoz!!");
                Console.WriteLine(ex.Message);

                Environment.Exit(1);
            }

            AtlagErtkeles();
            LegmagasabbErtekeles();
            Filmek2000Utan();
            KeresesMufajSzerint();
        }


        private static void AtlagErtkeles()
        {
            double atlag = movies.Average(m => m.Rating);
            Console.WriteLine($"A filmek átlagos értékelése: {atlag:F2}");
        }


        private static void LegmagasabbErtekeles()
        {
            Movie film = movies.OrderByDescending(m => m.Rating).First();

            Console.WriteLine("A legmagasabb értékelésű film:");
            Console.WriteLine($"Cím: {film.Title}");
            Console.WriteLine($"Megjelenés éve: {film.Year}");
            Console.WriteLine($"Értékelése: {film.Rating}");
        }

        private static void Filmek2000Utan()
        {
            int db = movies.Count(m => m.Year > 2000);
            Console.WriteLine($"2000 után megjelent filmek száma: {db}");
        }

        private static void KeresesMufajSzerint()
        {
            Console.WriteLine("Add meg a keresett műfajt: ");
            string mufaj = Console.ReadLine();

            var talalatok = movies.Where(m => m.Genre == mufaj).OrderByDescending(m => m.Year).ToList();

            if(talalatok.Count == 0)
            {
                Console.WriteLine("Nincs találat a megadott műfajra.");
            }
            else
            {
                foreach (var film in talalatok)
                {
                    Console.WriteLine($"Cím: {film.Title}, Megjelenés éve: {film.Year}, Értékelés: {film.Rating}");
                }
            }
        }
    }


}
