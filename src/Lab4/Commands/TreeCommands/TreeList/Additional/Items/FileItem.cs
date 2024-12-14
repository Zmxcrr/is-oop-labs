namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList.Additional.Items;

public class FileItem : FileSystemComponent
{
    public FileItem(string name, string path) : base(name, path) { }

    public override void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }
}