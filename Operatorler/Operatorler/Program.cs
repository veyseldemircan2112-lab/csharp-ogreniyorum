//int a = 10, b = 5, c = 20 ise c - a farkının b katı kaçtır?

//int? a = 50; int b = 20 ise a + b kaçtır? (eğer a null ise sonuç nedir?)

//a = 10 b = 20 ise a = b-- atamsından sonra a ve b 'nin değerleri kaçtır?

//Klavyeden girilen bir sayının tek / çift olduğunu bulan bir program yazınız.


//int a = 10, b = 5, c = 20;
//Console.WriteLine((c - a) * b); // c - a farkının b katı

//int? a = 50, b = 20;
//Console.WriteLine(a + b); // a + b (eğer a null ise sonuç null olur)

//int a = 10, b = 20;
//a = b--;
//Console.WriteLine($"a: {a}, b: {b}"); // a = 20, b = 19

//Console.Write("Bir sayı giriniz: ");
//int sayi = int.Parse(Console.ReadLine() ?? "0");
//var sonuc = (sayi % 2 == 0) ? "çift" : "tek";  //? operatörü mı mi sorusu gibi eğer cevap evetse 1. verilen cümle hayırsa 2. verilen cümleyi ele alıyor.
//Console.WriteLine($"Girilen sayı {sonuc}tir.");



var rnd = new Random();
string[] takımlar = {"Galatasaray", "Fenerbahçe", "Beşiktaş", "Trabzonspor", "Başakşehir"};
int sayi = rnd.Next(0, 4);
Console.WriteLine($"Seçilen takım:{takımlar[sayi]}");
