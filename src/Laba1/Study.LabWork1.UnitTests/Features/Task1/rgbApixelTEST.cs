using System.Collections.Generic;
using System.IO.Pipelines;
using NUnit.Framework;
using Study.LabWork1.Features.Task1;


namespace Study.LabWork1.UnitTests.Features.Task1
{
    [TestFixture]
    internal class rgbApixelTEST
    {
        #region Тесты конструктора и ограничения пикселей

        [Test]
        public void ConstructorSetColorsCorrect()
        {
            int Red = 10, Green = 100, Blue = 255;
            double Alpha = 0.5;
            var pixel = new RgbaPixel(Red, Green, Blue, Alpha);
            
            Assert.That(pixel.Red, Is.EqualTo(10), "Код красного цвета должен быть равен 10");
            Assert.That(pixel.Green, Is.EqualTo(100), "Код зеленого цвета должен быть равен 100");
            Assert.That(pixel.Blue, Is.EqualTo(255), "Код синего цвета должен быть равен 255");
            Assert.That(pixel.Alpha, Is.EqualTo(0.5), "Код прозрачности должен быть равен 0.5");
        }

        [Test]
        public void ConstructorSetNumbersCorrectWhenOutRange()
        {
            int Red = -100, Green = 100, Blue = 280;
            double Alpha = 2.5;
            var pixel = new RgbaPixel(Red, Green, Blue, Alpha);

            Assert.That(pixel.Red, Is.EqualTo(0), "Код красного цвета должен быть равен 0");
            Assert.That(pixel.Green, Is.EqualTo(100), "Код зеленого цвета должен быть равен 100");
            Assert.That(pixel.Blue, Is.EqualTo(255), "Код синего цвета должен быть равен 255");
            Assert.That(pixel.Alpha, Is.EqualTo(1.0), "Код прозрачности должен быть равен 1");
        }

        #endregion



        #region Тесты оператора +

        [Test]
        public void OperatorSumCorrectlyIfAlphaOutrangeRGBnormal()
        {
            var p1 = new RgbaPixel(100, 100, 200, 0.3);
            var p2 = new RgbaPixel(10, 100, 20, 0.9);

            var result = p1 + p2;

            Assert.That(result.Red, Is.EqualTo(110), "Сумма равна 110");
            Assert.That(result.Green, Is.EqualTo(200), "Сумма равна 200");
            Assert.That(result.Blue, Is.EqualTo(220), "Сумма равна 220");
            Assert.That(result.Alpha, Is.EqualTo(1.0), "Сумма равна 1");
        }

        [Test]
        public void OperatorSumCorrectlyIfRGBOutrangeAlphanormal()
        {
            var p1 = new RgbaPixel(100, 100, 200, 0.3);
            var p2 = new RgbaPixel(300, 20, 199, 0.1);

            var result = p1 + p2;

            Assert.That(result.Red, Is.EqualTo(255), "Сумма равна 255");
            Assert.That(result.Green, Is.EqualTo(120), "Сумма равна 120");
            Assert.That(result.Blue, Is.EqualTo(255), "Сумма равна 255");
            Assert.That(result.Alpha, Is.EqualTo(0.4), "Сумма равна 0.4");
        }

        #endregion

        #region Тесты оператора -

        [Test]
        public void OperatorSubtrCorrectlyIfAlphaOutrangeRGBnormal()
        {
            var p1 = new RgbaPixel(100, 100, 200, 0.3);
            var p2 = new RgbaPixel(10, 100, 20, 0.9);

            var result = p1 - p2;

            Assert.That(result.Red, Is.EqualTo(90), "Разность равна 110");
            Assert.That(result.Green, Is.EqualTo(0), "Разность равна 0");
            Assert.That(result.Blue, Is.EqualTo(180), "Разность равна 180");
            Assert.That(result.Alpha, Is.EqualTo(0.0), "Разность равна 0");
        }

