using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;

public interface IFileSystem
{
    public string AbsolutePath { get; }

    public IPathDriver PathDriver { get; }

    public IDirectoryDriver DirectoryDriver { get; }

    FileSystemOperationResult Disconnect();
}