using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional.Items;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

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
        DirectoryItem rootDirectory = ConstructFileSystemTree(context.FileSystem.AbsolutePath + context.RelativePath, context);

        var visitor = new TreeViewVisitor(_depth, _verticalSymbol, _horizontalSymbol, _crossSymbol, _cornerSymbol);
        rootDirectory.Accept(visitor);

        return new CommandExecutionResult.Success(visitor.GetResult());

        DirectoryItem ConstructFileSystemTree(string path, FileSystemContext context)
        {
            var currentDir = new DirectoryItem(Path.GetFileName(path), path);

            FileSystemOperationResult operationResult = context.FileSystem.DirectoryDriver.GetDirectoryItems(path);
            if (operationResult is not FileSystemOperationResult.Success<IEnumerable<FileSystemItem>> list)
                return currentDir;

            foreach (FileSystemItem item in list.Result)
            {
                if (item.IsDirectory)
                {
                    DirectoryItem subDir = ConstructFileSystemTree(item.Path, context);
                    currentDir.AddChild(subDir);
                }
                else
                {
                    currentDir.AddChild(new FileItem(item.Name, item.Path));
                }
            }

            return currentDir;
        }
    }
}