using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;

public interface IPathDriver
{
    string ConcatPaths(params string[] path);

    FileSystemOperationResult GetRelativePath(string path1, string path2);

    FileSystemOperationResult GetFileDirectory(string path);

    FileSystemOperationResult IsFile(string path);

    FileSystemOperationResult IsDirectory(string path);

    FileSystemOperationResult IsPathExists(string path);

    FileSystemOperationResult IsPathAbsolute(string path);

    FileSystemOperationResult IsDerivedFromBasePath(string path, string basePath);
}