using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

public class FileSystemContext
{
    public string RelativePath { get; set; }

    public IFileSystem FileSystem { get; set; }

    public FileSystemContext()
    {
        FileSystem = new NullFileSystem();
        RelativePath = string.Empty;
    }
}