using System.Collections.Generic;
using System.Globalization;

namespace Algorithms.Lab2.IndividualTasks.Parsing;

/// <summary>
///     Лексер арифметических выражений.
///     Поддерживает целые и дробные числа (разделитель '.' или ','), операции + - * / и скобки.
/// </summary>
public static class Lexer
{
    /// <summary>Разбивает строку на лексемы и добавляет служебный конец выражения.</summary>
    /// <exception cref="ParseException">Встретился неизвестный символ или некорректное число.</exception>
    public static List<Token> Tokenize(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var tokens = new List<Token>();
        var position = 0;

        while (position < input.Length)
        {
            var current = input[position];

            if (char.IsWhiteSpace(current))
            {
                position++;
                continue;
            }

            switch (current)
            {
                case '+':
                    tokens.Add(new Token(TokenType.Plus, "+", position));
                    position++;
                    break;
                case '-':
                    tokens.Add(new Token(TokenType.Minus, "-", position));
                    position++;
                    break;
                case '*':
                    tokens.Add(new Token(TokenType.Star, "*", position));
                    position++;
                    break;
                case '/':
                    tokens.Add(new Token(TokenType.Slash, "/", position));
                    position++;
                    break;
                case '(':
                    tokens.Add(new Token(TokenType.LeftParen, "(", position));
                    position++;
                    break;
                case ')':
                    tokens.Add(new Token(TokenType.RightParen, ")", position));
                    position++;
                    break;
                default:
                    if (char.IsAsciiDigit(current))
                    {
                        tokens.Add(ReadNumber(input, ref position));
                        break;
                    }

                    throw new ParseException($"Неизвестный символ '{current}'", position);
            }
        }

        tokens.Add(new Token(TokenType.End, string.Empty, input.Length));
        return tokens;
    }

    private static Token ReadNumber(string input, ref int position)
    {
        var start = position;

        while (position < input.Length && char.IsAsciiDigit(input[position])) position++;

        if (position < input.Length && input[position] is '.' or ',')
        {
            var separatorPosition = position;
            position++;

            if (position >= input.Length || !char.IsAsciiDigit(input[position]))
                throw new ParseException("После десятичного разделителя ожидалась цифра", separatorPosition);

            while (position < input.Length && char.IsAsciiDigit(input[position])) position++;
        }

        var text = input[start..position];
        var normalized = text.Replace(',', '.');

        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            throw new ParseException($"Некорректное число '{text}'", start);

        return new Token(TokenType.Number, text, start);
    }
}
