namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional.Items;

public abstract class FileSystemComponent
{
    public string Name { get; }

    public string Path { get; }

    protected FileSystemComponent(string name, string path)
    {
        Name = name;
        Path = path;
    }

    public abstract void Accept(IFileSystemVisitor visitor);
}