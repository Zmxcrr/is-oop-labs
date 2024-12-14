using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;

public interface IDirectoryDriver
{
    FileSystemOperationResult ReadDataFromFile(string path);

    FileSystemOperationResult FileMove(string sourcePath, string destinationPath);

    FileSystemOperationResult FileCopy(string sourcePath, string destinationPath);

    FileSystemOperationResult FileDelete(string path);

    FileSystemOperationResult FileRename(string path, string name);

    FileSystemOperationResult GetDirectoryItems(string path);
}