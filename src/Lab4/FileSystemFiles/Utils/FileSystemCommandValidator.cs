using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

public class FileSystemCommandValidator
{
    private readonly FileSystemContext _context;

    public FileSystemCommandValidator(FileSystemContext context)
    {
        _context = context;
    }

    public ValidationResult ValidateFileSystemConnected()
    {
        return _context.FileSystem is NullFileSystem
            ? new ValidationResult.Fail("File system is not connected")
            : new ValidationResult.Success("File system is connected");
    }

    public ValidationResult ValidatePathIsAbsolute(string path)
    {
        FileSystemOperationResult operationResult = _context.FileSystem.PathDriver.IsPathAbsolute(path);
        if (operationResult is not FileSystemOperationResult.Success<bool> absolute)
            return new ValidationResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        return absolute.Result
            ? new ValidationResult.Success("Path is absolute")
            : new ValidationResult.Fail("Path is not absolute");
    }

    public ValidationResult ValidatePathExists(string path)
    {
        FileSystemOperationResult operationResult = _context.FileSystem.PathDriver.IsPathExists(path);
        if (operationResult is not FileSystemOperationResult.Success<bool> exists)
            return new ValidationResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        return exists.Result
            ? new ValidationResult.Success("Path is exists")
            : new ValidationResult.Fail("Path does not exist");
    }

    public ValidationResult ValidateIsFilePath(string path)
    {
        FileSystemOperationResult operationResult = _context.FileSystem.PathDriver.IsFile(path);
        if (operationResult is not FileSystemOperationResult.Success<bool>)
            return new ValidationResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        return new ValidationResult.Success("Path is a file path");
    }

    public ValidationResult ValidateIsDirectoryPath(string path)
    {
        FileSystemOperationResult operationResult = _context.FileSystem.PathDriver.IsDirectory(path);
        if (operationResult is not FileSystemOperationResult.Success<bool>)
            return new ValidationResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        return new ValidationResult.Success("Path is a directory path");
    }

    public ValidationResult ValidatePathDerivedFromBase(string path, string basePath)
    {
        FileSystemOperationResult operationResult = _context.FileSystem.PathDriver.IsDerivedFromBasePath(path, basePath);
        if (operationResult is not FileSystemOperationResult.Success<bool> allowed)
            return new ValidationResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        return allowed.Result
            ? new ValidationResult.Success("Path is derived from base")
            : new ValidationResult.Fail("Directory is inaccessible");
    }

    public ValidationResult GetFullPath(string path)
    {
        FileSystemOperationResult operationResult = _context.FileSystem.PathDriver.IsPathAbsolute(path);
        if (operationResult is not FileSystemOperationResult.Success<bool> absolute)
            return new ValidationResult.Fail("Path is not absolute");

        return absolute.Result
            ? new ValidationResult.Success(path)
            : new ValidationResult.Success(_context.FileSystem.PathDriver.ConcatPaths(_context.FileSystem.AbsolutePath, _context.RelativePath, path));
    }
}