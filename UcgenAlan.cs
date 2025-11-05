using System;
namespace Metodlar
{
    internal class Program
    {
        static double birincisayi;
        static double ikincisayi;
        static void Main(string[] args)
        {
            Taban();
            Yukseklik();
            AlanHesap();
        }
        static void Taban()
        {
            Console.WriteLine($"Taban Uzunluğunu Girin: ");
            birincisayi = Convert.ToDouble(Console.ReadLine());
        }
        static void Yukseklik()
        {
            Console.WriteLine($"Yüksekliği Girin ");
            ikincisayi = Convert.ToDouble(Console.ReadLine());
        }
        static void AlanHesap()
        {
            Console.WriteLine($"Alan: {birincisayi*ikincisayi/2}");
        }
    
    }

}
