using System;

public class Program
{
    public static void Main(string[] args)
    {
        double[,] matris = new double[,]
        {
            { 2, 3, 4}, 
            { 3, 4, 5 }  
        };
        double toplam = 0; 
        Console.WriteLine("Matris Elemanları:");

        // Satırlar arasında gezinme
        for (int i = 0; i < matris.GetLength(0); i++)
        {
            // Sütunlar arasında gezinme
            for (int j = 0; j < matris.GetLength(1); j++)
            {
                if (i == j)
                    matris[i, j] = -1;

                if (matris[i, j] % 2 == 0)
                    matris[i, j] = 0;

                toplam+= matris[i,j];
                Console.Write($"{matris[i, j],5}");
            }
            // Her satır bittiğinde yeni satıra geç
            Console.WriteLine();
        }
        Console.WriteLine($"Toplam: {toplam}");

        // Programın kapanmaması için tuşa basılmasını bekle
        Console.ReadKey();
    }
}
