using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeGoto;

public class TreeGotoCommandBuilder : BaseCommandBuilder
{
    public override CommandBuildResult Build()
    {
        if (Path is null)
            return new CommandBuildResult.Fail("Path parameter is required");

        return new CommandBuildResult.Success(new TreeGotoCommand(Path));
    }
}