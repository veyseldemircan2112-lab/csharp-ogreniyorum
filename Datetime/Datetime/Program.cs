// See https://aka.ms/new-console-template for more information
var zaman = DateTime.Now;
Console.WriteLine(zaman.Year);
Console.WriteLine(zaman.Month); 
Console.WriteLine(zaman.Day);
Console.WriteLine(zaman.Hour);
Console.WriteLine(zaman.Minute);
Console.WriteLine(zaman.Second);
Console.WriteLine(zaman.DayOfWeek);

var dt = new DateTime(2023, 6, 1, 22, 13, 54);
Console.WriteLine(dt.Second);
var dt2 = dt.AddDays(5);
Console.WriteLine(dt2.DayOfWeek);
var fark = dt2 - dt;
Console.WriteLine(fark.TotalDays);