using System;
using System.Collections.Generic;
using System.Text;

namespace VectorDemo
{
    // Класс Vector - неизменяемый вектор данных
    public class Vector
    {
        private readonly double[] coordinates; // Неизменяемый массив координат

        // Конструктор, принимающий координаты
        public Vector(params double[] coords)
        {
            if (coords == null || coords.Length == 0)
                throw new ArgumentException("Вектор должен иметь хотя бы одну координату");

            coordinates = new double[coords.Length];
            Array.Copy(coords, coordinates, coords.Length);
        }

        // Свойство Dimension (размерность)
        public int Dimension => coordinates.Length; // Количество координат

        // Индексатор для чтения координат по индексу
        public double this[int index]
        {
            get
            {
                if (index < 0 || index >= Dimension)
                    throw new IndexOutOfRangeException($"Индекс {index} выходит за границы вектора размерности {Dimension}");
                return coordinates[index];
            }
        }

        // Свойство Magnitude для вычисления длины вектора
        public double Magnitude
        {
            get
            {
                double sum = 0;
                for (int i = 0; i < Dimension; i++)
                {
                    sum += coordinates[i] * coordinates[i];
                }
                return Math.Sqrt(sum);
            }
        }

        // Метод для получения нормализованного вектора
        public Vector Normalized()
        {
            double magnitude = Magnitude;
            if (magnitude == 0)
                throw new InvalidOperationException("Невозможно нормализовать нулевой вектор");

            double[] normalizedCoords = new double[Dimension];
            for (int i = 0; i < Dimension; i++)
            {
                normalizedCoords[i] = coordinates[i] / magnitude;
            }
            return new Vector(normalizedCoords);
        }

        // Скалярное произведение
        public double DotProduct(Vector other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            if (Dimension != other.Dimension)
                throw new ArgumentException("Векторы должны иметь одинаковую размерность");

            double result = 0;
            for (int i = 0; i < Dimension; i++)
            {
                result += coordinates[i] * other.coordinates[i];
            }
            return result;
        }

        // Евклидово расстояние между векторами
        public double DistanceTo(Vector other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            if (Dimension != other.Dimension)
                throw new ArgumentException("Векторы должны иметь одинаковую размерность");

            double sum = 0;
            for (int i = 0; i < Dimension; i++)
            {
                double diff = coordinates[i] - other.coordinates[i];
                sum += diff * diff;
            }
            return Math.Sqrt(sum);
        }

        // Перегрузка оператора сложения
        public static Vector operator +(Vector v1, Vector v2)
        {
            if (v1 == null || v2 == null)
                throw new ArgumentNullException(v1 == null ? nameof(v1) : nameof(v2));
            if (v1.Dimension != v2.Dimension)
                throw new ArgumentException("Векторы должны иметь одинаковую размерность");

            double[] result = new double[v1.Dimension];
            for (int i = 0; i < v1.Dimension; i++)
            {
                result[i] = v1.coordinates[i] + v2.coordinates[i];
            }
            return new Vector(result);
        }

        // Перегрузка оператора вычитания
        public static Vector operator -(Vector v1, Vector v2)
        {
            if (v1 == null || v2 == null)
                throw new ArgumentNullException(v1 == null ? nameof(v1) : nameof(v2));
            if (v1.Dimension != v2.Dimension)
                throw new ArgumentException("Векторы должны иметь одинаковую размерность");

            double[] result = new double[v1.Dimension];
            for (int i = 0; i < v1.Dimension; i++)
            {
                result[i] = v1.coordinates[i] - v2.coordinates[i];
            }
            return new Vector(result);
        }

        // Перегрузка оператора умножения на число (вектор * число)
        public static Vector operator *(Vector v, double scalar)
        {
            if (v == null)
                throw new ArgumentNullException(nameof(v));

            double[] result = new double[v.Dimension];
            for (int i = 0; i < v.Dimension; i++)
            {
                result[i] = v.coordinates[i] * scalar;
            }
            return new Vector(result);
        }

        // Перегрузка оператора умножения на число (число * вектор)
        public static Vector operator *(double scalar, Vector v)
        {
            return v * scalar;
        }

        // Статический метод GenerateRandom для генерации случайных векторов
        public static Vector GenerateRandom(int dimension, double minValue = -10.0, double maxValue = 10.0)
        {
            if (dimension <= 0)
                throw new ArgumentException("Размерность должна быть положительным числом");

            Random rand = new Random();
            double[] coords = new double[dimension];
            for (int i = 0; i < dimension; i++)
            {
                coords[i] = minValue + (maxValue - minValue) * rand.NextDouble();
            }
            return new Vector(coords);
        }

        // Переопределение ToString для удобного вывода
        public override string ToString()
        {
            return $"Vector({string.Join(", ", coordinates.Select(c => c.ToString("F2")))})";
        }
    }

}
