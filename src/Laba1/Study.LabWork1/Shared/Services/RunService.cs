using Study.LabWork1.Features.Task1;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1() {

        Console.WriteLine("\n--------Задание 1--------\n");


        Console.WriteLine("Вид пикселя в формате rgba и HEX");
        var pixel1 = new RgbaPixel(100, 150, 200, 0.5);
        Console.WriteLine($"RGBA пиксель: {pixel1}");
        Console.WriteLine($"HEX: {pixel1.ToHexWithAlpha()}");
        Console.WriteLine();

        Console.WriteLine("Что будет если вписать недопустимые параметры");
        var pixel2 = new RgbaPixel(300, -50, 150, 2.5);
        Console.WriteLine($"300, -50, 150, 2.5 ---> {pixel2}");
        Console.WriteLine();

     
        Console.WriteLine("Сложение пикселей");
        var p1 = new RgbaPixel(100, 100, 100, 0.3);
        var p2 = new RgbaPixel(200, 50, 80, 0.4);
        var sum = p1 + p2;
        Console.WriteLine($"{p1} + {p2} = {sum}");
        Console.WriteLine();

        Console.WriteLine("Вычитание пикселей");
        var diff = p2 - p1;
        Console.WriteLine($"{p2} - {p1} = {diff}");
        Console.WriteLine();

  
        Console.WriteLine("Умножение на скаляр");
        var pixel3 = new RgbaPixel(100, 150, 200, 0.5);
        var scaled = pixel3 * 2;
        var scaledLeft = 1.5 * pixel3;
        Console.WriteLine($"{pixel3} * 2 = {scaled}");
        Console.WriteLine($"1.5 * {pixel3} = {scaledLeft}");
        Console.WriteLine();

 
        Console.WriteLine("Деление на скаляр");
        var divided = pixel3 / 2;
        Console.WriteLine($"{pixel3} / 2 = {divided}");
        Console.WriteLine();


        Console.WriteLine("Умножение пикселя на пиксель");
        var small1 = new RgbaPixel(10, 20, 30, 1.0);
        var small2 = new RgbaPixel(5, 10, 8, 1.0);
        var product = small1 * small2;
        Console.WriteLine($"{small1} * {small2} = {product}");
        Console.WriteLine();

        // Пример 8: Сравнение пикселей
        Console.WriteLine("Сравнение пикселей");
        var a = new RgbaPixel(100, 150, 200, 0.5);
        var b = new RgbaPixel(100, 150, 200, 0.5);
        var c = new RgbaPixel(100, 150, 200, 0.6);
        Console.WriteLine($"{a} == {b} → {a == b}");
        Console.WriteLine($"{a} == {c} → {a == c}");
        Console.WriteLine($"{a} != {c} → {a != c}");
        Console.WriteLine();

    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
