using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileRename;

public class FileRenameCommandBuilder : BaseCommandBuilder
{
    private string? _name;

    public override FileRenameCommandBuilder Reset()
    {
        Path = null;
        _name = null;
        return this;
    }

    public FileRenameCommandBuilder SetName(string name)
    {
        _name = name;
        return this;
    }

    public override CommandBuildResult Build()
    {
        if (Path is null)
            return new CommandBuildResult.Fail("Missing path");

        if (_name is null)
            return new CommandBuildResult.Fail("Missing new name");

        return new CommandBuildResult.Success(new FileRenameCommand(Path, _name));
    }
}