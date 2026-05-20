using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;
using System.Diagnostics;

namespace Study.LabWork2.Feature.Task1.SubTask1;

/// <summary>
/// Версия 3. Использует Semaphore для синхронизации
/// </summary>
public sealed class SemaphoreService : IPrimeCounter
{
    private int _primeCount;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private List<int> _foundPrimes;

    public PrimeCountResultDto CountPrimes(int start, int end, int threadCount)
    {
        _primeCount = 0;
        _foundPrimes = new List<int>();
        var sw = Stopwatch.StartNew();

        var threads = new List<Thread>();
        int rangeSize = (end - start + 1) / threadCount;

        for (int i = 0; i < threadCount; i++)
        {
            int threadStart = start + i * rangeSize;
            int threadEnd = (i == threadCount - 1) ? end : threadStart + rangeSize - 1;
            var thread = new Thread(() => ProcessRange(threadStart, threadEnd));
            threads.Add(thread);
            thread.Start();
        }

        foreach (var t in threads) t.Join();
        sw.Stop();

        return new PrimeCountResultDto
        {
            PrimeCount = _primeCount,
            ExecutionTime = sw.Elapsed,
            ThreadCount = threadCount,
            SynchronizationType = GetVersionName(),
            FoundPrimes = _foundPrimes
        };
    }

    private void ProcessRange(int start, int end)
    {
        for (int num = start; num <= end; num++)
        {
            if (IsPrime(num))
            {
                _semaphore.Wait();
                try
                {
                    _primeCount++;
                    _foundPrimes.Add(num);
                }
                finally
                {
                    _semaphore.Release();
                }
                Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Найдено простое число: {num}");
            }
            Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Проверено число {num}");
        }
    }

    private bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;
        for (int i = 3; i * i <= number; i += 2)
            if (number % i == 0) return false;
        return true;
    }

    public string GetVersionName() => "Semaphore";
}