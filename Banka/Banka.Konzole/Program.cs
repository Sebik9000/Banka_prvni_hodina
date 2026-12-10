using Banka.Core;

var ucet = new BankovniUcet(500m);
Console.WriteLine($"Počáteční zůstatek: {ucet.Zustatek} Kč");
Console.Write("Kolik korun chceš vložit? ");

if (decimal.TryParse(Console.ReadLine(), out decimal castka) && castka > 0)
{
    ucet.Vloz(castka);
    Console.WriteLine($"Zůstatek po vkladu: {ucet.Zustatek} Kč");
}
else
{
    Console.WriteLine("Zadej kladnou částku.");
}
