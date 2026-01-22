using System;
using System.Collections.Generic;
using System.Linq;
using VectorDemo;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ДЕМОНСТРАЦИЯ РАБОТЫ С ВЕКТОРАМИ");

        try
        {
            // 1. Создание векторов разными способами
            Console.WriteLine("\n1. Создание векторов:");

            // Способ 1: через конструктор
            Vector v1 = new Vector(1, 6, 3);
            Console.WriteLine($"v1 = {v1}, Размерность = {v1.Dimension}, Длина = {v1.Magnitude:F2}");

            // Способ 2: через статический метод генерации
            Vector v2 = Vector.GenerateRandom(3, -5, 5);
            Console.WriteLine($"v2 = {v2}, Размерность = {v2.Dimension}, Длина = {v2.Magnitude:F2}");

            // Способ 3: еще один вектор
            Vector v3 = new Vector(4, 5, 6);
            Console.WriteLine($"v3 = {v3}, Размерность = {v3.Dimension}, Длина = {v3.Magnitude:F2}");

            // 2. Операции с векторами
            Console.WriteLine("\n2. Операции с векторами:");

            Vector sum = v1 + v3;
            Console.WriteLine($"v1 + v3 = {sum}");

            Vector diff = v3 - v1;
            Console.WriteLine($"v3 - v1 = {diff}");

            Vector scaled = v1 * 2.5;
            Console.WriteLine($"v1 * 2.5 = {scaled}");

            double dotProduct = v1.DotProduct(v3);
            Console.WriteLine($"Скалярное произведение v1 и v3 = {dotProduct:F2}");

            double distance = v1.DistanceTo(v3);
            Console.WriteLine($"Расстояние между v1 и v3 = {distance:F2}");

            // 3. Работа с Solver
            Console.WriteLine("\n3. Работа с Solver:");

            Solver solver = new Solver();

            // Добавляем векторы
            solver.AddVector(v1);
            solver.AddVector(v2);
            solver.AddVector(v3);
            solver.AddVector(new Vector(7, 8, 9));
            solver.AddVector(new Vector(-1, -2, -3));

            Console.WriteLine("Исходные векторы:");
            solver.PrintAllVectors();

            // Вычисляем средний вектор
            Vector mean = solver.CalculateMean();
            Console.WriteLine($"\nСредний вектор: {mean}, Длина = {mean.Magnitude:F2}");

            // Ищем ближайший и дальний вектор к среднему
            Vector nearest = solver.FindNearest(mean);
            Vector farthest = solver.FindFarthest(mean);
            Console.WriteLine($"Ближайший к среднему: {nearest}");
            Console.WriteLine($"Дальний от среднего: {farthest}");

            // 4. Ключевая проверка - нормализация
            Console.WriteLine("\n4. Нормализация всех векторов:");
            solver.NormalizeAll();

            Console.WriteLine("Векторы после нормализации:");
            solver.PrintAllVectors();

            // Проверка, что все векторы имеют длину 1 (с небольшой погрешностью)
            Console.WriteLine("\nПроверка длин (должны быть близки к 1):");
            double tolerance = 1e-10;
            bool allNormalized = true;

            for (int i = 0; i < solver.Count; i++)
            {
                double magnitude = solver.GetVector(i).Magnitude;
                bool isNormalized = Math.Abs(magnitude - 1.0) < tolerance;
                Console.WriteLine($"  Вектор {i}: длина = {magnitude:F10}, нормализован = {isNormalized}");
                allNormalized &= isNormalized;
            }

            Console.WriteLine($"\nВсе векторы нормализованы: {allNormalized}");
            Console.WriteLine("");

            // 5. Обработка исключительных ситуаций
            Console.WriteLine("\n5. Проверка обработки исключений:");

            try
            {
                // Попытка создать вектор нулевой размерности
                Vector invalid = new Vector();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ожидаемое исключение при попытке создать вектор нулевой размерности: {ex.Message}");
            }

            try
            {
                // Попытка сложить векторы разной размерности
                Vector a = new Vector(1, 2);
                Vector b = new Vector(1, 2, 3);
                Vector c = a + b;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ожидаемое исключение при попытке сложить векторы разной размерности: {ex.Message}");
            }

            try
            {
                // Попытка работать с пустым Solver
                Solver emptySolver = new Solver();
                emptySolver.CalculateMean();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ожидаемое исключение при попытке работать с пустым Solver: {ex.Message}");
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
        }

        Console.WriteLine("\nПРОГРАММА ЗАВЕРШЕНА");
    }
}