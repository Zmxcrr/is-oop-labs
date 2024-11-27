using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Disconnect;

public class DisconnectCommand : FileSystemCommand
{
    protected override CommandExecutionResult ExecuteValidated(FileSystemContext context, FileSystemCommandValidator validator)
    {
        context.FileSystem.Disconnect();
        context.FileSystem = new NullFileSystem();
        context.RelativePath = string.Empty;

        return new CommandExecutionResult.Success("Disconnected successfully");
    }
}