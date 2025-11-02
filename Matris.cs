using System;

public class Program
{
    public static void Main(string[] args)
    {
        double[,] matris = new double[,]
        {
            { 1, 2, 3, 4 }, 
            { 5, 6, 7, 8 }  
        };

        Console.WriteLine("Matris Elemanları:");

        // Satırlar arasında gezinme
        for (int i = 0; i < matris.GetLength(0); i++)
        {
            // Sütunlar arasında gezinme
            for (int j = 0; j < matris.GetLength(1); j++)
            {
                // 3. Çıktı Biçimlendirme Düzeltmesi: Fazla "]" kaldırıldı
                // {matris[i, j],5} ifadesi, sayıyı 5 karakter genişliğinde hizalar
                Console.Write($"{matris[i, j],5}");
            }
            // Her satır bittiğinde yeni satıra geç
            Console.WriteLine();
        }

        // Programın kapanmaması için tuşa basılmasını bekle
        Console.ReadKey();
    }
}
