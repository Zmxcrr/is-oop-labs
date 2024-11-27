using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;

public class ConnectCommandBuilder : BaseCommandBuilder
{
    private readonly IDirectoryDriver _directoryDriver;
    private readonly IPathDriver _pathDriver;
    private string? _connectionMode;

    public ConnectCommandBuilder(IPathDriver? pathDriver = null, IDirectoryDriver? driver = null)
    {
        _pathDriver = pathDriver ?? new LocalPathDriver();
        _directoryDriver = driver ?? new LocalDirectoryDriver();
    }

    public override ConnectCommandBuilder Reset()
    {
        _connectionMode = null;
        Path = null;
        return this;
    }

    public ConnectCommandBuilder SetConnectionMode(string mode)
    {
        _connectionMode = mode.ToLower(System.Globalization.CultureInfo.CurrentCulture);
        return this;
    }

    public override CommandBuildResult Build()
    {
        if (_connectionMode is null)
            return new CommandBuildResult.Fail("Specified connection mode required, use -m to specify");

        if (Path is null)
            return new CommandBuildResult.Fail("Connection path is not specified");

        return _connectionMode switch
        {
            "local" => new CommandBuildResult.Success(new ConnectLocalCommand(Path, _directoryDriver, _pathDriver)),
            _ => new CommandBuildResult.Fail("Unsupported connection mode"),
        };
    }
}