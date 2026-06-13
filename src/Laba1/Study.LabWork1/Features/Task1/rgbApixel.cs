using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

[assembly:InternalsVisibleTo("Study.LabWork1.UnitTests")]

namespace Study.LabWork1.Features.Task1
{
    internal class RgbaPixel
    {


        private byte red;
        private byte green;
        private byte blue;
        private double alpha;



        //Ограничения значений (для цветов байт(входит в 0-255), для прозрачности с плавающей точкой с высокой точностью( 0-1 )) 
        private static byte ByteValue(int value)
        {
            if (value < 0) return 0;
            if (value > 255) return 255;
            return (byte)value;
        }

        private static double AlphaValue(double value)
        {
            if (value < 0) return 0;
            if (value > 1) return 1;
            return value;
        }

        public RgbaPixel(int Red, int Green, int Blue, double Alpha)
            {
                red = ByteValue(Red);
                green = ByteValue(Green);
                blue = ByteValue(Blue);
                alpha = AlphaValue(Alpha);
            }


            public byte Red => red;
            public byte Green => green;
            public byte Blue => blue;
            public double Alpha => alpha;

 
            private static RgbaPixel CreateClamped(int r, int g, int b, double a)
            {
                return new RgbaPixel(r, g, b, a);
            }

        //-----------------------------------------Перегрузки-------------------------------------------


        // Сложение пикселей
        public static RgbaPixel operator +(RgbaPixel p1, RgbaPixel p2)
            {
                if (p1 is null || p2 is null)
                    throw new ArgumentNullException();

                return CreateClamped(
                    p1.red + p2.red,
                    p1.green + p2.green,
                    p1.blue + p2.blue,
                    p1.alpha + p2.alpha
                );
            }

            // Вычитание пикселей
            public static RgbaPixel operator -(RgbaPixel p1, RgbaPixel p2)
            {
                if (p1 is null || p2 is null)
                    throw new ArgumentNullException();

                return CreateClamped(
                    p1.red - p2.red,
                    p1.green - p2.green,
                    p1.blue - p2.blue,
                    p1.alpha - p2.alpha
                );
            }

            // Умножение на скаляр справа
            public static RgbaPixel operator *(RgbaPixel p, double scalar)
            {
                if (p is null)
                    throw new ArgumentNullException();

                return CreateClamped(
                    (int)(p.red * scalar),
                    (int)(p.green * scalar),
                    (int)(p.blue * scalar),
                    p.alpha * scalar
                );
            }

            // Умножение на скаляр слева
            public static RgbaPixel operator *(double scalar, RgbaPixel p)
            {
                return p * scalar;
            }

            //Умножение пикселя на пиксель
            public static RgbaPixel operator *(RgbaPixel p1, RgbaPixel p2)
            {
                if (p1 is null || p2 is null)
                    throw new ArgumentNullException();

                return CreateClamped(
                    p1.red * p2.red > 255 ? (int)(p1.red * (p2.red / 255.0)) : p1.red * p2.red,
                    p1.green * p2.green > 255 ? (int)(p1.green * (p2.green / 255.0)) : p1.green * p2.green,
                    p1.blue * p2.blue > 255 ? (int)(p1.blue * (p2.blue / 255.0)) : p1.blue * p2.blue,
                    p1.alpha * p2.alpha
                );
            }

            //Деление на скаляр
            public static RgbaPixel operator /(RgbaPixel p, double scalar)
                {
                    if (p is null)
                        throw new ArgumentNullException();

                    if (Math.Abs(scalar) < double.Epsilon)
                        throw new DivideByZeroException("Деление на ноль");

                    return CreateClamped(
                        (int)(p.red / scalar), (int)(p.green / scalar),
                    (int)(p.blue / scalar),
                    p.alpha / scalar
                );
            }

            //Проверка на равенство
            public static bool operator ==(RgbaPixel p1, RgbaPixel p2)
            {
                if (ReferenceEquals(p1, p2)) return true;
                if (p1 is null || p2 is null) return false;

                return p1.red == p2.red &&
                       p1.green == p2.green &&
                       p1.blue == p2.blue &&
                       Math.Abs(p1.alpha - p2.alpha) < (0.0001);
            }

            //Проверка на неравенство
            public static bool operator !=(RgbaPixel p1, RgbaPixel p2)
            {
                return !(p1 == p2);
            }

        //----------------Настройка вывода------------------------

        //Вывод в формате rgba(r, g, b, a)
        public override string ToString()
        {
            return $"rgba({red}, {green}, {blue}, {Math.Round(alpha, 4)})";
        }


        //Вывод в HEX-формате
        public string ToHexWithAlpha()
        {
            byte alphaByte = (byte)(alpha * 255);
            return $"#{red:X2}{green:X2}{blue:X2}{alphaByte:X2}";
        }

     }
}
