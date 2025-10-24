using Microsoft.Analytics.Interfaces;
using Microsoft.Analytics.Interfaces.Streaming;
using Microsoft.Analytics.Types.Sql;
using System;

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
        /// Умножает два числа.
        /// </summary>
        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Делит первое число на второе.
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
        /// Проверяет, является ли число простым.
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
        /// Возведение числа в степень.
        /// </summary>
        /// <param name="number">Основание</param>
        /// <param name="power">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        public static double Power(double number, double power)
        {
            if (power == 0)
                return 1;
            if (number == 0 && power > 0)
                return 0;
            if (number == 0 && power < 0)
                throw new ArgumentException("Невозможно возвести 0 в отрицательную степень");
            return Math.Pow(number, power);
        }

        /// <summary>
        /// Вычисление факториала числа.
        /// </summary>
        /// <param name="n">Неотрицательное целое число</param>
        /// <returns>Факториал числа</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном или слишком большом аргументе</exception>
        public static long Factorial(int n)
        {
            // Проверка на отрицательное число
            if (n < 0)
            {
                throw new ArgumentException("Факториал определен только для неотрицательных чисел.", nameof(n));
            }

            // Проверка на переполнение (максимум 20! помещается в long)
            if (n > 20)
            {
                throw new ArgumentException("Слишком большое число для вычисления факториала (n > 20). Используйте более высокую точность.", nameof(n));
            }

            // Базовые случаи
            if (n == 0 || n == 1)
                return 1;

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                checked // Включение проверки переполнения
                {
                    result *= i;
                }
            }
            return result;
        }

        /// <summary>
        /// Решение квадратного уравнения.
        /// </summary>
        /// <param name="a">Коэффициент при x в квадрате</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <param name="x1">Первый корень уравнения</param>
        /// <param name="x2">Второй корень уравнения</param>
        /// <returns>True если есть действительные корни, иначе False</returns>
        /// <exception cref="ArgumentException">Выбрасывается если a = 0 и b = 0 (уравнение не определено)</exception>
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            // Проверка на нулевые коэффициенты
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        // Уравнение вида 0x^2 + 0x + 0 = 0 (бесконечное число решений)
                        throw new ArgumentException("Уравнение не определено (все коэффициенты равны нулю).", nameof(a));
                    }
                    // Линейное уравнение: bx + c = 0
                    x1 = -c / b;
                    return true;
                }
                // Линейное уравнение: bx + c = 0
                x1 = -c / b;
                return true;
            }

            // Вычисление дискриминанта
            double discriminant = b * b - 4 * a * c;
            if (discriminant < 0)
            {
                return false;
            }
            else if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                double sqrtDiscriminant = Math.Sqrt(discriminant);
                x1 = (-b - sqrtDiscriminant) / (2 * a);
                x2 = (-b + sqrtDiscriminant) / (2 * a);
                return true;
            }
        }
    }
}