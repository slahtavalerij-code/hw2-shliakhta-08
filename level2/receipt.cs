using System.Globalization;

const int N = 8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");

decimal price;

while (true)
{
    Console.Write("Будь-ласка уведіть ціну: ");

    if (decimal.TryParse(Console.ReadLine(), out price) && price > 0)
        break;

    Console.Error.WriteLine("Некоректна ціна!");
}

decimal discount = 0.05m + (N % 5) * 0.01m;
decimal finalPrice = price * (1m - discount);

decimal r1 = Math.Round(finalPrice, 2);
decimal r2 = Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero);

DateOnly date = new DateOnly(2026, 9, 1).AddDays(N);

Console.WriteLine(new string('-', 38));
Console.WriteLine($"{"Дата:",-20}{date,18:dd.MM.yyyy}");
Console.WriteLine($"{"Ціна:",-20}{price,18:C}");
Console.WriteLine($"{"Знижка:",-20}{discount,18:P0}");
Console.WriteLine($"{"ToEven:",-20}{r1,18:C}");
Console.WriteLine($"{"AwayFromZero:",-20}{r2,18:C}");
Console.WriteLine(new string('-', 38));