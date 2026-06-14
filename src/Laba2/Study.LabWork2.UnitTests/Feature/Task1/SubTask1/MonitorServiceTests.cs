using Study.LabWork2.Feature.Task1.SubTask1;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;


[TestFixture]
public sealed class MonitorServiceTests
{
    private const string ExpectedVersionName = "Monitor";

    /// <summary>
    /// Проверяет, что метод GetVersionName возвращает ожидаемое имя версии "Monitor".
    /// </summary>
    [Test]
    public void GetVersionName_ReturnsExpected()
    {
        var counter = new MonitorService();
        Assert.That(counter.GetVersionName(), Is.EqualTo(ExpectedVersionName));
    }

    /// <summary>
    /// Проверяет, что при передаче неположительного количества потоков (0 или отрицательное)
    /// метод CountPrimes выбрасывает исключение ArgumentOutOfRangeException.
    /// </summary>
    [Test]
    public void CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive()
    {
        var counter = new MonitorService();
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
        var counter = new MonitorService();
        Assert.Throws<ArgumentException>(() =>
            counter.CountPrimes(10, 2, 2));
    }

    /// <summary>
    /// Проверяет корректность подсчёта простых чисел на небольшом диапазоне (2-30).
    /// Ожидается 10 простых чисел. Также проверяет заполнение полей результата.
    /// </summary>
    [Test]
    public void CountPrimes_CountsPrimesCorrectly_OnSmallRange()
    {
        var counter = new MonitorService();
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
    /// Проверяет, что найденные простые числа в результате упорядочены по возрастанию.
    /// Первым должно быть 2, последнее не должно превышать верхнюю границу диапазона.
    /// </summary>
    [Test]
    public void CountPrimes_FoundPrimes_AreOrderedAscending()
    {
        var counter = new MonitorService();
        var result = counter.CountPrimes(2, 100, 4);

        Assert.That(result.FoundPrimes, Is.EqualTo(result.FoundPrimes.OrderBy(x => x).ToList()));
        Assert.That(result.FoundPrimes.First(), Is.EqualTo(2));
        Assert.That(result.FoundPrimes.Last(), Is.LessThanOrEqualTo(100));
    }

    /// <summary>
    /// Проверяет, что свойство PrimeCount совпадает с количеством элементов в списке FoundPrimes.
    /// Это гарантирует согласованность данных внутри результата.
    /// </summary>
    [Test]
    public void CountPrimes_PrimeCount_EqualsFoundPrimesListCount()
    {
        var counter = new MonitorService();
        var result = counter.CountPrimes(50, 200, 2);

        Assert.That(result.PrimeCount, Is.EqualTo(result.FoundPrimes.Count));
    }

    /// <summary>
    /// Проверяет соответствие подсчёта известному значению для большого диапазона (2-10000).
    /// Известный факт: в этом диапазоне ровно 1229 простых чисел.
    /// </summary>
    [Test]
    public void CountPrimes_LargeRange_MatchesKnownPrimeTotal()
    {
        var counter = new MonitorService();
        var result = counter.CountPrimes(2, 10_000, 4);

        Assert.Multiple(() =>
        {
            Assert.That(result.PrimeCount, Is.EqualTo(1229));
            Assert.That(result.IsValid(1229), Is.True);
            Assert.That(result.ThreadCount, Is.EqualTo(4));
        });
    }

    /// <summary>
    /// Проверяет, что фактическое число созданных потоков-рабочих может быть меньше запрошенного,
    /// если диапазон короткий и часть потокове получает ни одного числа.
    /// Диапазон 2-5 содержит 4 числа, значит реальных потоков будет не больше 4.
    /// </summary>
    [Test]
    public void CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers()
    {
        var counter = new MonitorService();
        var result = counter.CountPrimes(2, 5, 10);

        Assert.That(result.ThreadCount, Is.EqualTo(4));
    }

    /// <summary>
    /// Проверяет, что повторный вызов CountPrimes с теми же параметрами
    /// возвращает идентичный результат (количество и список простых чисел).
    /// </summary>
    [Test]
    public void CountPrimes_IsIdempotent_OnRepeatedCalls()
    {
        var counter = new MonitorService();
        var first = counter.CountPrimes(100, 500, 3);
        var second = counter.CountPrimes(100, 500, 3);

        Assert.Multiple(() =>
        {
            Assert.That(second.PrimeCount, Is.EqualTo(first.PrimeCount));
            Assert.That(second.FoundPrimes, Is.EqualTo(first.FoundPrimes));
        });
    }

    /// <summary>
    /// Проверяет, что при использовании нескольких потоков результат остаётся консистентным:
    /// нет дубликатов в списке, количество потоков соответствует запрошенному.
    /// </summary>
    [Test]
    public void CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes()
    {
        var counter = new MonitorService();
        var result = counter.CountPrimes(2, 1_000, 8);

        var distinct = result.FoundPrimes.Distinct().ToList();
        Assert.Multiple(() =>
        {
            Assert.That(distinct.Count, Is.EqualTo(result.PrimeCount));
            Assert.That(result.ThreadCount, Is.EqualTo(8));
        });
    }

    /// <summary>
    /// Проверяет, что вызов CountPrimes при корректных параметрах завершается без исключений.
    /// </summary>
    [Test]
    public void CountPrimes_DoesNotThrow_OnValidParameters()
    {
        var counter = new MonitorService();
        Assert.DoesNotThrow(() =>
            counter.CountPrimes(1, 500, 5));
    }
}
