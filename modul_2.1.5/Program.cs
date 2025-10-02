using System;

// Класс датчика температуры с событием изменения температуры
class TemperatureSensor
{
    private double temperature;

    // Событие, возникающее при изменении температуры
    public event Action<double>? TemperatureChanged;

    // Свойство температуры с вызовом события при изменении
    public double Temperature
    {
        get => temperature;
        set
        {
            // Проверяем, изменилась ли температура больше чем на 0.01 градуса
            if (Math.Abs(temperature - value) > 0.01) // небольшая погрешность
            {
                temperature = value;
                // Вызываем событие, если есть подписчики
                TemperatureChanged?.Invoke(temperature);
            }
        }
    }
}

// Класс термостата, реагирующий на изменения температуры
class Thermostat
{
    // Метод-обработчик события изменения температуры
    public void OnTemperatureChanged(double temp)
    {
        // Логика управления отоплением в зависимости от температуры
        if (temp < 20)
            Console.WriteLine($"Температура {temp}°C: Включаю отопление.");
        else if (temp > 25)
            Console.WriteLine($"Температура {temp}°C: Выключаю отопление.");
        else
            Console.WriteLine($"Температура {temp}°C: Ничего не делаю.");
    }
}

class Program
{
    static void Main()
    {
        // Создаем экземпляры датчика и термостата
        TemperatureSensor sensor = new TemperatureSensor();
        Thermostat thermostat = new Thermostat();

        // Подписываем метод термостата на событие датчика
        sensor.TemperatureChanged += thermostat.OnTemperatureChanged;

        // Основной цикл ввода температур пользователем
        Console.WriteLine("Введите несколько температур (через Enter). Для выхода введите 'stop'.");
        while (true)
        {
            string? input = Console.ReadLine();

            // Проверяем условие выхода из программы
            if (input?.ToLower() == "stop") break;

            // Пытаемся преобразовать ввод в число и установить температуру
            if (double.TryParse(input, out double temp))
                sensor.Temperature = temp;
            else
                Console.WriteLine("Некорректный ввод, повторите.");
        }
    }
}