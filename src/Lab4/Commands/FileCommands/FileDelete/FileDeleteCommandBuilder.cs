using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileDelete;

public class FileDeleteCommandBuilder : BaseCommandBuilder
{
    public override CommandBuildResult Build()
    {
        if (Path is null)
            return new CommandBuildResult.Fail("Missing file path");

        return new CommandBuildResult.Success(new FileDeleteCommand(Path));
    }
}