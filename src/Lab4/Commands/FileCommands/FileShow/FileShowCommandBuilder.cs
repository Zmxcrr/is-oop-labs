using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileOutput;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;

public class FileShowCommandBuilder : BaseCommandBuilder
{
    private IFileOutput _fileOutput = new ConsoleFileOutput();

    public override FileShowCommandBuilder Reset()
    {
        _fileOutput = new ConsoleFileOutput();
        return this;
    }

    public FileShowCommandBuilder SetOutputMode(IFileOutput fileOutput)
    {
        _fileOutput = fileOutput;
        return this;
    }

    public override CommandBuildResult Build()
    {
        if (Path is null)
            return new CommandBuildResult.Fail("Path to file missing");

        return new CommandBuildResult.Success(new FileShowCommand(Path, _fileOutput));
    }
}