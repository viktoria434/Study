using Study.LabWork2.Feature.Task1.SubTask1;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;

/// <summary>
/// Тесты для <see cref="MutexService"/> — подсчёт простых чисел с синхронизацией через Mutex.
/// </summary>
[TestFixture]
public sealed class MutexServiceTests
{
    private const string ExpectedVersionName = "Mutex";

    /// <summary>
    /// Проверяет, что метод GetVersionName возвращает ожидаемое имя версии "Mutex".
    /// </summary>
    [Test]
    public void GetVersionName_ReturnsExpected()
    {
        var counter = new MutexService();
        Assert.That(counter.GetVersionName(), Is.EqualTo(ExpectedVersionName));
    }

    /// <summary>
    /// Проверяет, что при передаче неположительного количества потоков
    /// метод CountPrimes выбрасывает исключение ArgumentOutOfRangeException.
    /// </summary>
    [Test]
    public void CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive()
    {
        var counter = new MutexService();
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            counter.CountPrimes(2, 10, 0));
    }

    /// <summary>
    /// Проверяет, что если конец диапазона меньше начала,
    /// метод выбрасывает исключение ArgumentException.
    /// </summary>
    [Test]
    public void CountPrimes_ThrowsArgumentException_WhenEndLessThanStart()
    {
        var counter = new MutexService();
        Assert.Throws<ArgumentException>(() =>
            counter.CountPrimes(10, 2, 2));
    }

    /// <summary>
    /// Проверяет корректность подсчёта простых чисел на небольшом диапазоне (2-30).
    /// Ожидается 10 простых чисел. Mutex должен обеспечить корректную синхронизацию.
    /// </summary>
    [Test]
    public void CountPrimes_CountsPrimesCorrectly_OnSmallRange()
    {
        var counter = new MutexService();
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
    /// Проверяет, что найденные простые числа отсортированы по возрастанию.
    /// </summary>
    [Test]
    public void CountPrimes_FoundPrimes_AreOrderedAscending()
    {
        var counter = new MutexService();
        var result = counter.CountPrimes(2, 100, 4);

        Assert.That(result.FoundPrimes, Is.EqualTo(result.FoundPrimes.OrderBy(x => x).ToList()));
        Assert.That(result.FoundPrimes.First(), Is.EqualTo(2));
        Assert.That(result.FoundPrimes.Last(), Is.LessThanOrEqualTo(100));
    }

    /// <summary>
    /// Проверяет согласованность данных: PrimeCount должен равняться размеру списка FoundPrimes.
    /// </summary>
    [Test]
    public void CountPrimes_PrimeCount_EqualsFoundPrimesListCount()
    {
        var counter = new MutexService();
        var result = counter.CountPrimes(50, 200, 2);

        Assert.That(result.PrimeCount, Is.EqualTo(result.FoundPrimes.Count));
    }

    /// <summary>
    /// Проверяет соответствие подсчёта известному значению для диапазона 2-10000 (1229 простых чисел).
    /// </summary>
    [Test]
    public void CountPrimes_LargeRange_MatchesKnownPrimeTotal()
    {
        var counter = new MutexService();
        var result = counter.CountPrimes(2, 10_000, 4);

        Assert.Multiple(() =>
        {
            Assert.That(result.PrimeCount, Is.EqualTo(1229));
            Assert.That(result.IsValid(1229), Is.True);
            Assert.That(result.ThreadCount, Is.EqualTo(4));
        });
    }

    /// <summary>
    /// Проверяет, что при коротком диапазоне фактическое число потоков
    /// не может превышать количество чисел в диапазоне.
    /// </summary>
    [Test]
    public void CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers()
    {
        var counter = new MutexService();
        var result = counter.CountPrimes(2, 5, 10);

        Assert.That(result.ThreadCount, Is.EqualTo(4));
    }

    /// <summary>/// Проверяет, что повторный вызов даёт тот же результат (идемпотентность).
    /// </summary>
    [Test]
    public void CountPrimes_IsIdempotent_OnRepeatedCalls()
    {
        var counter = new MutexService();
        var first = counter.CountPrimes(100, 500, 3);
        var second = counter.CountPrimes(100, 500, 3);

        Assert.Multiple(() =>
        {
            Assert.That(second.PrimeCount, Is.EqualTo(first.PrimeCount));
            Assert.That(second.FoundPrimes, Is.EqualTo(first.FoundPrimes));
        });
    }

    /// <summary>
    /// Проверяет отсутствие дубликатов при многопоточном подсчёте.
    /// </summary>
    [Test]
    public void CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes()
    {
        var counter = new MutexService();
        var result = counter.CountPrimes(2, 1_000, 8);

        var distinct = result.FoundPrimes.Distinct().ToList();
        Assert.Multiple(() =>
        {
            Assert.That(distinct.Count, Is.EqualTo(result.PrimeCount));
            Assert.That(result.ThreadCount, Is.EqualTo(8));
        });
    }

    /// <summary>
    /// Проверяет, что метод не выбрасывает исключений при корректных параметрах.
    /// </summary>
    [Test]
    public void CountPrimes_DoesNotThrow_OnValidParameters()
    {
        var counter = new MutexService();
        Assert.DoesNotThrow(() =>
            counter.CountPrimes(1, 500, 5));
    }
}
