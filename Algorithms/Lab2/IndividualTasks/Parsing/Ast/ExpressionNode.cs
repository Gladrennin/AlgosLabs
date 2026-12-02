namespace Algorithms.Lab2.IndividualTasks.Parsing.Ast;

/// <summary>Унарная операция.</summary>
public enum UnaryOperator
{
    Plus,
    Minus
}

/// <summary>Бинарная операция.</summary>
public enum BinaryOperator
{
    Add,
    Subtract,
    Multiply,
    Divide
}

/// <summary>
///     Узел абстрактного синтаксического дерева.
///     <see cref="Position" /> — позиция начала конструкции в исходной строке.
/// </summary>
public abstract record ExpressionNode(int Position);

/// <summary>Числовой литерал.</summary>
public sealed record NumberNode(double Value, int Position) : ExpressionNode(Position);

/// <summary>Унарная операция: +x или -x.</summary>
public sealed record UnaryNode(UnaryOperator Operator, ExpressionNode Operand, int Position)
    : ExpressionNode(Position);

/// <summary>Бинарная операция: left op right.</summary>
public sealed record BinaryNode(
    ExpressionNode Left,
    BinaryOperator Operator,
    ExpressionNode Right,
    int Position)
    : ExpressionNode(Position);
