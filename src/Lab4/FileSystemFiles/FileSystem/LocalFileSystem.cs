using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;

public class LocalFileSystem : IFileSystem
{
    public string AbsolutePath { get; }

    public IPathDriver PathDriver { get; }

    public IDirectoryDriver DirectoryDriver { get; }

    public LocalFileSystem(string path, IDirectoryDriver directoryDriver, IPathDriver pathDriver)
    {
        AbsolutePath = path;
        PathDriver = pathDriver;
        DirectoryDriver = directoryDriver;
    }

    public FileSystemOperationResult Disconnect() => new FileSystemOperationResult.Success();
}