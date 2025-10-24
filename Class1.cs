using Microsoft.Analytics.Interfaces;
using Microsoft.Analytics.Interfaces.Streaming;
using Microsoft.Analytics.Types.Sql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MathLibrary
{
    /// <summary>
    /// Основной класс математической библиотеки.
    /// Содержит методы для базовых арифметических операций и проверки чисел.
    /// </summary>
    public class Calculator
    {
        /// <summary> 
        /// Складывает два числа.
        /// </summary>
        public static double Add(double a, double b)
        {
            return a + b;
        }

        /// <summary> 
        /// Вычитает второе число из первого.
        /// </summary>
        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        /// <summary> 
        /// Умножает два числа
        /// </summary>
        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        /// <summary> 
        /// Делит первое число на второе
        /// </summary>
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю");
            }
            return a / b;
        }

        /// <summary> 
        /// Проверяет, является ли число простым
        /// </summary>
        public static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;

            if (number <= 3)
                return true;

            if (number % 2 == 0 || number % 3 == 0)
                return false;

            for (int i = 5; i * i <= number; i += 6)
            {
                if (number % i == 0 || number % (i + 2) == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Возведение числа в степень
        /// </summary>
        /// <param name="number">Основание</param>
        /// <param name="power">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        public static double Power(double number, double power)
        {
            // Обработка особых случаев
            if (power == 0)
                return 1;
            if (number == 0 && power > 0)
                return 0;
            if (number == 0 && power < 0)
                throw new ArgumentException("Невозможно возвести 0 в отрицательную степень");

            return Math.Pow(number, power);
        }

        /// <summary>
        /// Вычисление факториала числа
        /// </summary>
        /// <param name="n">Неотрицательное целое число</param>
        /// <returns>Факториал числа</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном аргументе</exception>
        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел");

            if (n == 0 || n == 1)
                return 1;

            // Проверка на переполнение
            if (n > 20)
                throw new ArgumentException("Слишком большое число для вычисления факториала (n > 20)");

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        /// <summary>
        /// Решение квадратного уравнения 
        /// </summary>
        /// <param name="a">Коэффициент при х в квадрате</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <param name="x1">Первый корень уравнения</param>
        /// <param name="x2">Второй корень уравнения</param>-
        /// <returns>True если есть действительные корни, иначе False</returns>
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            // Проверка на линейное уравнение
            if (a == 0)
            {
                if (b == 0)
                {
                    return c == 0;
                }
                // Линейное уравнение: bx + c = 0
                x1 = -c / b;
                return true;
            }

            // Вычисление дискриминанта
            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
            {
                // Действительных корней нет
                return false;
            }
            else if (discriminant == 0)
            {
                // Один корень (кратности 2)
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                // Два различных корня
                double sqrtDiscriminant = Math.Sqrt(discriminant);
                x1 = (-b - sqrtDiscriminant) / (2 * a);
                x2 = (-b + sqrtDiscriminant) / (2 * a);
                return true;
            }
        }
    } 
}