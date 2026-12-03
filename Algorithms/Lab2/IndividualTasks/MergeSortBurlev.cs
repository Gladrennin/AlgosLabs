using System;
using System.Collections.Generic;
using Algorithms.Interfaces;

namespace Algorithms.Lab2.IndividualTasks;

/// <summary>
/// Снимок состояния массива на одном шаге алгоритма.
/// Используется для пошаговой визуализации: каждый снимок хранит
/// текущее состояние массива и индексы элементов, которые нужно подсветить.
/// </summary>
public class MergeSortSnapshot
{
    /// <summary>Копия массива на данном шаге. Клонирование необходимо,
    /// иначе все снимки ссылались бы на один и тот же массив.</summary>
    public int[] Data { get; set; } = Array.Empty<int>();

    /// <summary>Индексы двух элементов, которые сейчас сравниваются.
    /// -1 означает, что сравнение не происходит.</summary>
    public int ComparingIndex1 { get; set; } = -1;
    public int ComparingIndex2 { get; set; } = -1;

    /// <summary>Границы текущего диапазона [RangeLeft..RangeRight],
    /// в котором происходит слияние. Используется для подсветки оранжевым.</summary>
    public int RangeLeft { get; set; }
    public int RangeRight { get; set; }

    /// <summary>Флаг завершения сортировки. Когда true — все столбики серые.</summary>
    public bool IsSorted { get; set; }
}

/// <summary>
/// Рекурсивная сортировка слиянием (Merge Sort).
/// 
/// Алгоритм работает по принципу «разделяй и властвуй»:
/// 1. Разделяем массив пополам, пока не получим подмассивы из 1 элемента
///    (они уже отсортированы по определению).
/// 2. Сливаем соседние отсортированные подмассивы в один отсортированный,
///    последовательно выбирая меньший из двух текущих элементов.
/// 
/// Сложность: O(n log n) по времени, O(n) по дополнительной памяти.
/// Устойчивая сортировка (не меняет порядок равных элементов).
/// </summary>
public class MergeSortBurlev : IAlgorithm<int[]>, IIndividualAlgorithm
{
    public string Name => "Сортировка слиянием (Merge Sort)";
    public string Id => "MergeSortBurlev";
    public string Description => "Рекурсивный алгоритм сортировки слиянием. Сложность O(n log n).";
    public int MaxN => 1000;

    /// <summary>
    /// Токен отмены для прерывания вычисления. Устанавливается из ViewModel.
    /// </summary>
    public CancellationToken CancellationToken { get; set; }

    /// <summary>
    /// Список всех снимков состояния массива. Заполняется во время Execute,
    /// затем читается ViewModel для пошагового отображения.
    /// </summary>
    public List<MergeSortSnapshot> Snapshots { get; } = new();

    /// <summary>
    /// Генерирует входные данные — массив из n случайных чисел от 1 до n.
    /// Вызывается бенчмарк-сервисом и кнопкой «Вычислить».
    /// </summary>
    public int[] Generate(int n)
    {
        var rng = new Random();
        var arr = new int[n];
        for (int i = 0; i < n; i++)
            arr[i] = rng.Next(1, n + 1);
        return arr;
    }

    /// <summary>
    /// Точка входа алгоритма. Запускает сортировку копии входного массива
    /// и записывает снимки состояния на каждом значимом шаге.
    /// </summary>
    /// <param name="data">Входной массив (не модифицируется).</param>
    /// <param name="step">Не используется — размер входа задаётся длиной массива.</param>
    public void Execute(int[] data, int step)
    {
        // Очищаем снимки от предыдущего запуска.
        Snapshots.Clear();

        // Работаем с копией, чтобы не трогать исходный массив.
        var copy = (int[])data.Clone();

        // Первый снимок — исходное состояние массива до сортировки.
        Snapshots.Add(new MergeSortSnapshot { Data = (int[])copy.Clone() });

        // Запускаем рекурсивную сортировку всего диапазона [0..length-1].
        MergeSort(copy, 0, copy.Length - 1);

        // Финальный снимок — полностью отсортированный массив.
        Snapshots.Add(new MergeSortSnapshot
        {
            Data = (int[])copy.Clone(),
            IsSorted = true
        });
    }

