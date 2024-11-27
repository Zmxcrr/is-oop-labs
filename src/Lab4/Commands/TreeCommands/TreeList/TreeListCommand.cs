using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList;

public class TreeListCommand : ICommand
{
    private readonly int _depth;
    private readonly char _verticalSymbol;
    private readonly char _horizontalSymbol;
    private readonly char _crossSymbol;
    private readonly char _cornerSymbol;

    public TreeListCommand(int depth, char verticalSymbol, char horizontalSymbol, char crossSymbol, char cornerSymbol)
    {
        _verticalSymbol = verticalSymbol;
        _horizontalSymbol = horizontalSymbol;
        _crossSymbol = crossSymbol;
        _cornerSymbol = cornerSymbol;
        _depth = depth;
    }

    public CommandExecutionResult Execute(FileSystemContext context)
    {
        var builder = new StringBuilder();

        ConstructFileSystemTree(context.FileSystem.AbsolutePath + context.RelativePath);

        return new CommandExecutionResult.Success(builder.ToString());

        void ConstructFileSystemTree(string path, string indent = "", int depth = 0)
        {
            if (depth >= _depth)
                return;

            FileSystemOperationResult operationResult = context.FileSystem.DirectoryDriver.GetDirectoryItems(path);
            if (operationResult is not FileSystemOperationResult.Success<IEnumerable<FileSystemItem>> list)
                return;

            var items = list.Result.ToList();
            foreach (FileSystemItem item in items.Take(items.Count - 1))
            {
                builder
                    .Append(indent)
                    .Append(_crossSymbol)
                    .Append(_horizontalSymbol)
                    .Append(_horizontalSymbol)
                    .Append(' ')
                    .Append(item.Name)
                    .Append('\n');

                if (item.IsDirectory)
                    ConstructFileSystemTree(item.Path, indent + _verticalSymbol + "   ", depth + 1);
            }

            FileSystemItem? lastItem = items.LastOrDefault();
            if (lastItem is not null)
            {
                builder
                    .Append(indent)
                    .Append(_cornerSymbol)
                    .Append(_horizontalSymbol)
                    .Append(_horizontalSymbol)
                    .Append(' ')
                    .Append(lastItem.Name)
                    .Append('\n');

                if (lastItem.IsDirectory)
                    ConstructFileSystemTree(lastItem.Path, indent + "    ", depth + 1);
            }
        }
    }
}