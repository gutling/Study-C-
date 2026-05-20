using Study.LabWork2.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask2;

namespace Study.LabWork2;

public static class Program
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nВыберите задание:");
            Console.WriteLine("1 - Задание 1.1");
            Console.WriteLine("2 - Задание 1.2");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");
            string input = Console.ReadLine();

            if (input == "0") break;

            switch (input)
            {
                case "1":
                    RunTask11();
                    break;
                case "2":
                    RunTask12();
                    break;
                default:
                    Console.WriteLine("Неверный ввод. Попробуйте снова.");
                    break;
            }
        }
    }

    private static void RunTask11()
    {
        Console.WriteLine("\nЗадание 1.1. Подсчёт простых чисел от 1 до 10000");

        var monitor = new MonitorService();
        var r1 = monitor.CountPrimes(1, 10000, 4);

        var mutex = new MutexService();
        var r2 = mutex.CountPrimes(1, 10000, 4);

        var semaphore = new SemaphoreService();
        var r3 = semaphore.CountPrimes(1, 10000, 4);

        Console.WriteLine("\nРезультаты:");
        Console.WriteLine($"Monitor:   простых чисел = {r1.PrimeCount}, время = {r1.ExecutionTime.TotalMilliseconds:F2} мс");
        Console.WriteLine($"Mutex:     простых чисел = {r2.PrimeCount}, время = {r2.ExecutionTime.TotalMilliseconds:F2} мс");
        Console.WriteLine($"Semaphore: простых чисел = {r3.PrimeCount}, время = {r3.ExecutionTime.TotalMilliseconds:F2} мс");
    }

    private static void RunTask12()
    {
        Console.WriteLine("\nЗадание 1.2. Обработка 15 наборов чисел");
        var processor = new NumberSetProcessor(3);
        processor.Process();
        var result = processor.GetResult();
        Console.WriteLine($"Общая сумма всех наборов: {result.TotalSum}");
        Console.WriteLine($"Время выполнения: {result.ExecutionTime.TotalMilliseconds:F2} мс");
    }
}