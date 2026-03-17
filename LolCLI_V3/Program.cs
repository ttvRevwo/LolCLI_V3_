using LolCLI_V3.Models;
using System.Data;

namespace LolCLI_V3
{
    public class Program
    {
        public static List<Hos> hosok = new List<Hos>();
        static void Main(string[] args)
        {
            Beolvas();
            Feladat2();
            Feladat3();
            Feladat5();
        }

        private static void Feladat5()
        {
            Hos legnagyobb = hosok.Where(h => h.Category == "Tank").MaxBy(h => h.ArmorLevel(10));
            Console.WriteLine($"5. Feladat: 10. szinten a legnagyobb páncél értékkel rendelkező hős: {legnagyobb.Name}; Páncél={legnagyobb.Armor}");
        }

        private static void Feladat3()
        {
            Hos keresettHos = null;
            do
            {
                Console.WriteLine("3. Feladat: Kérem adja meg a hős nevét: ");
                string keresett = Console.ReadLine();
                keresettHos = hosok.FirstOrDefault(h => h.Name == keresett);
            } while (keresettHos == null);

            Console.WriteLine($"{keresettHos.Name} adatai: Mozgási sebesség:{keresettHos.Movespeed}; " +
                $"Páncél: {keresettHos.Armor}; Kategória: {keresettHos.Category}");
        }

        private static void Feladat2()
        {
            Console.WriteLine($"2. Feladat: Az állományban {hosok.Count} hős található");
        }

        public static void Beolvas()
        {
            StreamReader sr = new StreamReader("champions2017_V3.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                hosok.Add(new Hos(sr.ReadLine()));
            }
            sr.Close();
        }
    }
}
