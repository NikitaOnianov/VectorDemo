using System;
using System.Collections.Generic;
using System.Text;

namespace VectorDemo
{
    // Класс Solver работает с коллекцией векторов
    public class Solver
    {
        private List<Vector> vectors;

        public Solver()
        {
            vectors = new List<Vector>();
        }

        // Добавление вектора
        public void AddVector(Vector vector)
        {
            if (vector == null)
                throw new ArgumentNullException(nameof(vector));

            // Проверяем, что все векторы имеют одинаковую размерность
            if (vectors.Count > 0 && vectors[0].Dimension != vector.Dimension)
                throw new ArgumentException($"Все векторы должны иметь одинаковую размерность. Ожидалось: {vectors[0].Dimension}, получено: {vector.Dimension}");

            vectors.Add(vector);
        }

        // Вычисление среднего вектора
        public Vector CalculateMean()
        {
            if (vectors.Count == 0)
                throw new InvalidOperationException("Коллекция векторов пуста");

            int dimension = vectors[0].Dimension;
            double[] meanCoords = new double[dimension];

            foreach (var vector in vectors)
            {
                for (int i = 0; i < dimension; i++)
                {
                    meanCoords[i] += vector[i];
                }
            }

            for (int i = 0; i < dimension; i++)
            {
                meanCoords[i] /= vectors.Count;
            }

            return new Vector(meanCoords);
        }

        // Поиск ближайшего вектора к заданному
        public Vector FindNearest(Vector target)
        {
            if (vectors.Count == 0)
                throw new InvalidOperationException("Коллекция векторов пуста");
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            Vector nearest = vectors[0];
            double minDistance = target.DistanceTo(nearest);

            for (int i = 1; i < vectors.Count; i++)
            {
                double distance = target.DistanceTo(vectors[i]);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = vectors[i];
                }
            }

            return nearest;
        }

        // Поиск дальнего вектора к заданному
        public Vector FindFarthest(Vector target)
        {
            if (vectors.Count == 0)
                throw new InvalidOperationException("Коллекция векторов пуста");
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            Vector farthest = vectors[0];
            double maxDistance = target.DistanceTo(farthest);

            for (int i = 1; i < vectors.Count; i++)
            {
                double distance = target.DistanceTo(vectors[i]);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    farthest = vectors[i];
                }
            }

            return farthest;
        }

        // Нормализация всех векторов в коллекции
        public void NormalizeAll()
        {
            if (vectors.Count == 0)
                throw new InvalidOperationException("Коллекция векторов пуста");

            for (int i = 0; i < vectors.Count; i++)
            {
                vectors[i] = vectors[i].Normalized();
            }
        }

        // Свойство для получения количества векторов
        public int Count => vectors.Count;

        // Метод для получения вектора по индексу
        public Vector GetVector(int index)
        {
            return vectors[index];
        }

        // Метод для вывода информации о всех векторах
        public void PrintAllVectors()
        {
            Console.WriteLine($"Всего векторов: {Count}");
            for (int i = 0; i < vectors.Count; i++)
            {
                Console.WriteLine($"  [{i}] {vectors[i]}, длина = {vectors[i].Magnitude:F6}");
            }
        }
    }
}
