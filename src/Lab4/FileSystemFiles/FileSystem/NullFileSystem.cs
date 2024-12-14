using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;

public class NullFileSystem : IFileSystem
{
    public string AbsolutePath => string.Empty;

    public IPathDriver PathDriver => new NullPathDriver();

    public IDirectoryDriver DirectoryDriver => new NullDirectoryDriver();

    public FileSystemOperationResult Disconnect() => new FileSystemOperationResult.Success();
}