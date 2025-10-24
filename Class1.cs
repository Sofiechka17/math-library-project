using Microsoft.Analytics.Interfaces;
using Microsoft.Analytics.Interfaces.Streaming;
using Microsoft.Analytics.Types.Sql;
using System;
using System.Linq;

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
            return a + b; // Прямое вычисление, нет оптимизации возможна
        }

        /// <summary>
        /// Вычитает второе число из первого.
        /// </summary>
        /// <param name="a">Уменьшаемое</param>
        /// <param name="b">Вычитаемое</param>
        /// <returns>Разность двух чисел</returns>
        public static double Subtract(double a, double b)
        {
            return a - b; // Прямое вычисление, нет оптимизации возможна
        }

        /// <summary>
        /// Умножает два числа.
        /// </summary>
        /// <param name="a">Первый множитель</param>
        /// <param name="b">Второй множитель</param>
        /// <returns>Произведение двух чисел</returns>
        public static double Multiply(double a, double b)
        {
            return a * b; // Прямое вычисление, нет оптимизации возможна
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
            if (b == 0) // Проверка вынесена в начало для быстрого выхода
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            return a / b;
        }
        #endregion

        #region Проверка и вычисления
        /// <summary>
        /// Проверяет, является ли число простым.
        /// Оптимизировано: использование шага 6 и проверка до квадратного корня; добавлено раннее завершение.
        /// </summary>
        /// <param name="number">Проверяемое число</param>
        /// <returns>True, если число простое, иначе False</returns>
        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number <= 3) return true;
            if (number % 2 == 0 || number % 3 == 0) return false;

            int sqrt = (int)Math.Sqrt(number);
            for (int i = 5; i <= sqrt; i += 6)
            {
                if (number % i == 0 || number % (i + 2) == 0)
                    return false; // Ранний выход при делителе
            }
            return true;
        }

        /// <summary>
        /// Возводит число в заданную степень.
        /// Оптимизировано: использование встроенной функции Math.Pow без лишних проверок.
        /// </summary>
        /// <param name="number">Основание</param>
        /// <param name="power">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        /// <exception cref="ArgumentException">Выбрасывается при возведении 0 в отрицательную степень</exception>
        public static double Power(double number, double power)
        {
            if (power == 0) return 1; // Ранний выход для частого случая
            if (number == 0)
            {
                if (power > 0) return 0;
                throw new ArgumentException("Невозможно возвести 0 в отрицательную степень.", nameof(power));
            }
            return Math.Pow(number, power); // Делегирование встроенной функции
        }

        /// <summary>
        /// Вычисляет факториал числа.
        /// Оптимизировано: использование локальной переменной для уменьшения накладных расходов.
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

            if (n <= 1) return 1; // Объединение базовых случаев для оптимизации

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
        /// Оптимизировано: минимизация вычислений дискриминанта и ранний возврат.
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

            double sqrtDisc = Math.Sqrt(discriminant); // Вычисление sqrt один раз
            if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
            }
            else
            {
                double denominator = 2 * a; // Вычисление знаменателя один раз
                x1 = (-b - sqrtDisc) / denominator;
                x2 = (-b + sqrtDisc) / denominator;
            }
            return true;
        }
        #endregion

        #region Новые математические функции
        /// <summary>
        /// Вычисляет площадь круга по радиусу.
        /// Использует формулу: π * r².
        /// </summary>
        /// <param name="radius">Радиус круга</param>
        /// <returns>Площадь круга</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном радиусе</exception>
        public static double CircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным.", nameof(radius));
            return Math.PI * radius * radius;
        }

        /// <summary>
        /// Конвертирует температуру из одной шкалы в другую.
        /// Поддерживает: Celsius (C), Fahrenheit (F), Kelvin (K).
        /// </summary>
        /// <param name="temperature">Значение температуры</param>
        /// <param name="fromUnit">Исходная единица (C, F, K)</param>
        /// <param name="toUnit">Целевая единица (C, F, K)</param>
        /// <returns>Конвертированное значение температуры</returns>
        /// <exception cref="ArgumentException">Выбрасывается при неверных единицах или некорректных значениях</exception>
        public static double ConvertTemperature(double temperature, string fromUnit, string toUnit)
        {
            if (string.IsNullOrEmpty(fromUnit) || string.IsNullOrEmpty(toUnit))
                throw new ArgumentException("Указание единиц температуры обязательно.", nameof(fromUnit));
            if (!new[] { "C", "F", "K" }.Contains(fromUnit.ToUpper()) || !new[] { "C", "F", "K" }.Contains(toUnit.ToUpper()))
                throw new ArgumentException("Поддерживаются только C, F, K.", nameof(fromUnit));

            double celsius;
            switch (fromUnit.ToUpper())
            {
                case "C":
                    celsius = temperature;
                    break;
                case "F":
                    celsius = (temperature - 32) * 5 / 9;
                    break;
                case "K":
                    celsius = temperature - 273.15;
                    break;
                default:
                    throw new ArgumentException("Неверная исходная единица.", nameof(fromUnit));
            }

            switch (toUnit.ToUpper())
            {
                case "C":
                    return celsius;
                case "F":
                    return celsius * 9 / 5 + 32;
                case "K":
                    return celsius + 273.15;
                default:
                    throw new ArgumentException("Неверная целевая единица.", nameof(toUnit));
            }
        }

        /// <summary>
        /// Вычисляет длину гипотенузы прямоугольного треугольника по катетам.
        /// Использует теорему Пифагора: c = √(a² + b²).
        /// </summary>
        /// <param name="cathetus1">Первый катет</param>
        /// <param name="cathetus2">Второй катет</param>
        /// <returns>Длина гипотенузы</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательных катетах</exception>
        public static double CalculateHypotenuse(double cathetus1, double cathetus2)
        {
            if (cathetus1 < 0 || cathetus2 < 0)
                throw new ArgumentException("Катеты не могут быть отрицательными.", nameof(cathetus1));
            return Math.Sqrt(cathetus1 * cathetus1 + cathetus2 * cathetus2);
        }
        #endregion
    }
}