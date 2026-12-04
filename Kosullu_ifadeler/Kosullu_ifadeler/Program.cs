//Console.Write("Kullanıcı adınızı giriniz: ");

//string username = Console.ReadLine();

//Console.Write("Sifrenizi giriniz: ");

//string password = Console.ReadLine();

//if (username == "Veysel" && password == "12345")
//{
//    Console.WriteLine("Giriş başarılı!");
//}
//else if (username == "Veysel" && password != "12345")
//{
//    Console.WriteLine("Yanlış şifre.");
//}
//else if (username != "Veysel" && password == "12345")
//{
//    Console.WriteLine("Yanlış kullanıcı adı.");
//}
//else
//{
//    Console.WriteLine("Yanlış kullanıcı adı ve şifre.");
//}


//Console.Write("Lütfen yapmak istediğiniz işlemi giriniz \n1-Toplama\n2-Çıkarma\n3-Çarpma\n4-Bölme\nSeçiminiz: ");

//string secim = Console.ReadLine();

//if (secim == "1")
//{
//    Console.Write("Toplamak istediğiniz ilk sayıyı giriniz: ");

//    double sayi1 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Toplamak istediğiniz ikinci sayıyı giriniz: ");

//    double sayi2 = Convert.ToDouble(Console.ReadLine());

//    Console.WriteLine($"Toplam: {sayi1} + {sayi2} = {sayi1 + sayi2}");
//}

//else if (secim == "2")
//{
//    Console.Write("Çıkarmak istediğiniz ilk sayıyı giriniz: ");

//    double sayi1 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Çıkarmak istediğiniz ikinci sayıyı giriniz: ");

//    double sayi2 = Convert.ToDouble(Console.ReadLine());

//    Console.WriteLine($"Fark: {sayi1} - {sayi2} = {sayi1 - sayi2}");
//}

//if (secim == "3")
//{
//    Console.Write("Çarpmak istediğiniz ilk sayıyı giriniz: ");

//    double sayi1 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Çarpmak istediğiniz ikinci sayıyı giriniz: ");

//    double sayi2 = Convert.ToDouble(Console.ReadLine());

//    Console.WriteLine($"Çarpım: {sayi1} * {sayi2} = {sayi1 * sayi2}");
//}

//if (secim == "4")
//{

//    Console.Write("Bölmek istediğiniz ilk sayıyı giriniz: ");

//    double sayi1 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Bölmek istediğiniz ikinci sayıyı giriniz: ");

//    double sayi2 = Convert.ToDouble(Console.ReadLine());

//    if (sayi2 == 0)
//    {
//        Console.WriteLine("Bir sayıyı 0'a bölemezsiniz.");
//        return;
//    }
//    else
//    {
//        Console.WriteLine($"Bölüm: {sayi1} / {sayi2} = {sayi1 / sayi2}");
//    }

//}

Console.Write("Ogrencinin 1. sınav notunu giriniz: ");

double sinav1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Ogrencinin 2. sınav notunu giriniz: ");

double sinav2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Ogrencinin sozlunotunu giriniz: ");

double sozlu = Convert.ToDouble(Console.ReadLine());

if (sinav1 < 0 || sinav1 > 100 || sinav2 < 0 || sinav2 > 100 || sozlu < 0 || sozlu > 100)
{
    Console.WriteLine("Notlar 0 ile 100 arasında olmalıdır.");
    return;
}

double ortalama = (sinav1 + sinav2 + sozlu) / 3;

if (ortalama < 25)
{
    Console.WriteLine("Ogrencinin not aralığı: 0");
}
else if (ortalama < 45)
{
    Console.WriteLine("Ogrencinin not aralığı: 1");
}
else if (ortalama < 55)
{
    Console.WriteLine("Ogrencinin not aralığı: 2");
}
else if (ortalama < 70)
{
    Console.WriteLine("Ogrencinin not aralığı: 3");
}
else if (ortalama < 85)
{
    Console.WriteLine("Ogrencinin not aralığı: 4");
}
else
{
    Console.WriteLine("Ogrencinin not aralığı: 5");
}


//Console.Write("Ay giriniz: ");

//string ay = Console.ReadLine();

//switch (ay.ToLower())
//{
//    case "aralık":
//    case "ocak":
//    case "şubat":
//        Console.WriteLine("Kış mevsimindesiniz.");
//        break;
//    case "mart":
//    case "nisan":
//    case "mayıs":
//        Console.WriteLine("İlkbahar mevsimindesiniz.");
//        break;
//    case "haziran":
//    case "temmuz":
//    case "ağustos":
//        Console.WriteLine("Yaz mevsimindesiniz.");
//        break;
//    case "eylül":
//    case "ekim":
//    case "kasım":
//        Console.WriteLine("Sonbahar mevsimindesiniz.");
//        break;
//    default:
//        Console.WriteLine("Geçersiz ay girdiniz.");
//        break;
//}