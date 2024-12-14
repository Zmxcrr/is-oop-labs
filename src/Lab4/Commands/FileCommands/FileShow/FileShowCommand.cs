using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileOutput;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;

public class FileShowCommand : FileSystemCommand
{
    private readonly string _path;
    private readonly IFileOutput _fileOutput;

    public FileShowCommand(string path, IFileOutput fileOutput)
    {
        _path = path;
        _fileOutput = fileOutput;
    }

    protected override CommandExecutionResult ExecuteValidated(FileSystemContext context, FileSystemCommandValidator validator)
    {
        ValidationResult absoluteResult = validator.ValidatePathIsAbsolute(_path);
        if (absoluteResult is ValidationResult.Fail)
            absoluteResult = validator.GetFullPath(_path);
        if (absoluteResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(absoluteResult.Data);

        string path = absoluteResult.Data;

        ValidationResult existsResult = validator.ValidatePathExists(path);
        if (existsResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(existsResult.Data);

        ValidationResult typeResult = validator.ValidateIsFilePath(path);
        if (typeResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(typeResult.Data);

        FileSystemOperationResult operationResult = context.FileSystem.DirectoryDriver.ReadDataFromFile(path);
        if (operationResult is not FileSystemOperationResult.Success<string> data)
            return new CommandExecutionResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        _fileOutput.WriteLine(data.Result);
        return new CommandExecutionResult.Success("File writed successfully");
    }
}