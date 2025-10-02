using System;

class Person
{
    private string name;
    private int age;
    private string address;

    // Конструктор класса Person
    public Person(string name, int age, string address)
    {
        this.name = name;
        this.age = age;
        this.address = address;
    }

    // Методы для получения данных
    public string GetName() => name;
    public int GetAge() => age;
    public string GetAddress() => address;

    // Вывод информации о человеке
    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {name}, Возраст: {age}, Адрес: {address}");
    }
}
class Program
{
    static void Main()
    {
        // Ввод данных для первого человека
        Console.WriteLine("Введите данные для первого человека:");
        Console.Write("Имя: ");
        string name1 = Console.ReadLine() ?? "Неизвестно";

        Console.Write("Возраст: ");
        int age1;
        // Проверка корректности возраста
        while (!int.TryParse(Console.ReadLine(), out age1) || age1 < 0)
        {
            Console.Write("Введите корректный возраст: ");
        }

        Console.Write("Адрес: ");
        string address1 = Console.ReadLine() ?? "Не указан";

        Person p1 = new Person(name1, age1, address1);

        // Ввод данных для второго человека
        Console.WriteLine("\nВведите данные для второго человека:");
        Console.Write("Имя: ");
        string name2 = Console.ReadLine() ?? "Неизвестно";

        Console.Write("Возраст: ");
        int age2;
        // Проверка корректности возраста
        while (!int.TryParse(Console.ReadLine(), out age2) || age2 < 0)
        {
            Console.Write("Введите корректный возраст: ");
        }

        Console.Write("Адрес: ");
        string address2 = Console.ReadLine() ?? "Не указан";

        Person p2 = new Person(name2, age2, address2);

        // Вывод информации о созданных объектах
        Console.WriteLine("\nИнформация о людях");
        p1.PrintInfo();
        p2.PrintInfo();
    }
}