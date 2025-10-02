using System;
using System.Collections.Generic;

// Класс автора книги с основной информацией об авторе
class Author
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int BirthYear { get; set; }

    public Author(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    // Переопределение метода для красивого вывода информации об авторе
    public override string ToString()
    {
        return $"{FirstName} {LastName} (род. {BirthYear})";
    }
}

// Класс книги с информацией о названии, авторе и годе издания
class Book
{
    public string Title { get; set; }
    public Author Author { get; set; }
    public int Year { get; set; }

    public Book(string title, Author author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    // Переопределение метода для форматированного вывода информации о книге
    public override string ToString()
    {
        return $"\"{Title}\", {Author}, {Year}";
    }
}

// Класс библиотеки для управления коллекцией книг
class Library
{
    private List<Book> books = new List<Book>();

    // Добавление книги в библиотеку
    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"Книга добавлена: {book}");
    }

    // Удаление книги из библиотеки
    public void RemoveBook(Book book)
    {
        books.Remove(book);
        Console.WriteLine($"Книга удалена: {book}");
    }

    // Поиск книг по фамилии автора (без учета регистра)
    public void FindByAuthor(string lastName)
    {
        Console.WriteLine($"\nПоиск книг автора {lastName}:");
        bool found = false;
        foreach (var book in books)
        {
            if (book.Author.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(book);
                found = true;
            }
        }
        if (!found) Console.WriteLine("Книг не найдено.");
    }

    // Поиск книг по году издания
    public void FindByYear(int year)
    {
        Console.WriteLine($"\nПоиск книг {year} года:");
        bool found = false;
        foreach (var book in books)
        {
            if (book.Year == year)
            {
                Console.WriteLine(book);
                found = true;
            }
        }
        if (!found) Console.WriteLine("Книг не найдено.");
    }
}

class Program
{
    static void Main()
    {
        // Создание объектов авторов с их основными данными
        Author author1 = new Author("Уильям", "Шекспир", 1564);
        Author author2 = new Author("Чарльз", "Диккенс", 1812);
        Author author3 = new Author("Мигель", "Сервантес", 1547);
        Author author4 = new Author("Марк", "Твен", 1835);

        // Создание объектов книг с привязкой к авторам
        Book book1 = new Book("Гамлет", author1, 1601);
        Book book2 = new Book("Оливер Твист", author2, 1838);
        Book book3 = new Book("Дон Кихот", author3, 1605);
        Book book4 = new Book("Приключения Тома Сойера", author4, 1876);
        Book book5 = new Book("Большие надежды", author2, 1861);

        // Создание библиотеки и добавление в нее книг
        Library library = new Library();
        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);
        library.AddBook(book4);
        library.AddBook(book5);

        // Поиск книг по фамилии автора
        Console.WriteLine("\nВведите фамилию автора для поиска:");
        string inputAuthor = Console.ReadLine();
        library.FindByAuthor(inputAuthor);

        // Поиск книг по году издания
        Console.WriteLine("\nВведите год издания для поиска:");
        if (int.TryParse(Console.ReadLine(), out int inputYear))
        {
            library.FindByYear(inputYear);
        }
        else
        {
            Console.WriteLine("Ошибка: нужно ввести число.");
        }
    }
}