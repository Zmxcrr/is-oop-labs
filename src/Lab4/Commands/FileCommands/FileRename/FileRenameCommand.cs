using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileRename;

public class FileRenameCommand : FileSystemCommand
{
    private readonly string _path;
    private readonly string _name;

    public FileRenameCommand(string path, string name)
    {
        _path = path;
        _name = name;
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

        FileSystemOperationResult operationResult = context.FileSystem.DirectoryDriver.FileRename(path, _name);
        if (operationResult is FileSystemOperationResult.Fail fail)
            return new CommandExecutionResult.Fail(fail.ErrorMessage);

        return new CommandExecutionResult.Success("File renamed successfully");
    }
}