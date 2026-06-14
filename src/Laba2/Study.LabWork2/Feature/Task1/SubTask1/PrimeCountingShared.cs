using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask1;

using System.Diagnostics;


internal static class PrimeCountingShared
{
    public static PrimeCountResultDto CountPrimes(
        int start,
        int end,
        int threadCount,
        string synchronizationType,
        Action<int, List<int>> addPrimeAction)
    {
        if (threadCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(threadCount), "Количество потоков должно быть больше нуля.");

        if (end < start)
            throw new ArgumentException("Конец диапазона должен быть больше или равен началу.");

        var foundPrimes = new List<int>();
        var workerThreads = new List<Thread>();
        var stopwatch = Stopwatch.StartNew();

        int totalNumbers = end - start + 1;
        int chunkSize = totalNumbers / threadCount;
        int remainder = totalNumbers % threadCount;
        int currentStart = start;

        for (int i = 0; i < threadCount; i++)
        {
            int threadNumber = i + 1;
            int localSize = chunkSize + (i < remainder ? 1 : 0);
            if (localSize <= 0) continue;

            int localStart = currentStart;
            int localEnd = localStart + localSize - 1;
            currentStart = localEnd + 1;

            var thread = new Thread(() =>
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;

                for (int number = localStart; number <= localEnd; number++)
                {
                    Console.WriteLine($"[{synchronizationType}] Поток #{threadNumber} (ID:{threadId}): проверка {number}");

                    if (!IsPrime(number)) continue;

                    Console.WriteLine($"[{synchronizationType}] Поток #{threadNumber} (ID:{threadId}): {number} - ПРОСТОЕ");
                    addPrimeAction(number, foundPrimes);
                }
            });

            workerThreads.Add(thread);
        }

        foreach (var thread in workerThreads) thread.Start();
        foreach (var thread in workerThreads) thread.Join();

        stopwatch.Stop();

        return new PrimeCountResultDto
        {
            PrimeCount = foundPrimes.Count,
            ExecutionTime = stopwatch.Elapsed,
            ThreadCount = workerThreads.Count,
            SynchronizationType = synchronizationType,
            FoundPrimes = foundPrimes.OrderBy(x => x).ToList()
        };
    }

    public static bool IsPrime(int number)
    {
        if (number <= 1) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int limit = (int)Math.Sqrt(number);
        for (int divisor = 3; divisor <= limit; divisor += 2)
            if (number % divisor == 0) return false;

        return true;
    }
}
