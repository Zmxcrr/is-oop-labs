using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileMove;

public class FileMoveCommand : FileSystemCommand
{
    private readonly string _srcPath;
    private readonly string _destPath;

    public FileMoveCommand(string srcPath, string destPath)
    {
        _srcPath = srcPath;
        _destPath = destPath;
    }

    protected override CommandExecutionResult ExecuteValidated(FileSystemContext context, FileSystemCommandValidator validator)
    {
        ValidationResult fromAbsoluteResult = validator.ValidatePathIsAbsolute(_srcPath);
        if (fromAbsoluteResult is ValidationResult.Fail)
            fromAbsoluteResult = validator.GetFullPath(_srcPath);
        if (fromAbsoluteResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(fromAbsoluteResult.Data);

        string fromPath = fromAbsoluteResult.Data;

        ValidationResult fromExistsResult = validator.ValidatePathExists(fromPath);
        if (fromExistsResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(fromExistsResult.Data);

        ValidationResult fromTypeResult = validator.ValidateIsFilePath(fromPath);
        if (fromTypeResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(fromTypeResult.Data);

        ValidationResult toAbsoluteResult = validator.ValidatePathIsAbsolute(_destPath);
        if (toAbsoluteResult is ValidationResult.Fail)
            toAbsoluteResult = validator.GetFullPath(_destPath);
        if (toAbsoluteResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(toAbsoluteResult.Data);

        string toPath = toAbsoluteResult.Data;

        ValidationResult toTypeResult = validator.ValidateIsDirectoryPath(toPath);
        if (toTypeResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(toTypeResult.Data);

        FileSystemOperationResult operationResult = context.FileSystem.DirectoryDriver.FileMove(fromPath, toPath);
        if (operationResult is FileSystemOperationResult.Fail fail)
            return new CommandExecutionResult.Fail(fail.ErrorMessage);

        return new CommandExecutionResult.Success("File moved successfully");
    }
}