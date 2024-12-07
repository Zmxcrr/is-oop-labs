namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional.Items;

public class DirectoryItem : FileSystemComponent
{
    private readonly List<FileSystemComponent> _children = new();

    public DirectoryItem(string name, string path) : base(name, path) { }

    public void AddChild(FileSystemComponent child)
    {
        _children.Add(child);
    }

    public IReadOnlyList<FileSystemComponent> Children => _children;

    public override void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
        foreach (FileSystemComponent child in _children)
        {
            child.Accept(visitor);
        }
    }
}