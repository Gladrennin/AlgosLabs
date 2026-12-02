using System.Collections.Generic;
using System.Globalization;
using Algorithms.Interfaces;
using Algorithms.Lab2.IndividualTasks.Parsing.Ast;

namespace Algorithms.Lab2.IndividualTasks.Parsing;

/// <summary>
///     Рекурсивный нисходящий парсер арифметических выражений.
///
///     Грамматика (LL(1)):
///         expression := term (("+" | "-") term)*
///         term       := unary (("*" | "/") unary)*
///         unary      := ("+" | "-") unary | primary
///         primary    := NUMBER | "(" expression ")"
///         NUMBER     := digit+ ([.,] digit+)?
///
///     Соответствие методов правилам:
///         ParseExpression -> expression
///         ParseTerm       -> term
///         ParseUnary      -> unary
///         ParsePrimary    -> primary
///
///     Ключевая особенность — взаимная рекурсия:
///         ParseExpression -> ParseTerm -> ParseUnary -> ParsePrimary -> ParseExpression
///     Последний переход возникает при разборе скобок: primary вызывает expression,
///     то есть парсер снова возвращается к началу грамматики.
///
///     Бинарные операции левоассоциативны и разбираются циклами, поэтому
///     цепочка вида 1 + 2 + 3 не увеличивает глубину стека.
///     Унарный минус правоассоциативен: - - 5 разбирается как -(-5).
/// </summary>
public sealed class RecursiveDescentParser : IAlgorithm<string>
{
    /// <summary>Ограничение на длину плоского выражения для замеров и UI.</summary>
    public const int MaxSupportedLength = 5000;

    /// <summary>Ограничение глубины вложенности: защищает стек UI-потока.</summary>
    public const int MaxSupportedDepth = 500;

    public string Id => "recursive-descent-parser";

    public string Name => "Рекурсивный нисходящий парсер (Чикишев)";

    public int MaxN => MaxSupportedLength;

    public string Description =>
        "Разбирает арифметическое выражение методом рекурсивного спуска и строит AST. " +
        "Правила грамматики реализованы отдельными взаимно рекурсивными методами.";

    /// <summary>Генерирует плоское выражение указанной длины для общего механизма замеров.</summary>
    public string Generate(int n) => ExpressionGenerator.Flat(n);

    public void Execute(string expression, int step)
    {
        var ast = Parse(expression);
        GC.KeepAlive(ast);
    }

    /// <summary>Разбирает выражение и возвращает корень AST.</summary>
    /// <exception cref="ParseException">Ошибка лексического или синтаксического разбора.</exception>
    public static ExpressionNode Parse(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var state = new ParserState(Lexer.Tokenize(input));
        var expression = ParseExpression(state);
        state.Expect(TokenType.End, "Ожидался конец выражения");
        return expression;
    }

    // expression := term (("+" | "-") term)*
    private static ExpressionNode ParseExpression(ParserState state)
    {
        var left = ParseTerm(state);

        while (state.Current.Type is TokenType.Plus or TokenType.Minus)
        {
            var operatorToken = state.Advance();
            var right = ParseTerm(state);
            var op = operatorToken.Type == TokenType.Plus
                ? BinaryOperator.Add
                : BinaryOperator.Subtract;

            left = new BinaryNode(left, op, right, operatorToken.Position);
        }

        return left;
    }

    // term := unary (("*" | "/") unary)*
    private static ExpressionNode ParseTerm(ParserState state)
    {
        var left = ParseUnary(state);

        while (state.Current.Type is TokenType.Star or TokenType.Slash)
        {
            var operatorToken = state.Advance();
            var right = ParseUnary(state);
            var op = operatorToken.Type == TokenType.Star
                ? BinaryOperator.Multiply
                : BinaryOperator.Divide;

            left = new BinaryNode(left, op, right, operatorToken.Position);
        }

        return left;
    }

    // unary := ("+" | "-") unary | primary
    private static ExpressionNode ParseUnary(ParserState state)
    {
        if (state.Current.Type is TokenType.Plus or TokenType.Minus)
        {
            var operatorToken = state.Advance();
            var operand = ParseUnary(state);
            var op = operatorToken.Type == TokenType.Plus
                ? UnaryOperator.Plus
                : UnaryOperator.Minus;

            return new UnaryNode(op, operand, operatorToken.Position);
        }

        return ParsePrimary(state);
    }

    // primary := NUMBER | "(" expression ")"
    private static ExpressionNode ParsePrimary(ParserState state)
    {
        if (state.Current.Type == TokenType.Number)
        {
            var token = state.Advance();
            return new NumberNode(ParseNumber(token), token.Position);
        }

        if (state.Current.Type == TokenType.LeftParen)
        {
            state.Advance();
            var expression = ParseExpression(state);
            state.Expect(TokenType.RightParen, "Ожидалась закрывающая скобка");
            return expression;
        }

        throw new ParseException("Ожидалось число или '('", state.Current.Position);
    }

    private static double ParseNumber(Token token)
    {
        var text = token.Text.Replace(',', '.');

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            throw new ParseException($"Некорректное число '{token.Text}'", token.Position);

        return value;
    }

    /// <summary>Состояние разбора: поток лексем и текущая позиция.</summary>
    private sealed class ParserState
    {
        private readonly IReadOnlyList<Token> _tokens;
        private int _index;

        public ParserState(IReadOnlyList<Token> tokens)
        {
            _tokens = tokens;
        }

        public Token Current => _tokens[_index];

        public Token Advance()
        {
            var token = Current;
            if (_index < _tokens.Count - 1) _index++;
            return token;
        }

        public void Expect(TokenType type, string message)
        {
            if (Current.Type != type) throw new ParseException(message, Current.Position);
            Advance();
        }
    }
}
