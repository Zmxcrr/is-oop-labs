using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;

public class ConnectLocalCommand : ICommand
{
    private readonly string _path;
    private readonly IDirectoryDriver _directoryDriver;
    private readonly IPathDriver _pathDriver;

    public ConnectLocalCommand(string path, IDirectoryDriver directoryDriver, IPathDriver pathDriver)
    {
        _path = path;
        _directoryDriver = directoryDriver;
        _pathDriver = pathDriver;
    }

    public CommandExecutionResult Execute(FileSystemContext context)
    {
        if (context.FileSystem is not NullFileSystem)
            return new CommandExecutionResult.Fail("File system is already connected");

        FileSystemOperationResult operationResult = _pathDriver.IsPathAbsolute(_path);
        if (operationResult is not FileSystemOperationResult.Success<bool> rooted)
            return new CommandExecutionResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        if (!rooted.Result)
            return new CommandExecutionResult.Fail("Path is not absolute");

        operationResult = _pathDriver.IsPathExists(_path);
        if (operationResult is not FileSystemOperationResult.Success<bool> exists)
            return new CommandExecutionResult.Fail(((FileSystemOperationResult.Fail)operationResult).ErrorMessage);

        if (!exists.Result)
            return new CommandExecutionResult.Fail("Path does not exists");

        context.FileSystem = new LocalFileSystem(_path, _directoryDriver, _pathDriver);
        context.RelativePath = string.Empty;

        return new CommandExecutionResult.Success("Connected successfully");
    }
}