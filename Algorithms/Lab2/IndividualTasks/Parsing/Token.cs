namespace Algorithms.Lab2.IndividualTasks.Parsing;

/// <summary>Тип лексемы арифметического выражения.</summary>
public enum TokenType
{
    Number,
    Plus,
    Minus,
    Star,
    Slash,
    LeftParen,
    RightParen,
    End
}

/// <summary>
///     Лексема с позицией в исходной строке (индекс с нуля).
///     Позиция нужна для сообщений об ошибках парсинга.
/// </summary>
public readonly record struct Token(TokenType Type, string Text, int Position);
