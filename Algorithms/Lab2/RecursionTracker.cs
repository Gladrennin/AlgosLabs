using System;
using System.Collections.Generic;

namespace Algorithms.Lab2.Infrastructure;

public class RecursionNode
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
    public string MethodName { get; set; } = string.Empty;
    public string Parameters { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public int Depth { get; set; }
    public List<RecursionNode> Children { get; } = new List<RecursionNode>();
    public bool IsCompleted { get; set; }
}

public class RecursionTracker
{
    public RecursionNode Root { get; } = new RecursionNode { MethodName = "Root", Depth = -1 };

    private readonly Stack<RecursionNode> _callStack = new Stack<RecursionNode>();
    public int TotalCalls { get; private set; }

    // Событие для уведомления UI об изменении дерева в реальном времени
    public event Action? OnTreeUpdated;

    public RecursionTracker()
    {
        _callStack.Push(Root);
    }

    public void EnterCall(string methodName, string parameters)
    {
        TotalCalls++;
        var newNode = new RecursionNode
        {
            MethodName = methodName,
            Parameters = parameters,
            Depth = _callStack.Peek().Depth + 1
        };

        _callStack.Peek().Children.Add(newNode);
        _callStack.Push(newNode);

        OnTreeUpdated?.Invoke();
    }

    public void ExitCall(string result = "")
    {
        if (_callStack.Count > 1)
        {
            var node = _callStack.Pop();
            node.Result = result;
            node.IsCompleted = true;
            OnTreeUpdated?.Invoke();
        }
    }

    public void Reset()
    {
        Root.Children.Clear();
        _callStack.Clear();
        _callStack.Push(Root);
        TotalCalls = 0;
        OnTreeUpdated?.Invoke();
    }
}