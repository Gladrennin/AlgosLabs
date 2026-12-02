namespace Algorithms.Lab2.IndividualTasks.Parsing;

/// <summary>
///     Ошибка лексического или синтаксического разбора.
///     <see cref="Position" /> — индекс символа в исходном выражении, начиная с нуля.
/// </summary>
public sealed class ParseException : Exception
{
    public ParseException(string message, int position) : base(message)
    {
        Position = position;
    }

    public int Position { get; }
}
