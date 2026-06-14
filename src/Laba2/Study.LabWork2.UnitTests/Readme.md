<a name='assembly'></a>
# Study.LabWork2.UnitTests

## Contents

- [MonitorServiceTests](#T-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests')
  - [CountPrimes_CountsPrimesCorrectly_OnSmallRange()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_CountsPrimesCorrectly_OnSmallRange 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_CountsPrimesCorrectly_OnSmallRange')
  - [CountPrimes_DoesNotThrow_OnValidParameters()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_DoesNotThrow_OnValidParameters 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_DoesNotThrow_OnValidParameters')
  - [CountPrimes_FoundPrimes_AreOrderedAscending()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_FoundPrimes_AreOrderedAscending 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_FoundPrimes_AreOrderedAscending')
  - [CountPrimes_IsIdempotent_OnRepeatedCalls()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_IsIdempotent_OnRepeatedCalls 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_IsIdempotent_OnRepeatedCalls')
  - [CountPrimes_LargeRange_MatchesKnownPrimeTotal()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_LargeRange_MatchesKnownPrimeTotal 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_LargeRange_MatchesKnownPrimeTotal')
  - [CountPrimes_PrimeCount_EqualsFoundPrimesListCount()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_PrimeCount_EqualsFoundPrimesListCount 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_PrimeCount_EqualsFoundPrimesListCount')
  - [CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers')
  - [CountPrimes_ThrowsArgumentException_WhenEndLessThanStart()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_ThrowsArgumentException_WhenEndLessThanStart 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_ThrowsArgumentException_WhenEndLessThanStart')
  - [CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive')
  - [CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes')
  - [GetVersionName_ReturnsExpected()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-GetVersionName_ReturnsExpected 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MonitorServiceTests.GetVersionName_ReturnsExpected')
- [MutexServiceTests](#T-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests')
  - [CountPrimes_CountsPrimesCorrectly_OnSmallRange()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_CountsPrimesCorrectly_OnSmallRange 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_CountsPrimesCorrectly_OnSmallRange')
  - [CountPrimes_DoesNotThrow_OnValidParameters()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_DoesNotThrow_OnValidParameters 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_DoesNotThrow_OnValidParameters')
  - [CountPrimes_FoundPrimes_AreOrderedAscending()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_FoundPrimes_AreOrderedAscending 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_FoundPrimes_AreOrderedAscending')
  - [CountPrimes_IsIdempotent_OnRepeatedCalls()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_IsIdempotent_OnRepeatedCalls 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_IsIdempotent_OnRepeatedCalls')
  - [CountPrimes_LargeRange_MatchesKnownPrimeTotal()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_LargeRange_MatchesKnownPrimeTotal 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_LargeRange_MatchesKnownPrimeTotal')
  - [CountPrimes_PrimeCount_EqualsFoundPrimesListCount()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_PrimeCount_EqualsFoundPrimesListCount 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_PrimeCount_EqualsFoundPrimesListCount')
  - [CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers')
  - [CountPrimes_ThrowsArgumentException_WhenEndLessThanStart()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_ThrowsArgumentException_WhenEndLessThanStart 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_ThrowsArgumentException_WhenEndLessThanStart')
  - [CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive')
  - [CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes')
  - [GetVersionName_ReturnsExpected()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-GetVersionName_ReturnsExpected 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.MutexServiceTests.GetVersionName_ReturnsExpected')
- [SemaphoreServiceTests](#T-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests')
  - [CountPrimes_CountsPrimesCorrectly_OnSmallRange()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_CountsPrimesCorrectly_OnSmallRange 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_CountsPrimesCorrectly_OnSmallRange')
  - [CountPrimes_DoesNotThrow_OnValidParameters()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_DoesNotThrow_OnValidParameters 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_DoesNotThrow_OnValidParameters')
  - [CountPrimes_FoundPrimes_AreOrderedAscending()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_FoundPrimes_AreOrderedAscending 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_FoundPrimes_AreOrderedAscending')
  - [CountPrimes_IsIdempotent_OnRepeatedCalls()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_IsIdempotent_OnRepeatedCalls 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_IsIdempotent_OnRepeatedCalls')
  - [CountPrimes_LargeRange_MatchesKnownPrimeTotal()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_LargeRange_MatchesKnownPrimeTotal 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_LargeRange_MatchesKnownPrimeTotal')
  - [CountPrimes_PrimeCount_EqualsFoundPrimesListCount()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_PrimeCount_EqualsFoundPrimesListCount 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_PrimeCount_EqualsFoundPrimesListCount')
  - [CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers')
  - [CountPrimes_ThrowsArgumentException_WhenEndLessThanStart()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_ThrowsArgumentException_WhenEndLessThanStart 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_ThrowsArgumentException_WhenEndLessThanStart')
  - [CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive')
  - [CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes')
  - [GetVersionName_ReturnsExpected()](#M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-GetVersionName_ReturnsExpected 'Study.LabWork2.UnitTests.Feature.Task1.SubTask1.SemaphoreServiceTests.GetVersionName_ReturnsExpected')

<a name='T-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests'></a>
## MonitorServiceTests `type`

##### Namespace

Study.LabWork2.UnitTests.Feature.Task1.SubTask1

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_CountsPrimesCorrectly_OnSmallRange'></a>
### CountPrimes_CountsPrimesCorrectly_OnSmallRange() `method`

##### Summary

Проверяет корректность подсчёта простых чисел на небольшом диапазоне (2-30).
Ожидается 10 простых чисел. Также проверяет заполнение полей результата.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_DoesNotThrow_OnValidParameters'></a>
### CountPrimes_DoesNotThrow_OnValidParameters() `method`

##### Summary

Проверяет, что вызов CountPrimes при корректных параметрах завершается без исключений.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_FoundPrimes_AreOrderedAscending'></a>
### CountPrimes_FoundPrimes_AreOrderedAscending() `method`

##### Summary

Проверяет, что найденные простые числа в результате упорядочены по возрастанию.
Первым должно быть 2, последнее не должно превышать верхнюю границу диапазона.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_IsIdempotent_OnRepeatedCalls'></a>
### CountPrimes_IsIdempotent_OnRepeatedCalls() `method`

##### Summary

Проверяет, что повторный вызов CountPrimes с теми же параметрами
возвращает идентичный результат (количество и список простых чисел).

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_LargeRange_MatchesKnownPrimeTotal'></a>
### CountPrimes_LargeRange_MatchesKnownPrimeTotal() `method`

##### Summary

Проверяет соответствие подсчёта известному значению для большого диапазона (2-10000).
Известный факт: в этом диапазоне ровно 1229 простых чисел.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_PrimeCount_EqualsFoundPrimesListCount'></a>
### CountPrimes_PrimeCount_EqualsFoundPrimesListCount() `method`

##### Summary

Проверяет, что свойство PrimeCount совпадает с количеством элементов в списке FoundPrimes.
Это гарантирует согласованность данных внутри результата.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers'></a>
### CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers() `method`

##### Summary

Проверяет, что фактическое число созданных потоков-рабочих может быть меньше запрошенного,
если диапазон короткий и часть потокове получает ни одного числа.
Диапазон 2-5 содержит 4 числа, значит реальных потоков будет не больше 4.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_ThrowsArgumentException_WhenEndLessThanStart'></a>
### CountPrimes_ThrowsArgumentException_WhenEndLessThanStart() `method`

##### Summary

Проверяет, что если конец диапазона меньше начала,
метод выбрасывает исключение ArgumentException.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive'></a>
### CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive() `method`

##### Summary

Проверяет, что при передаче неположительного количества потоков (0 или отрицательное)
метод CountPrimes выбрасывает исключение ArgumentOutOfRangeException.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes'></a>
### CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes() `method`

##### Summary

Проверяет, что при использовании нескольких потоков результат остаётся консистентным:
нет дубликатов в списке, количество потоков соответствует запрошенному.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MonitorServiceTests-GetVersionName_ReturnsExpected'></a>
### GetVersionName_ReturnsExpected() `method`

##### Summary

Проверяет, что метод GetVersionName возвращает ожидаемое имя версии "Monitor".

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests'></a>
## MutexServiceTests `type`

##### Namespace

Study.LabWork2.UnitTests.Feature.Task1.SubTask1

##### Summary

Тесты для [MutexService](#T-Study-LabWork2-Feature-Task1-SubTask1-MutexService 'Study.LabWork2.Feature.Task1.SubTask1.MutexService') — подсчёт простых чисел с синхронизацией через Mutex.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_CountsPrimesCorrectly_OnSmallRange'></a>
### CountPrimes_CountsPrimesCorrectly_OnSmallRange() `method`

##### Summary

Проверяет корректность подсчёта простых чисел на небольшом диапазоне (2-30).
Ожидается 10 простых чисел. Mutex должен обеспечить корректную синхронизацию.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_DoesNotThrow_OnValidParameters'></a>
### CountPrimes_DoesNotThrow_OnValidParameters() `method`

##### Summary

Проверяет, что метод не выбрасывает исключений при корректных параметрах.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_FoundPrimes_AreOrderedAscending'></a>
### CountPrimes_FoundPrimes_AreOrderedAscending() `method`

##### Summary

Проверяет, что найденные простые числа отсортированы по возрастанию.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_IsIdempotent_OnRepeatedCalls'></a>
### CountPrimes_IsIdempotent_OnRepeatedCalls() `method`

##### Summary

/// Проверяет, что повторный вызов даёт тот же результат (идемпотентность).

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_LargeRange_MatchesKnownPrimeTotal'></a>
### CountPrimes_LargeRange_MatchesKnownPrimeTotal() `method`

##### Summary

Проверяет соответствие подсчёта известному значению для диапазона 2-10000 (1229 простых чисел).

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_PrimeCount_EqualsFoundPrimesListCount'></a>
### CountPrimes_PrimeCount_EqualsFoundPrimesListCount() `method`

##### Summary

Проверяет согласованность данных: PrimeCount должен равняться размеру списка FoundPrimes.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers'></a>
### CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers() `method`

##### Summary

Проверяет, что при коротком диапазоне фактическое число потоков
не может превышать количество чисел в диапазоне.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_ThrowsArgumentException_WhenEndLessThanStart'></a>
### CountPrimes_ThrowsArgumentException_WhenEndLessThanStart() `method`

##### Summary

Проверяет, что если конец диапазона меньше начала,
метод выбрасывает исключение ArgumentException.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive'></a>
### CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive() `method`

##### Summary

Проверяет, что при передаче неположительного количества потоков
метод CountPrimes выбрасывает исключение ArgumentOutOfRangeException.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes'></a>
### CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes() `method`

##### Summary

Проверяет отсутствие дубликатов при многопоточном подсчёте.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-MutexServiceTests-GetVersionName_ReturnsExpected'></a>
### GetVersionName_ReturnsExpected() `method`

##### Summary

Проверяет, что метод GetVersionName возвращает ожидаемое имя версии "Mutex".

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests'></a>
## SemaphoreServiceTests `type`

##### Namespace

Study.LabWork2.UnitTests.Feature.Task1.SubTask1

##### Summary

Тесты для [SemaphoreService](#T-Study-LabWork2-Feature-Task1-SubTask1-SemaphoreService 'Study.LabWork2.Feature.Task1.SubTask1.SemaphoreService') — подсчёт простых чисел с синхронизацией через Semaphore.
Semaphore ограничивает количество потоков, одновременно имеющих доступ к общему ресурсу.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_CountsPrimesCorrectly_OnSmallRange'></a>
### CountPrimes_CountsPrimesCorrectly_OnSmallRange() `method`

##### Summary

Проверяет корректность подсчёта на малом диапазоне.
Semaphore должен правильно синхронизировать доступ к общему списку.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_DoesNotThrow_OnValidParameters'></a>
### CountPrimes_DoesNotThrow_OnValidParameters() `method`

##### Summary

Проверяет, что метод не выбрасывает исключений при корректных входных данных.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_FoundPrimes_AreOrderedAscending'></a>
### CountPrimes_FoundPrimes_AreOrderedAscending() `method`

##### Summary

Проверяет сортировку найденных простых чисел по возрастанию.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_IsIdempotent_OnRepeatedCalls'></a>
### CountPrimes_IsIdempotent_OnRepeatedCalls() `method`

##### Summary

веряет идемпотентность — повторный вызов даёт тот же результат.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_LargeRange_MatchesKnownPrimeTotal'></a>
### CountPrimes_LargeRange_MatchesKnownPrimeTotal() `method`

##### Summary

Проверяет подсчёт на большом диапазоне 2-10000 (известно 1229 простых чисел).

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_PrimeCount_EqualsFoundPrimesListCount'></a>
### CountPrimes_PrimeCount_EqualsFoundPrimesListCount() `method`

##### Summary

Проверяет согласованность данных между PrimeCount и размером списка FoundPrimes.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers'></a>
### CountPrimes_ThreadCount_MatchesActuallySpawnedWorkers() `method`

##### Summary

Проверяет, что при коротком диапазоне создаётся ровно столько потоков,
сколько чисел в диапазоне (не больше).

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_ThrowsArgumentException_WhenEndLessThanStart'></a>
### CountPrimes_ThrowsArgumentException_WhenEndLessThanStart() `method`

##### Summary

Проверяет, что при некорректном диапазоне (конец меньше начала) выбрасывается исключение.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive'></a>
### CountPrimes_ThrowsArgumentOutOfRange_WhenThreadCountNotPositive() `method`

##### Summary

Проверяет, что при неположительном количестве потоков выбрасывается исключение.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes'></a>
### CountPrimes_WithMultipleThreads_HasUniqueOrderedPrimes() `method`

##### Summary

Проверяет, что при многопоточном подсчёте нет дубликатов в результате.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork2-UnitTests-Feature-Task1-SubTask1-SemaphoreServiceTests-GetVersionName_ReturnsExpected'></a>
### GetVersionName_ReturnsExpected() `method`

##### Summary

Проверяет, что метод GetVersionName возвращает ожидаемое имя версии "Semaphore".

##### Parameters

This method has no parameters.
