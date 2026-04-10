
using System.Numerics;

namespace ITMO;

internal static partial class Matrix
{
    // Меняет местами строки матрицы.
    public static void SwapRowsInPlace<T>(this T[,] matrix, int a, int b)
        where T : IFloatingPointIeee754<T>
    {
        for (int j = 0; j < matrix.J(); j++)
        {
            (matrix[a, j], matrix[b, j]) = (matrix[b, j], matrix[a, j]);
        }
    }

    // Решение СЛАУ.
    public static T[] SolveLinearSystemFor<T>(this T[,] aSource, T[] bSource) where
        T : IFloatingPointIeee754<T>
    {
        // Необходимо, чтобы столбец b был такой же длины, как и кол-во строк A.
        if (aSource.I() != bSource.Length)
        {
            throw new InvalidOperationException("Невозможно решить СЛАУ.");
        }

        // Копируем массивы, чтобы работать с ними.
        T[,] a = (T[,])aSource.Clone();
        T[] b = (T[])bSource.Clone();

        // Здесь просто используем метод Гаусса.
        for (int j = 0; j < a.J(); j++)
        {
            // 1. Поиск ведущего элемента.
            // Идея в том, чтобы поставить ведущей строку с наибольшим элементом для большей точности.
            int pivot = j;
            for (int i = j + 1; i < a.I(); i++)
            {
                if (T.Abs(a[i, j]) > T.Abs(a[pivot, j]))
                    pivot = i;
            }

            // Меняем строки местами
            if (pivot != j)
            {
                a.SwapRowsInPlace(j, pivot);
                (b[j], b[pivot]) = (b[pivot], b[j]);
            }

            // 2. Проверка на определитель или вырожденность матрицы.
            if (T.Abs(a[j, j]) < T.Epsilon)
            {
                MessageBox.Show("Матрица вырождена.");
                return b;
            }

            // 3. Нормализация текущей строки.
            // Делим всю строчку на некоторый коэффициент.
            T m1 = a[j, j];
            for (int j1 = 0; j1 < a.J(); j1++)
                a[j, j1] /= m1;

            // Умножаем столбец справа на тот же коэффициент.
            b[j] /= m1;

            // 4. Исключение неизвестных.
            // Вычитаем эту строчку из всех остальных.
            for (int i2 = 0; i2 < a.I(); i2++)
            {
                // Пропускаем данную строчку.
                if (i2 == j) continue;

                T m2 = a[i2, j];
                for (int j2 = 0; j2 < a.J(); j2++)
                    a[i2, j2] -= m2 * a[j, j2];

                // Умножаем столбец справа на тот же коэффициент.
                b[i2] -= m2 * b[j];
            }
        }

        return b;
    }
}
