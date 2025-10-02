using System;

class MyClass
{
    private int a;
    private int b;

    // Конструктор с параметрами - инициализирует поля объекта
    public MyClass(int x, int y)
    {
        a = x;
        b = y;
        Console.WriteLine($"Создан объект с параметрами: a={a}, b={b}");
    }

    // Деструктор - вызывается при уничтожении объекта сборщиком мусора
    ~MyClass()
    {
        Console.WriteLine("Объект удалён!");
    }

    // Метод для вывода значений полей объекта
    public void Print()
    {
        Console.WriteLine($"a = {a}, b = {b}");
    }
}

class Program
{
    static void Main()
    {
        // Создание первого объекта с фиксированными значениями
        MyClass obj1 = new MyClass(10, 20);
        obj1.Print();

        // Создание второго объекта со значениями от пользователя
        Console.Write("\nВведите значение a: ");
        int a = int.TryParse(Console.ReadLine(), out int tempA) ? tempA : 0;
        Console.Write("Введите значение b: ");
        int b = int.TryParse(Console.ReadLine(), out int tempB) ? tempB : 0;

        MyClass obj2 = new MyClass(a, b);
        obj2.Print();
    }
}