using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeGoto;

public class TreeGotoCommand : FileSystemCommand
{
    private readonly string _path;

    public TreeGotoCommand(string path)
    {
        _path = path;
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

        ValidationResult derivedResult = validator.ValidatePathDerivedFromBase(path, context.FileSystem.AbsolutePath);
        if (derivedResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(derivedResult.Data);

        FileSystemOperationResult operationResult = context.FileSystem.PathDriver.GetRelativePath(path, context.FileSystem.AbsolutePath);
        if (operationResult is not FileSystemOperationResult.Success<string> relative)
            return new CommandExecutionResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        context.RelativePath = relative.Result;
        return new CommandExecutionResult.Success($"Changed current directory to {path}");
    }
}