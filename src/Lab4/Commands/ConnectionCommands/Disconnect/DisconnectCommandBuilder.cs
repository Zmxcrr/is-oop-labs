using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Disconnect;

public class DisconnectCommandBuilder : IBuilder
{
    public CommandBuildResult Build()
    {
        return new CommandBuildResult.Success(new DisconnectCommand());
    }

    public IBuilder Reset()
    {
        return this;
    }
}