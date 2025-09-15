using System;
namespace ShopApp
{
    class Program
    {
        // Перечисление для типа скидочной карты
        enum DiscountCard
        {
            No,       // Нет карты
            Yes,       // Золотая
        }
        // Вложенная структура для даты
        struct Date
        {
            public int Day;
            public int Month;
            public int Year;

            public Date(int day, int month, int year)
            {
                Day = day;
                Month = month;
                Year = year;
            }

            public override string ToString()
            {
                return $"{Day:00}.{Month:00}.{Year}";
            }
        }
        // Основная структура для покупки
        struct Purchase
        {
            public string ProductCode;         // Код товара (строковый тип)
            public string ProductName;         // Наименование товара (строковый тип)
            public Date PurchaseDate;          // Дата покупки (вложенная структура)
            public string CreditCardNumber;    // Номер кредитной карты (строковый тип)
            public DiscountCard HasDiscountCard; // Скидочная карта (перечисление)

            public void DisplayInfo()
            {
                Console.WriteLine($"Код товара: {ProductCode}");
                Console.WriteLine($"Наименование: {ProductName}");
                Console.WriteLine($"Дата покупки: {PurchaseDate}");
                Console.WriteLine($"Номер кредитной карты: {CreditCardNumber}");
                Console.WriteLine($"Скидочная карта: {HasDiscountCard}");
                Console.WriteLine(new string('-', 30));
            }
        }

        static void Main(string[] args)
        {
            // Создаем и заполняем массив структур
            Purchase[] purchases = new Purchase[]
            {
                new Purchase {
                    ProductCode = "12-345",
                    ProductName = "Ноутбук",
                    PurchaseDate = new Date(15, 5, 2025),
                    CreditCardNumber = "1234-5",
                    HasDiscountCard = DiscountCard.Yes
                },
                new Purchase {
                    ProductCode = "23-456",
                    ProductName = "Смартфон",
                    PurchaseDate = new Date(20, 5, 2025),
                    CreditCardNumber = "2345-6",
                    HasDiscountCard = DiscountCard.Yes
                },
                new Purchase {
                    ProductCode = "34-567",
                    ProductName = "Наушники безпроводные",
                    PurchaseDate = new Date(25, 5, 2025),
                    CreditCardNumber = "3456-7",
                    HasDiscountCard = DiscountCard.No
                },
                new Purchase {
                    ProductCode = "45-678",
                    ProductName = "Планшет",
                    PurchaseDate = new Date(1, 6, 2025),
                    CreditCardNumber = "4567-8",
                    HasDiscountCard = DiscountCard.Yes
                },
                new Purchase {
                    ProductCode = "56-789",
                    ProductName = "Мышь проводная",
                    PurchaseDate = new Date(5, 6, 2025),
                    CreditCardNumber = "5678-9",
                    HasDiscountCard = DiscountCard.No
                }
            };
            // Организация поиска товара
            bool continueSearch = true;
            while (continueSearch)
            {
                Console.Write("Введите код товара для поиска (формат 00-000): ");
                string searchCode = Console.ReadLine();

                bool found = false;
                // Поиск товара по коду
                foreach (var purchase in purchases)
                {
                    if (purchase.ProductCode.Equals(searchCode, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("\nТовар найден:");
                        Console.WriteLine(new string('=', 30));
                        purchase.DisplayInfo();
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine($"\nТовар с кодом '{searchCode}' не найден.");
                }

                Console.WriteLine("Нажмите любую клавишу для выхода.");
                Console.ReadKey();
            }
        }
    }
}