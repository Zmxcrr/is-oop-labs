using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileMove;

public class FileMoveCommandBuilder : BaseCommandBuilder
{
    private protected string? DestinationPath { get; set; }

    public override FileMoveCommandBuilder Reset()
    {
        Path = null;
        DestinationPath = null;
        return this;
    }

    public FileMoveCommandBuilder SetDestinationPath(string path)
    {
        DestinationPath = path;
        return this;
    }

    public override CommandBuildResult Build()
    {
        if (Path is null)
            return new CommandBuildResult.Fail("Missing source path");

        if (DestinationPath is null)
            return new CommandBuildResult.Fail("Missing destination path");

        return new CommandBuildResult.Success(new FileMoveCommand(Path, DestinationPath));
    }
}