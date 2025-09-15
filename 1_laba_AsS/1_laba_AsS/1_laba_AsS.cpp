#include <iostream>
#include <string>
using namespace std;

// Перечисление для наличия скидочной карты
enum DiscountCard {
    No,   // Нет карты
    Yes   // Есть карта
};

// Структура для даты
struct Date {
    int day;
    int month;
    int year;
};

// Структура для информации о покупке
struct Purchase {
    int productCode;        // Код товара
    string productName;     // Наименование товара
    Date purchaseDate;      // Дата покупки
    string creditCardNumber;// Номер кредитной карты
    DiscountCard hasDiscountCard; // Наличие скидочной карты
};

int main() {
    setlocale(LC_ALL, "Russian");
    // Создаем и заполняем массив структур
    Purchase purchases[5] = {
        {101, "Ноутбук", {15, 5, 2025}, "1234-5", Yes},
        {102, "Смартфон", {20, 5, 2025}, "2345-6", Yes},
        {103, "Наушники безпроводные", {25, 5, 2025}, "3456-7", No},
        {104, "Планшет", {1, 6, 2025}, "4567-8", Yes},
        {105, "Мышь проводная", {5, 6, 2025}, "5678-9", No}
    };

    // Запрос кода товара для поиска
    int searchCode;
    cout << "Введите код товара для поиска (формат 000): ";
    cin >> searchCode;

    // Поиск товара
    bool found = false;
    for (int i = 0; i < 5; i++) {
        if (purchases[i].productCode == searchCode) {
            cout << "\nТовар найден:\n";
            cout << "Код: " << purchases[i].productCode << endl;
            cout << "Наименование: " << purchases[i].productName << endl;
            cout << "Дата покупки: " << purchases[i].purchaseDate.day << "."
                << purchases[i].purchaseDate.month << "."
                << purchases[i].purchaseDate.year << endl;
            cout << "Номер карты: " << purchases[i].creditCardNumber << endl;
            cout << "Скидочная карта: ";

            // Проверка наличия карты
            if (purchases[i].hasDiscountCard == Yes) {
                cout << "Есть";
            }
            else {
                cout << "Нет";
            }
            cout << endl;

            found = true;
            break;5
        }
    }

    // Если товар не найден
    if (!found) {
        cout << "Товар с кодом " << searchCode << " не найден." << endl;
    }

    return 0;
}