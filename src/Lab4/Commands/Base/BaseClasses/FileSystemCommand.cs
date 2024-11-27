using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;

public abstract class FileSystemCommand : ICommand
{
    public CommandExecutionResult Execute(FileSystemContext context)
    {
        var validator = new FileSystemCommandValidator(context);
        ValidationResult connectResult = validator.ValidateFileSystemConnected();
        if (connectResult is ValidationResult.Fail)
            return new CommandExecutionResult.Fail(connectResult.Data);
        return ExecuteValidated(context, validator);
    }

    protected abstract CommandExecutionResult ExecuteValidated(FileSystemContext context, FileSystemCommandValidator validator);
}