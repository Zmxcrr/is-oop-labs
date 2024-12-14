using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;

public class NullPathDriver : IPathDriver
{
    private readonly FileSystemOperationResult _fail =
        new FileSystemOperationResult.Fail("File System is not connected");

    public string ConcatPaths(params string[] path) => string.Empty;

    public FileSystemOperationResult GetRelativePath(string path1, string path2) => _fail;

    public FileSystemOperationResult GetFileDirectory(string path) => _fail;

    public FileSystemOperationResult IsFile(string path) => _fail;

    public FileSystemOperationResult IsDirectory(string path) => _fail;

    public FileSystemOperationResult IsPathExists(string path) => _fail;

    public FileSystemOperationResult IsPathAbsolute(string path) => _fail;

    public FileSystemOperationResult IsDerivedFromBasePath(string path, string basePath) => _fail;
}