        [Test]
        public void OperatorSubtrCorrectlyIfRGBOutrangeAlphanormal()
        {
            var p1 = new RgbaPixel(100, 100, 500, 0.3);
            var p2 = new RgbaPixel(300, 20, 100, 0.1);

            var result = p1 - p2;

            Assert.That(result.Red, Is.EqualTo(0), "Разность равна 0");
            Assert.That(result.Green, Is.EqualTo(80), "Разность равна 80");
            Assert.That(result.Blue, Is.EqualTo(155), "Разность равна 155");
            Assert.That(result.Alpha, Is.EqualTo(0.2).Within(0.0001), "Разность равна 0.2");
        }
        #endregion

        #region Тесты оператора * на скаляр

        [Test]
        public void OperatorMultiplyLeftNRightSideCorrectly()
        {
            var p1 = new RgbaPixel(100, 50, 200, 0.6);
            var result = p1 * 2;
            Assert.That(result.Red, Is.EqualTo(200), "Произведение равно 200");
            Assert.That(result.Green, Is.EqualTo(100), "Произведение равно 100");
            Assert.That(result.Blue, Is.EqualTo(255), "Произведение равно 255");
            Assert.That(result.Alpha, Is.EqualTo(1.0).Within(0.0001), "Произведение равно 1");

            result = 1.5 * p1;
            Assert.That(result.Red, Is.EqualTo(150), "Произведение равно 150");
            Assert.That(result.Green, Is.EqualTo(75), "Произведение равно 100");
            Assert.That(result.Blue, Is.EqualTo(255), "Произведение равно 255");
            Assert.That(result.Alpha, Is.EqualTo(0.9).Within(0.0001), "Произведение равно 0.9");

        }


        #endregion

        #region Тесты оператора / на скаляр

        [Test]
        public void OperatorDivisionCorrectly()
        {
            var p1 = new RgbaPixel(-100, 50, 600, 0.5);
            var result = (p1 / 2);
            Assert.That(result.Red, Is.EqualTo(0), "Частное равно 0");
            Assert.That(result.Green, Is.EqualTo(25), "Частное равно 25");
            Assert.That(result.Blue, Is.EqualTo(127), "Частное равно 127");
            Assert.That(result.Alpha, Is.EqualTo(0.25).Within(0.0001), "Частное равно 0.25");
        }


        #endregion

        #region Тесты оператора * пикселя на пиксель 

        [Test]
        public void OperatorMultiplyPixelOnPixelCorrectly()
        {

                //Малые числа
                var small1 = new RgbaPixel(10, 20, 30, 0.2);
                var small2 = new RgbaPixel(5, 10, 8, 0.2);
                var smallResult = small1 * small2;

 
                Assert.That(smallResult.Red, Is.EqualTo(50), "Произведение равно 50");
                Assert.That(smallResult.Green, Is.EqualTo(200), "Произведение равно 200");
                Assert.That(smallResult.Blue, Is.EqualTo(240), "Произведение равно 240");
                Assert.That(smallResult.Alpha, Is.EqualTo(0.04).Within(0.0001), "Произведение равно 0.04");

                //Большие числа (нормализованное умножение)
                var large1 = new RgbaPixel(200, 150, 100, 1.0);
                var large2 = new RgbaPixel(100, 200, 150, 1.0);
                var largeResult = large1 * large2;

                Assert.That(largeResult.Red, Is.EqualTo(78), "Произведение равно 78");
                Assert.That(largeResult.Green, Is.EqualTo(117), "Произведение равно 117");
                Assert.That(largeResult.Blue, Is.EqualTo(58), "Произведение равно 58");
                Assert.That(largeResult.Alpha, Is.EqualTo(1.0).Within(0.0001), "Произведение равно 1");

        }



        #endregion

        #region Тесты оператора равенства(неравенства)

        [Test]
        public void OperatorEqualityNNonequalityCorrectly()
        {
                var p1 = new RgbaPixel(100, 150, 200, 0.5);
                var p2 = new RgbaPixel(100, 150, 200, 0.5);
                var p3 = new RgbaPixel(100, 150, 200, 0.6);
                var p4 = new RgbaPixel(255, 150, 200, 0.5);

                Assert.That(p1 == p2, Is.True);
                Assert.That(p1 == p3, Is.False);
                Assert.That(p1 == p4, Is.False);
                Assert.That(p1 != p3, Is.True);
                Assert.That(p1 != p2, Is.False);
            
        }

        #endregion
    }
}
