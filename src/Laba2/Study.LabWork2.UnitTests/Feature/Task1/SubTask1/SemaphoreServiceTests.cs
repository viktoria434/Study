using Study.LabWork2.Feature.Task1.SubTask1;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;

/// <summary>
/// Тесты для <see cref="SemaphoreService"/> — подсчёт простых чисел с синхронизацией через Semaphore.
/// Semaphore ограничивает количество потоков, одновременно имеющих доступ к общему ресурсу.
/// </summary>
[TestFixture]
public sealed class SemaphoreServiceTests
{
    private const string ExpectedVersionName = "Semaphore";

    /// <summary>
    /// Проверяет, что метод GetVersionName возвращает ожидаемое имя версии "Semaphore".
    /// </summary>
    [Test]
    public void GetVersionName_ReturnsExpected()
    {
        var counter = new SemaphoreService();
        Assert.That(counter.GetVersionName(), Is.EqualTo(ExpectedVersionName));
    }

    /// <summary>
    /// Проверяет, что при неположительном количестве потоков выбрасывается исключение.
    /// </summary>
    [Test]
    public void CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive()
    {
        var counter = new SemaphoreService();
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            counter.CountPrimes(2, 10, 0));
    }

    /// <summary>
    /// Проверяет, что при некорректном диапазоне (конец меньше начала) выбрасывается исключение.
    /// </summary>
    [Test]
    public void CountPrimes_ThrowsArgumentException_WhenEndLessThanStart()
    {
        var counter = new SemaphoreService();
        Assert.Throws<ArgumentException>(() =>
            counter.CountPrimes(10, 2, 2));
    }

    /// <summary>
    /// Проверяет корректность подсчёта на малом диапазоне.
    /// Semaphore должен правильно синхронизировать доступ к общему списку.
    /// </summary>
    [Test]
    public void CountPrimes_CountsPrimesCorrectly_OnSmallRange()
    {
        var counter = new SemaphoreService();
        var result = counter.CountPrimes(2, 30, 3);

        Assert.Multiple(() =>
        {
            Assert.That(result.PrimeCount, Is.EqualTo(10));
            Assert.That(result.FoundPrimes, Has.Count.EqualTo(10));
            Assert.That(result.ExecutionTime, Is.GreaterThan(TimeSpan.Zero));
            Assert.That(result.SynchronizationType, Is.EqualTo(ExpectedVersionName));
        });
    }

    /// <summary>
    /// Проверяет сортировку найденных простых чисел по возрастанию.
    /// </summary>
    [Test]
    public void CountPrimes_FoundPrimes_AreOrderedAscending()
    {
        var counter = new SemaphoreService();
        var result = counter.CountPrimes(2, 100, 4);

        Assert.That(result.FoundPrimes, Is.EqualTo(result.FoundPrimes.OrderBy(x => x).ToList()));
        Assert.That(result.FoundPrimes.First(), Is.EqualTo(2));
        Assert.That(result.FoundPrimes.Last(), Is.LessThanOrEqualTo(100));
    }

    /// <summary>
    /// Проверяет согласованность данных между PrimeCount и размером списка FoundPrimes.
    /// </summary>
    [Test]
    public void CountPrimes_PrimeCount_EqualsFoundPrimesListCount()
    {
        var counter = new SemaphoreService();
        var result = counter.CountPrimes(50, 200, 2);

        Assert.That(result.PrimeCount, Is.EqualTo(result.FoundPrimes.Count));
    }

    /// <summary>
    /// Проверяет подсчёт на большом диапазоне 2-10000 (известно 1229 простых чисел).
    /// </summary>
    [Test]
    public void CountPrimes_LargeRange_MatchesKnownPrimeTotal()
    {
        var counter = new SemaphoreService();
        var result = counter.CountPrimes(2, 10_000, 4);

        Assert.Multiple(() =>
        {
            Assert.That(result.PrimeCount, Is.EqualTo(1229));
            Assert.That(result.IsValid(1229), Is.True);
            Assert.That(result.ThreadCount, Is.EqualTo(4));
        });
    }

    /// <summary>
    /// Проверяет, что при коротком диапазоне создаётся ровно столько потоков,
    /// сколько чисел в диапазоне (не больше).
    /// </summary>
    [Test]
    public void CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers()
    {
        var counter = new SemaphoreService();
        var result = counter.CountPrimes(2, 5, 10);

        Assert.That(result.ThreadCount, Is.EqualTo(4));
    }

    /// <summary>
    ///веряет идемпотентность — повторный вызов даёт тот же результат.
    /// </summary>
    [Test]
    public void CountPrimes_IsIdempotent_OnRepeatedCalls()
    {
        var counter = new SemaphoreService();
        var first = counter.CountPrimes(100, 500, 3);
        var second = counter.CountPrimes(100, 500, 3);

        Assert.Multiple(() =>
        {
            Assert.That(second.PrimeCount, Is.EqualTo(first.PrimeCount));
            Assert.That(second.FoundPrimes, Is.EqualTo(first.FoundPrimes));
        });
    }

    /// <summary>
    /// Проверяет, что при многопоточном подсчёте нет дубликатов в результате.
    /// </summary>
    [Test]
    public void CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes()
    {
        var counter = new SemaphoreService();
        var result = counter.CountPrimes(2, 1_000, 8);

        var distinct = result.FoundPrimes.Distinct().ToList();
        Assert.Multiple(() =>
        {
            Assert.That(distinct.Count, Is.EqualTo(result.PrimeCount));
            Assert.That(result.ThreadCount, Is.EqualTo(8));
        });
    }

    /// <summary>
    /// Проверяет, что метод не выбрасывает исключений при корректных входных данных.
    /// </summary>
    [Test]
    public void CountPrimes_DoesNotThrow_OnValidParameters()
    {
        var counter = new SemaphoreService();
        Assert.DoesNotThrow(() =>
            counter.CountPrimes(1, 500, 5));
    }
}
