using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;

public class NullDirectoryDriver : IDirectoryDriver
{
    private readonly FileSystemOperationResult.Fail _fail =
        new FileSystemOperationResult.Fail("File System is not connected");

    public FileSystemOperationResult ReadDataFromFile(string path) => _fail;

    public FileSystemOperationResult FileMove(string sourcePath, string destinationPath) => _fail;

    public FileSystemOperationResult FileCopy(string sourcePath, string destinationPath) => _fail;

    public FileSystemOperationResult FileDelete(string path) => _fail;

    public FileSystemOperationResult FileRename(string path, string name) => _fail;

    public FileSystemOperationResult GetDirectoryItems(string path) => _fail;
}