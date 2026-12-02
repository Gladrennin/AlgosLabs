namespace Algorithms.Lab2.IndividualTasks.Parsing.Ast;

/// <summary>Вычисляет значение выражения по построенному AST.</summary>
public static class AstEvaluator
{
    /// <summary>Рекурсивно обходит дерево и возвращает значение выражения.</summary>
    /// <exception cref="DivideByZeroException">В выражении есть деление на ноль.</exception>
    public static double Evaluate(ExpressionNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        return node switch
        {
            NumberNode number => number.Value,
            UnaryNode unary => EvaluateUnary(unary),
            BinaryNode binary => EvaluateBinary(binary),
            _ => throw new InvalidOperationException($"Неизвестный тип узла AST: {node.GetType().Name}")
        };
    }

    private static double EvaluateUnary(UnaryNode node) => node.Operator switch
    {
        UnaryOperator.Plus => Evaluate(node.Operand),
        UnaryOperator.Minus => -Evaluate(node.Operand),
        _ => throw new ArgumentOutOfRangeException(nameof(node), node.Operator, "Неизвестная унарная операция")
    };

    private static double EvaluateBinary(BinaryNode node)
    {
        var left = Evaluate(node.Left);
        var right = Evaluate(node.Right);

        return node.Operator switch
        {
            BinaryOperator.Add => left + right,
            BinaryOperator.Subtract => left - right,
            BinaryOperator.Multiply => left * right,
            BinaryOperator.Divide => right == 0
                ? throw new DivideByZeroException("Деление на ноль")
                : left / right,
            _ => throw new ArgumentOutOfRangeException(nameof(node), node.Operator, "Неизвестная бинарная операция")
        };
    }
}
