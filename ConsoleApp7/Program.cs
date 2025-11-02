using System;

namespace KinoTeatr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Кінотеатр — бронювання квитків";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== КІНОТЕАТР «ПРЕМ'ЄРА» ===");
            Console.ResetColor();
            Console.WriteLine();

            // Меню фільмів з цінами
            Console.WriteLine("Меню фільмів з цінами квитків:");
            Console.WriteLine("1. Бойовик — 150 грн/квиток");
            Console.WriteLine("2. Комедія — 130 грн/квиток");
            Console.WriteLine("3. Жахи — 120 грн/квиток");
            Console.WriteLine("4. Мультфільм — 100 грн/квиток");
            Console.WriteLine("5. Драма — 140 грн/квиток");
            Console.WriteLine();

            // Ціни на квитки
            double priceAction = 150;
            double priceComedy = 130;
            double priceHorror = 120;
            double priceCartoon = 100;
            double priceDrama = 140;

            // Ввід кількості квитків
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Введіть кількість квитків на кожен фільм:");
            Console.ResetColor();

            Console.Write("Бойовик: ");
            double action = Convert.ToDouble(Console.ReadLine());

            Console.Write("Комедія: ");
            double comedy = Convert.ToDouble(Console.ReadLine());

            Console.Write("Жахи: ");
            double horror = Convert.ToDouble(Console.ReadLine());

            Console.Write("Мультфільм: ");
            double cartoon = Convert.ToDouble(Console.ReadLine());

            Console.Write("Драма: ");
            double drama = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            // Обчислення вартості кожного фільму
            double totalAction = action * priceAction;
            double totalComedy = comedy * priceComedy;
            double totalHorror = horror * priceHorror;
            double totalCartoon = cartoon * priceCartoon;
            double totalDrama = drama * priceDrama;

            // Підсумок суми
            double total = totalAction + totalComedy + totalHorror + totalCartoon + totalDrama;

            // Випадкова знижка від 5% до 20%
            Random rnd = new Random();
            double randomDiscount = Math.Round(rnd.NextDouble() * 0.15 + 0.05, 2); // 0.05–0.20
            double discountPercent = Math.Round(randomDiscount * 100, 1);
            double totalWithDiscount = Math.Round(total - (total * randomDiscount), 2);

            // Вивід підсумку
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== ПІДСУМОК ПОКУПКИ ===");
            Console.ResetColor();

            Console.WriteLine($"Бойовик: {totalAction} грн");
            Console.WriteLine($"Комедія: {totalComedy} грн");
            Console.WriteLine($"Жахи: {totalHorror} грн");
            Console.WriteLine($"Мультфільм: {totalCartoon} грн");
            Console.WriteLine($"Драма: {totalDrama} грн");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Загальна сума: {total} грн");
            Console.WriteLine($"Знижка: {discountPercent}%");
            Console.WriteLine($"Сума до сплати: {totalWithDiscount} грн");
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("Дякуємо за покупку! Гарного перегляду :)");

            Console.ReadKey();
        }
    }
}