    /// <summary>
    /// Рекурсивное разделение массива пополам.
    /// Базовый случай: подмассив из 1 элемента (left >= right) — уже отсортирован.
    /// Шаг рекурсии: делим по середине, сортируем левую и правую половины,
    /// затем сливаем их.
    /// </summary>
    /// <param name="arr">Массив, который сортируется in-place.</param>
    /// <param name="left">Левая граница текущего подмассива (включительно).</param>
    /// <param name="right">Правая граница текущего подмассива (включительно).</param>
    private void MergeSort(int[] arr, int left, int right)
    {
        // Базовый случай рекурсии: подмассив из 0 или 1 элемента.
        if (left >= right) return;

        // Середина диапазона. Формула left + (right-left)/2 защищает
        // от переполнения при больших индексах (в отличие от (left+right)/2).
        int mid = left + (right - left) / 2;

        // Рекурсивно сортируем левую половину [left..mid].
        MergeSort(arr, left, mid);

        // Рекурсивно сортируем правую половину [mid+1..right].
        MergeSort(arr, mid + 1, right);

        // Сливаем две отсортированные половины в одну.
        Merge(arr, left, mid, right);
    }

    /// <summary>
    /// Слияние двух отсортированных подмассивов:
    ///   левый  = arr[left..mid]
    ///   правый = arr[mid+1..right]
    /// 
    /// Алгоритм:
    /// 1. Копируем обе половины во временные массивы L и R.
    /// 2. Идём по ним двумя указателями i и j, на каждом шаге берём
    ///    меньший из L[i] и R[j] и записываем обратно в arr[k].
    /// 3. Когда один из массивов закончился — дописываем остаток другого.
    /// </summary>
    private void Merge(int[] arr, int left, int mid, int right)
    {
        // Размеры левой и правой половин.
        int n1 = mid - left + 1;
        int n2 = right - mid;

        // Временные массивы для хранения половин.
        // Без них мы бы перезаписывали элементы arr до того, как их прочитаем.
        int[] L = new int[n1];
        int[] R = new int[n2];

        // Копируем данные из arr во временные массивы.
        Array.Copy(arr, left, L, 0, n1);
        Array.Copy(arr, mid + 1, R, 0, n2);

        // Три указателя:
        //   i — текущий элемент в L
        //   j — текущий элемент в R
        //   k — позиция в arr, куда записываем результат
        int i = 0, j = 0, k = left;

        // Пока в обеих половинах есть элементы — сравниваем и берём меньший.
        while (i < n1 && j < n2)
        {
            // Сохраняем снимок перед сравнением: UI подсветит сравниваемые элементы красным,
            // а текущий диапазон — оранжевым.
            Snapshots.Add(new MergeSortSnapshot
            {
                Data = (int[])arr.Clone(),
                ComparingIndex1 = left + i,   // абсолютный индекс в arr
                ComparingIndex2 = mid + 1 + j,
                RangeLeft = left,
                RangeRight = right
            });

            // Записываем меньший из двух элементов. Тернарник вместо if
            // для компактности; логика: если L[i] <= R[j] — берём L[i], иначе R[j].
            arr[k++] = L[i] <= R[j] ? L[i++] : R[j++];
        }

        // Дописываем остаток левой половины (если правая закончилась раньше).
        // Снимки не сохраняем — это просто копирование, сравнений нет.
        while (i < n1)
            arr[k++] = L[i++];

        // Дописываем остаток правой половины (если левая закончилась раньше).
        while (j < n2)
            arr[k++] = R[j++];

        // Примечание: снимок после слияния не добавляем явно —
        // он будет записан на следующем уровне рекурсии или в финальном снимке Execute.
    }
}