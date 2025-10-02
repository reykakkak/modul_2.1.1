using System;

// Интерфейс для рисуемых объектов
interface IDrawable
{
    void Draw();
}

// Класс "Круг"
class Circle : IDrawable
{
    public double Radius { get; set; }
    public Circle(double radius) => Radius = radius;

    public void Draw()
    {
        Console.WriteLine($"Рисую круг с радиусом {Radius}");
        Console.WriteLine($"  Площадь: {Math.PI * Radius * Radius:F2}");
    }
}

// Класс "Прямоугольник"
class Rectangle : IDrawable
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void Draw()
    {
        Console.WriteLine($"Рисую прямоугольник {Width} x {Height}");
        Console.WriteLine($"  Площадь: {Width * Height:F2}");
    }
}

// Класс "Треугольник"
class Triangle : IDrawable
{
    public double SideA { get; set; }
    public double SideB { get; set; }
    public double SideC { get; set; }

    public Triangle(double a, double b, double c)
    {
        SideA = a;
        SideB = b;
        SideC = c;
    }

    public void Draw()
    {
        // Расчет площади по формуле Герона
        double p = (SideA + SideB + SideC) / 2;
        double area = Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));

        Console.WriteLine($"Рисую треугольник со сторонами {SideA}, {SideB}, {SideC}");
        Console.WriteLine($"  Площадь: {area:F2}");
    }
}

class Program
{
    static void Main()
    {
        // Массив рисуемых объектов
        IDrawable[] drawables =
        {
            new Circle(5),
            new Rectangle(4, 6),
            new Triangle(3, 4, 5),
            new Circle(3.5),
            new Rectangle(8, 2),
            new Triangle(5, 5, 5)
        };

        // Отрисовка всех фигур
        Console.WriteLine("Рисование фигур:\n");
        foreach (IDrawable drawable in drawables)
        {
            drawable.Draw();
            Console.WriteLine();
        }
    }
}