using System.Text;

namespace Algorithms.Lab2.IndividualTasks.Parsing;

/// <summary>
///     Генерирует корректные выражения для замеров времени.
///     Плоские цепочки проверяют линейный рост по длине, вложенные — по глубине рекурсии.
/// </summary>
public static class ExpressionGenerator
{
    /// <summary>Строит плоскую цепочку из <paramref name="terms" /> чисел: 1 + 2 - 3 + 4 ...</summary>
    public static string Flat(int terms)
    {
        var count = Math.Max(1, terms);
        var builder = new StringBuilder();
        builder.Append('1');

        for (var i = 1; i < count; i++)
        {
            builder.Append(i % 2 == 1 ? " + " : " - ");
            builder.Append(i + 1);
        }

        return builder.ToString();
    }

    /// <summary>Строит право-вложенное выражение: 1 + (1 + (1 + ...)).</summary>
    public static string Nested(int depth)
    {
        var count = Math.Max(1, depth);
        var builder = new StringBuilder();

        for (var i = 0; i < count; i++) builder.Append("1 + (");

        builder.Append('1');
        builder.Append(')', count);

        return builder.ToString();
    }
}
