using System;
namespace inl6._8
{
    class Program
    {
        static bool Primtal(int tal)
        {
            for (int i = 2; i < tal; i++)
            {
                if (tal % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static int Antalprim(int num)
        {
            int antal = 0;
            for (int i = 2; i <= num; i++)
            {
                if (Primtal(i))
                {
                    antal++;
                }
            }
            return antal;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv ett heltal");
            int tal = int.Parse(Console.ReadLine());
            Console.WriteLine($"Före talet {tal} finns {Antalprim(tal)} primtal");
        }
    }
}