// for döngüsü

var sonuc = 0;
for (var i = 0; i < 100; i++)
{
    sonuc += i;
}

Console.WriteLine($"0'dan 100'e kadar olan sayıların toplamı: {sonuc}");

Console.Write("Bir başlangıç değeri veriniz: ");

var baslangiç = Console.ReadLine();

Console.Write("Bir bitiş değeri veriniz: ");

var bitis = Console.ReadLine();

var sonuc1 = 0;
if (Convert.ToInt32(baslangiç) > Convert.ToInt32(bitis))
{
    Console.WriteLine("Başlangıç değeri bitiş değerinden büyük olamaz.");
}
else
{
    for (var i = Convert.ToInt32(baslangiç); i < Convert.ToInt32(bitis); i++)
    {
        sonuc1 += i;
    }

    Console.WriteLine($"Verilen aralıktaki sayıların toplamı: {sonuc1}");
}
string[] isimler = { "Ahmet", "Mehmet", "Ayşe", "Fatma", "Ali" };
for (var i = 0; i < isimler.Length; i++)
{
    Console.WriteLine(isimler[i]);
}

int[] sayilar = { 1, 3, 4, 34, 41, 56, 89 };

for (var i = 0;i < sayilar.Length; i++)
{
    if (sayilar[i] % 3 == 0)
    {
        Console.WriteLine($"{sayilar[i]} sayısı üçe tam bölünür.");
    }
    else
    {
        Console.WriteLine($"{sayilar[i]} sayısı üçe tam bölünmez.");
    }
}

// while döngüsü

var sayac = 0;
while (sayac < 10)
{
    Console.WriteLine($"Sayaç: {sayac}");
    sayac++;
}

string[] isimler1 = { "Ahmet", "Mehmet", "Ayşe", "Fatma", "Ali" };

sayac = 0;

while (sayac < isimler1.Length)
{
    Console.WriteLine(isimler1[sayac]);
    sayac++;
}

// break ve continue

string isim = "Veysel Demircan";

for (var i = 0; i < isim.Length; i++)
{
    if (isim[i] == ' ')
    {
        continue;
    }
    Console.WriteLine(isim[i]);
}


// do while döngüsü

Console.Write("Ürün adedi: ");
var adet = Convert.ToInt32(Console.ReadLine());

string[] urunler = new string[adet];

int j = 0;

do
{
    Console.Write("Ürün adı: ");
    urunler[j] = Console.ReadLine();
    j++;
} while (adet != j);

Console.WriteLine("Girilen ürünler: ");

for (var i = 0; i < urunler.Length; i++)
{
    Console.WriteLine(urunler[i]);
}


// foreach döngüsü

int[] sayilar1 = { 1, 3, 4, 34, 41, 56, 89 };

foreach (var sayi in sayilar1)
{
    if (sayi % 3 == 0)
    {
        Console.WriteLine($"{sayi} sayısı üçe tam bölünür.");
    }
    else
    {
        Console.WriteLine($"{sayi} sayısı üçe tam bölünmez.");
    }
} //foreach döngüsünde indeks numarası yoktur. Sadece koleksiyonun elemanlarını tek tek alır ve işlem yapar.

