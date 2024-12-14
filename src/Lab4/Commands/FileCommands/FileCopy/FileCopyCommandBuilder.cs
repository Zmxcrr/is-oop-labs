using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileCopy;

public class FileCopyCommandBuilder : BaseCommandBuilder
{
    private protected string? DestinationPath { get; set; }

    public override FileCopyCommandBuilder Reset()
    {
        Path = null;
        DestinationPath = null;
        return this;
    }

    public FileCopyCommandBuilder SetDestinationPath(string path)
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

        return new CommandBuildResult.Success(new FileCopyCommand(Path, DestinationPath));
    }
}