using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional.Items;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional;

public interface IFileSystemVisitor
{
    void Visit(FileItem file);

    void Visit(DirectoryItem directory);
}