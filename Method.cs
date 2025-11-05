using System;
namespace Metodlar
{
    internal class Program
    {
        static double birincisayi;
        static double ikincisayi;
        static void Main(string[] args)
        {
            BirinciSayi();
            Ikincisayi();
            EkranaYaz();
        }
        static void BirinciSayi()
        {
            Console.WriteLine($"Birinci Sayiyi Giriniz: ");
            birincisayi = Convert.ToDouble(Console.ReadLine());
        }
        static void Ikincisayi()
        {
            Console.WriteLine($"İkinci Sayiyi Giriniz: ");
            ikincisayi = Convert.ToDouble(Console.ReadLine());
        }
        static void EkranaYaz()
        {
            Console.WriteLine($"Toplam: {birincisayi+ikincisayi}");
        }
    
    }

}
