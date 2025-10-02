using System;

// Класс автора книги
class Author
{
    public string Name { get; set; }
    public int BirthYear { get; set; }

    public Author(string name, int year)
    {
        Name = name;
        BirthYear = year;
    }
}

// Класс книги с ссылкой на автора
class Book
{
    public string Title { get; set; }
    public int Year { get; set; }
    public Author Author { get; set; }

    public Book(string title, int year, Author author)
    {
        Title = title;
        Year = year;
        Author = author;
    }

    // Вывод информации о книге
    public void PrintInfo()
    {
        Console.WriteLine($"Книга: {Title} ({Year}), Автор: {Author.Name}, Род. {Author.BirthYear}");
    }
}

class Program
{
    static void Main()
    {
        // Ввод данных автора
        Console.Write("Введите имя автора: ");
        string name = Console.ReadLine() ?? "Неизвестный автор";

        Console.Write("Введите год рождения автора: ");
        if (!int.TryParse(Console.ReadLine(), out int birthYear))
            birthYear = 0;

        Author author = new Author(name, birthYear);

        // Ввод данных книги
        Console.Write("Введите название книги: ");
        string title = Console.ReadLine() ?? "Без названия";

        Console.Write("Введите год выпуска книги: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
            year = 0;

        Book book = new Book(title, year, author);

        // Вывод результата
        Console.WriteLine("\nИнформация о книге:");
        book.PrintInfo();
    }
}