using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional.Items;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional;

public class TreeViewVisitor : IFileSystemVisitor
{
    private readonly StringBuilder _builder = new();
    private readonly int _maxDepth;
    private readonly char _verticalSymbol;
    private readonly char _horizontalSymbol;
    private readonly char _crossSymbol;
    private readonly char _cornerSymbol;
    private int _currentDepth;
    private string _currentIndent = string.Empty;

    public string GetResult() => _builder.ToString();

    public TreeViewVisitor(int maxDepth, char verticalSymbol, char horizontalSymbol, char crossSymbol, char cornerSymbol)
    {
        _maxDepth = maxDepth;
        _verticalSymbol = verticalSymbol;
        _horizontalSymbol = horizontalSymbol;
        _crossSymbol = crossSymbol;
        _cornerSymbol = cornerSymbol;
    }

    public void Visit(FileItem file)
    {
        if (_currentDepth >= _maxDepth) return;
        AppendItem(file.Name, isLast: true);
    }

    public void Visit(DirectoryItem directory)
    {
        if (_currentDepth >= _maxDepth) return;

        if (!string.IsNullOrEmpty(directory.Name))
        {
            AppendItem(directory.Name, isLast: true);
        }

        _currentDepth++;
        string previousIndent = _currentIndent;
        _currentIndent += "    ";

        for (int i = 0; i < directory.Children.Count; i++)
        {
            bool isLast = i == directory.Children.Count - 1;
            if (!isLast)
            {
                _currentIndent = previousIndent + _verticalSymbol + "   ";
            }
            else
            {
                _currentIndent = previousIndent + "    ";
            }
        }

        _currentDepth--;
        _currentIndent = previousIndent;
    }

    private void AppendItem(string name, bool isLast)
    {
        _builder
            .Append(_currentIndent)
            .Append(isLast ? _cornerSymbol : _crossSymbol)
            .Append(_horizontalSymbol)
            .Append(_horizontalSymbol)
            .Append(' ')
            .Append(name)
            .Append('\n');
    }
}