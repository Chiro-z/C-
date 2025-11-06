using System;
using System.Collections.Generic;

internal class Program
{
    public static void Main()
    {
        Dictionary<string, string> ogrenciler = new Dictionary<string, string>();
        Dictionary<string, int> notlar = new Dictionary<string, int>();

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("\n--- MENÜ ---");
            Console.WriteLine("1- Öğrenci Ekle");
            Console.WriteLine("2- Not Ekle");
            Console.WriteLine("3- Listele");
            Console.WriteLine("4- Ortalama Hesapla");
            Console.WriteLine("5- Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1": // Öğrenci Ekle
                    Console.Write("Öğrenci numarası: ");
                    string numara = Console.ReadLine();

                    if (ogrenciler.ContainsKey(numara))
                    {
                        Console.WriteLine("Hata: Bu numara zaten kayıtlı!");
                    }
                    else
                    {
                        Console.Write("Öğrenci adı: ");
                        string ad = Console.ReadLine();
                        ogrenciler.Add(numara, ad);
                        Console.WriteLine($"Öğrenci eklendi: {numara} - {ad}");
                    }
                    break;

                case "2": // Not Ekle
                    Console.Write("Öğrenci numarası: ");
                    string numaraNot = Console.ReadLine();

                    if (!ogrenciler.ContainsKey(numaraNot))
                    {
                        Console.WriteLine("Hata: Bu numara kayıtlı değil!");
                    }
                    else
                    {
                        Console.Write("Not girin: ");
                        string notInput = Console.ReadLine();

                        if (int.TryParse(notInput, out int not))
                        {
                            notlar[numaraNot] = not; // varsa günceller
                            Console.WriteLine($"Not kaydedildi: {numaraNot} -> {not}");
                        }
                        else
                        {
                            Console.WriteLine("Hata: Lütfen sayısal bir not giriniz!");
                        }
                    }
                    break;

                case "3": // Listele
                    Console.WriteLine("\n--- Öğrenciler ---");
                    foreach (var ogr in ogrenciler)
                    {
                        string notBilgi = notlar.ContainsKey(ogr.Key) ? notlar[ogr.Key].ToString() : "Not girilmemiş";
                        Console.WriteLine($"{ogr.Key} - {ogr.Value}: {notBilgi}");
                    }
                    break;

                case "4": // Ortalama Hesapla
                    if (notlar.Count == 0)
                    {
                        Console.WriteLine("Henüz not girilmedi!");
                    }
                    else
                    {
                        double toplam = 0;
                        foreach (var n in notlar.Values)
                            toplam += n;
                        double ortalama = toplam / notlar.Count;
                        Console.WriteLine($"Sınıf ortalaması ({notlar.Count} öğrenci): {ortalama:F2}");
                    }
                    break;

                case "5": // Çıkış
                    devam = false;
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }
    }
}
