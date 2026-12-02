//string[] sehirler = {"İstanbul", "Ankara", "İzmir"};
//int[] plakalar = {34, 6, 35};
//sehirler.SetValue("Bursa", 1); // sehirler dizisinin 1. indeksine "Bursa" değerini atar
//string sehir = (string)sehirler.GetValue(1); // sehir değişkenine sehirler dizisinin 1. indeksindeki değeri atar
//Console.WriteLine(sehir); // "Bursa" yazdırır
//int sehirsayisi = sehirler.Length; // sehirler dizisinin uzunluğunu alır
//int sehirindeksi = Array.IndexOf(sehirler, "İzmir"); // sehirler dizisinde "İzmir" değerinin indeksini alır
//Array.Sort(sehirler); // sehirler dizisini alfabetik olarak sıralar
//Array.Sort(plakalar); // plakalar dizisini küçükten büyüğe sıralar
//Console.WriteLine(sehirler.GetValue(1));
//Console.WriteLine(sehirler.GetValue(2));
//Console.WriteLine(plakalar.GetValue(1));
//Console.WriteLine(plakalar.GetValue(2));
//Array.Reverse(sehirler); // sehirler dizisini tersine çevirir
//Console.WriteLine(sehirler.GetValue(0));
//Array.Clear(plakalar); // plakalar dizisini sıfırlar
//Console.WriteLine(plakalar.GetValue(0));


//string[] sehirler = { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya" };
//foreach(string sehir in sehirler)
//{
//    Console.WriteLine(sehir);
//}// sehirler dizisinin tüm elemanlarını ekrana yazdırır bir nevi döngüdür. Eğer sehirler[0..3] şeklinde yazarsak 0. indexten 3. indexe kadar olan elemanları ekrana yazdırır.

//string[] ogrenciler = new string[3];
//int[] notlar = new int[3];
//Console.Write("Lütfen 1. öğrencinin adını giriniz: ");
//ogrenciler[0] = Console.ReadLine() ?? "";

//Console.Write("Lütfen 1. öğrencinin notunu giriniz: ");
//notlar[0] = Convert.ToInt32(Console.ReadLine() ?? "0");

//Console.Write("Lütfen 2. öğrencinin adını giriniz: ");
//ogrenciler[1] = Console.ReadLine() ?? "";

//Console.Write("Lütfen 2. öğrencinin notunu giriniz: ");
//notlar[1] =Convert.ToInt32(Console.ReadLine() ?? "0");

//Console.Write("Lütfen 3. öğrencinin adını giriniz: ");
//ogrenciler[2] = Console.ReadLine() ?? "";

//Console.Write("Lütfen 3. öğrencinin notunu giriniz: ");
//notlar[2] = Convert.ToInt32(Console.ReadLine() ?? "0");

//foreach(var ogrenci in ogrenciler)
//{
//    Console.WriteLine(ogrenci);
//}

//foreach(var not in notlar)
//{
//    Console.WriteLine(not);
//}
//Console.WriteLine("öğrenciler dizisinin eleman sayısı: " + ogrenciler.Length);
//Console.WriteLine(ogrenciler[0] + " adlı öğrencinin notu: " + notlar[0] + "\n" + ogrenciler[1] + "adlı öğrencinin notu: " + notlar[1]);
//int ortalama = (notlar[0] + notlar[1] + notlar[2]) / 3;
//Console.WriteLine("Öğrencilerin not ortalaması: " + ortalama);



//string[]ogrenciler = {"Veysel","Can","Berdan"};
//int [,] notlar = new int[3,3];
////veyselin notları 
//notlar[0,0] = 100;
//notlar[0,1] = 90;
//notlar[0,2] = 95;

////canın notları
//notlar[1,0] = 80;
//notlar[1,1] = 70;
//notlar[1,2] = 75;

////berdanın notları
//notlar[2,0] = 90;
//notlar[2,1] = 85;
//notlar[2,2] = 80;

//var ortalama_1 = (notlar[0,0] + notlar[0,1] + notlar[0,2]) / 3;
//var ortalama_2 = (notlar[1,0] + notlar[1,1] + notlar[1,2]) / 3;
//var ortalama_3 = (notlar[2,0] + notlar[2,1] + notlar[2,2]) / 3;

//Console.WriteLine(ogrenciler[0] + " adlı öğrencinin not ortalaması: " + ortalama_1);
//Console.WriteLine(ogrenciler[1] + " adlı öğrencinin not ortalaması: " + ortalama_2);
//Console.WriteLine(ogrenciler[2] + " adlı öğrencinin not ortalaması: " + ortalama_3);

