using System;
class Employee
{
    private string name;
    private int age;
    private string position;
    private double salary;
    // Конструктор по умолчанию
    public Employee()
    {
        name = "Неизвестно";
        age = 0;
        position = "Без должности";
        salary = 0;
    }
    // Конструктор с параметрами
    public Employee(string name, int age, string position, double salary)
    {
        this.name = name;
        this.age = age;
        this.position = position;
        this.salary = salary;
    }
    // Методы для доступа к полям
    public string GetName() => name;
    public void SetName(string value) => name = value;
    public int GetAge() => age;
    public void SetAge(int value) => age = value;
    public string GetPosition() => position;
    public void SetPosition(string value) => position = value;
    public double GetSalary() => salary;
    public void SetSalary(double value) => salary = value;
    // Метод для расчета годового дохода
    public double GetAnnualIncome() => salary * 12;
    public void PrintInfo()
    {
        Console.WriteLine($"Сотрудник: {name}, Возраст: {age}, Должность: {position}, Зарплата: {salary} руб.");
        Console.WriteLine($"Годовой доход: {GetAnnualIncome()} руб.\n");
    }
}
class Program
{
    static void Main()
    {
        Employee emp1 = new Employee("Иван Иванов", 30, "Программист", 80000);
        Employee emp2 = new Employee("Петр Петров", 45, "Менеджер", 100000);
        emp1.PrintInfo();
        emp2.PrintInfo();
    }
}