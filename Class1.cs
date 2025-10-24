using Microsoft.Analytics.Interfaces;
using Microsoft.Analytics.Interfaces.Streaming;
using Microsoft.Analytics.Types.Sql;
using System;

namespace MathLibrary
{
    /// <summary>
    /// Основной класс математической библиотеки.
    /// Предоставляет методы для арифметических операций, проверки чисел и решения уравнений.
    /// </summary>
    public class Calculator
    {
        #region Базовые арифметические операции
        /// <summary>
        /// Складывает два числа.
        /// </summary>
        /// <param name="a">Первое слагаемое</param>
        /// <param name="b">Второе слагаемое</param>
        /// <returns>Сумма двух чисел</returns>
        public static double Add(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Вычитает второе число из первого.
        /// </summary>
        /// <param name="a">Уменьшаемое</param>
        /// <param name="b">Вычитаемое</param>
        /// <returns>Разность двух чисел</returns>
        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        /// <summary>
        /// Умножает два числа.
        /// </summary>
        /// <param name="a">Первый множитель</param>
        /// <param name="b">Второй множитель</param>
        /// <returns>Произведение двух чисел</returns>
        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Делит первое число на второе.
        /// </summary>
        /// <param name="a">Делимое</param>
        /// <param name="b">Делитель</param>
        /// <returns>Результат деления</returns>
        /// <exception cref="DivideByZeroException">Выбрасывается при делении на ноль</exception>
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }
            return a / b;
        }
        #endregion

        #region Проверка и вычисления
        /// <summary>
        /// Проверяет, является ли число простым.
        /// Оптимизировано: использование шага 6 и проверка до квадратного корня.
        /// </summary>
        /// <param name="number">Проверяемое число</param>
        /// <returns>True, если число простое, иначе False</returns>
        public static bool IsPrime(int number)
        {
            // Быстрая проверка на отрицательные и малые числа
            if (number <= 1) return false;
            if (number <= 3) return true;
            if (number % 2 == 0 || number % 3 == 0) return false;

            // Оптимизация: проверка только чисел вида 6k ± 1 до sqrt(number)
            int sqrt = (int)Math.Sqrt(number);
            for (int i = 5; i <= sqrt; i += 6)
            {
                if (number % i == 0 || number % (i + 2) == 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Возводит число в заданную степень.
        /// </summary>
        /// <param name="number">Основание</param>
        /// <param name="power">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        /// <exception cref="ArgumentException">Выбрасывается при возведении 0 в отрицательную степень</exception>
        public static double Power(double number, double power)
        {
            if (power == 0) return 1;
            if (number == 0 && power > 0) return 0;//
            if (number == 0 && power < 0)
                throw new ArgumentException("Невозможно возвести 0 в отрицательную степень.", nameof(power));
            return Math.Pow(number, power);
        }

        /// <summary>
        /// Вычисляет факториал числа.
        /// Оптимизировано: использование рекурсии с мемоизацией не требуется для малых n.
        /// надеюсь последнее изменение
        /// </summary>
        /// <param name="n">Неотрицательное целое число</param>
        /// <returns>Факториал числа</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном или слишком большом аргументе</exception>
        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел.", nameof(n));
            if (n > 20)
                throw new ArgumentException("Слишком большое число для вычисления факториала (n > 20). Используйте более высокую точность.", nameof(n));
            if (n == 0 || n == 1) return 1;

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                checked
                {
                    result *= i;
                }
            }
            return result;
        }
        #endregion

        #region Решение уравнений
        /// <summary>
        /// Решает квадратное уравнение ax² + bx + c = 0.
        /// </summary>
        /// <param name="a">Коэффициент при x²</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <param name="x1">Первый корень</param>
        /// <param name="x2">Второй корень</param>
        /// <returns>True, если есть действительные корни, иначе False</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если уравнение не определено (a = 0 и b = 0)</exception>
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                        throw new ArgumentException("Уравнение не определено (все коэффициенты равны нулю).", nameof(a));
                    x1 = -c / b;
                    return true;
                }
                x1 = -c / b;
                return true;
            }

            double discriminant = b * b - 4 * a * c;
            if (discriminant < 0) return false;
            if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }

            double sqrtDiscriminant = Math.Sqrt(discriminant);
            x1 = (-b - sqrtDiscriminant) / (2 * a);
            x2 = (-b + sqrtDiscriminant) / (2 * a);
            return true;
        }
        #endregion
    }
}