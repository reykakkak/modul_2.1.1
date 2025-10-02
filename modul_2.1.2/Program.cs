using System;

// Абстрактный класс для геометрических фигур
abstract class Shape
{
    public abstract double Area();
    public abstract double Perimeter();
}

// Класс круга
class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(double r) => Radius = r;

    public override double Area() => Math.PI * Radius * Radius;
    public override double Perimeter() => 2 * Math.PI * Radius;
}

// Класс прямоугольника
class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double w, double h)
    {
        Width = w; Height = h;
    }

    public override double Area() => Width * Height;
    public override double Perimeter() => 2 * (Width + Height);
}

class Program
{
    static void Main()
    {
        // Создание круга
        Console.Write("Введите радиус круга: ");
        if (!double.TryParse(Console.ReadLine(), out double r))
            r = 0;
        Circle circle = new Circle(r);

        // Создание прямоугольника
        Console.Write("Введите ширину прямоугольника: ");
        if (!double.TryParse(Console.ReadLine(), out double w))
            w = 0;
        Console.Write("Введите высоту прямоугольника: ");
        if (!double.TryParse(Console.ReadLine(), out double h))
            h = 0;
        Rectangle rect = new Rectangle(w, h);

        // Вывод результатов
        Console.WriteLine($"\nКруг: Площадь = {circle.Area():F2}, Периметр = {circle.Perimeter():F2}");
        Console.WriteLine($"Прямоугольник: Площадь = {rect.Area():F2}, Периметр = {rect.Perimeter():F2}");
    }
}