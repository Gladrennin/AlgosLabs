using System.Globalization;
using System.Text;

namespace Algorithms.Lab2.IndividualTasks.Parsing.Ast;

/// <summary>Преобразует AST в читаемое текстовое дерево для демонстрации.</summary>
public static class AstPrinter
{
    /// <summary>Возвращает многострочное представление дерева с отступами.</summary>
    public static string ToTree(ExpressionNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var builder = new StringBuilder();
        Append(node, 0, builder);
        return builder.ToString().TrimEnd();
    }

    private static void Append(ExpressionNode node, int depth, StringBuilder builder)
    {
        builder.Append(' ', depth * 2);

        switch (node)
        {
            case NumberNode number:
                builder.Append("Число(")
                    .Append(number.Value.ToString("G", CultureInfo.InvariantCulture))
                    .AppendLine(")");
                break;

            case UnaryNode unary:
                builder.Append("Унарный(")
                    .Append(Format(unary.Operator))
                    .AppendLine(")");
                Append(unary.Operand, depth + 1, builder);
                break;

            case BinaryNode binary:
                builder.Append("Бинарный(")
                    .Append(Format(binary.Operator))
                    .AppendLine(")");
                Append(binary.Left, depth + 1, builder);
                Append(binary.Right, depth + 1, builder);
                break;

            default:
                throw new InvalidOperationException($"Неизвестный тип узла AST: {node.GetType().Name}");
        }
    }

    private static string Format(UnaryOperator op) => op switch
    {
        UnaryOperator.Plus => "+",
        UnaryOperator.Minus => "-",
        _ => throw new ArgumentOutOfRangeException(nameof(op), op, "Неизвестная унарная операция")
    };

    private static string Format(BinaryOperator op) => op switch
    {
        BinaryOperator.Add => "+",
        BinaryOperator.Subtract => "-",
        BinaryOperator.Multiply => "*",
        BinaryOperator.Divide => "/",
        _ => throw new ArgumentOutOfRangeException(nameof(op), op, "Неизвестная бинарная операция")
    };
}
